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
        var model = new DashboardViewModel
        {
            Role = role,
            DisplayName = User.GetFullName() ?? "Người dùng",
        };

        if (role == RoleNames.Admin)
        {
            model.SubjectCount = await dbContext.Subjects.CountAsync();
            model.QuestionCount = await dbContext.Questions.CountAsync();
            model.SessionCount = await dbContext.ExamSessions.CountAsync();
            model.UserCount = await dbContext.Users.CountAsync();
            model.StudentCount = await dbContext.Users.CountAsync(x => x.Role == RoleNames.Student);
            model.ManagedSubjects = await dbContext.Subjects
                .Include(x => x.ManagerUser)
                .OrderBy(x => x.Name)
                .Take(8)
                .ToListAsync();
            model.ManagedSessions = await dbContext.ExamSessions
                .Include(x => x.Subject)
                .OrderByDescending(x => x.StartsAt)
                .Take(8)
                .ToListAsync();
        }
        else if (role == RoleNames.Teacher)
        {
            model.ManagedSubjects = await dbContext.Subjects
                .Include(x => x.ManagerUser)
                .Where(x => x.ManagerUserId == currentUserId)
                .OrderBy(x => x.Name)
                .ToListAsync();
            var subjectIds = model.ManagedSubjects.Select(x => x.Id).ToList();
            model.SubjectCount = model.ManagedSubjects.Count;
            model.QuestionCount = await dbContext.Questions.CountAsync(x => subjectIds.Contains(x.SubjectId));
            model.SessionCount = await dbContext.ExamSessions.CountAsync(x => subjectIds.Contains(x.SubjectId));
            model.ManagedSessions = await dbContext.ExamSessions
                .Include(x => x.Subject)
                .Where(x => subjectIds.Contains(x.SubjectId))
                .OrderByDescending(x => x.StartsAt)
                .Take(10)
                .ToListAsync();
        }
        else
        {
            var now = DateTime.Now;
            model.AvailableSessions = await dbContext.ExamSessions
                .Include(x => x.Subject)
                .Where(x => x.IsPublished && x.StartsAt <= now && x.EndsAt >= now)
                .OrderBy(x => x.EndsAt)
                .ThenBy(x => x.Title)
                .ToListAsync();
            model.RecentAttempts = await dbContext.ExamAttempts
                .Include(x => x.ExamSession)
                .ThenInclude(x => x!.Subject)
                .Where(x => x.StudentUserId == currentUserId)
                .OrderByDescending(x => x.StartedAt)
                .Take(10)
                .ToListAsync();
            model.SessionCount = model.AvailableSessions.Count;
        }

        return View(model);
    }
}
