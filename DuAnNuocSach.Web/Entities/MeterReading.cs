using System.ComponentModel.DataAnnotations;

namespace ThiTracNghiem.Web.Entities;

public class MeterReading
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    [Required]
    public DateTime BillingMonth { get; set; }

    public int PreviousIndex { get; set; }

    public int CurrentIndex { get; set; }

    public int Consumption { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal TotalAmount { get; set; }

    public DateTime RecordedAt { get; set; }

    public int RecordedByUserId { get; set; }

    public string? Note { get; set; }

    public Customer? Customer { get; set; }
    public AppUser? RecordedByUser { get; set; }
    public WaterBill? WaterBill { get; set; }
}
