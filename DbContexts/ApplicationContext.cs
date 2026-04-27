using BackendLabsTry2.Models;
using Microsoft.EntityFrameworkCore;

namespace BackendLabsTry2.DbContexts
{
    public class ApplicationContext : DbContext
    {
        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<Activity> Activities { get; set; } = null!;
        public DbSet<ActivityType> ActivityTypes { get; set; } = null!;
        public DbSet<StudentActivity> StudentActivities { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Role> Roles { get; set; } = null!;
        public DbSet<UserRole> UserRoles { get; set; } = null!;

        public ApplicationContext(DbContextOptions<ApplicationContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Настройка уникальности для регистрации студента на активность
            modelBuilder.Entity<StudentActivity>()
                .HasIndex(sa => new { sa.StudentId, sa.ActivityId })
                .IsUnique();

            // Начальные данные для типов активностей
            modelBuilder.Entity<ActivityType>().HasData(
                new ActivityType { Id = 1, Name = "Спорт", Description = "Спортивные мероприятия и секции" },
                new ActivityType { Id = 2, Name = "Наука", Description = "Научные конференции, олимпиады" },
                new ActivityType { Id = 3, Name = "Волонтерство", Description = "Волонтерская деятельность" },
                new ActivityType { Id = 4, Name = "Творчество", Description = "Кружки и творческие мероприятия" },
                new ActivityType { Id = 5, Name = "Общественная работа", Description = "Работа в студсовете и организациях" }
            );

            // Настройка связи UserRole (многие-ко-многим)
            modelBuilder.Entity<UserRole>()
                .HasKey(ur => new { ur.UserId, ur.RoleId });

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(ur => ur.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            // Начальные данные для ролей
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "Admin" },
                new Role { Id = 2, Name = "User" }
            );
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql("Host=localhost; Port=5432; Database=StudentActivitiesDb; Username=postgres; Password=16689527");
            }
        }
    }
}
