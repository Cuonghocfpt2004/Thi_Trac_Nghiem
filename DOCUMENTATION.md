# Tài Liệu Hướng Dẫn Chi Tiết Dự Án Thi Trắc Nghiệm Online

## 1. Mục đích tài liệu

Tài liệu này được viết theo hướng bàn giao kỹ thuật chi tiết. Mục tiêu là:

- Giải thích rõ project đang làm gì.
- Chỉ ra cấu trúc code và vai trò của từng file/chùm file chính.
- Mô tả đầy đủ nghiệp vụ, dữ liệu, phân quyền, validation, bảo mật cơ bản.
- Hướng dẫn cách chạy, cách demo, cách test từng chức năng.
- Giúp người đọc không cần đoán nghĩa code và không cần lần tìm toàn bộ project từ đầu.

Tài liệu này ưu tiên **code và chức năng** hơn là mô tả học thuật chung chung.

---

## 2. Tổng quan bài toán

Project xây dựng một website thi trắc nghiệm trực tuyến với các yêu cầu chính:

- Thí sinh đăng nhập bằng tài khoản riêng.
- Thí sinh được làm bài thi online trong thời gian quy định.
- Đề thi được sinh ngẫu nhiên từ kho câu hỏi của môn học.
- Đề thi có thể sinh theo:
  - Số câu mục tiêu.
  - Tổng điểm mục tiêu.
- Hệ thống hỗ trợ 2 loại câu hỏi:
  - Trắc nghiệm nhiều lựa chọn.
  - Tự nhập đáp án ngắn.
- Admin và Teacher có thể quản lý:
  - Tài khoản.
  - Môn học.
  - Câu hỏi.
  - Kỳ thi.
- Hệ thống chấm điểm tự động sau khi nộp bài.

---

## 3. Công nghệ sử dụng

### 3.1. Nền tảng

- ASP.NET Core MVC
- .NET 10

### 3.2. Cơ sở dữ liệu

- SQL Server
- Entity Framework Core SQL Server

### 3.3. Giao diện

- Razor Views
- Bootstrap
- CSS tùy chỉnh trong `wwwroot/css/site.css`

### 3.4. Xác thực và bảo mật

- Cookie Authentication
- Role-based Authorization
- Auto validate anti-forgery token cho các form POST
- Password hashing bằng `PasswordHasher<AppUser>`

---

## 4. Cấu trúc thư mục

Thư mục chính:

```text
ThiTracNghiem.Web/
|-- Common/
|-- Controllers/
|-- Data/
|-- Entities/
|-- Models/
|-- Services/
|-- Views/
|-- wwwroot/
|-- Program.cs
|-- appsettings.json
```

Ý nghĩa từng nhóm:

- `Common/`
  - Chứa enum, constant, extension method và helper text.
- `Controllers/`
  - Xử lý request/response cho từng màn hình và nghiệp vụ.
- `Data/`
  - Chứa `ApplicationDbContext` và class seed database.
- `Entities/`
  - Các model dữ liệu map xuống database.
- `Models/`
  - Các ViewModel dùng cho form và dữ liệu hiển thị lên View.
- `Services/`
  - Chứa logic nghiệp vụ có thể tách riêng, hiện tại là sinh đề thi.
- `Views/`
  - Razor view cho giao diện.
- `wwwroot/`
  - CSS, JS, Bootstrap, jQuery.

---

## 5. Khởi động ứng dụng

File quan trọng nhất ở mức startup là:

- `ThiTracNghiem.Web/Program.cs`

### 5.1. Việc Program.cs đang làm

1. Đăng ký MVC:
   - `AddControllersWithViews(...)`

2. Bật anti-forgery token tự động cho mọi form POST:
   - `AutoValidateAntiforgeryTokenAttribute`

3. Cấu hình `ApplicationDbContext`:
   - `UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))`

4. Đăng ký `PasswordHasher<AppUser>`:
   - Dùng để hash và verify mật khẩu.

5. Đăng ký `IExamGenerationService`:
   - Dùng để sinh bộ câu hỏi cho mỗi lần thi.

6. Cấu hình cookie authentication:
   - Login path: `/Account/Login`
   - Access denied path: `/Account/Login`
   - Cookie name: `ThiTracNghiem.Auth`
   - Thời gian hết hạn: 8 giờ

7. Khởi tạo database và seed dữ liệu:
   - Gọi `DatabaseInitializer.InitializeAsync(...)`

8. Cấu hình middleware pipeline:
   - `UseExceptionHandler`
   - `UseHsts`
   - `UseHttpsRedirection`
   - `UseRouting`
   - `UseAuthentication`
   - `UseAuthorization`
   - `MapStaticAssets`
   - `MapControllerRoute`

### 5.2. Route mặc định

Ứng dụng dùng route MVC mặc định:

```text
{controller=Home}/{action=Index}/{id?}
```

Có nghĩa là:

- Trang đầu mở ra là `HomeController.Index()`
- Các URL có dạng:
  - `/Home/Index`
  - `/Account/Login`
  - `/Dashboard/Index`
  - `/Subjects/Index`

---

## 6. Cấu hình cơ sở dữ liệu

File:

- `ThiTracNghiem.Web/appsettings.json`

Connection string mặc định đang hướng đến SQL Server LocalDB.

Nếu muốn đổi sang SQL Server khác thì sửa `DefaultConnection`.

Project hiện tại sử dụng:

- `EnsureCreatedAsync()`

Điều này có nghĩa:

- Database sẽ tự tạo nếu chưa tồn tại.
- Không dùng migration trong luồng chạy hiện tại.

Lưu ý:

- Cách này phù hợp bài tập lớn và demo nhanh.
- Nếu muốn triển khai chuẩn production thì nên đổi sang EF Core Migration.

---

## 7. Các thành phần dữ liệu chính trong project

Dưới đây là các entity map xuống database.

### 7.1. AppUser

File:

- `Entities/AppUser.cs`

Mục đích:

- Lưu thông tin tài khoản đăng nhập.
- Dùng cho cả Admin, Teacher và Student.

Thuộc tính:

- `Id`: khóa chính.
- `Username`: tên đăng nhập, unique.
- `FullName`: họ tên đầy đủ.
- `Email`: email.
- `PasswordHash`: mật khẩu đã hash.
- `Role`: vai trò.
- `IsActive`: khóa/mở tài khoản.
- `CreatedAt`: ngày tạo.

Quan hệ:

- `ManagedSubjects`: danh sách môn học mà user phụ trách.
- `CreatedSessions`: danh sách kỳ thi do user tạo.
- `Attempts`: danh sách lần thi của học sinh.

### 7.2. Subject

File:

- `Entities/Subject.cs`

Mục đích:

- Đại diện cho môn học.
- Là đơn vị để gom câu hỏi và kỳ thi.

Thuộc tính:

- `Id`
- `Code`: mã môn, unique.
- `Name`: tên môn.
- `Description`: mô tả môn học.
- `IsActive`: trạng thái môn học.
- `ManagerUserId`: giáo viên phụ trách.
- `CreatedAt`

Quan hệ:

- `ManagerUser`
- `Questions`
- `ExamSessions`

### 7.3. Question

File:

- `Entities/Question.cs`

Mục đích:

- Lưu câu hỏi trong ngân hàng câu hỏi.

Thuộc tính:

- `Id`
- `SubjectId`
- `Content`: nội dung câu hỏi.
- `Type`: loại câu hỏi.
- `Points`: số điểm của câu.
- `CorrectTextAnswer`: đáp án đúng nếu là câu tự nhập.
- `Explanation`: giải thích.
- `IsActive`
- `CreatedAt`

Quan hệ:

- `Subject`
- `Options`

### 7.4. QuestionOption

File:

- `Entities/QuestionOption.cs`

Mục đích:

- Lưu đáp án của câu trắc nghiệm.

Thuộc tính:

- `Id`
- `QuestionId`
- `Content`
- `IsCorrect`
- `DisplayOrder`

### 7.5. ExamSession

File:

- `Entities/ExamSession.cs`

Mục đích:

- Đại diện cho một kỳ thi cụ thể.

Thuộc tính:

- `Id`
- `SubjectId`
- `Title`
- `Description`
- `DurationMinutes`
- `StartsAt`
- `EndsAt`
- `AssemblyMode`
- `TargetQuestionCount`
- `TargetScore`
- `IsPublished`
- `RandomizeOptions`
- `CreatedByUserId`
- `CreatedAt`

Quan hệ:

- `Subject`
- `CreatedByUser`
- `Attempts`

### 7.6. ExamAttempt

File:

- `Entities/ExamAttempt.cs`

Mục đích:

- Lưu một lần thi của một thí sinh trong một kỳ thi.

Thuộc tính:

- `Id`
- `ExamSessionId`
- `StudentUserId`
- `Status`
- `StartedAt`
- `DueAt`
- `SubmittedAt`
- `TotalPossibleScore`
- `AutoScoredPoints`
- `FinalScore`

Quan hệ:

- `ExamSession`
- `StudentUser`
- `Questions`

Lưu ý quan trọng:

- Một học sinh chỉ có 1 attempt cho 1 kỳ thi.
- Điều này được ràng buộc bằng unique index trong `ApplicationDbContext`.

### 7.7. ExamAttemptQuestion

File:

- `Entities/ExamAttemptQuestion.cs`

Mục đích:

- Lưu snapshot câu hỏi trong từng lần thi.

Đây là điểm rất quan trọng của hệ thống:

- Khi học sinh bắt đầu thi, câu hỏi được copy vào attempt.
- Nếu sau đó giáo viên sửa ngân hàng câu hỏi gốc thì kết quả bài thi cũ vẫn không bị ảnh hưởng.

Thuộc tính:

- `Id`
- `ExamAttemptId`
- `OriginalQuestionId`
- `DisplayOrder`
- `Prompt`
- `Type`
- `Points`
- `Explanation`
- `OptionsJson`
- `CorrectOptionIndex`
- `CorrectTextAnswer`
- `SelectedOptionIndex`
- `AnswerText`
- `IsCorrect`
- `AwardedPoints`

---

## 8. Ràng buộc dữ liệu trong ApplicationDbContext

File:

- `Data/ApplicationDbContext.cs`

Những điểm quan trọng:

### 8.1. AppUser

- `Username` là unique.
- Giới hạn độ dài:
  - `Username`: 50
  - `FullName`: 150
  - `Email`: 150
  - `Role`: 20
  - `PasswordHash`: 500

### 8.2. Subject

- `Code` là unique.
- `Code` tối đa 20 ký tự.
- `Name` tối đa 150 ký tự.
- Quan hệ `ManagerUser` dùng `DeleteBehavior.Restrict`.

### 8.3. Question

- `Content`: tối đa 2000.
- `Explanation`: tối đa 2000.
- `CorrectTextAnswer`: tối đa 500.
- Nếu xóa Subject thì Question bị xóa theo.

### 8.4. QuestionOption

- `Content`: tối đa 500.
- Nếu xóa Question thì Option bị xóa theo.

### 8.5. ExamSession

- `Title`: tối đa 150.
- `Description`: tối đa 1000.
- Nếu xóa Subject thì Session bị xóa theo.
- Không cho xóa user tạo session nếu session vẫn còn tham chiếu.

### 8.6. ExamAttempt

- Unique index trên:
  - `(ExamSessionId, StudentUserId)`
- `Status` tối đa 20 ký tự.
- Nếu xóa Session thì Attempt bị xóa theo.
- Không cho xóa Student nếu vẫn còn Attempt tham chiếu.

### 8.7. ExamAttemptQuestion

- `Prompt`: tối đa 4000.
- `OptionsJson`: tối đa 4000.
- `CorrectTextAnswer`: tối đa 500.
- `AnswerText`: tối đa 1000.
- Nếu xóa Attempt thì các AttemptQuestion bị xóa theo.

---

## 9. Common layer: enum, constant, helper

Thư mục:

- `Common/`

### 9.1. RoleNames

File:

- `Common/RoleNames.cs`

Dùng để lưu 3 role cố định:

- `Admin`
- `Teacher`
- `Student`

### 9.2. QuestionType

File:

- `Common/QuestionType.cs`

Giá trị:

- `MultipleChoice = 1`
- `ShortAnswer = 2`

### 9.3. ExamAssemblyMode

File:

- `Common/ExamAssemblyMode.cs`

Giá trị:

- `QuestionCount = 1`
- `TotalScore = 2`

### 9.4. AttemptStatus

File:

- `Common/AttemptStatus.cs`

Giá trị:

- `InProgress`
- `Submitted`
- `Expired`

### 9.5. ClaimsPrincipalExtensions

File:

- `Common/ClaimsPrincipalExtensions.cs`

Hàm hỗ trợ:

- `GetUserId()`
- `GetFullName()`

Mục đích:

- Đọc thông tin user đang đăng nhập từ `ClaimsPrincipal`.

### 9.6. UiText

File:

- `Common/UiText.cs`

Mục đích:

- Chuyển enum và status thành text hiển thị lên giao diện.

Ví dụ:

- `QuestionCount` -> `Theo số câu`
- `TotalScore` -> `Theo tổng điểm`
- `InProgress` -> `Đang làm bài`

---

## 10. ViewModel layer

ViewModel dùng để:

- Nhận dữ liệu từ form.
- Hiển thị dữ liệu ra View.
- Validation nghiệp vụ và validation giao diện.

### 10.1. LoginViewModel

File:

- `Models/Account/LoginViewModel.cs`

Chứa:

- `Username`
- `Password`
- `ReturnUrl`

Validation:

- Bắt buộc nhập username.
- Bắt buộc nhập password.

### 10.2. UserFormViewModel

File:

- `Models/Users/UserFormViewModel.cs`

Dùng cho:

- Tạo tài khoản.
- Sửa tài khoản.

Chứa:

- `Username`
- `FullName`
- `Email`
- `Role`
- `Password`
- `IsActive`

### 10.3. SubjectFormViewModel

File:

- `Models/Subjects/SubjectFormViewModel.cs`

Chứa:

- `Code`
- `Name`
- `Description`
- `IsActive`
- `ManagerUserId`

### 10.4. QuestionFormViewModel

File:

- `Models/Questions/QuestionFormViewModel.cs`

Đây là ViewModel quan trọng vì có validation nghiệp vụ trong `IValidatableObject`.

Trường dữ liệu:

- `SubjectId`
- `Content`
- `Type`
- `Points`
- `CorrectTextAnswer`
- `Explanation`
- `IsActive`
- `CorrectOptionIndex`
- `Options`

Validation nghiệp vụ:

- Nếu là `MultipleChoice`
  - Phải có `CorrectOptionIndex`
  - 4 đáp án không được để trống
- Nếu là `ShortAnswer`
  - `CorrectTextAnswer` không được để trống

### 10.5. ExamSessionFormViewModel

File:

- `Models/ExamSessions/ExamSessionFormViewModel.cs`

Chứa:

- `SubjectId`
- `Title`
- `Description`
- `DurationMinutes`
- `StartsAt`
- `EndsAt`
- `AssemblyMode`
- `TargetQuestionCount`
- `TargetScore`
- `IsPublished`
- `RandomizeOptions`

Validation nghiệp vụ:

- `EndsAt` phải sau `StartsAt`
- Nếu sinh theo số câu thì `TargetQuestionCount` phải hợp lệ
- Nếu sinh theo tổng điểm thì `TargetScore` phải hợp lệ

### 10.6. TakeExamViewModel và related models

Files:

- `Models/Exams/TakeExamViewModel.cs`
- `Models/Exams/TakeExamSubmissionViewModel.cs`
- `Models/Exams/ExamResultViewModel.cs`
- `Models/Exams/ExamQuestionResultViewModel.cs`

Mục đích:

- Dùng cho trang làm bài.
- Dùng cho submit bài thi.
- Dùng cho trang kết quả.

---

## 11. Controllers và chức năng chi tiết

### 11.1. AccountController

File:

- `Controllers/AccountController.cs`

Action:

- `Login(GET)`
  - Nếu đã đăng nhập thì chuyển sang Dashboard.
  - Nếu chưa đăng nhập thì hiện form login.

- `Login(POST)`
  - Kiểm tra ModelState.
  - Tìm user theo username đã normalize.
  - Kiểm tra `IsActive`.
  - Verify password hash.
  - Tạo claim:
    - `NameIdentifier`
    - `Name`
    - `GivenName`
    - `Role`
  - Sign in bằng cookie authentication.
  - Nếu có `ReturnUrl` hợp lệ thì redirect về đó.
  - Nếu không thì vào Dashboard.

- `Logout(POST)`
  - Sign out cookie.
  - Về trang chủ.

### 11.2. DashboardController

File:

- `Controllers/DashboardController.cs`

Mục đích:

- Hiển thị dashboard khác nhau theo vai trò.

Nếu role là `Admin`:

- Đếm tổng số:
  - Môn học
  - Câu hỏi
  - Kỳ thi
  - Tài khoản
  - Học sinh
- Lấy danh sách môn học và kỳ thi gần đây.

Nếu role là `Teacher`:

- Chỉ thấy môn học mình phụ trách.
- Chỉ thấy câu hỏi/kỳ thi thuộc môn đó.

Nếu role là `Student`:

- Lấy danh sách kỳ thi đang mở.
- Lấy lịch sử bài thi gần đây.

### 11.3. UsersController

File:

- `Controllers/UsersController.cs`

Quyền:

- Chỉ `Admin`.

Action:

- `Index`
  - Có filter theo `role`
  - Có filter theo `isActive`
  - Có paging

- `Create(GET)`
  - Hiện form tạo user

- `Create(POST)`
  - Bắt buộc nhập password
  - Không cho trùng username
  - Hash password trước khi lưu

- `Edit(GET)`
  - Load user cần sửa

- `Edit(POST)`
  - Không cho trùng username
  - Nếu nhập password mới thì hash lại

Lưu ý:

- Controller này hiện tại **không có xóa user**.
- Điều này không phải lỗi, nhưng cần viết đúng trong báo cáo, không được mô tả là đã có delete nếu project chưa làm.

### 11.4. SubjectsController

File:

- `Controllers/SubjectsController.cs`

Quyền:

- `Admin`, `Teacher`

Logic quyền:

- `Admin` thấy tất cả môn học.
- `Teacher` chỉ thấy môn học có `ManagerUserId` là chính mình.

Action:

- `Index`
  - Có paging
  - Có include `ManagerUser`, `Questions`, `ExamSessions`

- `Create(GET)`
  - Admin được chọn giáo viên phụ trách
  - Teacher tạo môn thì tự động gán cho chính mình

- `Create(POST)`
  - Check trùng `Code`
  - Set `CreatedAt`

- `Edit(GET)/(POST)`
  - Kiểm tra quyền trên môn học
  - Admin mới được đổi giáo viên phụ trách

- `Details`
  - Hiện chi tiết môn học
  - Hiện danh sách câu hỏi
  - Hiện danh sách kỳ thi liên quan

### 11.5. QuestionsController

File:

- `Controllers/QuestionsController.cs`

Quyền:

- `Admin`, `Teacher`

Logic quyền:

- `Admin` thấy tất cả subject.
- `Teacher` chỉ thao tác trên subject mình phụ trách.

Action:

- `Index`
  - Lọc theo `subjectId`
  - Có paging
  - Load `Subject`, `Options`

- `Create(GET)/(POST)`
  - Validate theo `QuestionFormViewModel`
  - Kiểm tra user có được truy cập subject đó không
  - Nếu là `MultipleChoice` thì build `QuestionOption`

- `Edit(GET)/(POST)`
  - Load question và options
  - Kiểm tra quyền trên subject cũ và subject mới
  - Xóa options cũ, tạo options mới

Hàm quan trọng:

- `BuildOptions(model)`
  - Tạo 4 `QuestionOption` từ ViewModel

- `GetAccessibleSubjectIdsAsync()`
  - Xác định danh sách subject user có quyền thao tác

- `CanAccessSubjectAsync(subjectId)`
  - Check 1 subject cụ thể có nằm trong danh sách quyền không

### 11.6. ExamSessionsController

File:

- `Controllers/ExamSessionsController.cs`

Quyền:

- `Admin`, `Teacher`

Action:

- `Index`
  - Lọc theo `subjectId`
  - Có paging
  - Load `Subject`, `Attempts`

- `Create(GET)/(POST)`
  - Tạo kỳ thi
  - Set `CreatedByUserId`
  - Validate nghiệp vụ trước khi lưu

- `Edit(GET)/(POST)`
  - Sửa kỳ thi
  - Kiểm tra quyền trên subject

- `Details`
  - Hiện thông tin kỳ thi
  - Hiện lịch sử thi của sinh viên

Hàm nghiệp vụ quan trọng:

- `ValidateSessionTargetsAsync(model)`

Hàm này kiểm tra:

- Nếu sinh theo số câu
  - `TargetQuestionCount` không được lớn hơn tổng số câu đang active của môn
- Nếu sinh theo tổng điểm
  - `TargetScore` không được lớn hơn tổng điểm của kho câu hỏi active

### 11.7. ExamsController

File:

- `Controllers/ExamsController.cs`

Quyền:

- Chỉ `Student`

Action:

- `Start(POST)`
  - Kiểm tra user đăng nhập
  - Load session + subject + questions + options
  - Chỉ cho thi nếu:
    - Session tồn tại
    - Session đã publish
    - Đang trong khoảng thời gian cho phép
  - Nếu đã có attempt rồi:
    - Đang làm dở -> quay lại trang `Take`
    - Đã nộp -> sang `Result`
  - Nếu chưa có:
    - Gọi `ExamGenerationService`
    - Tạo `ExamAttempt`
    - Tạo `ExamAttemptQuestion`
    - Lưu DB

- `Take(GET)`
  - Chỉ cho xem attempt của chính mình
  - Nếu bài đã nộp -> redirect sang `Result`
  - Nếu hết giờ -> tự động finalize và redirect sang kết quả
  - Build `TakeExamViewModel`

- `Submit(POST)`
  - Chỉ cho nộp attempt của chính mình
  - Nếu đã nộp rồi -> sang `Result`
  - Gọi `FinalizeAttempt(...)`
  - Save DB

- `Result(GET)`
  - Hiện điểm, trạng thái, từng câu hỏi, đáp án, giải thích

Hàm quan trọng:

- `LoadOwnedAttemptAsync(attemptId)`
  - Chỉ load attempt của đúng user đang login

- `FinalizeAttempt(attempt, inputs)`
  - Ghi đáp án user
  - Chấm điểm
  - Đặt trạng thái `Submitted` hoặc `Expired`
  - Tính tổng điểm

- `Normalize(value)`
  - Chuẩn hóa đáp án tự nhập:
    - trim
    - upper
    - bỏ khoảng trắng

Vì vậy:

- Đáp án tự nhập không phân biệt hoa thường
- Đáp án tự nhập bỏ qua khoảng trắng đầu/cuối
- Và bỏ qua khoảng trắng bên trong khi so sánh

---

## 12. Service layer: sinh đề thi

File:

- `Services/ExamGenerationService.cs`

Interface:

- `IExamGenerationService`

Hàm chính:

- `BuildAttemptQuestions(ExamSession session, IReadOnlyList<Question> availableQuestions)`

### 12.1. Luồng tổng quát

1. Kiểm tra kho câu hỏi có rỗng không.
2. Trộn thứ tự câu hỏi.
3. Chọn câu hỏi theo `AssemblyMode`.
4. Chuyển từng `Question` thành `ExamAttemptQuestion`.
5. Nếu session bật `RandomizeOptions` thì đảo thứ tự đáp án.

### 12.2. Sinh đề theo số câu

Hàm:

- `BuildByQuestionCount(...)`

Điều kiện:

- `TargetQuestionCount > 0`
- Kho câu hỏi phải đủ số lượng

Kết quả:

- Lấy `target` câu đầu tiên sau khi đã shuffle

### 12.3. Sinh đề theo tổng điểm

Hàm:

- `BuildByTotalScore(...)`

Cơ chế:

- Dùng dictionary để theo dõi các tổng điểm có thể tạo ra.
- Cố gắng tìm tổ hợp bằng đúng `TargetScore`.
- Nếu không có exact match:
  - Lấy tổng điểm gần nhất nhỏ hơn target.
  - Nếu vẫn không có thì lấy tổng điểm gần nhất lớn hơn target.

Ý nghĩa:

- Hệ thống cố gắng sinh đề hợp lý ngay cả khi kho câu hỏi không tạo được tổng điểm chính xác 100%.

### 12.4. Snapshot đáp án

Hàm:

- `CreateAttemptQuestion(...)`

Nếu là `MultipleChoice`:

- Tạo list option snapshot.
- Có thể shuffle.
- Lưu `OptionsJson`.
- Lưu `CorrectOptionIndex`.

Nếu là `ShortAnswer`:

- Lưu `CorrectTextAnswer`.

Điều này giúp:

- Đề thi sau khi tạo là độc lập với ngân hàng câu hỏi gốc.

---

## 13. DatabaseInitializer và dữ liệu mẫu

File:

- `Data/DatabaseInitializer.cs`

Mục đích:

- Khởi tạo dữ liệu demo ngay khi app chạy lần đầu.

### 13.1. Các bước seed

1. `EnsureUsersAsync`
2. `EnsureSubjectsAsync`
3. `EnsureQuestionsAsync`
4. `EnsureExamSessionsAsync`
5. `EnsureExamAttemptsAsync`
6. `EnsureExamAttemptQuestionsAsync`

### 13.2. Tài khoản demo

Tài liệu và giao diện phải dùng đúng các tài khoản seed sau:

- `admin / Admin@123`
- `giangvien1 / Teacher@123`
- `giangvien2 / Teacher@123`
- `giangvien3 / Teacher@123`
- `thisinh1 / Student@123`
- `thisinh2 / Student@123`

Ngoài ra seed còn tạo thêm nhiều tài khoản học sinh để demo danh sách, lịch sử và dữ liệu phong phú.

### 13.3. Dữ liệu môn học

Project seed nhiều môn học khác nhau, trong đó có:

- `WEB101`
- `DB201`
- Và nhiều môn khác để tạo bộ dữ liệu phong phú cho demo.

### 13.4. Dữ liệu câu hỏi

- `WEB101` và `DB201` có bộ câu hỏi demo chi tiết hơn.
- Các môn khác có bộ câu hỏi generic để hệ thống có dữ liệu tạo kỳ thi.

### 13.5. Dữ liệu kỳ thi

Seed tạo nhiều kỳ thi:

- Có kỳ thi sinh theo số câu.
- Có kỳ thi sinh theo tổng điểm.
- Đã publish sẵn.

### 13.6. Dữ liệu lịch sử bài thi

Seed tạo thêm attempt và attempt question để:

- Dashboard của sinh viên không bị trống.
- Màn hình kết quả có dữ liệu demo.
- Danh sách lượt thi trong chi tiết kỳ thi có dữ liệu để trình bày.

---

## 14. Giao diện và Views

### 14.1. Layout tổng

File:

- `Views/Shared/_Layout.cshtml`

Chứa:

- Header
- Menu theo role
- Footer
- Thông báo `TempData["SuccessMessage"]`
- Thông báo `TempData["ErrorMessage"]`

### 14.2. CSS tổng

File:

- `wwwroot/css/site.css`

Mục đích:

- Định nghĩa bộ màu.
- Định dạng card, button, table, form, hero section.
- Responsive cho desktop/mobile.

### 14.3. Các view quan trọng

- `Views/Home/Index.cshtml`
  - Trang chủ
- `Views/Account/Login.cshtml`
  - Đăng nhập
- `Views/Dashboard/Index.cshtml`
  - Dashboard theo role
- `Views/Subjects/*`
  - Danh sách, chi tiết, form môn học
- `Views/Questions/*`
  - Danh sách, form câu hỏi
- `Views/ExamSessions/*`
  - Danh sách, chi tiết, form kỳ thi
- `Views/Exams/Take.cshtml`
  - Làm bài thi
- `Views/Exams/Result.cshtml`
  - Kết quả bài thi

### 14.4. Validation client-side

Files:

- `Views/Shared/_ValidationScriptsPartial.cshtml`
- jQuery validation trong `wwwroot/lib`

Mục đích:

- Hiện lỗi ngay trên form trước khi submit.

---

## 15. Phân quyền và bảo mật

### 15.1. Phân quyền bằng Authorize

Đang sử dụng:

- `[Authorize]`
- `[Authorize(Roles = ...)]`
- `[AllowAnonymous]`

Phân quyền cụ thể:

- `UsersController`: Admin
- `SubjectsController`: Admin, Teacher
- `QuestionsController`: Admin, Teacher
- `ExamSessionsController`: Admin, Teacher
- `ExamsController`: Student
- `DashboardController`: mọi user đã đăng nhập
- `AccountController.Login`: anonymous

### 15.2. Bảo vệ form POST

Toàn bộ MVC đã bật:

- `AutoValidateAntiforgeryTokenAttribute`

Tác dụng:

- Mọi request POST từ form cần có anti-forgery token hợp lệ.

### 15.3. Mật khẩu

Không lưu mật khẩu plain text.

Đang sử dụng:

- `PasswordHasher<AppUser>`

### 15.4. Giới hạn truy cập dữ liệu

Không chỉ chặn bằng menu.

Controller còn lọc dữ liệu theo user:

- Teacher chỉ xem/sửa subject mình phụ trách.
- Student chỉ xem attempt của chính mình.

Điều này rất quan trọng trong bài tập lớn vì nếu chỉ ẩn menu mà không chặn đường dẫn thì vẫn là lỗi nghiệp vụ.

---

## 16. Luồng nghiệp vụ chi tiết

### 16.1. Luồng đăng nhập

1. User mở `/Account/Login`
2. Nhập username/password
3. Controller normalize username
4. Tìm user active trong DB
5. Verify password hash
6. Tạo claim và sign in bằng cookie
7. Redirect:
   - Nếu có `ReturnUrl` hợp lệ -> quay về trang trước đó
   - Nếu không -> Dashboard

### 16.2. Luồng tạo môn học

1. Admin/Teacher mở form tạo môn
2. Nhập mã môn, tên môn, mô tả
3. Submit form
4. Server check:
   - ModelState
   - Trùng `Code`
5. Lưu DB
6. Quay về danh sách

### 16.3. Luồng tạo câu hỏi

1. Admin/Teacher chọn môn học
2. Chọn loại câu hỏi:
   - Trắc nghiệm
   - Tự nhập
3. Nhập nội dung, điểm, giải thích
4. Nếu trắc nghiệm:
   - Nhập 4 lựa chọn
   - Chọn đáp án đúng
5. Nếu tự nhập:
   - Nhập đáp án đúng
6. Submit
7. Controller build entity và lưu DB

### 16.4. Luồng tạo kỳ thi

1. Chọn môn thi
2. Nhập tên kỳ thi, mô tả
3. Chọn thời lượng, bắt đầu, kết thúc
4. Chọn cách sinh đề:
   - Theo số câu
   - Theo tổng điểm
5. Nhập target tương ứng
6. Chọn publish hay không
7. Chọn có đảo đáp án hay không
8. Submit
9. Controller validate nghiệp vụ và lưu DB

### 16.5. Luồng học sinh bắt đầu thi

1. Student vào Dashboard
2. Chọn kỳ thi đang mở
3. POST `Start`
4. Hệ thống check:
   - Session tồn tại
   - Session đã publish
   - Trong khung thời gian
   - Học sinh đã thi chưa
5. Nếu chưa thi:
   - Gọi `ExamGenerationService`
   - Tạo Attempt
   - Tạo AttemptQuestion
6. Redirect sang trang `Take`

### 16.6. Luồng làm bài và nộp bài

1. Trang `Take` hiện:
   - Tên kỳ thi
   - Môn học
   - Đồng hồ đếm ngược
   - Danh sách câu hỏi
2. Học sinh chọn đáp án/nhập đáp án
3. Submit form
4. `FinalizeAttempt(...)`:
   - Ghi câu trả lời
   - So sánh đáp án
   - Tính điểm từng câu
   - Tính tổng điểm
   - Đặt status
5. Chuyển sang trang `Result`

### 16.7. Luồng hết giờ

1. Học sinh mở trang `Take`
2. Nếu `DateTime.Now > DueAt`
3. Hệ thống tự động gọi `FinalizeAttempt(...)`
4. Save DB
5. Báo lỗi "đã tự động nộp vì hết giờ"
6. Chuyển sang `Result`

---

## 17. Cách test từng vai trò

### 17.1. Test Admin

Đăng nhập bằng:

- `admin / Admin@123`

Cần test:

1. Vào Dashboard
2. Xem danh sách tài khoản
3. Tạo user mới
4. Sửa user
5. Xem danh sách môn học
6. Tạo môn học mới
7. Tạo câu hỏi
8. Tạo kỳ thi
9. Xem chi tiết kỳ thi và lịch sử thi

### 17.2. Test Teacher

Đăng nhập bằng:

- `giangvien1 / Teacher@123`

Cần test:

1. Dashboard chỉ hiện dữ liệu môn mình phụ trách
2. Không thấy menu quản lý user
3. Vào `Subjects`
4. Tạo/sửa môn học
5. Vào `Questions`
6. Tạo/sửa câu hỏi
7. Vào `ExamSessions`
8. Tạo/sửa kỳ thi
9. Xác nhận không sửa được môn của teacher khác

### 17.3. Test Student

Đăng nhập bằng:

- `thisinh1 / Student@123`

Cần test:

1. Dashboard hiện kỳ thi đang mở
2. Bấm "Bắt đầu thi"
3. Làm bài trắc nghiệm
4. Làm bài tự nhập
5. Nộp bài
6. Xem kết quả chi tiết
7. Thử vào lại kỳ thi đã làm -> phải về trang kết quả, không tạo attempt mới

---

## 18. Danh sách file quan trọng nên đọc nếu cần hiểu sâu hơn

Nếu cần đọc code theo thứ tự hợp lý, nên đọc:

1. `Program.cs`
2. `Data/ApplicationDbContext.cs`
3. `Data/DatabaseInitializer.cs`
4. `Common/*`
5. `Entities/*`
6. `Services/ExamGenerationService.cs`
7. `Controllers/AccountController.cs`
8. `Controllers/DashboardController.cs`
9. `Controllers/SubjectsController.cs`
10. `Controllers/QuestionsController.cs`
11. `Controllers/ExamSessionsController.cs`
12. `Controllers/ExamsController.cs`
13. `Views/Shared/_Layout.cshtml`
14. `wwwroot/css/site.css`

Thứ tự này giúp hiểu:

- App khởi động thế nào
- Dữ liệu map ra sao
- Người dùng đăng nhập như thế nào
- Kỳ thi được tạo và thi ra sao

---

## 19. Cách chạy project từ đầu

### 19.1. Yêu cầu môi trường

Cần có:

- .NET SDK 10
- SQL Server LocalDB hoặc SQL Server thông thường

### 19.2. Lệnh chạy

```powershell
dotnet restore .\ThiTracNghiem.Web\ThiTracNghiem.Web.csproj
dotnet build .\ThiTracNghiem.Web\ThiTracNghiem.Web.csproj
dotnet run --project .\ThiTracNghiem.Web\ThiTracNghiem.Web.csproj
```

### 19.3. Điều gì xảy ra ở lần chạy đầu

- App kết nối DB
- Nếu DB chưa tồn tại thì tạo mới
- Seed dữ liệu demo
- Có sẵn tài khoản để login demo

---

## 20. Các điểm mạnh kỹ thuật của project

Những điểm này nên đưa vào báo cáo hoặc phần thuyết trình:

- Phân quyền rõ theo role.
- Teacher chỉ thao tác trong phạm vi môn học được giao.
- Student chỉ xem được bài thi của chính mình.
- Dùng anti-forgery token cho POST.
- Password được hash.
- Đề thi được snapshot vào attempt.
- Có auto-submit khi hết giờ.
- Có 2 cơ chế sinh đề:
  - Theo số câu.
  - Theo tổng điểm.
- Validation có cả client-side và server-side.
- Giao diện có responsive cơ bản.

---

## 21. Giới hạn hiện tại của project

Để viết báo cáo trung thực, cần nói rõ các giới hạn sau:

- Chưa dùng EF Core Migration trong luồng chạy mặc định, đang dùng `EnsureCreated`.
- Chưa có chức năng xóa user/subject/question/session trên giao diện.
- Chưa có upload file/import Excel/PDF câu hỏi.
- Chưa có dashboard thống kê nâng cao bằng biểu đồ.
- Chưa có logging nghiệp vụ riêng.

Những mục này không làm project sai đề bài, nhưng nên biết để trình bày đúng.

---

## 22. Checklist đối chiếu nhanh với bài tập lớn

- [x] Dùng ASP.NET
- [x] Dùng SQL Server
- [x] Có web thi trực tuyến
- [x] Có đăng nhập tài khoản
- [x] Có phân quyền role
- [x] Có quản lý môn học
- [x] Có quản lý kho câu hỏi
- [x] Có tạo kỳ thi
- [x] Có sinh đề ngẫu nhiên
- [x] Có sinh theo số câu
- [x] Có sinh theo tổng điểm
- [x] Có câu hỏi trắc nghiệm
- [x] Có câu hỏi tự nhập đáp án
- [x] Có chấm điểm tự động
- [x] Có validation client/server
- [x] Có bảo mật cơ bản
- [x] Có dữ liệu demo để thuyết trình

---

## 23. Kết luận

Project hiện tại đã có đầy đủ khung chức năng và kỹ thuật để được xem là một bài tập lớn hoàn chỉnh ở mức độ nghiệp vụ chính.

Giá trị lớn nhất của source code này nằm ở:

- Cấu trúc MVC rõ ràng
- Phân quyền đúng vai trò
- Sinh đề và snapshot câu hỏi hợp lý
- Tự động chấm điểm
- Tài liệu và dữ liệu demo đủ để trình bày

Nếu cần mở rộng thêm, nên ưu tiên:

1. Thêm xóa dữ liệu có xác nhận.
2. Thêm thống kê và báo cáo.
3. Chuyển sang migration.
4. Thêm audit log.
