using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ThiTracNghiem.Web.Common;
using ThiTracNghiem.Web.Data;
using ThiTracNghiem.Web.Entities;
using ThiTracNghiem.Web.Models.Questions;

namespace ThiTracNghiem.Web.Controllers;

[Authorize(Roles = RoleNames.Admin + "," + RoleNames.Teacher)]
public class QuestionsController(ApplicationDbContext dbContext) : Controller
{
    public async Task<IActionResult> Index(int? subjectId, int page = 1, int pageSize = 10)
    {
        await PopulateSubjectOptionsAsync(subjectId);

        var subjectIds = await GetAccessibleSubjectIdsAsync();
        var query = dbContext.Questions
            .Include(x => x.Subject)
            .Include(x => x.Options)
            .Where(x => subjectIds.Contains(x.SubjectId))
            .AsQueryable();

        if (subjectId.HasValue)
        {
            query = query.Where(x => x.SubjectId == subjectId.Value);
        }

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        var questions = await query
            .OrderBy(x => x.Subject!.Name)
            .ThenByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.PageSize = pageSize;
        ViewBag.HasPreviousPage = page > 1;
        ViewBag.HasNextPage = page < totalPages;
        ViewBag.SubjectId = subjectId;

        return View(questions);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? subjectId)
    {
        await PopulateSubjectOptionsAsync(subjectId);
        return View("Form", new QuestionFormViewModel { SubjectId = subjectId ?? 0 });
    }

    [HttpPost]
    public async Task<IActionResult> Create(QuestionFormViewModel model)
    {
        await PopulateSubjectOptionsAsync(model.SubjectId);

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        if (!await CanAccessSubjectAsync(model.SubjectId))
        {
            return NotFound();
        }

        var question = new Question
        {
            SubjectId = model.SubjectId,
            Content = model.Content.Trim(),
            Type = model.Type,
            Points = model.Points,
            CorrectTextAnswer = model.Type == QuestionType.ShortAnswer ? model.CorrectTextAnswer?.Trim() : null,
            Explanation = model.Explanation?.Trim(),
            IsActive = model.IsActive,
            CreatedAt = DateTime.Now,
            Options = BuildOptions(model),
        };

        dbContext.Questions.Add(question);
        await dbContext.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã thêm câu hỏi.";
        return RedirectToAction(nameof(Index), new { subjectId = model.SubjectId });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var question = await dbContext.Questions
            .Include(x => x.Options)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (question is null || !await CanAccessSubjectAsync(question.SubjectId))
        {
            return NotFound();
        }

        await PopulateSubjectOptionsAsync(question.SubjectId);

        var model = new QuestionFormViewModel
        {
            Id = question.Id,
            SubjectId = question.SubjectId,
            Content = question.Content,
            Type = question.Type,
            Points = question.Points,
            CorrectTextAnswer = question.CorrectTextAnswer,
            Explanation = question.Explanation,
            IsActive = question.IsActive,
            Options = question.Options
                .OrderBy(x => x.DisplayOrder)
                .Select(x => new QuestionOptionInputViewModel { Content = x.Content })
                .ToList(),
            CorrectOptionIndex = question.Options
                .OrderBy(x => x.DisplayOrder)
                .Select((x, index) => new { x.IsCorrect, index })
                .FirstOrDefault(x => x.IsCorrect)?.index,
        };

        while (model.Options.Count < 4)
        {
            model.Options.Add(new QuestionOptionInputViewModel());
        }

        return View("Form", model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(QuestionFormViewModel model)
    {
        await PopulateSubjectOptionsAsync(model.SubjectId);

        if (!ModelState.IsValid || model.Id is null)
        {
            return View("Form", model);
        }

        var question = await dbContext.Questions
            .Include(x => x.Options)
            .FirstOrDefaultAsync(x => x.Id == model.Id.Value);

        if (question is null || !await CanAccessSubjectAsync(question.SubjectId) || !await CanAccessSubjectAsync(model.SubjectId))
        {
            return NotFound();
        }

        question.SubjectId = model.SubjectId;
        question.Content = model.Content.Trim();
        question.Type = model.Type;
        question.Points = model.Points;
        question.CorrectTextAnswer = model.Type == QuestionType.ShortAnswer ? model.CorrectTextAnswer?.Trim() : null;
        question.Explanation = model.Explanation?.Trim();
        question.IsActive = model.IsActive;
        dbContext.QuestionOptions.RemoveRange(question.Options);
        question.Options = BuildOptions(model);

        await dbContext.SaveChangesAsync();
        TempData["SuccessMessage"] = "Đã cập nhật câu hỏi.";
        return RedirectToAction(nameof(Index), new { subjectId = model.SubjectId });
    }

    private static List<QuestionOption> BuildOptions(QuestionFormViewModel model)
    {
        if (model.Type != QuestionType.MultipleChoice)
        {
            return [];
        }

        return model.Options
            .Select((x, index) => new QuestionOption
            {
                Content = x.Content!.Trim(),
                IsCorrect = model.CorrectOptionIndex == index,
                DisplayOrder = index + 1,
            })
            .ToList();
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
}
