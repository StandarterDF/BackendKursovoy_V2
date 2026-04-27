namespace BackendLabsTry2.Models
{
    /// <summary>
    /// Модель роли пользователя.
    /// </summary>
    public class Role
    {
        /// <summary>
        /// Уникальный идентификатор роли.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Название роли (например, "Admin", "User").
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Связь с пользователями, имеющими эту роль.
        /// </summary>
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}
