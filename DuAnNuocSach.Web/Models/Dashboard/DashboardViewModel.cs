using ThiTracNghiem.Web.Entities;

namespace ThiTracNghiem.Web.Models.Dashboard;

public class DashboardViewModel
{
    public string Role { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public int EmployeeCount { get; set; }
    public int CustomerCount { get; set; }
    public int ReadingCountThisMonth { get; set; }
    public int UnpaidBillCount { get; set; }
    public decimal RevenueThisMonth { get; set; }
    public decimal CollectedAmountThisMonth { get; set; }
    public int MyReadingsThisMonth { get; set; }
    public List<MeterReading> RecentReadings { get; set; } = [];
    public List<WaterBill> RecentBills { get; set; } = [];
}
