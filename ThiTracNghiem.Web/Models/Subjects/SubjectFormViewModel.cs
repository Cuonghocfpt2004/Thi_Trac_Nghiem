using System.ComponentModel.DataAnnotations;

namespace ThiTracNghiem.Web.Models.Subjects;

public class SubjectFormViewModel
{
    public int? Id { get; set; }

    [Display(Name = "Mã môn")]
    [Required(ErrorMessage = "Bạn cần nhập mã môn.")]
    [StringLength(20)]
    public string Code { get; set; } = string.Empty;

    [Display(Name = "Tên môn")]
    [Required(ErrorMessage = "Bạn cần nhập tên môn.")]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Mô tả")]
    [StringLength(1000)]
    public string? Description { get; set; }

    [Display(Name = "Kích hoạt")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Giảng viên phụ trách")]
    public int? ManagerUserId { get; set; }
}
