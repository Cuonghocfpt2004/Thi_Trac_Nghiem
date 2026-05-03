using System.ComponentModel.DataAnnotations;

namespace ThiTracNghiem.Web.Entities;

public class WaterBill
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public int MeterReadingId { get; set; }

    [Required]
    public string BillCode { get; set; } = string.Empty;

    [Required]
    public DateTime BillingMonth { get; set; }

    public decimal Amount { get; set; }

    public DateTime DueDate { get; set; }

    public bool IsPaid { get; set; }

    public DateTime? PaidAt { get; set; }

    public string? Note { get; set; }

    public DateTime CreatedAt { get; set; }

    public Customer? Customer { get; set; }
    public MeterReading? MeterReading { get; set; }
}
