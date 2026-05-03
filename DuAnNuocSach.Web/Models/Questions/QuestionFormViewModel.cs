using System.ComponentModel.DataAnnotations;
using ThiTracNghiem.Web.Common;

namespace ThiTracNghiem.Web.Models.Questions;

public class QuestionFormViewModel : IValidatableObject
{
    public int? Id { get; set; }

    [Display(Name = "Môn học")]
    [Required(ErrorMessage = "Bạn cần chọn môn học.")]
    public int SubjectId { get; set; }

    [Display(Name = "Nội dung câu hỏi")]
    [Required(ErrorMessage = "Bạn cần nhập nội dung câu hỏi.")]
    [StringLength(2000)]
    public string Content { get; set; } = string.Empty;

    [Display(Name = "Loại câu hỏi")]
    public QuestionType Type { get; set; } = QuestionType.MultipleChoice;

    [Display(Name = "Số điểm")]
    [Range(1, 50, ErrorMessage = "Số điểm phải từ 1 đến 50.")]
    public int Points { get; set; } = 1;

    [Display(Name = "Đáp án tự nhập đúng")]
    [StringLength(500)]
    public string? CorrectTextAnswer { get; set; }

    [Display(Name = "Giải thích")]
    [StringLength(2000)]
    public string? Explanation { get; set; }

    [Display(Name = "Kích hoạt")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Đáp án đúng")]
    public int? CorrectOptionIndex { get; set; }

    public List<QuestionOptionInputViewModel> Options { get; set; } =
    [
        new(),
        new(),
        new(),
        new(),
    ];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Type == QuestionType.MultipleChoice)
        {
            if (CorrectOptionIndex is null or < 0 or > 3)
            {
                yield return new ValidationResult("Bạn cần chọn đáp án đúng.", [nameof(CorrectOptionIndex)]);
            }

            for (var index = 0; index < Options.Count; index++)
            {
                if (string.IsNullOrWhiteSpace(Options[index].Content))
                {
                    yield return new ValidationResult(
                        $"Đáp án lựa chọn {index + 1} không được để trống.",
                        [$"{nameof(Options)}[{index}].{nameof(QuestionOptionInputViewModel.Content)}"]);
                }
            }
        }

        if (Type == QuestionType.ShortAnswer && string.IsNullOrWhiteSpace(CorrectTextAnswer))
        {
            yield return new ValidationResult("Bạn cần nhập đáp án đúng cho câu tự nhập.", [nameof(CorrectTextAnswer)]);
        }
    }
}

public class QuestionOptionInputViewModel
{
    [StringLength(500)]
    public string? Content { get; set; }
}
