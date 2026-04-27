using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BackendLabsTry2.Models
{
    public class Activity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        public int ActivityTypeId { get; set; }

        [ForeignKey("ActivityTypeId")]
        public ActivityType? ActivityType { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public int MaxParticipants { get; set; }

        public int Points { get; set; } = 1;

        [MaxLength(200)]
        public string? Location { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Навигационное свойство
        public ICollection<StudentActivity> StudentActivities { get; set; } = new List<StudentActivity>();
    }
}
