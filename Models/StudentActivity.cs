using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BackendLabsTry2.Models
{
    public enum ParticipationStatus
    {
        Registered = 0,
        Confirmed = 1,
        Completed = 2,
        Cancelled = 3
    }

    public class StudentActivity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int StudentId { get; set; }

        [ForeignKey("StudentId")]
        public Student? Student { get; set; }

        public int ActivityId { get; set; }

        [ForeignKey("ActivityId")]
        public Activity? Activity { get; set; }

        public ParticipationStatus Status { get; set; } = ParticipationStatus.Registered;

        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

        public DateTime? CompletionDate { get; set; }

        public int? EarnedPoints { get; set; }

        [MaxLength(500)]
        public string? Comment { get; set; }
    }
}
