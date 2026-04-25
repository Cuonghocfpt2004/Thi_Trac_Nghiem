using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ThiTracNghiem.Web.Common;
using ThiTracNghiem.Web.Entities;

namespace ThiTracNghiem.Web.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var dbContext = services.GetRequiredService<ApplicationDbContext>();
        var passwordHasher = services.GetRequiredService<IPasswordHasher<AppUser>>();

        await dbContext.Database.EnsureCreatedAsync();

        if (await dbContext.Users.AnyAsync())
        {
            return;
        }

        var now = DateTime.Now;

        var admin = new AppUser
        {
            Username = "admin",
            FullName = "Quản trị hệ thống",
            Email = "admin@thitracnghiem.local",
            Role = RoleNames.Admin,
            IsActive = true,
            CreatedAt = now,
        };

        var teacher = new AppUser
        {
            Username = "giangvien",
            FullName = "Nguyễn Lan Anh",
            Email = "teacher@thitracnghiem.local",
            Role = RoleNames.Teacher,
            IsActive = true,
            CreatedAt = now,
        };

        var student = new AppUser
        {
            Username = "thisinh",
            FullName = "Trần Minh Khang",
            Email = "student1@thitracnghiem.local",
            Role = RoleNames.Student,
            IsActive = true,
            CreatedAt = now,
        };

        var student2 = new AppUser
        {
            Username = "thisinh2",
            FullName = "Phạm Thu Hà",
            Email = "student2@thitracnghiem.local",
            Role = RoleNames.Student,
            IsActive = true,
            CreatedAt = now,
        };

        admin.PasswordHash = passwordHasher.HashPassword(admin, "Admin@123");
        teacher.PasswordHash = passwordHasher.HashPassword(teacher, "Teacher@123");
        student.PasswordHash = passwordHasher.HashPassword(student, "Student@123");
        student2.PasswordHash = passwordHasher.HashPassword(student2, "Student@123");

        dbContext.Users.AddRange(admin, teacher, student, student2);
        await dbContext.SaveChangesAsync();

        var webSubject = new Subject
        {
            Code = "WEB101",
            Name = "Lập trình Web",
            Description = "Kho câu hỏi thực hành về ASP.NET, HTML, CSS, C# và cơ sở dữ liệu.",
            IsActive = true,
            ManagerUserId = teacher.Id,
            CreatedAt = now,
        };

        var dbSubject = new Subject
        {
            Code = "DB201",
            Name = "Cơ sở dữ liệu",
            Description = "Môn minh hoạ thêm để kiểm tra luồng quản trị nhiều môn thi.",
            IsActive = true,
            ManagerUserId = teacher.Id,
            CreatedAt = now,
        };

        dbContext.Subjects.AddRange(webSubject, dbSubject);
        await dbContext.SaveChangesAsync();

        dbContext.Questions.AddRange(
            CreateMultipleChoiceQuestion(webSubject.Id, "ASP.NET Core MVC dùng thành phần nào để nhận request và trả về View?", 2, 1, "Model", "Controller", "Middleware", "Partial View", "Controller xử lý request và trả về View hoặc dữ liệu thích hợp."),
            CreateMultipleChoiceQuestion(webSubject.Id, "Thẻ HTML nào dùng để tạo liên kết?", 1, 0, "<a>", "<div>", "<table>", "<form>", "Liên kết điều hướng được tạo bằng thẻ <a>."),
            CreateMultipleChoiceQuestion(webSubject.Id, "Trong CSS, thuộc tính nào dùng để thay đổi màu chữ?", 1, 2, "background-color", "font-weight", "color", "text-align", "Thuộc tính color điều khiển màu của văn bản."),
            CreateMultipleChoiceQuestion(webSubject.Id, "Entity Framework Core là thư viện dùng để làm gì?", 2, 3, "Render giao diện", "Xử lý session", "Mã hoá mật khẩu", "ORM thao tác dữ liệu", "EF Core là ORM giúp ánh xạ đối tượng sang CSDL."),
            CreateShortAnswerQuestion(webSubject.Id, "Từ khoá C# nào dùng để khai báo lớp?", 2, "class", "Cú pháp khai báo lớp trong C# bắt đầu bằng từ khoá class."),
            CreateShortAnswerQuestion(webSubject.Id, "Phương thức HTTP nào thường dùng để gửi biểu mẫu tạo mới dữ liệu?", 2, "POST", "Thao tác tạo mới thường dùng phương thức POST."),
            CreateMultipleChoiceQuestion(webSubject.Id, "Bootstrap hỗ trợ tốt nhất cho mục tiêu nào sau đây?", 2, 2, "Tối ưu truy vấn SQL", "Biên dịch C#", "Thiết kế giao diện responsive", "Mã hoá cookie", "Bootstrap giúp xây dựng giao diện responsive nhanh."),
            CreateMultipleChoiceQuestion(webSubject.Id, "Trong SQL Server, lệnh nào dùng để truy vấn dữ liệu?", 1, 1, "INSERT", "SELECT", "UPDATE", "DELETE", "SELECT dùng để đọc dữ liệu."),
            CreateShortAnswerQuestion(webSubject.Id, "Tên middleware dùng để bật xác thực cookie trong pipeline ASP.NET Core là gì?", 3, "UseAuthentication", "Pipeline phải gọi app.UseAuthentication() trước app.UseAuthorization()."),
            CreateMultipleChoiceQuestion(webSubject.Id, "Kĩ thuật chống tấn công CSRF trong ASP.NET MVC thường dùng gì?", 2, 0, "Anti-forgery token", "TempData", "ViewBag", "Session Id", "Các form POST cần anti-forgery token để hạn chế CSRF."));

        await dbContext.SaveChangesAsync();

        dbContext.ExamSessions.AddRange(
            new ExamSession
            {
                SubjectId = webSubject.Id,
                Title = "Thi giữa kỳ Web - Sinh đề theo số câu",
                Description = "Đề gồm 5 câu ngẫu nhiên, kết hợp câu trắc nghiệm và câu tự nhập đáp án.",
                DurationMinutes = 20,
                StartsAt = now.AddDays(-1),
                EndsAt = now.AddDays(15),
                AssemblyMode = ExamAssemblyMode.QuestionCount,
                TargetQuestionCount = 5,
                IsPublished = true,
                RandomizeOptions = true,
                CreatedByUserId = teacher.Id,
                CreatedAt = now,
            },
            new ExamSession
            {
                SubjectId = webSubject.Id,
                Title = "Ôn tập Web - Sinh đề theo tổng điểm",
                Description = "Hệ thống chọn bộ câu hỏi sao cho gần hoặc bằng mốc điểm yêu cầu.",
                DurationMinutes = 25,
                StartsAt = now.AddDays(-2),
                EndsAt = now.AddDays(20),
                AssemblyMode = ExamAssemblyMode.TotalScore,
                TargetScore = 10,
                IsPublished = true,
                RandomizeOptions = true,
                CreatedByUserId = teacher.Id,
                CreatedAt = now,
            });

        await dbContext.SaveChangesAsync();
    }

    private static Question CreateMultipleChoiceQuestion(
        int subjectId,
        string content,
        int points,
        int correctIndex,
        string option1,
        string option2,
        string option3,
        string option4,
        string explanation)
    {
        var options = new[] { option1, option2, option3, option4 };

        return new Question
        {
            SubjectId = subjectId,
            Content = content,
            Type = QuestionType.MultipleChoice,
            Points = points,
            Explanation = explanation,
            IsActive = true,
            CreatedAt = DateTime.Now,
            Options = options
                .Select((value, index) => new QuestionOption
                {
                    Content = value,
                    IsCorrect = index == correctIndex,
                    DisplayOrder = index + 1,
                })
                .ToList(),
        };
    }

    private static Question CreateShortAnswerQuestion(
        int subjectId,
        string content,
        int points,
        string answer,
        string explanation)
    {
        return new Question
        {
            SubjectId = subjectId,
            Content = content,
            Type = QuestionType.ShortAnswer,
            Points = points,
            CorrectTextAnswer = answer,
            Explanation = explanation,
            IsActive = true,
            CreatedAt = DateTime.Now,
        };
    }
}
