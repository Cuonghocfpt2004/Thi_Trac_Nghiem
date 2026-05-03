using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThiTracNghiem.Web.Common;
using ThiTracNghiem.Web.Data;
using ThiTracNghiem.Web.Models.Dashboard;

namespace ThiTracNghiem.Web.Controllers;

[Authorize]
public class DashboardController(ApplicationDbContext dbContext) : Controller
{
    public async Task<IActionResult> Index()
    {
        var currentUserId = User.GetUserId();
        if (currentUserId is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        var currentMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        var model = new DashboardViewModel
        {
            Role = role,
            DisplayName = User.GetFullName() ?? "Người dùng",
            EmployeeCount = await dbContext.Users.CountAsync(x => x.IsActive && x.Role == RoleNames.Staff),
            CustomerCount = await dbContext.Customers.CountAsync(x => x.IsActive),
            ReadingCountThisMonth = await dbContext.MeterReadings.CountAsync(x => x.BillingMonth == currentMonth),
            UnpaidBillCount = await dbContext.WaterBills.CountAsync(x => !x.IsPaid),
            RevenueThisMonth = await dbContext.WaterBills
                .Where(x => x.BillingMonth == currentMonth)
                .SumAsync(x => (decimal?)x.Amount) ?? 0m,
            CollectedAmountThisMonth = await dbContext.WaterBills
                .Where(x => x.BillingMonth == currentMonth && x.IsPaid)
                .SumAsync(x => (decimal?)x.Amount) ?? 0m,
            MyReadingsThisMonth = await dbContext.MeterReadings.CountAsync(x =>
                x.BillingMonth == currentMonth && x.RecordedByUserId == currentUserId.Value),
            RecentReadings = await dbContext.MeterReadings
                .Include(x => x.Customer)
                .Include(x => x.RecordedByUser)
                .OrderByDescending(x => x.RecordedAt)
                .Take(8)
                .ToListAsync(),
            RecentBills = await dbContext.WaterBills
                .Include(x => x.Customer)
                .Include(x => x.MeterReading)
                .OrderByDescending(x => x.BillingMonth)
                .ThenBy(x => x.BillCode)
                .Take(8)
                .ToListAsync(),
        };

        return View(model);
    }
}
