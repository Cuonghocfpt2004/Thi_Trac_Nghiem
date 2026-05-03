using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThiTracNghiem.Web.Common;
using ThiTracNghiem.Web.Data;
using ThiTracNghiem.Web.Entities;
using ThiTracNghiem.Web.Models.Customers;

namespace ThiTracNghiem.Web.Controllers;

[Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Staff}")]
public class CustomersController(ApplicationDbContext dbContext) : Controller
{
    public async Task<IActionResult> Index(string? keyword = null, bool? isActive = null)
    {
        var query = dbContext.Customers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var normalizedKeyword = keyword.Trim().ToLower();
            query = query.Where(x =>
                x.CustomerCode.ToLower().Contains(normalizedKeyword) ||
                x.FullName.ToLower().Contains(normalizedKeyword) ||
                x.Address.ToLower().Contains(normalizedKeyword) ||
                (x.PhoneNumber != null && x.PhoneNumber.Contains(normalizedKeyword)) ||
                x.MeterSerial.ToLower().Contains(normalizedKeyword));
        }

        if (isActive.HasValue)
        {
            query = query.Where(x => x.IsActive == isActive.Value);
        }

        ViewBag.Keyword = keyword;
        ViewBag.IsActive = isActive;

        return View(await query.OrderBy(x => x.CustomerCode).ToListAsync());
    }

    [HttpGet]
    public IActionResult Create() => View("Form", new CustomerFormViewModel());

    [HttpPost]
    public async Task<IActionResult> Create(CustomerFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var codeExists = await dbContext.Customers.AnyAsync(x =>
            x.CustomerCode.ToLower() == model.CustomerCode.Trim().ToLower());
        if (codeExists)
        {
            ModelState.AddModelError(nameof(model.CustomerCode), "Mã khách hàng đã tồn tại.");
            return View("Form", model);
        }

        var meterExists = await dbContext.Customers.AnyAsync(x =>
            x.MeterSerial.ToLower() == model.MeterSerial.Trim().ToLower());
        if (meterExists)
        {
            ModelState.AddModelError(nameof(model.MeterSerial), "Số đồng hồ đã tồn tại.");
            return View("Form", model);
        }

        dbContext.Customers.Add(new Customer
        {
            CustomerCode = model.CustomerCode.Trim(),
            FullName = model.FullName.Trim(),
            Address = model.Address.Trim(),
            PhoneNumber = model.PhoneNumber?.Trim(),
            MeterSerial = model.MeterSerial.Trim(),
            UnitPrice = model.UnitPrice,
            Note = model.Note?.Trim(),
            IsActive = model.IsActive,
            CreatedAt = DateTime.Now,
        });
        await dbContext.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã thêm khách hàng mới.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var customer = await dbContext.Customers.FindAsync(id);
        if (customer is null)
        {
            return NotFound();
        }

        return View("Form", new CustomerFormViewModel
        {
            Id = customer.Id,
            CustomerCode = customer.CustomerCode,
            FullName = customer.FullName,
            Address = customer.Address,
            PhoneNumber = customer.PhoneNumber,
            MeterSerial = customer.MeterSerial,
            UnitPrice = customer.UnitPrice,
            Note = customer.Note,
            IsActive = customer.IsActive,
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(CustomerFormViewModel model)
    {
        if (!ModelState.IsValid || model.Id is null)
        {
            return View("Form", model);
        }

        var customer = await dbContext.Customers.FindAsync(model.Id.Value);
        if (customer is null)
        {
            return NotFound();
        }

        var duplicateCode = await dbContext.Customers.AnyAsync(x =>
            x.Id != customer.Id &&
            x.CustomerCode.ToLower() == model.CustomerCode.Trim().ToLower());
        if (duplicateCode)
        {
            ModelState.AddModelError(nameof(model.CustomerCode), "Mã khách hàng đã tồn tại.");
            return View("Form", model);
        }

        var duplicateMeter = await dbContext.Customers.AnyAsync(x =>
            x.Id != customer.Id &&
            x.MeterSerial.ToLower() == model.MeterSerial.Trim().ToLower());
        if (duplicateMeter)
        {
            ModelState.AddModelError(nameof(model.MeterSerial), "Số đồng hồ đã tồn tại.");
            return View("Form", model);
        }

        customer.CustomerCode = model.CustomerCode.Trim();
        customer.FullName = model.FullName.Trim();
        customer.Address = model.Address.Trim();
        customer.PhoneNumber = model.PhoneNumber?.Trim();
        customer.MeterSerial = model.MeterSerial.Trim();
        customer.UnitPrice = model.UnitPrice;
        customer.Note = model.Note?.Trim();
        customer.IsActive = model.IsActive;

        await dbContext.SaveChangesAsync();
        TempData["SuccessMessage"] = "Đã cập nhật khách hàng.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var customer = await dbContext.Customers.FindAsync(id);
        if (customer is null)
        {
            return NotFound();
        }

        customer.IsActive = false;
        await dbContext.SaveChangesAsync();
        TempData["SuccessMessage"] = "Đã khóa hồ sơ khách hàng.";
        return RedirectToAction(nameof(Index));
    }
}
