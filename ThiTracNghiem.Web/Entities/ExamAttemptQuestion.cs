using ThiTracNghiem.Web.Common;

namespace ThiTracNghiem.Web.Entities;

public class ExamAttemptQuestion
{
    public int Id { get; set; }
    public int ExamAttemptId { get; set; }
    public int OriginalQuestionId { get; set; }
    public int DisplayOrder { get; set; }
    public string Prompt { get; set; } = string.Empty;
    public QuestionType Type { get; set; }
    public int Points { get; set; }
    public string? Explanation { get; set; }
    public string? OptionsJson { get; set; }
    public int? CorrectOptionIndex { get; set; }
    public string? CorrectTextAnswer { get; set; }
    public int? SelectedOptionIndex { get; set; }
    public string? AnswerText { get; set; }
    public bool IsCorrect { get; set; }
    public int AwardedPoints { get; set; }

    public ExamAttempt? ExamAttempt { get; set; }
}
