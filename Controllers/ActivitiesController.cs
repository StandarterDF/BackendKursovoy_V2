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
    /// Контроллер для управления активностями (мероприятиями).
    /// Позволяет получать список, создавать, обновлять и удалять активности.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ActivitiesController : ControllerBase
    {
        private readonly ApplicationContext _context;

        public ActivitiesController(ApplicationContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Получить список всех активностей.
        /// </summary>
        /// <returns>Список активностей с типами активностей.</returns>
        /// <response code="200">Возвращает список активностей.</response>
        // GET: api/activities
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ActivityDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ActivityDto>>> GetActivities()
        {
            var activities = await _context.Activities
                .Include(a => a.ActivityType)
                .Select(a => new ActivityDto
                {
                    Id = a.Id,
                    Title = a.Title,
                    Description = a.Description,
                    ActivityTypeId = a.ActivityTypeId,
                    ActivityType = a.ActivityType != null ? new ActivityTypeDto
                    {
                        Id = a.ActivityType.Id,
                        Name = a.ActivityType.Name,
                        Description = a.ActivityType.Description
                    } : null,
                    StartDate = a.StartDate,
                    EndDate = a.EndDate,
                    MaxParticipants = a.MaxParticipants,
                    Points = a.Points,
                    Location = a.Location,
                    IsActive = a.IsActive,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();

            return activities;
        }

        /// <summary>
        /// Получить активность по ID.
        /// </summary>
        /// <param name="id">Идентификатор активности.</param>
        /// <returns>Активность с указанным ID.</returns>
        /// <response code="200">Возвращает активность.</response>
        /// <response code="404">Если активность не найдена.</response>
        // GET: api/activities/5
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ActivityDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ActivityDto>> GetActivity(int id)
        {
            var activity = await _context.Activities
                .Include(a => a.ActivityType)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (activity == null)
            {
                return NotFound();
            }

            var dto = new ActivityDto
            {
                Id = activity.Id,
                Title = activity.Title,
                Description = activity.Description,
                ActivityTypeId = activity.ActivityTypeId,
                ActivityType = activity.ActivityType != null ? new ActivityTypeDto
                {
                    Id = activity.ActivityType.Id,
                    Name = activity.ActivityType.Name,
                    Description = activity.ActivityType.Description
                } : null,
                StartDate = activity.StartDate,
                EndDate = activity.EndDate,
                MaxParticipants = activity.MaxParticipants,
                Points = activity.Points,
                Location = activity.Location,
                IsActive = activity.IsActive,
                CreatedAt = activity.CreatedAt
            };

            return dto;
        }

        /// <summary>
        /// Создать новую активность.
        /// </summary>
        /// <param name="activity">Данные новой активности.</param>
        /// <returns>Созданная активность.</returns>
        /// <response code="201">Возвращает созданную активность.</response>
        /// <response code="400">Если данные некорректны.</response>
        /// <example>
        /// Пример запроса:
        /// {
        ///     "title": "Новая активность",
        ///     "description": "Описание активности",
        ///     "activityTypeId": 1,
        ///     "startDate": "2026-06-01T10:00:00Z",
        ///     "maxParticipants": 30,
        ///     "points": 3,
        ///     "location": "Аудитория 101",
        ///     "isActive": true
        /// }
        /// </example>
        // POST: api/activities
        [HttpPost]
        [ProducesResponseType(typeof(ActivityDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ActivityDto>> PostActivity(Activity activity)
        {
            // Ensure DateTime values are UTC for PostgreSQL
            if (activity.StartDate.Kind == DateTimeKind.Unspecified)
                activity.StartDate = DateTime.SpecifyKind(activity.StartDate, DateTimeKind.Utc);
            if (activity.EndDate.HasValue && activity.EndDate.Value.Kind == DateTimeKind.Unspecified)
                activity.EndDate = DateTime.SpecifyKind(activity.EndDate.Value, DateTimeKind.Utc);

            // Set CreatedAt if not provided
            if (activity.CreatedAt == default)
                activity.CreatedAt = DateTime.UtcNow;

            _context.Activities.Add(activity);
            await _context.SaveChangesAsync();

            // Load ActivityType for response
            await _context.Entry(activity).Reference(a => a.ActivityType).LoadAsync();

            var dto = new ActivityDto
            {
                Id = activity.Id,
                Title = activity.Title,
                Description = activity.Description,
                ActivityTypeId = activity.ActivityTypeId,
                ActivityType = activity.ActivityType != null ? new ActivityTypeDto
                {
                    Id = activity.ActivityType.Id,
                    Name = activity.ActivityType.Name,
                    Description = activity.ActivityType.Description
                } : null,
                StartDate = activity.StartDate,
                EndDate = activity.EndDate,
                MaxParticipants = activity.MaxParticipants,
                Points = activity.Points,
                Location = activity.Location,
                IsActive = activity.IsActive,
                CreatedAt = activity.CreatedAt
            };

            return CreatedAtAction(nameof(GetActivity), new { id = activity.Id }, dto);
        }

        /// <summary>
        /// Обновить данные активности.
        /// </summary>
        /// <param name="id">Идентификатор активности.</param>
        /// <param name="activity">Обновленные данные активности.</param>
        /// <response code="204">Данные успешно обновлены.</response>
        /// <response code="400">Если ID в URL не совпадает с ID в теле запроса.</response>
        /// <response code="404">Если активность не найдена.</response>
        /// <example>
        /// Пример запроса:
        /// {
        ///     "id": 1,
        ///     "title": "Обновленная активность",
        ///     "description": "Новое описание",
        ///     "activityTypeId": 2,
        ///     "startDate": "2026-06-01T10:00:00Z",
        ///     "maxParticipants": 40,
        ///     "points": 4,
        ///     "location": "Аудитория 202",
        ///     "isActive": false
        /// }
        /// </example>
        // PUT: api/activities/5
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> PutActivity(int id, Activity activity)
        {
            if (id != activity.Id)
            {
                return BadRequest();
            }

            // Load existing entity to preserve CreatedAt and handle DateTime correctly
            var existingActivity = await _context.Activities.FindAsync(id);
            if (existingActivity == null)
            {
                return NotFound();
            }

            // Preserve original CreatedAt
            var originalCreatedAt = existingActivity.CreatedAt;

            // Ensure DateTime values are UTC for PostgreSQL
            if (activity.StartDate.Kind == DateTimeKind.Unspecified)
                activity.StartDate = DateTime.SpecifyKind(activity.StartDate, DateTimeKind.Utc);
            if (activity.EndDate.HasValue && activity.EndDate.Value.Kind == DateTimeKind.Unspecified)
                activity.EndDate = DateTime.SpecifyKind(activity.EndDate.Value, DateTimeKind.Utc);

            // Update only the fields that should be modified (preserve CreatedAt)
            _context.Entry(existingActivity).CurrentValues.SetValues(activity);
            existingActivity.CreatedAt = originalCreatedAt;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ActivityExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        /// <summary>
        /// Удалить активность.
        /// </summary>
        /// <param name="id">Идентификатор активности.</param>
        /// <response code="204">Активность успешно удалена.</response>
        /// <response code="404">Если активность не найдена.</response>
        // DELETE: api/activities/5
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteActivity(int id)
        {
            var activity = await _context.Activities.FindAsync(id);
            if (activity == null)
            {
                return NotFound();
            }

            _context.Activities.Remove(activity);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ActivityExists(int id)
        {
            return _context.Activities.Any(e => e.Id == id);
        }
    }
}
