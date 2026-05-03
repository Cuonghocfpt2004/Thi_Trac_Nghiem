using System.ComponentModel.DataAnnotations;

namespace ThiTracNghiem.Web.Models.MeterReadings;

public class MeterReadingFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Bạn cần chọn khách hàng.")]
    public int CustomerId { get; set; }

    [Required(ErrorMessage = "Bạn cần chọn tháng ghi số.")]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM}", ApplyFormatInEditMode = true)]
    public DateTime BillingMonth { get; set; } = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

    [Range(0, int.MaxValue)]
    public int PreviousIndex { get; set; }

    [Range(0, int.MaxValue)]
    public int CurrentIndex { get; set; }

    [StringLength(1000)]
    public string? Note { get; set; }
}
