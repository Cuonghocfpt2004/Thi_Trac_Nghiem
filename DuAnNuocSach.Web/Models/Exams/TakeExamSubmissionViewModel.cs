namespace ThiTracNghiem.Web.Models.Exams;

public class TakeExamSubmissionViewModel
{
    public int AttemptId { get; set; }
    public List<TakeExamAnswerInputViewModel> Questions { get; set; } = [];
}
