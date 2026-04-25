namespace ThiTracNghiem.Web.Common;

public static class UiText
{
    public static string ToDisplayText(this ExamAssemblyMode mode)
    {
        return mode switch
        {
            ExamAssemblyMode.QuestionCount => "Theo số câu",
            ExamAssemblyMode.TotalScore => "Theo tổng điểm",
            _ => mode.ToString(),
        };
    }

    public static string ToDisplayText(this QuestionType type)
    {
        return type switch
        {
            QuestionType.MultipleChoice => "Trắc nghiệm",
            QuestionType.ShortAnswer => "Tự nhập đáp án",
            _ => type.ToString(),
        };
    }

    public static string ToDisplayText(this string status)
    {
        return status switch
        {
            AttemptStatus.InProgress => "Đang làm bài",
            AttemptStatus.Submitted => "Đã nộp bài",
            AttemptStatus.Expired => "Hết giờ",
            _ => status,
        };
    }
}
