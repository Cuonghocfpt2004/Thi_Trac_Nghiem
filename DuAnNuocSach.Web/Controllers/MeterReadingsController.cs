using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ThiTracNghiem.Web.Common;
using ThiTracNghiem.Web.Data;
using ThiTracNghiem.Web.Entities;
using ThiTracNghiem.Web.Models.MeterReadings;

namespace ThiTracNghiem.Web.Controllers;

[Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Staff}")]
public class MeterReadingsController(ApplicationDbContext dbContext) : Controller
{
    public async Task<IActionResult> Index(string? keyword = null, DateTime? month = null)
    {
        var query = dbContext.MeterReadings
            .Include(x => x.Customer)
            .Include(x => x.RecordedByUser)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var normalizedKeyword = keyword.Trim().ToLower();
            query = query.Where(x =>
                x.Customer != null &&
                (x.Customer.CustomerCode.ToLower().Contains(normalizedKeyword) ||
                 x.Customer.FullName.ToLower().Contains(normalizedKeyword) ||
                 x.Customer.MeterSerial.ToLower().Contains(normalizedKeyword)));
        }

        if (month.HasValue)
        {
            var normalizedMonth = new DateTime(month.Value.Year, month.Value.Month, 1);
            query = query.Where(x => x.BillingMonth == normalizedMonth);
        }

        ViewBag.Keyword = keyword;
        ViewBag.Month = month?.ToString("yyyy-MM");

        return View(await query
            .OrderByDescending(x => x.BillingMonth)
            .ThenBy(x => x.Customer!.CustomerCode)
            .ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopulateCustomersAsync();
        return View("Form", new MeterReadingFormViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(MeterReadingFormViewModel model)
    {
        await PopulateCustomersAsync();

        if (!ValidateMeterReading(model))
        {
            return View("Form", model);
        }

        var customer = await dbContext.Customers.FindAsync(model.CustomerId);
        if (customer is null)
        {
            ModelState.AddModelError(nameof(model.CustomerId), "Khách hàng không tồn tại.");
            return View("Form", model);
        }

        var billingMonth = NormalizeMonth(model.BillingMonth);
        var duplicate = await dbContext.MeterReadings.AnyAsync(x =>
            x.CustomerId == model.CustomerId && x.BillingMonth == billingMonth);
        if (duplicate)
        {
            ModelState.AddModelError(nameof(model.BillingMonth), "Đã tồn tại chỉ số cho khách hàng trong tháng này.");
            return View("Form", model);
        }

        var userId = User.GetUserId();
        if (userId is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var reading = new MeterReading
        {
            CustomerId = model.CustomerId,
            BillingMonth = billingMonth,
            PreviousIndex = model.PreviousIndex,
            CurrentIndex = model.CurrentIndex,
            Consumption = model.CurrentIndex - model.PreviousIndex,
            UnitPrice = customer.UnitPrice,
            TotalAmount = (model.CurrentIndex - model.PreviousIndex) * customer.UnitPrice,
            RecordedAt = DateTime.Now,
            RecordedByUserId = userId.Value,
            Note = model.Note?.Trim(),
        };

        dbContext.MeterReadings.Add(reading);
        await dbContext.SaveChangesAsync();
        await UpsertBillAsync(reading.Id);

        TempData["SuccessMessage"] = "Đã cập nhật chỉ số nước.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var reading = await dbContext.MeterReadings.FindAsync(id);
        if (reading is null)
        {
            return NotFound();
        }

        await PopulateCustomersAsync();
        return View("Form", new MeterReadingFormViewModel
        {
            Id = reading.Id,
            CustomerId = reading.CustomerId,
            BillingMonth = reading.BillingMonth,
            PreviousIndex = reading.PreviousIndex,
            CurrentIndex = reading.CurrentIndex,
            Note = reading.Note,
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(MeterReadingFormViewModel model)
    {
        await PopulateCustomersAsync();

        if (!ValidateMeterReading(model) || model.Id is null)
        {
            return View("Form", model);
        }

        var reading = await dbContext.MeterReadings.FindAsync(model.Id.Value);
        if (reading is null)
        {
            return NotFound();
        }

        var customer = await dbContext.Customers.FindAsync(model.CustomerId);
        if (customer is null)
        {
            ModelState.AddModelError(nameof(model.CustomerId), "Khách hàng không tồn tại.");
            return View("Form", model);
        }

        var billingMonth = NormalizeMonth(model.BillingMonth);
        var duplicate = await dbContext.MeterReadings.AnyAsync(x =>
            x.Id != reading.Id &&
            x.CustomerId == model.CustomerId &&
            x.BillingMonth == billingMonth);
        if (duplicate)
        {
            ModelState.AddModelError(nameof(model.BillingMonth), "Đã tồn tại chỉ số cho khách hàng trong tháng này.");
            return View("Form", model);
        }

        reading.CustomerId = model.CustomerId;
        reading.BillingMonth = billingMonth;
        reading.PreviousIndex = model.PreviousIndex;
        reading.CurrentIndex = model.CurrentIndex;
        reading.Consumption = model.CurrentIndex - model.PreviousIndex;
        reading.UnitPrice = customer.UnitPrice;
        reading.TotalAmount = reading.Consumption * customer.UnitPrice;
        reading.Note = model.Note?.Trim();

        await dbContext.SaveChangesAsync();
        await UpsertBillAsync(reading.Id);

        TempData["SuccessMessage"] = "Đã cập nhật bản ghi chỉ số.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var reading = await dbContext.MeterReadings.FindAsync(id);
        if (reading is null)
        {
            return NotFound();
        }

        var bill = await dbContext.WaterBills.FirstOrDefaultAsync(x => x.MeterReadingId == id);
        if (bill is not null && bill.IsPaid)
        {
            TempData["ErrorMessage"] = "Không thể xóa chỉ số đã có hóa đơn thanh toán.";
            return RedirectToAction(nameof(Index));
        }

        if (bill is not null)
        {
            dbContext.WaterBills.Remove(bill);
        }

        dbContext.MeterReadings.Remove(reading);
        await dbContext.SaveChangesAsync();
        TempData["SuccessMessage"] = "Đã xóa bản ghi chỉ số.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateCustomersAsync()
    {
        ViewBag.CustomerOptions = await dbContext.Customers
            .Where(x => x.IsActive)
            .OrderBy(x => x.CustomerCode)
            .Select(x => new SelectListItem($"{x.CustomerCode} - {x.FullName}", x.Id.ToString()))
            .ToListAsync();
    }

    private bool ValidateMeterReading(MeterReadingFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return false;
        }

        if (model.CurrentIndex < model.PreviousIndex)
        {
            ModelState.AddModelError(nameof(model.CurrentIndex), "Chỉ số mới phải lớn hơn hoặc bằng chỉ số cũ.");
            return false;
        }

        return true;
    }

    private async Task UpsertBillAsync(int readingId)
    {
        var reading = await dbContext.MeterReadings
            .Include(x => x.Customer)
            .FirstAsync(x => x.Id == readingId);

        var bill = await dbContext.WaterBills
            .FirstOrDefaultAsync(x => x.MeterReadingId == readingId);

        var dueDate = new DateTime(reading.BillingMonth.Year, reading.BillingMonth.Month, 1)
            .AddMonths(1)
            .AddDays(9);
        var billCode = $"HD-{reading.BillingMonth:yyyyMM}-{reading.Customer?.CustomerCode}";

        if (bill is null)
        {
            bill = new WaterBill
            {
                CustomerId = reading.CustomerId,
                MeterReadingId = reading.Id,
                BillingMonth = reading.BillingMonth,
                BillCode = billCode,
                Amount = reading.TotalAmount,
                DueDate = dueDate,
                CreatedAt = DateTime.Now,
            };
            dbContext.WaterBills.Add(bill);
        }
        else
        {
            bill.CustomerId = reading.CustomerId;
            bill.BillingMonth = reading.BillingMonth;
            bill.BillCode = billCode;
            bill.Amount = reading.TotalAmount;
            bill.DueDate = dueDate;
        }

        await dbContext.SaveChangesAsync();
    }

    private static DateTime NormalizeMonth(DateTime value) => new(value.Year, value.Month, 1);
}
