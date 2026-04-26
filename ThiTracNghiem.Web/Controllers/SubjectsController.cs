using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ThiTracNghiem.Web.Common;
using ThiTracNghiem.Web.Data;
using ThiTracNghiem.Web.Entities;
using ThiTracNghiem.Web.Models.Subjects;

namespace ThiTracNghiem.Web.Controllers;

[Authorize(Roles = RoleNames.Admin + "," + RoleNames.Teacher)]
public class SubjectsController(ApplicationDbContext dbContext) : Controller
{
    public async Task<IActionResult> Index(int page = 1, int pageSize = 10)
    {
        var currentUserId = User.GetUserId();
        if (currentUserId is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var query = dbContext.Subjects
            .Include(x => x.ManagerUser)
            .Include(x => x.Questions)
            .Include(x => x.ExamSessions)
            .AsQueryable();

        if (!User.IsInRole(RoleNames.Admin))
        {
            query = query.Where(x => x.ManagerUserId == currentUserId);
        }

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        var subjects = await query
            .OrderBy(x => x.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.PageSize = pageSize;
        ViewBag.HasPreviousPage = page > 1;
        ViewBag.HasNextPage = page < totalPages;

        return View(subjects);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopulateTeacherOptionsAsync();
        return View("Form", new SubjectFormViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(SubjectFormViewModel model)
    {
        await PopulateTeacherOptionsAsync();

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var currentUserId = User.GetUserId()!.Value;
        if (!User.IsInRole(RoleNames.Admin))
        {
            model.ManagerUserId = currentUserId;
        }

        var duplicate = await dbContext.Subjects.AnyAsync(x => x.Code.ToLower() == model.Code.Trim().ToLower());
        if (duplicate)
        {
            ModelState.AddModelError(nameof(model.Code), "Mã môn đã tồn tại.");
            return View("Form", model);
        }

        var subject = new Subject
        {
            Code = model.Code.Trim(),
            Name = model.Name.Trim(),
            Description = model.Description?.Trim(),
            IsActive = model.IsActive,
            ManagerUserId = model.ManagerUserId,
            CreatedAt = DateTime.Now,
        };

        dbContext.Subjects.Add(subject);
        await dbContext.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã thêm môn học.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var subject = await GetManagedSubjectQuery().FirstOrDefaultAsync(x => x.Id == id);
        if (subject is null)
        {
            return NotFound();
        }

        await PopulateTeacherOptionsAsync();
        return View("Form", new SubjectFormViewModel
        {
            Id = subject.Id,
            Code = subject.Code,
            Name = subject.Name,
            Description = subject.Description,
            IsActive = subject.IsActive,
            ManagerUserId = subject.ManagerUserId,
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(SubjectFormViewModel model)
    {
        await PopulateTeacherOptionsAsync();

        if (!ModelState.IsValid || model.Id is null)
        {
            return View("Form", model);
        }

        var subject = await GetManagedSubjectQuery().FirstOrDefaultAsync(x => x.Id == model.Id.Value);
        if (subject is null)
        {
            return NotFound();
        }

        var duplicate = await dbContext.Subjects.AnyAsync(x =>
            x.Id != subject.Id && x.Code.ToLower() == model.Code.Trim().ToLower());
        if (duplicate)
        {
            ModelState.AddModelError(nameof(model.Code), "Mã môn đã tồn tại.");
            return View("Form", model);
        }

        subject.Code = model.Code.Trim();
        subject.Name = model.Name.Trim();
        subject.Description = model.Description?.Trim();
        subject.IsActive = model.IsActive;

        if (User.IsInRole(RoleNames.Admin))
        {
            subject.ManagerUserId = model.ManagerUserId;
        }

        await dbContext.SaveChangesAsync();
        TempData["SuccessMessage"] = "Đã cập nhật môn học.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var subject = await GetManagedSubjectQuery()
            .Include(x => x.ManagerUser)
            .Include(x => x.Questions)
            .Include(x => x.ExamSessions)
            .FirstOrDefaultAsync(x => x.Id == id);

        return subject is null ? NotFound() : View(subject);
    }

    private IQueryable<Subject> GetManagedSubjectQuery()
    {
        var query = dbContext.Subjects.AsQueryable();
        var currentUserId = User.GetUserId();

        if (!User.IsInRole(RoleNames.Admin) && currentUserId is not null)
        {
            query = query.Where(x => x.ManagerUserId == currentUserId);
        }

        return query;
    }

    private async Task PopulateTeacherOptionsAsync()
    {
        if (!User.IsInRole(RoleNames.Admin))
        {
            return;
        }

        ViewBag.TeacherOptions = await dbContext.Users
            .Where(x => x.Role == RoleNames.Teacher && x.IsActive)
            .OrderBy(x => x.FullName)
            .Select(x => new SelectListItem(x.FullName, x.Id.ToString()))
            .ToListAsync();
    }
}
