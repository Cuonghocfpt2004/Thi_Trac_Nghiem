using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThiTracNghiem.Web.Common;
using ThiTracNghiem.Web.Data;
using ThiTracNghiem.Web.Models.Bills;

namespace ThiTracNghiem.Web.Controllers;

[Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Staff}")]
public class BillsController(ApplicationDbContext dbContext) : Controller
{
    public async Task<IActionResult> Index(string? keyword = null, bool? isPaid = null, DateTime? month = null)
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
                  x.Customer.FullName.ToLower().Contains(normalizedKeyword))));
        }

        if (isPaid.HasValue)
        {
            query = query.Where(x => x.IsPaid == isPaid.Value);
        }

        if (month.HasValue)
        {
            var normalizedMonth = new DateTime(month.Value.Year, month.Value.Month, 1);
            query = query.Where(x => x.BillingMonth == normalizedMonth);
        }

        ViewBag.Keyword = keyword;
        ViewBag.IsPaid = isPaid;
        ViewBag.Month = month?.ToString("yyyy-MM");

        return View(await query
            .OrderByDescending(x => x.BillingMonth)
            .ThenBy(x => x.BillCode)
            .ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var bill = await dbContext.WaterBills
            .Include(x => x.Customer)
            .Include(x => x.MeterReading)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (bill is null)
        {
            return NotFound();
        }

        return View("Form", new BillEditViewModel
        {
            Id = bill.Id,
            BillCode = bill.BillCode,
            CustomerCode = bill.Customer?.CustomerCode ?? string.Empty,
            CustomerName = bill.Customer?.FullName ?? string.Empty,
            BillingMonth = bill.BillingMonth,
            Consumption = bill.MeterReading?.Consumption ?? 0,
            Amount = bill.Amount,
            DueDate = bill.DueDate,
            IsPaid = bill.IsPaid,
            PaidAt = bill.PaidAt,
            Note = bill.Note,
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(BillEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var bill = await dbContext.WaterBills.FindAsync(model.Id);
        if (bill is null)
        {
            return NotFound();
        }

        bill.DueDate = model.DueDate;
        bill.Note = model.Note?.Trim();
        bill.IsPaid = model.IsPaid;
        bill.PaidAt = model.IsPaid ? model.PaidAt ?? DateTime.Now : null;

        await dbContext.SaveChangesAsync();
        TempData["SuccessMessage"] = "Đã cập nhật hóa đơn.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> TogglePaid(int id)
    {
        var bill = await dbContext.WaterBills.FindAsync(id);
        if (bill is null)
        {
            return NotFound();
        }

        bill.IsPaid = !bill.IsPaid;
        bill.PaidAt = bill.IsPaid ? DateTime.Now : null;
        await dbContext.SaveChangesAsync();

        TempData["SuccessMessage"] = bill.IsPaid
            ? "Đã đánh dấu hóa đơn đã thanh toán."
            : "Đã chuyển hóa đơn về trạng thái chưa thanh toán.";
        return RedirectToAction(nameof(Index));
    }
}
