using ThiTracNghiem.Web.Common;

namespace ThiTracNghiem.Web.Entities;

public class Question
{
    public int Id { get; set; }
    public int SubjectId { get; set; }
    public string Content { get; set; } = string.Empty;
    public QuestionType Type { get; set; }
    public int Points { get; set; }
    public string? CorrectTextAnswer { get; set; }
    public string? Explanation { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    public Subject? Subject { get; set; }
    public ICollection<QuestionOption> Options { get; set; } = new List<QuestionOption>();
}
