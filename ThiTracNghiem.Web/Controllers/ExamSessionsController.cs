using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ThiTracNghiem.Web.Common;
using ThiTracNghiem.Web.Data;
using ThiTracNghiem.Web.Models.ExamSessions;

namespace ThiTracNghiem.Web.Controllers;

[Authorize(Roles = RoleNames.Admin + "," + RoleNames.Teacher)]
public class ExamSessionsController(ApplicationDbContext dbContext) : Controller
{
    public async Task<IActionResult> Index(int? subjectId, int page = 1, int pageSize = 10)
    {
        await PopulateSubjectOptionsAsync(subjectId);
        var subjectIds = await GetAccessibleSubjectIdsAsync();
        var query = dbContext.ExamSessions
            .Include(x => x.Subject)
            .Include(x => x.Attempts)
            .Where(x => subjectIds.Contains(x.SubjectId))
            .AsQueryable();

        if (subjectId.HasValue)
        {
            query = query.Where(x => x.SubjectId == subjectId.Value);
        }

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        var sessions = await query
            .OrderByDescending(x => x.StartsAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.PageSize = pageSize;
        ViewBag.HasPreviousPage = page > 1;
        ViewBag.HasNextPage = page < totalPages;
        ViewBag.SubjectId = subjectId;

        return View(sessions);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? subjectId)
    {
        await PopulateSubjectOptionsAsync(subjectId);
        return View("Form", new ExamSessionFormViewModel { SubjectId = subjectId ?? 0 });
    }

    [HttpPost]
    public async Task<IActionResult> Create(ExamSessionFormViewModel model)
    {
        await PopulateSubjectOptionsAsync(model.SubjectId);

        await ValidateSessionTargetsAsync(model);

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        if (!await CanAccessSubjectAsync(model.SubjectId))
        {
            return NotFound();
        }

        var session = new Entities.ExamSession
        {
            SubjectId = model.SubjectId,
            Title = model.Title.Trim(),
            Description = model.Description?.Trim(),
            DurationMinutes = model.DurationMinutes,
            StartsAt = model.StartsAt,
            EndsAt = model.EndsAt,
            AssemblyMode = model.AssemblyMode,
            TargetQuestionCount = model.AssemblyMode == ExamAssemblyMode.QuestionCount ? model.TargetQuestionCount : null,
            TargetScore = model.AssemblyMode == ExamAssemblyMode.TotalScore ? model.TargetScore : null,
            IsPublished = model.IsPublished,
            RandomizeOptions = model.RandomizeOptions,
            CreatedByUserId = User.GetUserId()!.Value,
            CreatedAt = DateTime.Now,
        };

        dbContext.ExamSessions.Add(session);
        await dbContext.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã tạo kỳ thi.";
        return RedirectToAction(nameof(Index), new { subjectId = model.SubjectId });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var session = await dbContext.ExamSessions.FirstOrDefaultAsync(x => x.Id == id);
        if (session is null || !await CanAccessSubjectAsync(session.SubjectId))
        {
            return NotFound();
        }

        await PopulateSubjectOptionsAsync(session.SubjectId);

        return View("Form", new ExamSessionFormViewModel
        {
            Id = session.Id,
            SubjectId = session.SubjectId,
            Title = session.Title,
            Description = session.Description,
            DurationMinutes = session.DurationMinutes,
            StartsAt = session.StartsAt,
            EndsAt = session.EndsAt,
            AssemblyMode = session.AssemblyMode,
            TargetQuestionCount = session.TargetQuestionCount,
            TargetScore = session.TargetScore,
            IsPublished = session.IsPublished,
            RandomizeOptions = session.RandomizeOptions,
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(ExamSessionFormViewModel model)
    {
        await PopulateSubjectOptionsAsync(model.SubjectId);

        if (!ModelState.IsValid || model.Id is null)
        {
            return View("Form", model);
        }

        var session = await dbContext.ExamSessions.FirstOrDefaultAsync(x => x.Id == model.Id.Value);
        if (session is null || !await CanAccessSubjectAsync(session.SubjectId) || !await CanAccessSubjectAsync(model.SubjectId))
        {
            return NotFound();
        }

        await ValidateSessionTargetsAsync(model);

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        session.SubjectId = model.SubjectId;
        session.Title = model.Title.Trim();
        session.Description = model.Description?.Trim();
        session.DurationMinutes = model.DurationMinutes;
        session.StartsAt = model.StartsAt;
        session.EndsAt = model.EndsAt;
        session.AssemblyMode = model.AssemblyMode;
        session.TargetQuestionCount = model.AssemblyMode == ExamAssemblyMode.QuestionCount ? model.TargetQuestionCount : null;
        session.TargetScore = model.AssemblyMode == ExamAssemblyMode.TotalScore ? model.TargetScore : null;
        session.IsPublished = model.IsPublished;
        session.RandomizeOptions = model.RandomizeOptions;

        await dbContext.SaveChangesAsync();
        TempData["SuccessMessage"] = "Đã cập nhật kỳ thi.";
        return RedirectToAction(nameof(Index), new { subjectId = model.SubjectId });
    }

    public async Task<IActionResult> Details(int id)
    {
        var session = await dbContext.ExamSessions
            .Include(x => x.Subject)
            .Include(x => x.Attempts)
            .ThenInclude(x => x.StudentUser)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (session is null || !await CanAccessSubjectAsync(session.SubjectId))
        {
            return NotFound();
        }

        return View(session);
    }

    private async Task<List<int>> GetAccessibleSubjectIdsAsync()
    {
        if (User.IsInRole(RoleNames.Admin))
        {
            return await dbContext.Subjects.Select(x => x.Id).ToListAsync();
        }

        var currentUserId = User.GetUserId()!.Value;
        return await dbContext.Subjects
            .Where(x => x.ManagerUserId == currentUserId)
            .Select(x => x.Id)
            .ToListAsync();
    }

    private async Task<bool> CanAccessSubjectAsync(int subjectId)
    {
        var subjectIds = await GetAccessibleSubjectIdsAsync();
        return subjectIds.Contains(subjectId);
    }

    private async Task PopulateSubjectOptionsAsync(int? selectedId)
    {
        var subjectIds = await GetAccessibleSubjectIdsAsync();
        ViewBag.SubjectOptions = await dbContext.Subjects
            .Where(x => subjectIds.Contains(x.Id))
            .OrderBy(x => x.Name)
            .Select(x => new SelectListItem(x.Name, x.Id.ToString(), selectedId == x.Id))
            .ToListAsync();
    }

    private async Task ValidateSessionTargetsAsync(ExamSessionFormViewModel model)
    {
        var questionCount = await dbContext.Questions.CountAsync(x => x.SubjectId == model.SubjectId && x.IsActive);
        var totalPoints = await dbContext.Questions
            .Where(x => x.SubjectId == model.SubjectId && x.IsActive)
            .SumAsync(x => (int?)x.Points) ?? 0;

        if (model.AssemblyMode == ExamAssemblyMode.QuestionCount &&
            model.TargetQuestionCount.HasValue &&
            model.TargetQuestionCount.Value > questionCount)
        {
            ModelState.AddModelError(nameof(model.TargetQuestionCount), "Kho câu hỏi hiện không đủ số câu để sinh đề.");
        }

        if (model.AssemblyMode == ExamAssemblyMode.TotalScore &&
            model.TargetScore.HasValue &&
            model.TargetScore.Value > totalPoints)
        {
            ModelState.AddModelError(nameof(model.TargetScore), "Tổng điểm mục tiêu đang lớn hơn tổng điểm của kho câu hỏi.");
        }
    }
}
