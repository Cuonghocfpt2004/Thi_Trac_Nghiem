using ThiTracNghiem.Web.Common;

namespace ThiTracNghiem.Web.Models.Exams;

public class ExamQuestionResultViewModel
{
    public int DisplayOrder { get; set; }
    public string Prompt { get; set; } = string.Empty;
    public QuestionType Type { get; set; }
    public int Points { get; set; }
    public IReadOnlyList<string> Options { get; set; } = [];
    public int? CorrectOptionIndex { get; set; }
    public int? SelectedOptionIndex { get; set; }
    public string? CorrectTextAnswer { get; set; }
    public string? AnswerText { get; set; }
    public bool IsCorrect { get; set; }
    public int AwardedPoints { get; set; }
    public string? Explanation { get; set; }
}
