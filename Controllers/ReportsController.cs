#pragma warning disable CS8602 // Dereference of a possibly null reference.
using BackendLabsTry2.DbContexts;
using BackendLabsTry2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BackendLabsTry2.Controllers
{
    /// <summary>
    /// Контроллер для получения отчетов по студентам и активностям.
    /// Предоставляет статистику, рейтинги и сводные данные.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly ApplicationContext _context;

        public ReportsController(ApplicationContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Получить рейтинг студентов по заработанным баллам.
        /// </summary>
        /// <returns>Список студентов, отсортированный по убыванию баллов.</returns>
        /// <response code="200">Возвращает рейтинг студентов.</response>
        // GET: api/reports/student-ranking
        [HttpGet("student-ranking")]
        [ProducesResponseType(typeof(IEnumerable<object>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<object>>> GetStudentRanking()
        {
            var ranking = await _context.Students
                .Select(s => new
                {
                    StudentId = s.Id,
                    FullName = $"{s.LastName} {s.FirstName} {s.MiddleName}".Trim(),
                    Group = s.Group,
                    Course = s.Course,
                    TotalPoints = s.StudentActivities
                        .Where(sa => sa.Status == ParticipationStatus.Completed)
                        .Sum(sa => sa.EarnedPoints ?? 0),
                    ActivitiesCount = s.StudentActivities
                        .Count(sa => sa.Status == ParticipationStatus.Completed)
                })
                .OrderByDescending(r => r.TotalPoints)
                .ToListAsync();

            return ranking;
        }

        /// <summary>
        /// Получить статистику по активностям.
        /// </summary>
        /// <returns>Список активностей с количеством зарегистрированных и завершивших.</returns>
        /// <response code="200">Возвращает статистику по активностям.</response>
        // GET: api/reports/activity-stats
        [HttpGet("activity-stats")]
        [ProducesResponseType(typeof(IEnumerable<object>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<object>>> GetActivityStats()
        {
            var activities = await _context.Activities
                .Include(a => a.ActivityType)
                .Include(a => a.StudentActivities)
                .ToListAsync();

            var stats = activities.Select(a => new
            {
                ActivityId = a.Id,
                Title = a.Title,
                ActivityType = a.ActivityType?.Name ?? "Unknown",
                StartDate = a.StartDate,
                RegisteredCount = a.StudentActivities.Count(sa => sa.Status == ParticipationStatus.Registered),
                CompletedCount = a.StudentActivities.Count(sa => sa.Status == ParticipationStatus.Completed),
                MaxParticipants = a.MaxParticipants,
                IsActive = a.IsActive
            }).ToList();

            return stats;
        }

        /// <summary>
        /// Получить сводную информацию о студенте: баллы, активности по типам, последние регистрации.
        /// </summary>
        /// <param name="id">ID студента.</param>
        /// <returns>Сводная информация о студенте.</returns>
        /// <response code="200">Возвращает сводную информацию.</response>
        /// <response code="404">Если студент не найден.</response>
        // GET: api/reports/student/{id}/summary
        [HttpGet("student/{id}/summary")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<object>> GetStudentSummary(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }

            var activities = await _context.StudentActivities
                .Include(sa => sa.Activity)
                    .ThenInclude(a => a.ActivityType)
                .Where(sa => sa.StudentId == id)
                .ToListAsync();

            var summary = new
            {
                Student = new
                {
                    student.Id,
                    FullName = $"{student.LastName} {student.FirstName} {student.MiddleName}".Trim(),
                    student.Group,
                    student.Course
                },
                TotalPoints = activities
                    .Where(a => a.Status == ParticipationStatus.Completed)
                    .Sum(a => a.EarnedPoints ?? 0),
                ActivitiesByType = activities
                    .GroupBy(a => a.Activity?.ActivityType?.Name ?? "Unknown")
                    .Select(g => new
                    {
                        ActivityType = g.Key,
                        Count = g.Count(),
                        Points = g.Where(a => a.Status == ParticipationStatus.Completed)
                                  .Sum(a => a.EarnedPoints ?? 0)
                    }),
                RecentActivities = activities
                    .OrderByDescending(a => a.RegistrationDate)
                    .Take(5)
                    .Select(a => new
                    {
                        a.Id,
                        ActivityTitle = a.Activity?.Title,
                        a.Status,
                        a.RegistrationDate,
                        a.EarnedPoints
                    })
            };

            return summary;
        }

        /// <summary>
        /// Получить топ студентов по баллам.
        /// </summary>
        /// <param name="count">Количество студентов в топе (по умолчанию 10).</param>
        /// <returns>Список лучших студентов.</returns>
        /// <response code="200">Возвращает топ студентов.</response>
        /// <example>
        /// Пример запроса: GET /api/reports/top-students?count=5
        /// </example>
        // GET: api/reports/top-students
        [HttpGet("top-students")]
        [ProducesResponseType(typeof(IEnumerable<object>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<object>>> GetTopStudents([FromQuery] int count = 10)
        {
            var topStudents = await _context.Students
                .Select(s => new
                {
                    StudentId = s.Id,
                    FullName = $"{s.LastName} {s.FirstName} {s.MiddleName}".Trim(),
                    Group = s.Group,
                    Course = s.Course,
                    TotalPoints = s.StudentActivities
                        .Where(sa => sa.Status == ParticipationStatus.Completed)
                        .Sum(sa => sa.EarnedPoints ?? 0)
                })
                .OrderByDescending(s => s.TotalPoints)
                .Take(count)
                .ToListAsync();

            return topStudents;
        }
    }
}
