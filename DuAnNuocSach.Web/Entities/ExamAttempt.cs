namespace ThiTracNghiem.Web.Entities;

public class ExamAttempt
{
    public int Id { get; set; }
    public int ExamSessionId { get; set; }
    public int StudentUserId { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime StartedAt { get; set; }
    public DateTime DueAt { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public int TotalPossibleScore { get; set; }
    public int AutoScoredPoints { get; set; }
    public int? FinalScore { get; set; }

    public ExamSession? ExamSession { get; set; }
    public AppUser? StudentUser { get; set; }
    public ICollection<ExamAttemptQuestion> Questions { get; set; } = new List<ExamAttemptQuestion>();
}
