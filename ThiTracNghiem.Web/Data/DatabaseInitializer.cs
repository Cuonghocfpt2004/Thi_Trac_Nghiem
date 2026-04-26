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

        var now = DateTime.Now;
        var usersByUsername = await EnsureUsersAsync(dbContext, passwordHasher, now);
        var subjectsByCode = await EnsureSubjectsAsync(dbContext, usersByUsername, now);
        var questionsBySubjectId = await EnsureQuestionsAsync(dbContext, subjectsByCode, now);
        var examSessionsByTitle = await EnsureExamSessionsAsync(dbContext, subjectsByCode, usersByUsername, now);
        var attemptsByKey = await EnsureExamAttemptsAsync(dbContext, examSessionsByTitle, usersByUsername, now);

        await EnsureExamAttemptQuestionsAsync(dbContext, questionsBySubjectId, examSessionsByTitle, attemptsByKey);
    }

    private static async Task<Dictionary<string, AppUser>> EnsureUsersAsync(
        ApplicationDbContext dbContext,
        IPasswordHasher<AppUser> passwordHasher,
        DateTime now)
    {
        var existingUsers = await dbContext.Users
            .ToDictionaryAsync(x => x.Username, StringComparer.OrdinalIgnoreCase);

        foreach (var seed in GetUserSeeds())
        {
            if (existingUsers.ContainsKey(seed.Username))
            {
                continue;
            }

            var user = new AppUser
            {
                Username = seed.Username,
                FullName = seed.FullName,
                Email = seed.Email,
                Role = seed.Role,
                IsActive = true,
                CreatedAt = now,
            };
            user.PasswordHash = passwordHasher.HashPassword(user, seed.Password);

            dbContext.Users.Add(user);
            existingUsers[user.Username] = user;
        }

        await dbContext.SaveChangesAsync();

        return await dbContext.Users
            .ToDictionaryAsync(x => x.Username, StringComparer.OrdinalIgnoreCase);
    }

    private static async Task<Dictionary<string, Subject>> EnsureSubjectsAsync(
        ApplicationDbContext dbContext,
        IReadOnlyDictionary<string, AppUser> usersByUsername,
        DateTime now)
    {
        var existingSubjects = await dbContext.Subjects
            .ToDictionaryAsync(x => x.Code, StringComparer.OrdinalIgnoreCase);

        foreach (var seed in GetSubjectSeeds())
        {
            if (existingSubjects.ContainsKey(seed.Code))
            {
                continue;
            }

            existingSubjects[seed.Code] = new Subject
            {
                Code = seed.Code,
                Name = seed.Name,
                Description = seed.Description,
                IsActive = true,
                ManagerUserId = usersByUsername[seed.ManagerUsername].Id,
                CreatedAt = now,
            };

            dbContext.Subjects.Add(existingSubjects[seed.Code]);
        }

        await dbContext.SaveChangesAsync();

        return await dbContext.Subjects
            .ToDictionaryAsync(x => x.Code, StringComparer.OrdinalIgnoreCase);
    }

    private static async Task<Dictionary<int, List<Question>>> EnsureQuestionsAsync(
        ApplicationDbContext dbContext,
        IReadOnlyDictionary<string, Subject> subjectsByCode,
        DateTime now)
    {
        var existingQuestionKeys = new HashSet<string>(
            await dbContext.Questions
                .Select(x => $"{x.SubjectId}|{x.Content}")
                .ToListAsync(),
            StringComparer.Ordinal);

        foreach (var question in BuildSeedQuestions(subjectsByCode, now))
        {
            var key = $"{question.SubjectId}|{question.Content}";
            if (!existingQuestionKeys.Add(key))
            {
                continue;
            }

            dbContext.Questions.Add(question);
        }

        await dbContext.SaveChangesAsync();

        return await dbContext.Questions
            .Include(x => x.Options)
            .GroupBy(x => x.SubjectId)
            .ToDictionaryAsync(x => x.Key, x => x.OrderBy(q => q.Id).ToList());
    }

    private static async Task<Dictionary<string, ExamSession>> EnsureExamSessionsAsync(
        ApplicationDbContext dbContext,
        IReadOnlyDictionary<string, Subject> subjectsByCode,
        IReadOnlyDictionary<string, AppUser> usersByUsername,
        DateTime now)
    {
        var existingSessions = await dbContext.ExamSessions
            .ToDictionaryAsync(x => x.Title, StringComparer.OrdinalIgnoreCase);

        foreach (var seed in BuildExamSessionSeeds(subjectsByCode, usersByUsername, now))
        {
            if (existingSessions.ContainsKey(seed.Title))
            {
                continue;
            }

            existingSessions[seed.Title] = seed;
            dbContext.ExamSessions.Add(seed);
        }

        await dbContext.SaveChangesAsync();

        return await dbContext.ExamSessions
            .ToDictionaryAsync(x => x.Title, StringComparer.OrdinalIgnoreCase);
    }

    private static async Task<Dictionary<string, ExamAttempt>> EnsureExamAttemptsAsync(
        ApplicationDbContext dbContext,
        IReadOnlyDictionary<string, ExamSession> examSessionsByTitle,
        IReadOnlyDictionary<string, AppUser> usersByUsername,
        DateTime now)
    {
        var existingAttempts = new Dictionary<string, ExamAttempt>(StringComparer.Ordinal);
        foreach (var attempt in await dbContext.ExamAttempts.ToListAsync())
        {
            existingAttempts[BuildAttemptKey(attempt.ExamSessionId, attempt.StudentUserId)] = attempt;
        }

        var random = new Random(20260427);
        var examTitles = GetExamTitles();

        for (int i = 0; i < 15; i++)
        {
            var session = examSessionsByTitle[examTitles[i % examTitles.Length]];
            var student = usersByUsername[$"thisinh{i + 1}"];
            var key = BuildAttemptKey(session.Id, student.Id);

            if (existingAttempts.ContainsKey(key))
            {
                continue;
            }

            var attempt = new ExamAttempt
            {
                ExamSessionId = session.Id,
                StudentUserId = student.Id,
                StartedAt = now.AddDays(-3 + i),
                DueAt = now.AddDays(-3 + i).AddMinutes(session.DurationMinutes),
                Status = random.Next(3) == 0 ? AttemptStatus.InProgress : AttemptStatus.Submitted,
                TotalPossibleScore = 10,
                AutoScoredPoints = random.Next(0, 11),
            };

            existingAttempts[key] = attempt;
            dbContext.ExamAttempts.Add(attempt);
        }

        await dbContext.SaveChangesAsync();

        return await dbContext.ExamAttempts
            .ToDictionaryAsync(x => BuildAttemptKey(x.ExamSessionId, x.StudentUserId), StringComparer.Ordinal);
    }

    private static async Task EnsureExamAttemptQuestionsAsync(
        ApplicationDbContext dbContext,
        IReadOnlyDictionary<int, List<Question>> questionsBySubjectId,
        IReadOnlyDictionary<string, ExamSession> examSessionsByTitle,
        IReadOnlyDictionary<string, ExamAttempt> attemptsByKey)
    {
        var existingAttemptIds = new HashSet<int>(
            await dbContext.ExamAttemptQuestions
                .Select(x => x.ExamAttemptId)
                .Distinct()
                .ToListAsync());

        var random = new Random(20260428);
        var sessionsById = examSessionsByTitle.Values.ToDictionary(x => x.Id);

        foreach (var attempt in attemptsByKey.Values.Where(x => x.Status == AttemptStatus.Submitted))
        {
            if (existingAttemptIds.Contains(attempt.Id))
            {
                continue;
            }

            var session = sessionsById[attempt.ExamSessionId];
            if (!questionsBySubjectId.TryGetValue(session.SubjectId, out var subjectQuestions))
            {
                continue;
            }

            foreach (var question in subjectQuestions.Take(5))
            {
                dbContext.ExamAttemptQuestions.Add(new ExamAttemptQuestion
                {
                    ExamAttemptId = attempt.Id,
                    OriginalQuestionId = question.Id,
                    DisplayOrder = subjectQuestions.IndexOf(question) + 1,
                    Prompt = question.Content,
                    Type = question.Type,
                    Points = question.Points,
                    Explanation = question.Explanation,
                    OptionsJson = question.Type == QuestionType.MultipleChoice
                        ? System.Text.Json.JsonSerializer.Serialize(question.Options.Select(o => o.Content))
                        : null,
                    CorrectOptionIndex = question.Type == QuestionType.MultipleChoice
                        ? question.Options.First(o => o.IsCorrect).DisplayOrder - 1
                        : null,
                    CorrectTextAnswer = question.CorrectTextAnswer,
                    SelectedOptionIndex = question.Type == QuestionType.MultipleChoice && question.Options.Count > 0
                        ? random.Next(0, question.Options.Count)
                        : null,
                    AnswerText = question.Type == QuestionType.ShortAnswer ? "Sample answer" : null,
                    IsCorrect = random.Next(2) == 1,
                    AwardedPoints = random.Next(0, question.Points + 1),
                });
            }
        }

        await dbContext.SaveChangesAsync();
    }

    private static List<Question> BuildSeedQuestions(
        IReadOnlyDictionary<string, Subject> subjectsByCode,
        DateTime now)
    {
        var questions = new List<Question>();

        questions.AddRange(
        [
            CreateMultipleChoiceQuestion(subjectsByCode["WEB101"].Id, "ASP.NET Core MVC dùng thành phần nào để nhận request và trả về View?", 2, 1, now, "Model", "Controller", "Middleware", "Partial View", "Controller xử lý request và trả về View hoặc dữ liệu thích hợp."),
            CreateMultipleChoiceQuestion(subjectsByCode["WEB101"].Id, "Thẻ HTML nào dùng để tạo liên kết?", 1, 0, now, "<a>", "<div>", "<table>", "<form>", "Liên kết điều hướng được tạo bằng thẻ <a>."),
            CreateMultipleChoiceQuestion(subjectsByCode["WEB101"].Id, "Trong CSS, thuộc tính nào dùng để thay đổi màu chữ?", 1, 2, now, "background-color", "font-weight", "color", "text-align", "Thuộc tính color điều khiển màu của văn bản."),
            CreateMultipleChoiceQuestion(subjectsByCode["WEB101"].Id, "Entity Framework Core là thư viện dùng để làm gì?", 2, 3, now, "Render giao diện", "Xử lý session", "Mã hoá mật khẩu", "ORM thao tác dữ liệu", "EF Core là ORM giúp ánh xạ đối tượng sang CSDL."),
            CreateShortAnswerQuestion(subjectsByCode["WEB101"].Id, "Từ khoá C# nào dùng để khai báo lớp?", 2, now, "class", "Cú pháp khai báo lớp trong C# bắt đầu bằng từ khoá class."),
            CreateShortAnswerQuestion(subjectsByCode["WEB101"].Id, "Phương thức HTTP nào thường dùng để gửi biểu mẫu tạo mới dữ liệu?", 2, now, "POST", "Thao tác tạo mới thường dùng phương thức POST."),
            CreateMultipleChoiceQuestion(subjectsByCode["WEB101"].Id, "Bootstrap hỗ trợ tốt nhất cho mục tiêu nào sau đây?", 2, 2, now, "Tối ưu truy vấn SQL", "Biên dịch C#", "Thiết kế giao diện responsive", "Mã hoá cookie", "Bootstrap giúp xây dựng giao diện responsive nhanh."),
            CreateMultipleChoiceQuestion(subjectsByCode["WEB101"].Id, "Trong SQL Server, lệnh nào dùng để truy vấn dữ liệu?", 1, 1, now, "INSERT", "SELECT", "UPDATE", "DELETE", "SELECT dùng để đọc dữ liệu."),
            CreateShortAnswerQuestion(subjectsByCode["WEB101"].Id, "Tên middleware dùng để bật xác thực cookie trong pipeline ASP.NET Core là gì?", 3, now, "UseAuthentication", "Pipeline phải gọi app.UseAuthentication() trước app.UseAuthorization()."),
            CreateMultipleChoiceQuestion(subjectsByCode["WEB101"].Id, "Kĩ thuật chống tấn công CSRF trong ASP.NET MVC thường dùng gì?", 2, 0, now, "Anti-forgery token", "TempData", "ViewBag", "Session Id", "Các form POST cần anti-forgery token để hạn chế CSRF."),
            CreateMultipleChoiceQuestion(subjectsByCode["WEB101"].Id, "JavaScript framework nào phổ biến nhất cho frontend hiện nay?", 2, 2, now, "Angular", "Vue.js", "React", "Svelte", "React được sử dụng rộng rãi trong cộng đồng developer."),
            CreateShortAnswerQuestion(subjectsByCode["WEB101"].Id, "Thuộc tính HTML nào dùng để định danh duy nhất một element?", 1, now, "id", "Thuộc tính id phải là duy nhất trong toàn bộ document."),
            CreateMultipleChoiceQuestion(subjectsByCode["WEB101"].Id, "Trong ASP.NET Core, interface nào dùng để inject DbContext?", 2, 3, now, "IServiceCollection", "IDbContext", "DbContextOptions", "IServiceProvider", "DbContext được inject thông qua IServiceProvider."),
            CreateMultipleChoiceQuestion(subjectsByCode["WEB101"].Id, "CSS Grid layout được hỗ trợ từ phiên bản nào?", 2, 0, now, "CSS3", "CSS2", "CSS2.1", "CSS1", "CSS Grid là tính năng của CSS3."),
            CreateShortAnswerQuestion(subjectsByCode["WEB101"].Id, "Từ khoá C# nào dùng để xử lý ngoại lệ?", 2, now, "try-catch", "Cú pháp try-catch-finally dùng để xử lý exception."),
            CreateMultipleChoiceQuestion(subjectsByCode["WEB101"].Id, "REST API thường trả về dữ liệu dưới định dạng nào?", 2, 1, now, "XML", "JSON", "HTML", "Plain text", "JSON là định dạng phổ biến nhất cho REST API."),
            CreateMultipleChoiceQuestion(subjectsByCode["WEB101"].Id, "Trong HTML5, thẻ nào dùng để tạo video player?", 1, 3, now, "<media>", "<player>", "<movie>", "<video>", "Thẻ <video> là element HTML5 chuẩn cho video."),
            CreateShortAnswerQuestion(subjectsByCode["WEB101"].Id, "Namespace nào chứa các class LINQ trong .NET?", 3, now, "System.Linq", "LINQ extension methods được định nghĩa trong System.Linq."),
            CreateMultipleChoiceQuestion(subjectsByCode["WEB101"].Id, "HTTP status code nào biểu thị thành công?", 1, 1, now, "400", "200", "300", "500", "200 OK biểu thị request thành công."),
            CreateMultipleChoiceQuestion(subjectsByCode["WEB101"].Id, "Trong ASP.NET Core, phương thức nào dùng để redirect đến action khác?", 2, 0, now, "RedirectToAction", "View", "Json", "File", "RedirectToAction chuyển hướng đến action khác trong controller."),
        ]);

        questions.AddRange(
        [
            CreateMultipleChoiceQuestion(subjectsByCode["DB201"].Id, "SQL Server thuộc loại cơ sở dữ liệu nào?", 2, 1, now, "NoSQL", "Relational", "Document", "Graph", "SQL Server là hệ quản trị cơ sở dữ liệu quan hệ."),
            CreateShortAnswerQuestion(subjectsByCode["DB201"].Id, "Lệnh SQL nào dùng để tạo bảng mới?", 2, now, "CREATE TABLE", "Cú pháp: CREATE TABLE table_name (column definitions)."),
            CreateMultipleChoiceQuestion(subjectsByCode["DB201"].Id, "Khóa chính (Primary Key) có đặc điểm gì?", 2, 1, now, "Có thể null", "Giá trị duy nhất", "Cho phép trùng lặp", "Tự động tăng", "Primary Key đảm bảo tính duy nhất của bản ghi."),
            CreateMultipleChoiceQuestion(subjectsByCode["DB201"].Id, "JOIN nào trả về tất cả bản ghi từ bảng trái?", 2, 1, now, "INNER JOIN", "LEFT JOIN", "RIGHT JOIN", "FULL JOIN", "LEFT JOIN giữ lại tất cả bản ghi từ bảng bên trái."),
            CreateShortAnswerQuestion(subjectsByCode["DB201"].Id, "Từ khóa nào dùng để sắp xếp kết quả truy vấn?", 1, now, "ORDER BY", "ORDER BY column_name ASC|DESC."),
            CreateMultipleChoiceQuestion(subjectsByCode["DB201"].Id, "Index trong database dùng để làm gì?", 2, 2, now, "Lưu trữ dữ liệu", "Thiết kế giao diện", "Tăng tốc truy vấn", "Mã hóa dữ liệu", "Index giúp tăng tốc độ truy vấn dữ liệu."),
            CreateMultipleChoiceQuestion(subjectsByCode["DB201"].Id, "ACID trong database là viết tắt của gì?", 3, 0, now, "Atomicity, Consistency, Isolation, Durability", "Access, Control, Identity, Data", "Application, Connection, Interface, Database", "Array, Class, Instance, Definition", "ACID đảm bảo tính toàn vẹn của transaction."),
            CreateShortAnswerQuestion(subjectsByCode["DB201"].Id, "Lệnh nào dùng để xóa dữ liệu trong bảng?", 1, now, "DELETE", "DELETE FROM table_name WHERE condition."),
            CreateMultipleChoiceQuestion(subjectsByCode["DB201"].Id, "Stored Procedure là gì?", 2, 1, now, "Bảng tạm thời", "Thủ tục lưu trữ", "Chế độ xem", "Trigger", "Stored Procedure là tập lệnh SQL được lưu trữ trong database."),
            CreateMultipleChoiceQuestion(subjectsByCode["DB201"].Id, "Normalization trong database dùng để?", 2, 1, now, "Tăng tốc độ", "Giảm redundancy", "Mã hóa dữ liệu", "Sao lưu dữ liệu", "Normalization giúp giảm thiểu dữ liệu trùng lặp."),
            CreateShortAnswerQuestion(subjectsByCode["DB201"].Id, "Constraint nào đảm bảo giá trị không null?", 2, now, "NOT NULL", "NOT NULL constraint bắt buộc phải có giá trị."),
            CreateMultipleChoiceQuestion(subjectsByCode["DB201"].Id, "Transaction isolation level nào cao nhất?", 2, 3, now, "READ UNCOMMITTED", "READ COMMITTED", "REPEATABLE READ", "SERIALIZABLE", "SERIALIZABLE cung cấp mức isolation cao nhất."),
            CreateMultipleChoiceQuestion(subjectsByCode["DB201"].Id, "Foreign Key dùng để?", 2, 1, now, "Tạo index", "Tham chiếu đến Primary Key khác", "Mã hóa dữ liệu", "Tạo view", "Foreign Key tạo mối quan hệ giữa các bảng."),
            CreateShortAnswerQuestion(subjectsByCode["DB201"].Id, "Lệnh nào dùng để cập nhật dữ liệu?", 1, now, "UPDATE", "UPDATE table_name SET column = value WHERE condition."),
            CreateMultipleChoiceQuestion(subjectsByCode["DB201"].Id, "View trong SQL là gì?", 2, 2, now, "Bảng vật lý", "Thủ tục lưu trữ", "Bảng ảo", "Index", "View là bảng ảo dựa trên kết quả truy vấn."),
            CreateMultipleChoiceQuestion(subjectsByCode["DB201"].Id, "Backup type nào sao lưu tất cả database?", 2, 0, now, "Full backup", "Differential backup", "Transaction log backup", "File backup", "Full backup sao lưu toàn bộ database."),
            CreateShortAnswerQuestion(subjectsByCode["DB201"].Id, "Hàm tổng hợp nào đếm số bản ghi?", 1, now, "COUNT", "COUNT(*) hoặc COUNT(column)."),
            CreateMultipleChoiceQuestion(subjectsByCode["DB201"].Id, "Data type nào lưu trữ chuỗi ký tự có độ dài cố định?", 2, 1, now, "VARCHAR", "CHAR", "TEXT", "NVARCHAR", "CHAR lưu chuỗi có độ dài cố định."),
            CreateMultipleChoiceQuestion(subjectsByCode["DB201"].Id, "Trigger kích hoạt khi nào?", 2, 1, now, "Khi query", "Khi insert/update/delete", "Khi tạo bảng", "Khi backup", "Trigger tự động thực thi khi có thao tác DML."),
            CreateShortAnswerQuestion(subjectsByCode["DB201"].Id, "Lệnh nào dùng để tạo index?", 2, now, "CREATE INDEX", "CREATE INDEX index_name ON table_name (column)."),
        ]);

        foreach (var subjectSeed in GetSubjectSeeds().Skip(2))
        {
            var subject = subjectsByCode[subjectSeed.Code];
            questions.AddRange(
            [
                CreateMultipleChoiceQuestion(subject.Id, $"Câu hỏi trắc nghiệm 1 cho môn {subject.Name}", 1, 0, now, "Đáp án A", "Đáp án B", "Đáp án C", "Đáp án D", "Giải thích cho câu hỏi."),
                CreateMultipleChoiceQuestion(subject.Id, $"Câu hỏi trắc nghiệm 2 cho môn {subject.Name}", 1, 1, now, "Đáp án A", "Đáp án B", "Đáp án C", "Đáp án D", "Giải thích cho câu hỏi."),
                CreateShortAnswerQuestion(subject.Id, $"Câu hỏi tự luận 1 cho môn {subject.Name}", 2, now, "Đáp án đúng", "Giải thích cho câu hỏi."),
                CreateShortAnswerQuestion(subject.Id, $"Câu hỏi tự luận 2 cho môn {subject.Name}", 2, now, "Đáp án đúng", "Giải thích cho câu hỏi."),
                CreateMultipleChoiceQuestion(subject.Id, $"Câu hỏi trắc nghiệm 3 cho môn {subject.Name}", 1, 2, now, "Đáp án A", "Đáp án B", "Đáp án C", "Đáp án D", "Giải thích cho câu hỏi."),
            ]);
        }

        return questions;
    }

    private static IReadOnlyList<ExamSession> BuildExamSessionSeeds(
        IReadOnlyDictionary<string, Subject> subjectsByCode,
        IReadOnlyDictionary<string, AppUser> usersByUsername,
        DateTime now)
    {
        var titles = GetExamTitles();
        var subjectCodes = GetSubjectSeeds().Select(x => x.Code).ToArray();
        var teacherUsernames = new[] { "giangvien1", "giangvien2", "giangvien3" };
        var result = new List<ExamSession>();

        for (int i = 0; i < titles.Length; i++)
        {
            var subject = subjectsByCode[subjectCodes[i % subjectCodes.Length]];
            var teacher = usersByUsername[teacherUsernames[i % teacherUsernames.Length]];

            result.Add(new ExamSession
            {
                SubjectId = subject.Id,
                Title = titles[i],
                Description = $"Đề thi cho môn {subject.Name}. Thời gian làm bài {20 + (i % 3) * 10} phút.",
                DurationMinutes = 20 + (i % 3) * 10,
                StartsAt = now.AddDays(-5 + i),
                EndsAt = now.AddDays(15 + i),
                AssemblyMode = i % 2 == 0 ? ExamAssemblyMode.QuestionCount : ExamAssemblyMode.TotalScore,
                TargetQuestionCount = i % 2 == 0 ? 5 + (i % 3) : null,
                TargetScore = i % 2 == 1 ? 9 : null,
                IsPublished = true,
                RandomizeOptions = true,
                CreatedByUserId = teacher.Id,
                CreatedAt = now.AddDays(-7 + i),
            });
        }

        return result;
    }

    private static IReadOnlyList<UserSeed> GetUserSeeds() =>
    [
        new("admin", "Quản trị hệ thống", "admin@thitracnghiem.local", RoleNames.Admin, "Admin@123"),
        new("giangvien1", "Nguyễn Lan Anh", "teacher1@thitracnghiem.local", RoleNames.Teacher, "Teacher@123"),
        new("giangvien2", "Trần Minh Tuấn", "teacher2@thitracnghiem.local", RoleNames.Teacher, "Teacher@123"),
        new("giangvien3", "Phạm Thu Hà", "teacher3@thitracnghiem.local", RoleNames.Teacher, "Teacher@123"),
        new("thisinh1", "Trần Minh Khang", "student1@thitracnghiem.local", RoleNames.Student, "Student@123"),
        new("thisinh2", "Phạm Thu Hà", "student2@thitracnghiem.local", RoleNames.Student, "Student@123"),
        new("thisinh3", "Lê Văn Đức", "student3@thitracnghiem.local", RoleNames.Student, "Student@123"),
        new("thisinh4", "Nguyễn Thị Mai", "student4@thitracnghiem.local", RoleNames.Student, "Student@123"),
        new("thisinh5", "Hoàng Minh Tuấn", "student5@thitracnghiem.local", RoleNames.Student, "Student@123"),
        new("thisinh6", "Đỗ Thị Linh", "student6@thitracnghiem.local", RoleNames.Student, "Student@123"),
        new("thisinh7", "Vũ Văn Hùng", "student7@thitracnghiem.local", RoleNames.Student, "Student@123"),
        new("thisinh8", "Bùi Thị Lan", "student8@thitracnghiem.local", RoleNames.Student, "Student@123"),
        new("thisinh9", "Đinh Văn Nam", "student9@thitracnghiem.local", RoleNames.Student, "Student@123"),
        new("thisinh10", "Cao Thị Hoa", "student10@thitracnghiem.local", RoleNames.Student, "Student@123"),
        new("thisinh11", "Trương Minh Đức", "student11@thitracnghiem.local", RoleNames.Student, "Student@123"),
        new("thisinh12", "Lý Thị Nga", "student12@thitracnghiem.local", RoleNames.Student, "Student@123"),
        new("thisinh13", "Tạ Văn Tùng", "student13@thitracnghiem.local", RoleNames.Student, "Student@123"),
        new("thisinh14", "Mai Thị Hương", "student14@thitracnghiem.local", RoleNames.Student, "Student@123"),
        new("thisinh15", "Đặng Văn Long", "student15@thitracnghiem.local", RoleNames.Student, "Student@123"),
        new("thisinh16", "Hồ Thị Mai", "student16@thitracnghiem.local", RoleNames.Student, "Student@123"),
    ];

    private static IReadOnlyList<SubjectSeed> GetSubjectSeeds() =>
    [
        new("WEB101", "Lập trình Web", "Kho câu hỏi thực hành về ASP.NET, HTML, CSS, C# và cơ sở dữ liệu.", "giangvien1"),
        new("DB201", "Cơ sở dữ liệu", "Môn minh hoạ thêm để kiểm tra luồng quản trị nhiều môn thi.", "giangvien1"),
        new("CS301", "Cấu trúc dữ liệu và Giải thuật", "Nắm vững các cấu trúc dữ liệu cơ bản và giải thuật quan trọng.", "giangvien2"),
        new("SE401", "Kỹ nghệ phần mềm", "Quy trình phát triển phần mềm, UML, design patterns.", "giangvien2"),
        new("AI501", "Trí tuệ nhân tạo", "Machine Learning, Neural Networks, Computer Vision.", "giangvien3"),
        new("CN601", "Mạng máy tính", "TCP/IP, HTTP, DNS, bảo mật mạng.", "giangvien3"),
        new("OS701", "Hệ điều hành", "Process management, memory management, file systems.", "giangvien1"),
        new("JAVA801", "Lập trình Java", "OOP, Collections, Multi-threading, Spring Framework.", "giangvien2"),
        new("PY901", "Lập trình Python", "Data Science, Web Development, Automation.", "giangvien3"),
        new("MOBILE1001", "Lập trình Mobile", "Android, iOS, React Native, Flutter.", "giangvien1"),
        new("SEC1101", "An ninh mạng", "Cryptography, Ethical Hacking, Security Protocols.", "giangvien2"),
        new("CLOUD1201", "Điện toán đám mây", "AWS, Azure, Docker, Kubernetes.", "giangvien3"),
        new("BIGDATA1301", "Big Data", "Hadoop, Spark, NoSQL databases.", "giangvien1"),
        new("IOT1401", "Internet of Things", "Embedded systems, Sensors, IoT protocols.", "giangvien2"),
        new("BLOCKCHAIN1501", "Blockchain", "Cryptocurrency, Smart Contracts, DApps.", "giangvien3"),
        new("GAMEDEV1601", "Phát triển game", "Unity, Unreal Engine, Game Design.", "giangvien1"),
        new("UXUI1701", "Thiết kế UX/UI", "User Research, Wireframing, Prototyping.", "giangvien2"),
        new("DEVOPS1801", "DevOps", "CI/CD, Infrastructure as Code, Monitoring.", "giangvien3"),
        new("MICROSERVICES1901", "Kiến trúc Microservices", "Service Mesh, API Gateway, Event Sourcing.", "giangvien1"),
        new("MACHINELEARNING2001", "Machine Learning nâng cao", "Deep Learning, NLP, Computer Vision.", "giangvien2"),
    ];

    private static string[] GetExamTitles() =>
    [
        "Thi giữa kỳ Web - Sinh đề theo số câu",
        "Ôn tập Web - Sinh đề theo tổng điểm",
        "Thi cuối kỳ Cơ sở dữ liệu",
        "Bài tập Cấu trúc dữ liệu",
        "Kiểm tra Kỹ nghệ phần mềm",
        "Thi thực hành Trí tuệ nhân tạo",
        "Bài tập Mạng máy tính",
        "Thi giữa kỳ Hệ điều hành",
        "Kiểm tra Java nâng cao",
        "Bài tập Python",
        "Thi cuối kỳ Mobile Development",
        "Kiểm tra An ninh mạng",
        "Bài tập Cloud Computing",
        "Thi giữa kỳ Big Data",
        "Kiểm tra IoT",
        "Bài tập Blockchain",
        "Thi cuối kỳ Game Development",
        "Kiểm tra UX/UI Design",
        "Bài tập DevOps",
        "Thi cuối kỳ Microservices",
    ];

    private static string BuildAttemptKey(int examSessionId, int studentUserId) =>
        $"{examSessionId}|{studentUserId}";

    private static Question CreateMultipleChoiceQuestion(
        int subjectId,
        string content,
        int points,
        int correctIndex,
        DateTime createdAt,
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
            CreatedAt = createdAt,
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
        DateTime createdAt,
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
            CreatedAt = createdAt,
        };
    }

    private sealed record UserSeed(string Username, string FullName, string Email, string Role, string Password);
    private sealed record SubjectSeed(string Code, string Name, string Description, string ManagerUsername);
}
