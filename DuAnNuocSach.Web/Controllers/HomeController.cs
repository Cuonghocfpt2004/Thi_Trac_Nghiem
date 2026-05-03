using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThiTracNghiem.Web.Data;
using ThiTracNghiem.Web.Models;

namespace ThiTracNghiem.Web.Controllers;

public class HomeController(ApplicationDbContext dbContext) : Controller
{
    public async Task<IActionResult> Index()
    {
        var currentMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        ViewBag.UserCount = await dbContext.Users.CountAsync(x => x.IsActive);
        ViewBag.EmployeeCount = await dbContext.Users.CountAsync(x => x.IsActive && x.Role == Common.RoleNames.Staff);
        ViewBag.CustomerCount = await dbContext.Customers.CountAsync(x => x.IsActive);
        ViewBag.ReadingCountThisMonth = await dbContext.MeterReadings.CountAsync(x => x.BillingMonth == currentMonth);
        ViewBag.UnpaidBillCount = await dbContext.WaterBills.CountAsync(x => !x.IsPaid);
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
