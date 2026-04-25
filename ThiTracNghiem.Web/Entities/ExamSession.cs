using ThiTracNghiem.Web.Common;

namespace ThiTracNghiem.Web.Entities;

public class ExamSession
{
    public int Id { get; set; }
    public int SubjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DurationMinutes { get; set; }
    public DateTime StartsAt { get; set; }
    public DateTime EndsAt { get; set; }
    public ExamAssemblyMode AssemblyMode { get; set; }
    public int? TargetQuestionCount { get; set; }
    public int? TargetScore { get; set; }
    public bool IsPublished { get; set; }
    public bool RandomizeOptions { get; set; } = true;
    public int CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }

    public Subject? Subject { get; set; }
    public AppUser? CreatedByUser { get; set; }
    public ICollection<ExamAttempt> Attempts { get; set; } = new List<ExamAttempt>();
}
