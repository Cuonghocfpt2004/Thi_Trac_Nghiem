using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThiTracNghiem.Web.Common;
using ThiTracNghiem.Web.Data;
using ThiTracNghiem.Web.Models.Reports;

namespace ThiTracNghiem.Web.Controllers;

[Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Staff}")]
public class ReportsController(ApplicationDbContext dbContext) : Controller
{
    public async Task<IActionResult> Index(string? keyword = null, DateTime? fromMonth = null, DateTime? toMonth = null, bool? isPaid = null)
    {
        var query = dbContext.WaterBills
            .Include(x => x.Customer)
            .Include(x => x.MeterReading)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var normalizedKeyword = keyword.Trim().ToLower();
            query = query.Where(x =>
                x.BillCode.ToLower().Contains(normalizedKeyword) ||
                (x.Customer != null &&
                 (x.Customer.CustomerCode.ToLower().Contains(normalizedKeyword) ||
                  x.Customer.FullName.ToLower().Contains(normalizedKeyword) ||
                  x.Customer.Address.ToLower().Contains(normalizedKeyword))));
        }

        if (fromMonth.HasValue)
        {
            var normalizedFrom = new DateTime(fromMonth.Value.Year, fromMonth.Value.Month, 1);
            query = query.Where(x => x.BillingMonth >= normalizedFrom);
        }

        if (toMonth.HasValue)
        {
            var normalizedTo = new DateTime(toMonth.Value.Year, toMonth.Value.Month, 1);
            query = query.Where(x => x.BillingMonth <= normalizedTo);
        }

        if (isPaid.HasValue)
        {
            query = query.Where(x => x.IsPaid == isPaid.Value);
        }

        var bills = await query
            .OrderByDescending(x => x.BillingMonth)
            .ThenBy(x => x.BillCode)
            .ToListAsync();

        return View(new BillingReportViewModel
        {
            Keyword = keyword,
            FromMonth = fromMonth,
            ToMonth = toMonth,
            IsPaid = isPaid,
            Bills = bills,
            TotalBills = bills.Count,
            PaidBills = bills.Count(x => x.IsPaid),
            TotalAmount = bills.Sum(x => x.Amount),
            PaidAmount = bills.Where(x => x.IsPaid).Sum(x => x.Amount),
            TotalConsumption = bills.Sum(x => x.MeterReading?.Consumption ?? 0),
        });
    }
}
