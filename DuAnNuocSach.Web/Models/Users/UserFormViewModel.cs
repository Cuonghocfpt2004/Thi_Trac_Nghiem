using System.ComponentModel.DataAnnotations;

namespace ThiTracNghiem.Web.Models.Users;

public class UserFormViewModel
{
    public int? Id { get; set; }

    [Display(Name = "Mã nhân viên")]
    [Required(ErrorMessage = "Bạn cần nhập mã nhân viên.")]
    [StringLength(20)]
    public string EmployeeCode { get; set; } = string.Empty;

    [Display(Name = "Tên đăng nhập")]
    [Required(ErrorMessage = "Bạn cần nhập tên đăng nhập.")]
    [StringLength(50)]
    public string Username { get; set; } = string.Empty;

    [Display(Name = "Họ tên")]
    [Required(ErrorMessage = "Bạn cần nhập họ tên.")]
    [StringLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Email")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    [StringLength(150)]
    public string? Email { get; set; }

    [Display(Name = "Phòng ban")]
    [StringLength(100)]
    public string? Department { get; set; }

    [Display(Name = "Số điện thoại")]
    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    [Display(Name = "Vai trò")]
    [Required(ErrorMessage = "Bạn cần chọn vai trò.")]
    public string Role { get; set; } = string.Empty;

    [Display(Name = "Mật khẩu")]
    [DataType(DataType.Password)]
    public string? Password { get; set; }

    [Display(Name = "Tài khoản hoạt động")]
    public bool IsActive { get; set; } = true;
}
