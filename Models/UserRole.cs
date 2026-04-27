namespace BackendLabsTry2.Models
{
    /// <summary>
    /// Промежуточная модель для связи пользователей и ролей (многие-ко-многим).
    /// </summary>
    public class UserRole
    {
        /// <summary>
        /// Идентификатор пользователя.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Идентификатор роли.
        /// </summary>
        public int RoleId { get; set; }

        /// <summary>
        /// Навигационное свойство пользователя.
        /// </summary>
        public User User { get; set; } = null!;

        /// <summary>
        /// Навигационное свойство роли.
        /// </summary>
        public Role Role { get; set; } = null!;
    }
}
