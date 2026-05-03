namespace ThiTracNghiem.Web.Models.Exams;

public class ExamResultViewModel
{
    public int AttemptId { get; set; }
    public string SessionTitle { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime StartedAt { get; set; }
    public DateTime DueAt { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public int Score { get; set; }
    public int TotalScore { get; set; }
    public IReadOnlyList<ExamQuestionResultViewModel> Questions { get; set; } = [];
}
