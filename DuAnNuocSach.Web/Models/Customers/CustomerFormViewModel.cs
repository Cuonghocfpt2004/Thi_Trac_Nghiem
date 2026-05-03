using System.ComponentModel.DataAnnotations;

namespace ThiTracNghiem.Web.Models.Customers;

public class CustomerFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Bạn cần nhập mã khách hàng.")]
    [StringLength(20)]
    public string CustomerCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Bạn cần nhập tên khách hàng.")]
    [StringLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Bạn cần nhập địa chỉ.")]
    [StringLength(250)]
    public string Address { get; set; } = string.Empty;

    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    [Required(ErrorMessage = "Bạn cần nhập số đồng hồ.")]
    [StringLength(50)]
    public string MeterSerial { get; set; } = string.Empty;

    [Range(1, 1000000, ErrorMessage = "Đơn giá phải lớn hơn 0.")]
    public decimal UnitPrice { get; set; } = 7200m;

    [StringLength(1000)]
    public string? Note { get; set; }

    public bool IsActive { get; set; } = true;
}
