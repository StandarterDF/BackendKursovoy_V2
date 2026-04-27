using BackendLabsTry2.DbContexts;
using BackendLabsTry2.Models;
using BackendLabsTry2.Models.DTOs;
using BackendLabsTry2.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BackendLabsTry2.Controllers
{
    /// <summary>
    /// Контроллер для управления аутентификацией и регистрацией пользователей.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationContext _context;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IPasswordHasher<User> _passwordHasher;

        public AuthController(ApplicationContext context, IJwtTokenService jwtTokenService, IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _jwtTokenService = jwtTokenService;
            _passwordHasher = passwordHasher;
        }

        /// <summary>
        /// Регистрация нового пользователя.
        /// </summary>
        /// <param name="registerDto">Данные для регистрации.</param>
        /// <returns>Результат операции.</returns>
        /// <response code="200">Пользователь успешно зарегистрирован.</response>
        /// <response code="400">Если пользователь уже существует или данные некорректны.</response>
        // POST: api/auth/register
        [HttpPost("register")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            // Проверка на существование пользователя
            if (await _context.Users.AnyAsync(u => u.UserName == registerDto.UserName || u.Email == registerDto.Email))
            {
                return BadRequest("Пользователь с таким именем или email уже существует.");
            }

            // Создание нового пользователя
            var user = new User
            {
                UserName = registerDto.UserName,
                Email = registerDto.Email,
                CreatedAt = DateTime.UtcNow
            };

            // Хеширование пароля
            user.PasswordHash = _passwordHasher.HashPassword(user, registerDto.Password);

            // Добавление пользователя
            _context.Users.Add(user);
            await _context.SaveChangesAsync(); // Сохраняем, чтобы получить ID

            // Определяем роль: 
            // 1. Если это первый пользователь в системе - Admin
            // 2. Если email содержит "admin" - Admin (для тестирования)
            // 3. Иначе - User
            int roleId;
            if (await _context.Users.CountAsync() == 1)
            {
                roleId = 1; // Admin
            }
            else if (registerDto.Email.Contains("admin", StringComparison.OrdinalIgnoreCase))
            {
                roleId = 1; // Admin (for testing)
            }
            else
            {
                roleId = 2; // User
            }

            // Назначение роли
            var userRole = new UserRole
            {
                UserId = user.Id,
                RoleId = roleId
            };

            _context.UserRoles.Add(userRole);
            await _context.SaveChangesAsync();

            return Ok("Пользователь успешно зарегистрирован.");
        }

        /// <summary>
        /// Вход в систему (получение JWT токена).
        /// </summary>
        /// <param name="loginDto">Данные для входа.</param>
        /// <returns>JWT токен и данные пользователя.</returns>
        /// <response code="200">Возвращает токен доступа.</response>
        /// <response code="401">Если учетные данные неверны.</response>
        // POST: api/auth/login
        [HttpPost("login")]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<AuthResponseDto>> Login(LoginDto loginDto)
        {
            // Поиск пользователя
            var user = await _context.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.UserName == loginDto.UserName);

            if (user == null)
            {
                return Unauthorized("Неверное имя пользователя или пароль.");
            }

            // Проверка пароля
            var passwordResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, loginDto.Password);
            if (passwordResult == PasswordVerificationResult.Failed)
            {
                return Unauthorized("Неверное имя пользователя или пароль.");
            }

            // Получение ролей пользователя
            var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();

            // Генерация токена
            var token = _jwtTokenService.GenerateToken(user, roles);

            // Формирование ответа
            var response = new AuthResponseDto
            {
                Token = token,
                UserName = user.UserName,
                Roles = roles
            };

            return Ok(response);
        }
    }
}
