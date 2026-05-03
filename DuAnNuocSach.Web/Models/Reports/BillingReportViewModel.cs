using ThiTracNghiem.Web.Entities;

namespace ThiTracNghiem.Web.Models.Reports;

public class BillingReportViewModel
{
    public string? Keyword { get; set; }
    public DateTime? FromMonth { get; set; }
    public DateTime? ToMonth { get; set; }
    public bool? IsPaid { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal UnpaidAmount => TotalAmount - PaidAmount;
    public int TotalBills { get; set; }
    public int PaidBills { get; set; }
    public int UnpaidBills => TotalBills - PaidBills;
    public int TotalConsumption { get; set; }
    public List<WaterBill> Bills { get; set; } = [];
}
