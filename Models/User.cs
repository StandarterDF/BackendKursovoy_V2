using Microsoft.AspNetCore.Identity;

namespace BackendLabsTry2.Models
{
    /// <summary>
    /// Модель пользователя системы.
    /// </summary>
    public class User
    {
        /// <summary>
        /// Уникальный идентификатор пользователя.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Имя пользователя (логин).
        /// </summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>
        /// Хеш пароля.
        /// </summary>
        public string PasswordHash { get; set; } = string.Empty;

        /// <summary>
        /// Email пользователя.
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Дата создания аккаунта.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Связь с ролями пользователя.
        /// </summary>
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

        /// <summary>
        /// Навигационное свойство для проверки пароля.
        /// </summary>
        public PasswordVerificationResult VerifyPassword(string password, IPasswordHasher<User> hasher)
        {
            return hasher.VerifyHashedPassword(this, PasswordHash, password);
        }
    }
}
