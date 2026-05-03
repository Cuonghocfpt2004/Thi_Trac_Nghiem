using System.ComponentModel.DataAnnotations;

namespace ThiTracNghiem.Web.Entities;

public class AppUser
{
    public int Id { get; set; }

    public string? EmployeeCode { get; set; }

    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string FullName { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? Department { get; set; }

    public string? PhoneNumber { get; set; }

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    public ICollection<Subject> ManagedSubjects { get; set; } = new List<Subject>();
    public ICollection<ExamSession> CreatedSessions { get; set; } = new List<ExamSession>();
    public ICollection<ExamAttempt> Attempts { get; set; } = new List<ExamAttempt>();
    public ICollection<MeterReading> RecordedMeterReadings { get; set; } = new List<MeterReading>();
}
