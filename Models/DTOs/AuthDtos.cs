namespace BackendLabsTry2.Models.DTOs
{
    /// <summary>
    /// DTO для регистрации нового пользователя.
    /// </summary>
    public class RegisterDto
    {
        /// <summary>
        /// Имя пользователя.
        /// </summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>
        /// Пароль.
        /// </summary>
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// Email пользователя.
        /// </summary>
        public string Email { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO для входа в систему.
    /// </summary>
    public class LoginDto
    {
        /// <summary>
        /// Имя пользователя.
        /// </summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>
        /// Пароль.
        /// </summary>
        public string Password { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO ответа при успешной аутентификации.
    /// </summary>
    public class AuthResponseDto
    {
        /// <summary>
        /// JWT токен доступа.
        /// </summary>
        public string Token { get; set; } = string.Empty;

        /// <summary>
        /// Имя пользователя.
        /// </summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>
        /// Список ролей пользователя.
        /// </summary>
        public IList<string> Roles { get; set; } = new List<string>();
    }
}
