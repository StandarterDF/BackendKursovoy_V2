#pragma warning disable CS8602 // Dereference of a possibly null reference.
using BackendLabsTry2.DbContexts;
using BackendLabsTry2.Models;
using BackendLabsTry2.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BackendLabsTry2.Controllers
{
    /// <summary>
    /// Контроллер для управления регистрациями студентов на активности.
    /// Позволяет регистрировать студентов, подтверждать участие и получать списки регистраций.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class StudentActivitiesController : ControllerBase
    {
        private readonly ApplicationContext _context;

        public StudentActivitiesController(ApplicationContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Получить все регистрации студентов на активности.
        /// </summary>
        /// <returns>Список всех регистраций с данными студентов и активностей.</returns>
        /// <response code="200">Возвращает список регистраций.</response>
        // GET: api/studentactivities
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<StudentActivityDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<StudentActivityDto>>> GetStudentActivities()
        {
            var studentActivities = await _context.StudentActivities
                .Include(sa => sa.Student)
                .Include(sa => sa.Activity)
                    .ThenInclude(a => a.ActivityType)
                .Select(sa => new StudentActivityDto
                {
                    Id = sa.Id,
                    StudentId = sa.StudentId,
                    Student = sa.Student == null ? null : new StudentDto
                    {
                        Id = sa.Student!.Id,
                        FirstName = sa.Student.FirstName,
                        LastName = sa.Student.LastName,
                        MiddleName = sa.Student.MiddleName,
                        Group = sa.Student.Group,
                        Course = sa.Student.Course,
                        StudentId = sa.Student.StudentId,
                        CreatedAt = sa.Student.CreatedAt
                    },
                    ActivityId = sa.ActivityId,
                    Activity = sa.Activity == null ? null : new ActivityDto
                    {
                        Id = sa.Activity!.Id,
                        Title = sa.Activity.Title,
                        Description = sa.Activity.Description,
                        ActivityTypeId = sa.Activity.ActivityTypeId,
                        ActivityType = sa.Activity.ActivityType == null ? null : new ActivityTypeDto
                        {
                            Id = sa.Activity.ActivityType!.Id,
                            Name = sa.Activity.ActivityType.Name,
                            Description = sa.Activity.ActivityType.Description
                        },
                        StartDate = sa.Activity.StartDate,
                        EndDate = sa.Activity.EndDate,
                        MaxParticipants = sa.Activity.MaxParticipants,
                        Points = sa.Activity.Points,
                        Location = sa.Activity.Location,
                        IsActive = sa.Activity.IsActive,
                        CreatedAt = sa.Activity.CreatedAt
                    },
                    Status = sa.Status,
                    RegistrationDate = sa.RegistrationDate,
                    CompletionDate = sa.CompletionDate,
                    EarnedPoints = sa.EarnedPoints,
                    Comment = sa.Comment
                })
                .ToListAsync();

            return studentActivities;
        }

        /// <summary>
        /// Получить регистрацию по ID.
        /// </summary>
        /// <param name="id">Идентификатор регистрации.</param>
        /// <returns>Регистрация с указанным ID.</returns>
        /// <response code="200">Возвращает регистрацию.</response>
        /// <response code="404">Если регистрация не найдена.</response>
        // GET: api/studentactivities/5
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(StudentActivityDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<StudentActivityDto>> GetStudentActivity(int id)
        {
            var studentActivity = await _context.StudentActivities
                .Include(sa => sa.Student)
                .Include(sa => sa.Activity)
                    .ThenInclude(a => a.ActivityType)
                .FirstOrDefaultAsync(sa => sa.Id == id);

            if (studentActivity == null)
            {
                return NotFound();
            }

            var dto = new StudentActivityDto
            {
                Id = studentActivity.Id,
                StudentId = studentActivity.StudentId,
                Student = studentActivity.Student == null ? null : new StudentDto
                {
                    Id = studentActivity.Student!.Id,
                    FirstName = studentActivity.Student.FirstName,
                    LastName = studentActivity.Student.LastName,
                    MiddleName = studentActivity.Student.MiddleName,
                    Group = studentActivity.Student.Group,
                    Course = studentActivity.Student.Course,
                    StudentId = studentActivity.Student.StudentId,
                    CreatedAt = studentActivity.Student.CreatedAt
                },
                ActivityId = studentActivity.ActivityId,
                Activity = studentActivity.Activity == null ? null : new ActivityDto
                {
                    Id = studentActivity.Activity!.Id,
                    Title = studentActivity.Activity.Title,
                    Description = studentActivity.Activity.Description,
                    ActivityTypeId = studentActivity.Activity.ActivityTypeId,
                    ActivityType = studentActivity.Activity.ActivityType == null ? null : new ActivityTypeDto
                    {
                        Id = studentActivity.Activity.ActivityType!.Id,
                        Name = studentActivity.Activity.ActivityType.Name,
                        Description = studentActivity.Activity.ActivityType.Description
                    },
                    StartDate = studentActivity.Activity.StartDate,
                    EndDate = studentActivity.Activity.EndDate,
                    MaxParticipants = studentActivity.Activity.MaxParticipants,
                    Points = studentActivity.Activity.Points,
                    Location = studentActivity.Activity.Location,
                    IsActive = studentActivity.Activity.IsActive,
                    CreatedAt = studentActivity.Activity.CreatedAt
                },
                Status = studentActivity.Status,
                RegistrationDate = studentActivity.RegistrationDate,
                CompletionDate = studentActivity.CompletionDate,
                EarnedPoints = studentActivity.EarnedPoints,
                Comment = studentActivity.Comment
            };

            return dto;
        }

        /// <summary>
        /// Получить все регистрации конкретного студента.
        /// </summary>
        /// <param name="studentId">ID студента.</param>
        /// <returns>Список регистраций студента с данными активностей.</returns>
        /// <response code="200">Возвращает список регистраций студента.</response>
        // GET: api/studentactivities/student/5
        [HttpGet("student/{studentId}")]
        [ProducesResponseType(typeof(IEnumerable<StudentActivityDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<StudentActivityDto>>> GetActivitiesByStudent(int studentId)
        {
            var studentActivities = await _context.StudentActivities
                .Include(sa => sa.Activity)
                    .ThenInclude(a => a.ActivityType)
                .Where(sa => sa.StudentId == studentId)
                .Select(sa => new StudentActivityDto
                {
                    Id = sa.Id,
                    StudentId = sa.StudentId,
                    ActivityId = sa.ActivityId,
                    Activity = sa.Activity == null ? null : new ActivityDto
                    {
                        Id = sa.Activity!.Id,
                        Title = sa.Activity.Title,
                        Description = sa.Activity.Description,
                        ActivityTypeId = sa.Activity.ActivityTypeId,
                        ActivityType = sa.Activity.ActivityType == null ? null : new ActivityTypeDto
                        {
                            Id = sa.Activity.ActivityType!.Id,
                            Name = sa.Activity.ActivityType.Name,
                            Description = sa.Activity.ActivityType.Description
                        },
                        StartDate = sa.Activity.StartDate,
                        EndDate = sa.Activity.EndDate,
                        MaxParticipants = sa.Activity.MaxParticipants,
                        Points = sa.Activity.Points,
                        Location = sa.Activity.Location,
                        IsActive = sa.Activity.IsActive,
                        CreatedAt = sa.Activity.CreatedAt
                    },
                    Status = sa.Status,
                    RegistrationDate = sa.RegistrationDate,
                    CompletionDate = sa.CompletionDate,
                    EarnedPoints = sa.EarnedPoints,
                    Comment = sa.Comment
                })
                .ToListAsync();

            return studentActivities;
        }

        /// <summary>
        /// Получить всех студентов, зарегистрированных на активность.
        /// </summary>
        /// <param name="activityId">ID активности.</param>
        /// <returns>Список регистраций на активность с данными студентов.</returns>
        /// <response code="200">Возвращает список регистраций на активность.</response>
        // GET: api/studentactivities/activity/5
        [HttpGet("activity/{activityId}")]
        [ProducesResponseType(typeof(IEnumerable<StudentActivityDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<StudentActivityDto>>> GetStudentsByActivity(int activityId)
        {
            var studentActivities = await _context.StudentActivities
                .Include(sa => sa.Student)
                .Where(sa => sa.ActivityId == activityId)
                .Select(sa => new StudentActivityDto
                {
                    Id = sa.Id,
                    StudentId = sa.StudentId,
                    Student = sa.Student == null ? null : new StudentDto
                    {
                        Id = sa.Student!.Id,
                        FirstName = sa.Student.FirstName,
                        LastName = sa.Student.LastName,
                        MiddleName = sa.Student.MiddleName,
                        Group = sa.Student.Group,
                        Course = sa.Student.Course,
                        StudentId = sa.Student.StudentId,
                        CreatedAt = sa.Student.CreatedAt
                    },
                    ActivityId = sa.ActivityId,
                    Status = sa.Status,
                    RegistrationDate = sa.RegistrationDate,
                    CompletionDate = sa.CompletionDate,
                    EarnedPoints = sa.EarnedPoints,
                    Comment = sa.Comment
                })
                .ToListAsync();

            return studentActivities;
        }

        /// <summary>
        /// Зарегистрировать студента на активность.
        /// </summary>
        /// <param name="model">Данные для регистрации (StudentId и ActivityId).</param>
        /// <returns>Созданная регистрация.</returns>
        /// <response code="201">Возвращает созданную регистрацию.</response>
        /// <response code="400">Если студент или активность не найдены.</response>
        /// <response code="409">Если студент уже зарегистрирован на эту активность.</response>
        /// <example>
        /// Пример запроса:
        /// {
        ///     "studentId": 1,
        ///     "activityId": 2
        /// }
        /// </example>
        // POST: api/studentactivities/register
        [HttpPost("register")]
        [ProducesResponseType(typeof(StudentActivityDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<StudentActivityDto>> RegisterStudent([FromBody] RegisterModel model)
        {
            var student = await _context.Students.FindAsync(model.StudentId);
            var activity = await _context.Activities.FindAsync(model.ActivityId);

            if (student == null || activity == null)
            {
                return BadRequest("Student or Activity not found");
            }

            var existingRegistration = await _context.StudentActivities
                .FirstOrDefaultAsync(sa => sa.StudentId == model.StudentId && sa.ActivityId == model.ActivityId);

            if (existingRegistration != null)
            {
                return Conflict("Student already registered for this activity");
            }

            var studentActivity = new StudentActivity
            {
                StudentId = model.StudentId,
                ActivityId = model.ActivityId,
                Status = ParticipationStatus.Registered
            };

            _context.StudentActivities.Add(studentActivity);
            await _context.SaveChangesAsync();

            // Load related data for response
            await _context.Entry(studentActivity).Reference(sa => sa.Student).LoadAsync();
            await _context.Entry(studentActivity).Reference(sa => sa.Activity).LoadAsync();
            if (studentActivity.Activity != null)
            {
                await _context.Entry(studentActivity.Activity).Reference(a => a.ActivityType).LoadAsync();
            }

            var dto = new StudentActivityDto
            {
                Id = studentActivity.Id,
                StudentId = studentActivity.StudentId,
                Student = studentActivity.Student == null ? null : new StudentDto
                {
                    Id = studentActivity.Student!.Id,
                    FirstName = studentActivity.Student.FirstName,
                    LastName = studentActivity.Student.LastName,
                    MiddleName = studentActivity.Student.MiddleName,
                    Group = studentActivity.Student.Group,
                    Course = studentActivity.Student.Course,
                    StudentId = studentActivity.Student.StudentId,
                    CreatedAt = studentActivity.Student.CreatedAt
                },
                ActivityId = studentActivity.ActivityId,
                Activity = studentActivity.Activity == null ? null : new ActivityDto
                {
                    Id = studentActivity.Activity!.Id,
                    Title = studentActivity.Activity.Title,
                    Description = studentActivity.Activity.Description,
                    ActivityTypeId = studentActivity.Activity.ActivityTypeId,
                    ActivityType = studentActivity.Activity.ActivityType == null ? null : new ActivityTypeDto
                    {
                        Id = studentActivity.Activity.ActivityType!.Id,
                        Name = studentActivity.Activity.ActivityType.Name,
                        Description = studentActivity.Activity.ActivityType.Description
                    },
                    StartDate = studentActivity.Activity.StartDate,
                    EndDate = studentActivity.Activity.EndDate,
                    MaxParticipants = studentActivity.Activity.MaxParticipants,
                    Points = studentActivity.Activity.Points,
                    Location = studentActivity.Activity.Location,
                    IsActive = studentActivity.Activity.IsActive,
                    CreatedAt = studentActivity.Activity.CreatedAt
                },
                Status = studentActivity.Status,
                RegistrationDate = studentActivity.RegistrationDate,
                CompletionDate = studentActivity.CompletionDate,
                EarnedPoints = studentActivity.EarnedPoints,
                Comment = studentActivity.Comment
            };

            return CreatedAtAction(nameof(GetStudentActivity), new { id = studentActivity.Id }, dto);
        }

        /// <summary>
        /// Подтвердить участие студента в активности (завершить регистрацию).
        /// </summary>
        /// <param name="id">ID регистрации.</param>
        /// <response code="204">Участие успешно подтверждено.</response>
        /// <response code="404">Если регистрация не найдена.</response>
        // PUT: api/studentactivities/5/confirm
        [HttpPut("{id}/confirm")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ConfirmParticipation(int id)
        {
            var studentActivity = await _context.StudentActivities.FindAsync(id);
            if (studentActivity == null)
            {
                return NotFound();
            }

            studentActivity.Status = ParticipationStatus.Completed;
            studentActivity.CompletionDate = DateTime.UtcNow;
            studentActivity.EarnedPoints = studentActivity.Activity?.Points ?? 1;

            _context.Entry(studentActivity).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Удалить регистрацию.
        /// </summary>
        /// <param name="id">ID регистрации.</param>
        /// <response code="204">Регистрация успешно удалена.</response>
        /// <response code="404">Если регистрация не найдена.</response>
        // DELETE: api/studentactivities/5
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteStudentActivity(int id)
        {
            var studentActivity = await _context.StudentActivities.FindAsync(id);
            if (studentActivity == null)
            {
                return NotFound();
            }

            _context.StudentActivities.Remove(studentActivity);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }

    public class RegisterModel
    {
        /// <summary>
        /// ID студента.
        /// </summary>
        public int StudentId { get; set; }

        /// <summary>
        /// ID активности.
        /// </summary>
        public int ActivityId { get; set; }
    }
}
