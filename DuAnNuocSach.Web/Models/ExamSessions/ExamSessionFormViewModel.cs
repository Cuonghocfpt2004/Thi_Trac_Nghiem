using System.ComponentModel.DataAnnotations;
using ThiTracNghiem.Web.Common;

namespace ThiTracNghiem.Web.Models.ExamSessions;

public class ExamSessionFormViewModel : IValidatableObject
{
    public int? Id { get; set; }

    [Display(Name = "Môn thi")]
    [Required(ErrorMessage = "Bạn cần chọn môn thi.")]
    public int SubjectId { get; set; }

    [Display(Name = "Tên kỳ thi")]
    [Required(ErrorMessage = "Bạn cần nhập tên kỳ thi.")]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Mô tả")]
    [StringLength(1000)]
    public string? Description { get; set; }

    [Display(Name = "Thời lượng (phút)")]
    [Range(5, 300, ErrorMessage = "Thời lượng phải từ 5 đến 300 phút.")]
    public int DurationMinutes { get; set; } = 30;

    [Display(Name = "Bắt đầu")]
    [DataType(DataType.DateTime)]
    public DateTime StartsAt { get; set; } = DateTime.Now;

    [Display(Name = "Kết thúc")]
    [DataType(DataType.DateTime)]
    public DateTime EndsAt { get; set; } = DateTime.Now.AddDays(7);

    [Display(Name = "Cách sinh đề")]
    public ExamAssemblyMode AssemblyMode { get; set; } = ExamAssemblyMode.QuestionCount;

    [Display(Name = "Số câu mục tiêu")]
    public int? TargetQuestionCount { get; set; }

    [Display(Name = "Tổng điểm mục tiêu")]
    public int? TargetScore { get; set; }

    [Display(Name = "Công khai cho thí sinh")]
    public bool IsPublished { get; set; } = true;

    [Display(Name = "Đảo thứ tự đáp án")]
    public bool RandomizeOptions { get; set; } = true;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndsAt <= StartsAt)
        {
            yield return new ValidationResult("Thời gian kết thúc phải sau thời gian bắt đầu.", [nameof(EndsAt)]);
        }

        if (AssemblyMode == ExamAssemblyMode.QuestionCount && (TargetQuestionCount is null or <= 0))
        {
            yield return new ValidationResult("Bạn cần nhập số câu mục tiêu.", [nameof(TargetQuestionCount)]);
        }

        if (AssemblyMode == ExamAssemblyMode.TotalScore && (TargetScore is null or <= 0))
        {
            yield return new ValidationResult("Bạn cần nhập tổng điểm mục tiêu.", [nameof(TargetScore)]);
        }
    }
}
