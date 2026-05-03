using System.ComponentModel.DataAnnotations;

namespace ThiTracNghiem.Web.Entities;

public class Customer
{
    public int Id { get; set; }

    [Required]
    public string CustomerCode { get; set; } = string.Empty;

    [Required]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public string Address { get; set; } = string.Empty;

    public string? PhoneNumber { get; set; }

    [Required]
    public string MeterSerial { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public bool IsActive { get; set; } = true;

    public string? Note { get; set; }

    public DateTime CreatedAt { get; set; }

    public ICollection<MeterReading> MeterReadings { get; set; } = new List<MeterReading>();
    public ICollection<WaterBill> WaterBills { get; set; } = new List<WaterBill>();
}
