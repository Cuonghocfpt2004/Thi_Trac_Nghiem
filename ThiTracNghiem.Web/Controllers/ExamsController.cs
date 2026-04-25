using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThiTracNghiem.Web.Common;
using ThiTracNghiem.Web.Data;
using ThiTracNghiem.Web.Entities;
using ThiTracNghiem.Web.Models.Exams;
using ThiTracNghiem.Web.Services;

namespace ThiTracNghiem.Web.Controllers;

[Authorize(Roles = RoleNames.Student)]
public class ExamsController(
    ApplicationDbContext dbContext,
    IExamGenerationService examGenerationService) : Controller
{
    [HttpPost]
    public async Task<IActionResult> Start(int sessionId)
    {
        var currentUserId = User.GetUserId();
        if (currentUserId is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var session = await dbContext.ExamSessions
            .Include(x => x.Subject)
            .ThenInclude(x => x!.Questions)
            .ThenInclude(x => x.Options)
            .FirstOrDefaultAsync(x => x.Id == sessionId);

        if (session is null || !session.IsPublished)
        {
            return NotFound();
        }

        var now = DateTime.Now;
        if (session.StartsAt > now || session.EndsAt < now)
        {
            TempData["ErrorMessage"] = "Kỳ thi này hiện không nằm trong thời gian cho phép dự thi.";
            return RedirectToAction("Index", "Dashboard");
        }

        var existingAttempt = await dbContext.ExamAttempts
            .Include(x => x.Questions)
            .FirstOrDefaultAsync(x => x.ExamSessionId == sessionId && x.StudentUserId == currentUserId);

        if (existingAttempt is not null)
        {
            return existingAttempt.Status == AttemptStatus.InProgress
                ? RedirectToAction(nameof(Take), new { attemptId = existingAttempt.Id })
                : RedirectToAction(nameof(Result), new { attemptId = existingAttempt.Id });
        }

        try
        {
            var availableQuestions = session.Subject!.Questions
                .Where(x => x.IsActive)
                .ToList();
            var attemptQuestions = examGenerationService.BuildAttemptQuestions(session, availableQuestions);

            var attempt = new ExamAttempt
            {
                ExamSessionId = session.Id,
                StudentUserId = currentUserId.Value,
                Status = AttemptStatus.InProgress,
                StartedAt = now,
                DueAt = now.AddMinutes(session.DurationMinutes),
                TotalPossibleScore = attemptQuestions.Sum(x => x.Points),
                Questions = attemptQuestions.ToList(),
            };

            dbContext.ExamAttempts.Add(attempt);
            await dbContext.SaveChangesAsync();

            return RedirectToAction(nameof(Take), new { attemptId = attempt.Id });
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction("Index", "Dashboard");
        }
    }

    [HttpGet]
    public async Task<IActionResult> Take(int attemptId)
    {
        var attempt = await LoadOwnedAttemptAsync(attemptId);
        if (attempt is null)
        {
            return NotFound();
        }

        if (attempt.Status != AttemptStatus.InProgress)
        {
            return RedirectToAction(nameof(Result), new { attemptId });
        }

        if (DateTime.Now > attempt.DueAt)
        {
            FinalizeAttempt(attempt, null);
            await dbContext.SaveChangesAsync();
            TempData["ErrorMessage"] = "Bài thi đã tự động nộp vì hết giờ.";
            return RedirectToAction(nameof(Result), new { attemptId });
        }

        var model = new TakeExamViewModel
        {
            AttemptId = attempt.Id,
            SessionTitle = attempt.ExamSession!.Title,
            SubjectName = attempt.ExamSession.Subject!.Name,
            StartedAt = attempt.StartedAt,
            DueAt = attempt.DueAt,
            RemainingSeconds = Math.Max(1, (int)(attempt.DueAt - DateTime.Now).TotalSeconds),
            Questions = attempt.Questions
                .OrderBy(x => x.DisplayOrder)
                .Select(x => new TakeExamQuestionViewModel
                {
                    AttemptQuestionId = x.Id,
                    DisplayOrder = x.DisplayOrder,
                    Prompt = x.Prompt,
                    Type = x.Type,
                    Points = x.Points,
                    Options = DeserializeOptions(x.OptionsJson),
                    SelectedOptionIndex = x.SelectedOptionIndex,
                    AnswerText = x.AnswerText,
                })
                .ToList(),
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Submit(TakeExamSubmissionViewModel model)
    {
        var attempt = await LoadOwnedAttemptAsync(model.AttemptId);
        if (attempt is null)
        {
            return NotFound();
        }

        if (attempt.Status != AttemptStatus.InProgress)
        {
            return RedirectToAction(nameof(Result), new { attemptId = attempt.Id });
        }

        FinalizeAttempt(attempt, model.Questions);
        await dbContext.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã nộp bài thi.";
        return RedirectToAction(nameof(Result), new { attemptId = attempt.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Result(int attemptId)
    {
        var attempt = await LoadOwnedAttemptAsync(attemptId);
        if (attempt is null)
        {
            return NotFound();
        }

        var model = new ExamResultViewModel
        {
            AttemptId = attempt.Id,
            SessionTitle = attempt.ExamSession!.Title,
            SubjectName = attempt.ExamSession.Subject!.Name,
            Status = attempt.Status,
            StartedAt = attempt.StartedAt,
            DueAt = attempt.DueAt,
            SubmittedAt = attempt.SubmittedAt,
            Score = attempt.FinalScore ?? attempt.AutoScoredPoints,
            TotalScore = attempt.TotalPossibleScore,
            Questions = attempt.Questions
                .OrderBy(x => x.DisplayOrder)
                .Select(x => new ExamQuestionResultViewModel
                {
                    DisplayOrder = x.DisplayOrder,
                    Prompt = x.Prompt,
                    Type = x.Type,
                    Points = x.Points,
                    Options = DeserializeOptions(x.OptionsJson),
                    CorrectOptionIndex = x.CorrectOptionIndex,
                    SelectedOptionIndex = x.SelectedOptionIndex,
                    CorrectTextAnswer = x.CorrectTextAnswer,
                    AnswerText = x.AnswerText,
                    IsCorrect = x.IsCorrect,
                    AwardedPoints = x.AwardedPoints,
                    Explanation = x.Explanation,
                })
                .ToList(),
        };

        return View(model);
    }

    private async Task<ExamAttempt?> LoadOwnedAttemptAsync(int attemptId)
    {
        var currentUserId = User.GetUserId();
        if (currentUserId is null)
        {
            return null;
        }

        return await dbContext.ExamAttempts
            .Include(x => x.ExamSession)
            .ThenInclude(x => x!.Subject)
            .Include(x => x.Questions)
            .FirstOrDefaultAsync(x => x.Id == attemptId && x.StudentUserId == currentUserId);
    }

    private static void FinalizeAttempt(ExamAttempt attempt, List<TakeExamAnswerInputViewModel>? inputs)
    {
        var inputMap = inputs?.ToDictionary(x => x.AttemptQuestionId) ?? [];

        foreach (var question in attempt.Questions)
        {
            inputMap.TryGetValue(question.Id, out var input);

            if (question.Type == QuestionType.MultipleChoice)
            {
                question.SelectedOptionIndex = input?.SelectedOptionIndex;
                question.AnswerText = null;
                question.IsCorrect = question.SelectedOptionIndex.HasValue &&
                                     question.SelectedOptionIndex == question.CorrectOptionIndex;
            }
            else
            {
                question.AnswerText = input?.AnswerText?.Trim();
                question.SelectedOptionIndex = null;
                question.IsCorrect = Normalize(question.AnswerText) == Normalize(question.CorrectTextAnswer);
            }

            question.AwardedPoints = question.IsCorrect ? question.Points : 0;
        }

        var submittedAt = DateTime.Now;
        attempt.Status = submittedAt > attempt.DueAt ? AttemptStatus.Expired : AttemptStatus.Submitted;
        attempt.SubmittedAt = submittedAt;
        attempt.AutoScoredPoints = attempt.Questions.Sum(x => x.AwardedPoints);
        attempt.FinalScore = attempt.AutoScoredPoints;
    }

    private static string Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? string.Empty
            : string.Concat(value.Trim().ToUpperInvariant().Where(x => !char.IsWhiteSpace(x)));
    }

    private static List<string> DeserializeOptions(string? json)
    {
        return string.IsNullOrWhiteSpace(json)
            ? []
            : JsonSerializer.Deserialize<List<string>>(json) ?? [];
    }
}
