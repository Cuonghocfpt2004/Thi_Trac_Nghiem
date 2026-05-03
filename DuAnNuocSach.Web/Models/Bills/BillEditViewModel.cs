using System.ComponentModel.DataAnnotations;

namespace ThiTracNghiem.Web.Models.Bills;

public class BillEditViewModel
{
    public int Id { get; set; }
    public string BillCode { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerCode { get; set; } = string.Empty;
    public DateTime BillingMonth { get; set; }
    public int Consumption { get; set; }
    public decimal Amount { get; set; }

    [Required]
    public DateTime DueDate { get; set; }

    public bool IsPaid { get; set; }

    public DateTime? PaidAt { get; set; }

    [StringLength(1000)]
    public string? Note { get; set; }
}
