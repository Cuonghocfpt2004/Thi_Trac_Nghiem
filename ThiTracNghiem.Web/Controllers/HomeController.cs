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
        ViewBag.SubjectCount = await dbContext.Subjects.CountAsync(x => x.IsActive);
        ViewBag.QuestionCount = await dbContext.Questions.CountAsync(x => x.IsActive);
        ViewBag.ExamSessionCount = await dbContext.ExamSessions.CountAsync(x => x.IsPublished);
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
