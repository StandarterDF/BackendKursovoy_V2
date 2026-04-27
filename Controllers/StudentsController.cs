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
    /// Контроллер для управления студентами.
    /// Позволяет получать список, создавать, обновлять и удалять студентов.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StudentsController : ControllerBase
    {
        private readonly ApplicationContext _context;

        public StudentsController(ApplicationContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Получить список всех студентов.
        /// </summary>
        /// <returns>Список студентов в формате JSON.</returns>
        /// <response code="200">Возвращает список студентов.</response>
        // GET: api/students
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<StudentDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<StudentDto>>> GetStudents()
        {
            var students = await _context.Students
                .Select(s => new StudentDto
                {
                    Id = s.Id,
                    FirstName = s.FirstName,
                    LastName = s.LastName,
                    MiddleName = s.MiddleName,
                    Group = s.Group,
                    Course = s.Course,
                    StudentId = s.StudentId,
                    CreatedAt = s.CreatedAt
                })
                .ToListAsync();

            return students;
        }

        /// <summary>
        /// Получить студента по ID.
        /// </summary>
        /// <param name="id">Идентификатор студента (целое число).</param>
        /// <returns>Студент с указанным ID.</returns>
        /// <response code="200">Возвращает студента.</response>
        /// <response code="404">Если студент не найден.</response>
        // GET: api/students/5
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(StudentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<StudentDto>> GetStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            var dto = new StudentDto
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                MiddleName = student.MiddleName,
                Group = student.Group,
                Course = student.Course,
                StudentId = student.StudentId,
                CreatedAt = student.CreatedAt
            };

            return dto;
        }

        /// <summary>
        /// Создать нового студента.
        /// </summary>
        /// <param name="student">Данные нового студента.</param>
        /// <returns>Созданный студент.</returns>
        /// <response code="201">Возвращает созданного студента.</response>
        /// <response code="400">Если данные некорректны.</response>
        /// <example>
        /// Пример запроса:
        /// {
        ///     "firstName": "Иван",
        ///     "lastName": "Петров",
        ///     "middleName": "Сергеевич",
        ///     "group": "ИТ-21",
        ///     "course": 2,
        ///     "studentId": "S2001"
        /// }
        /// </example>
        // POST: api/students
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(StudentDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<StudentDto>> PostStudent(Student student)
        {
            // Set CreatedAt if not provided
            if (student.CreatedAt == default)
                student.CreatedAt = DateTime.UtcNow;

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            var dto = new StudentDto
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                MiddleName = student.MiddleName,
                Group = student.Group,
                Course = student.Course,
                StudentId = student.StudentId,
                CreatedAt = student.CreatedAt
            };

            return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, dto);
        }

        /// <summary>
        /// Обновить данные студента.
        /// </summary>
        /// <param name="id">Идентификатор студента.</param>
        /// <param name="student">Обновленные данные студента.</param>
        /// <response code="204">Данные успешно обновлены.</response>
        /// <response code="400">Если ID в URL не совпадает с ID в теле запроса.</response>
        /// <response code="404">Если студент не найден.</response>
        /// <example>
        /// Пример запроса:
        /// {
        ///     "id": 1,
        ///     "firstName": "Александр",
        ///     "lastName": "Иванов",
        ///     "middleName": "Петрович",
        ///     "group": "ИТ-21",
        ///     "course": 2,
        ///     "studentId": "S1001"
        /// }
        /// </example>
        // PUT: api/students/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> PutStudent(int id, Student student)
        {
            if (id != student.Id)
            {
                return BadRequest();
            }

            // Load existing entity to preserve CreatedAt
            var existingStudent = await _context.Students.FindAsync(id);
            if (existingStudent == null)
            {
                return NotFound();
            }

            // Preserve original CreatedAt
            var originalCreatedAt = existingStudent.CreatedAt;

            // Update only the fields that should be modified (preserve CreatedAt)
            _context.Entry(existingStudent).CurrentValues.SetValues(student);
            existingStudent.CreatedAt = originalCreatedAt;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StudentExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        /// <summary>
        /// Удалить студента.
        /// </summary>
        /// <param name="id">Идентификатор студента.</param>
        /// <response code="204">Студент успешно удален.</response>
        /// <response code="404">Если студент не найден.</response>
        // DELETE: api/students/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool StudentExists(int id)
        {
            return _context.Students.Any(e => e.Id == id);
        }
    }
}
