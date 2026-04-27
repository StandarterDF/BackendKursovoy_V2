using BackendLabsTry2.Models;

namespace BackendLabsTry2.Models.DTOs
{
    public class StudentActivityDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public StudentDto? Student { get; set; }
        public int ActivityId { get; set; }
        public ActivityDto? Activity { get; set; }
        public ParticipationStatus Status { get; set; }
        public DateTime RegistrationDate { get; set; }
        public DateTime? CompletionDate { get; set; }
        public int? EarnedPoints { get; set; }
        public string? Comment { get; set; }
    }

    public class StudentDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string Group { get; set; } = string.Empty;
        public int Course { get; set; }
        public string? StudentId { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ActivityDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int ActivityTypeId { get; set; }
        public ActivityTypeDto? ActivityType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int MaxParticipants { get; set; }
        public int Points { get; set; }
        public string? Location { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ActivityTypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
