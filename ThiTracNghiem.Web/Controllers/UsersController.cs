using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ThiTracNghiem.Web.Common;
using ThiTracNghiem.Web.Data;
using ThiTracNghiem.Web.Entities;
using ThiTracNghiem.Web.Models.Users;

namespace ThiTracNghiem.Web.Controllers;

[Authorize(Roles = RoleNames.Admin)]
public class UsersController(
    ApplicationDbContext dbContext,
    IPasswordHasher<AppUser> passwordHasher) : Controller
{
    public async Task<IActionResult> Index()
    {
        var users = await dbContext.Users
            .OrderBy(x => x.Role)
            .ThenBy(x => x.FullName)
            .ToListAsync();

        return View(users);
    }

    [HttpGet]
    public IActionResult Create()
    {
        PopulateRoleOptions();
        return View("Form", new UserFormViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(UserFormViewModel model)
    {
        PopulateRoleOptions();

        if (string.IsNullOrWhiteSpace(model.Password))
        {
            ModelState.AddModelError(nameof(model.Password), "Bạn cần nhập mật khẩu.");
        }

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var exists = await dbContext.Users.AnyAsync(x => x.Username.ToLower() == model.Username.Trim().ToLower());
        if (exists)
        {
            ModelState.AddModelError(nameof(model.Username), "Tên đăng nhập đã tồn tại.");
            return View("Form", model);
        }

        var user = new AppUser
        {
            Username = model.Username.Trim(),
            FullName = model.FullName.Trim(),
            Email = model.Email?.Trim(),
            Role = model.Role,
            IsActive = model.IsActive,
            CreatedAt = DateTime.Now,
        };

        user.PasswordHash = passwordHasher.HashPassword(user, model.Password!);

        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã tạo tài khoản mới.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var user = await dbContext.Users.FindAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        PopulateRoleOptions();
        return View("Form", new UserFormViewModel
        {
            Id = user.Id,
            Username = user.Username,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role,
            IsActive = user.IsActive,
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(UserFormViewModel model)
    {
        PopulateRoleOptions();

        if (!ModelState.IsValid || model.Id is null)
        {
            return View("Form", model);
        }

        var user = await dbContext.Users.FindAsync(model.Id.Value);
        if (user is null)
        {
            return NotFound();
        }

        var duplicate = await dbContext.Users.AnyAsync(x =>
            x.Id != user.Id && x.Username.ToLower() == model.Username.Trim().ToLower());
        if (duplicate)
        {
            ModelState.AddModelError(nameof(model.Username), "Tên đăng nhập đã tồn tại.");
            return View("Form", model);
        }

        user.Username = model.Username.Trim();
        user.FullName = model.FullName.Trim();
        user.Email = model.Email?.Trim();
        user.Role = model.Role;
        user.IsActive = model.IsActive;

        if (!string.IsNullOrWhiteSpace(model.Password))
        {
            user.PasswordHash = passwordHasher.HashPassword(user, model.Password);
        }

        await dbContext.SaveChangesAsync();
        TempData["SuccessMessage"] = "Đã cập nhật tài khoản.";
        return RedirectToAction(nameof(Index));
    }

    private void PopulateRoleOptions()
    {
        ViewBag.RoleOptions = RoleNames.All
            .Select(x => new SelectListItem(x, x))
            .ToList();
    }
}
