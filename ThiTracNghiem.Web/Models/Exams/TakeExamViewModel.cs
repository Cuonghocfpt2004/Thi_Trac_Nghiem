using ThiTracNghiem.Web.Common;

namespace ThiTracNghiem.Web.Models.Exams;

public class TakeExamViewModel
{
    public int AttemptId { get; set; }
    public string SessionTitle { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public DateTime StartedAt { get; set; }
    public DateTime DueAt { get; set; }
    public int RemainingSeconds { get; set; }
    public List<TakeExamQuestionViewModel> Questions { get; set; } = [];
}

public class TakeExamQuestionViewModel
{
    public int AttemptQuestionId { get; set; }
    public int DisplayOrder { get; set; }
    public string Prompt { get; set; } = string.Empty;
    public QuestionType Type { get; set; }
    public int Points { get; set; }
    public List<string> Options { get; set; } = [];
    public int? SelectedOptionIndex { get; set; }
    public string? AnswerText { get; set; }
}

public class TakeExamAnswerInputViewModel
{
    public int AttemptQuestionId { get; set; }
    public int? SelectedOptionIndex { get; set; }
    public string? AnswerText { get; set; }
}
