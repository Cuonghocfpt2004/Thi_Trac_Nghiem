# HƯỚNG DẪN TRA CỨU CHỨC NĂNG THEO CODE

## 1. Mục đích của tài liệu

Tài liệu này dùng khi giảng viên hoặc người phản biện hỏi:

- Chức năng này được xây dựng ở đâu?
- Logic xử lý chính nằm ở file nào?
- Nếu cần mở nhanh phần code của chức năng thì mở theo thứ tự nào?
- Nếu không nhớ tên file thì tìm kiếm bằng từ khóa gì nhanh nhất?

Mục tiêu là giúp trả lời theo đúng luồng code thực tế của project `ThiTracNghiem.Web`.

---

## 2. Quy tắc tra cứu chung

Khi bị hỏi một chức năng bất kỳ, nên mở file theo thứ tự chuẩn sau:

1. `ThiTracNghiem.Web/Program.cs`
2. `ThiTracNghiem.Web/Controllers/...`
3. `ThiTracNghiem.Web/Models/...`
4. `ThiTracNghiem.Web/Services/...` nếu có xử lý nghiệp vụ riêng
5. `ThiTracNghiem.Web/Data/ApplicationDbContext.cs`
6. `ThiTracNghiem.Web/Entities/...`
7. `ThiTracNghiem.Web/Views/...`

Ý nghĩa của từng tầng:

- `Program.cs`: điểm vào ứng dụng, cấu hình route, DI, authentication, authorization.
- `Controllers`: nơi nhận request và điều phối luồng xử lý chức năng.
- `Models`: nơi khai báo dữ liệu đầu vào, view model và validation.
- `Services`: nơi chứa logic nghiệp vụ tách riêng khỏi controller.
- `ApplicationDbContext.cs`: nơi cấu hình bảng, khóa, quan hệ, unique index.
- `Entities`: nơi biểu diễn dữ liệu lõi của hệ thống.
- `Views`: giao diện người dùng nhìn thấy và nơi submit form.

---

## 3. Cách tìm nhanh bằng keyword

Nếu cần mở rất nhanh một chức năng trong VS Code search, ưu tiên tìm theo `Controller` và `Action`.

Ví dụ mẫu:

- Tìm keyword: "public async Task<IActionResult> Login" hoặc "public IActionResult Login" trong thư mục Controllers
- Tìm keyword: "Start(" hoặc "Take(" hoặc "Submit(" hoặc "Result(" trong thư mục Controllers
- Tìm keyword: "BuildAttemptQuestions" hoặc "BuildByQuestionCount" hoặc "BuildByTotalScore" trong thư mục Services
- Tìm keyword: "IValidatableObject" hoặc "ValidationResult" hoặc "ModelState" trong thư mục Models và Controllers
- Tìm keyword: "Authorize" hoặc "RoleNames" trong thư mục Controllers và Common

Quy tắc nhớ nhanh:

- Nếu là chức năng bấm nút hoặc submit form: tìm trong `Controllers`.
- Nếu là kiểm tra dữ liệu hợp lệ: tìm trong `Models/...ViewModel.cs` và `ModelState`.
- Nếu là logic sinh đề hoặc chấm điểm: tìm trong `Services` hoặc private method trong controller.
- Nếu là ràng buộc dữ liệu: tìm trong `ApplicationDbContext.cs`.
- Nếu là dữ liệu demo hoặc tài khoản mẫu: tìm trong `Data/DatabaseInitializer.cs`.

---

## 4. Bản đồ chức năng chi tiết

## 4.1. Khởi động ứng dụng và cấu hình toàn hệ thống

### Chức năng làm gì

- Khởi động web.
- Kết nối SQL Server.
- Đăng ký authentication cookie.
- Đăng ký authorization.
- Nạp dữ liệu seed ban đầu.
- Khai báo route mặc định.

### Mở file theo thứ tự

1. `ThiTracNghiem.Web/Program.cs`
2. `ThiTracNghiem.Web/Data/DatabaseInitializer.cs`
3. `ThiTracNghiem.Web/Data/ApplicationDbContext.cs`

### Từ khóa tìm nhanh

- Tìm keyword: "AddControllersWithViews" hoặc "AddDbContext" hoặc "AddAuthentication" hoặc "AddAuthorization" hoặc "MapControllerRoute" hoặc "DatabaseInitializer" trong file Program.cs

### Logic chính nằm ở đâu

- `Program.cs`: cấu hình toàn bộ pipeline.
- `DatabaseInitializer.InitializeAsync(...)`: seed dữ liệu ban đầu.
- `ApplicationDbContext`: định nghĩa bảng và quan hệ.

### Khi bị hỏi nên trả lời

“Điểm vào của toàn bộ hệ thống nằm ở `Program.cs`. Tại đây em cấu hình MVC, SQL Server, cookie authentication, authorization và route mặc định. Sau đó gọi `DatabaseInitializer.InitializeAsync(...)` để seed dữ liệu mẫu.”

---

## 4.2. Đăng nhập hệ thống

### Chức năng làm gì

- Hiển thị form đăng nhập.
- Kiểm tra username và password.
- Xác thực bằng `PasswordHasher`.
- Tạo cookie đăng nhập.
- Chuyển về dashboard sau khi login thành công.

### Mở file theo thứ tự

1. `ThiTracNghiem.Web/Views/Account/Login.cshtml`
2. `ThiTracNghiem.Web/Models/Account/LoginViewModel.cs`
3. `ThiTracNghiem.Web/Controllers/AccountController.cs`
4. `ThiTracNghiem.Web/Data/ApplicationDbContext.cs`
5. `ThiTracNghiem.Web/Entities/AppUser.cs`

### Từ khóa tìm nhanh

- Tìm keyword: "class AccountController" hoặc "Login(" hoặc "Logout(" trong thư mục Controllers
- Tìm keyword: "SignInAsync" hoặc "VerifyHashedPassword" hoặc "ReturnUrl" trong file AccountController.cs

### Logic chính nằm ở đâu

- `AccountController.Login(GET)`: mở form đăng nhập.
- `AccountController.Login(POST)`: xử lý đăng nhập.
- `AccountController.Logout()`: đăng xuất.

### Luồng xử lý nên nhớ

1. Người dùng mở `/Account/Login`.
2. Form bind vào `LoginViewModel`.
3. `AccountController.Login(POST)` kiểm tra `ModelState`.
4. Tìm user đang active theo username trong bảng `Users`.
5. Dùng `IPasswordHasher<AppUser>` để xác thực mật khẩu.
6. Nếu đúng thì tạo `ClaimsIdentity`, `ClaimsPrincipal`.
7. Gọi `HttpContext.SignInAsync(...)` để tạo cookie.
8. Nếu có `ReturnUrl` hợp lệ thì quay về trang cũ, nếu không vào `Dashboard`.

### Nếu bị hỏi “phần phân quyền khi đăng nhập nằm ở đâu”

Trả lời:

- Gán role vào claim nằm trong `AccountController` tại danh sách `ClaimTypes.Role`.
- Phần chặn truy cập theo role nằm ở các attribute `[Authorize(...)]` trên từng controller.

---

## 4.3. Đăng xuất

### Mở file theo thứ tự

1. `ThiTracNghiem.Web/Views/Shared/_Layout.cshtml`
2. `ThiTracNghiem.Web/Controllers/AccountController.cs`

### Từ khóa tìm nhanh

- Tìm keyword: "Logout(" trong thư mục Controllers và Views

### Logic chính

- `AccountController.Logout()`: gọi `HttpContext.SignOutAsync(...)` rồi quay về `Home/Index`.

---

## 4.4. Phân quyền người dùng

### Chức năng làm gì

- Admin quản lý toàn bộ.
- Teacher quản lý môn học, câu hỏi, kỳ thi trong phạm vi môn được giao.
- Student chỉ được xem dashboard sinh viên và làm bài thi.

### Mở file theo thứ tự

1. `ThiTracNghiem.Web/Common/RoleNames.cs`
2. `ThiTracNghiem.Web/Controllers/UsersController.cs`
3. `ThiTracNghiem.Web/Controllers/SubjectsController.cs`
4. `ThiTracNghiem.Web/Controllers/QuestionsController.cs`
5. `ThiTracNghiem.Web/Controllers/ExamSessionsController.cs`
6. `ThiTracNghiem.Web/Controllers/ExamsController.cs`
7. `ThiTracNghiem.Web/Common/ClaimsPrincipalExtensions.cs`

### Từ khóa tìm nhanh

- Tìm keyword: "Authorize" hoặc "RoleNames" hoặc "GetUserId" hoặc "GetFullName" trong toàn bộ project

### Logic chính nằm ở đâu

- `RoleNames.cs`: khai báo các role chuẩn.
- `[Authorize]`, `[Authorize(Roles = ...)]`: chặn quyền truy cập tại controller.
- `ClaimsPrincipalExtensions.cs`: lấy `UserId`, `FullName` từ claim.
- Các hàm như `GetAccessibleSubjectIdsAsync`, `CanAccessSubjectAsync`, `GetManagedSubjectQuery`: chặn dữ liệu theo phạm vi quản lý.

### Cách giải thích ngắn gọn

“Phân quyền của hệ thống làm ở 2 lớp. Lớp thứ nhất là chặn route bằng `[Authorize]`. Lớp thứ hai là chặn dữ liệu trong query, ví dụ teacher chỉ lấy được subject mà mình phụ trách.”

---

## 4.5. Dashboard theo từng vai trò

### Chức năng làm gì

- Admin xem thống kê tổng thể.
- Teacher xem môn học và kỳ thi mình quản lý.
- Student xem các kỳ thi đang mở và các lần thi gần đây.

### Mở file theo thứ tự

1. `ThiTracNghiem.Web/Views/Dashboard/Index.cshtml`
2. `ThiTracNghiem.Web/Models/Dashboard/DashboardViewModel.cs`
3. `ThiTracNghiem.Web/Controllers/DashboardController.cs`

### Từ khóa tìm nhanh

- Tìm keyword: "class DashboardController" hoặc "Index(" trong file DashboardController.cs
- Tìm keyword: "AvailableSessions" hoặc "RecentAttempts" hoặc "ManagedSubjects" hoặc "ManagedSessions" trong toàn bộ project

### Logic chính nằm ở đâu

- `DashboardController.Index()`: tách nhánh theo role.
- Nếu role là Admin: đếm user, môn học, câu hỏi, kỳ thi.
- Nếu role là Teacher: lấy subject và session theo `ManagerUserId`.
- Nếu role là Student: lấy `ExamSessions` đang published và trong thời gian làm bài, đồng thời lấy `ExamAttempts` gần đây.

### Điểm hay bị hỏi

- “Vì sao student chỉ thấy kỳ thi đang diễn ra?”

Trả lời:

Trong `DashboardController`, query của sinh viên lọc theo:

- `x.IsPublished`
- `x.StartsAt <= now`
- `x.EndsAt >= now`

---

## 4.6. Quản lý tài khoản người dùng

### Chức năng làm gì

- Danh sách tài khoản.
- Lọc theo vai trò và trạng thái.
- Tạo tài khoản mới.
- Sửa tài khoản.
- Đổi mật khẩu khi sửa.

### Mở file theo thứ tự

1. `ThiTracNghiem.Web/Views/Users/Index.cshtml`
2. `ThiTracNghiem.Web/Views/Users/Form.cshtml`
3. `ThiTracNghiem.Web/Models/Users/UserFormViewModel.cs`
4. `ThiTracNghiem.Web/Controllers/UsersController.cs`
5. `ThiTracNghiem.Web/Entities/AppUser.cs`
6. `ThiTracNghiem.Web/Data/ApplicationDbContext.cs`

### Từ khóa tìm nhanh

- Tìm keyword: "class UsersController" hoặc "Create(" hoặc "Edit(" hoặc "Index(" trong file UsersController.cs
- Tìm keyword: "HashPassword" hoặc "AnyAsync" hoặc "RoleOptions" hoặc "StatusOptions" trong file UsersController.cs

### Logic chính nằm ở đâu

- `UsersController.Index(...)`: danh sách + lọc + phân trang.
- `UsersController.Create(GET/POST)`: tạo tài khoản.
- `UsersController.Edit(GET/POST)`: cập nhật tài khoản.
- `UserFormViewModel`: validation input cơ bản.

### Luồng xử lý cần nhớ

#### Danh sách tài khoản

1. `Index()` nhận `role`, `isActive`, `page`, `pageSize`.
2. Tạo query từ `dbContext.Users`.
3. Nếu có filter thì thêm `Where`.
4. Tính `totalItems`, `totalPages`.
5. `Skip/Take` để phân trang.
6. Gán `ViewBag` để render UI.

#### Tạo tài khoản

1. `Create(GET)` trả về form.
2. `Create(POST)` kiểm tra password bắt buộc.
3. Kiểm tra `ModelState`.
4. Kiểm tra username trùng bằng `AnyAsync`.
5. Hash mật khẩu bằng `passwordHasher.HashPassword(...)`.
6. Lưu user mới.

#### Sửa tài khoản

1. `Edit(GET)` đọc user theo `id`.
2. `Edit(POST)` kiểm tra `ModelState`.
3. Kiểm tra username bị trùng với user khác.
4. Nếu có nhập password mới thì hash lại.
5. `SaveChangesAsync()`.

### Nếu bị hỏi “ràng buộc username unique ở đâu”

Trả lời:

- Kiểm tra nghiệp vụ ở `UsersController` bằng `AnyAsync`.
- Ràng buộc mức database ở `ApplicationDbContext`, dòng cấu hình `entity.HasIndex(x => x.Username).IsUnique();`

---

## 4.7. Quản lý môn học

### Chức năng làm gì

- Xem danh sách môn.
- Tạo môn học.
- Sửa môn học.
- Xem chi tiết môn học.
- Gán giảng viên phụ trách.

### Mở file theo thứ tự

1. `ThiTracNghiem.Web/Views/Subjects/Index.cshtml`
2. `ThiTracNghiem.Web/Views/Subjects/Form.cshtml`
3. `ThiTracNghiem.Web/Views/Subjects/Details.cshtml`
4. `ThiTracNghiem.Web/Models/Subjects/SubjectFormViewModel.cs`
5. `ThiTracNghiem.Web/Controllers/SubjectsController.cs`
6. `ThiTracNghiem.Web/Entities/Subject.cs`
7. `ThiTracNghiem.Web/Data/ApplicationDbContext.cs`

### Từ khóa tìm nhanh

- Tìm keyword: "class SubjectsController" hoặc "GetManagedSubjectQuery" hoặc "PopulateTeacherOptionsAsync" hoặc "Details(" trong file SubjectsController.cs
- Tìm keyword: "HasIndex(x => x.Code)" hoặc "ManagerUserId" trong thư mục Data và Entities

### Logic chính nằm ở đâu

- `SubjectsController.Index()`: danh sách môn.
- `SubjectsController.Create(GET/POST)`: tạo môn.
- `SubjectsController.Edit(GET/POST)`: sửa môn.
- `SubjectsController.Details(int id)`: xem chi tiết.
- `GetManagedSubjectQuery()`: teacher chỉ xem môn của mình.
- `PopulateTeacherOptionsAsync()`: admin chọn giáo viên phụ trách.

### Luồng xử lý cần nhớ

#### Danh sách môn

1. Lấy `currentUserId`.
2. Query `Subjects` kèm `ManagerUser`, `Questions`, `ExamSessions`.
3. Nếu không phải admin thì lọc `ManagerUserId == currentUserId`.
4. Phân trang bằng `Skip/Take`.

#### Tạo môn

1. Nạp danh sách teacher nếu là admin.
2. Kiểm tra `ModelState`.
3. Nếu teacher tự tạo thì ép `ManagerUserId` bằng chính teacher đó.
4. Kiểm tra trùng `Code`.
5. Tạo entity `Subject` và lưu.

#### Sửa môn

1. Tìm subject bằng `GetManagedSubjectQuery()`.
2. Chỉ subject nằm trong phạm vi quản lý mới sửa được.
3. Kiểm tra trùng mã môn.
4. Admin được đổi `ManagerUserId`, teacher thì không.

### Nếu bị hỏi “teacher bị giới hạn dữ liệu ở đâu”

Trả lời:

- Nằm trong `GetManagedSubjectQuery()`.
- Nếu không phải admin thì query sẽ tự thêm điều kiện `ManagerUserId == currentUserId`.

---

## 4.8. Quản lý câu hỏi

### Chức năng làm gì

- Xem danh sách câu hỏi.
- Lọc theo môn học.
- Tạo câu hỏi trắc nghiệm hoặc tự luận ngắn.
- Chỉnh sửa câu hỏi.
- Khai báo đáp án đúng, điểm số, giải thích.

### Mở file theo thứ tự

1. `ThiTracNghiem.Web/Views/Questions/Index.cshtml`
2. `ThiTracNghiem.Web/Views/Questions/Form.cshtml`
3. `ThiTracNghiem.Web/Models/Questions/QuestionFormViewModel.cs`
4. `ThiTracNghiem.Web/Controllers/QuestionsController.cs`
5. `ThiTracNghiem.Web/Common/QuestionType.cs`
6. `ThiTracNghiem.Web/Entities/Question.cs`
7. `ThiTracNghiem.Web/Entities/QuestionOption.cs`
8. `ThiTracNghiem.Web/Data/ApplicationDbContext.cs`

### Từ khóa tìm nhanh

- Tìm keyword: "class QuestionsController" hoặc "BuildOptions" hoặc "CanAccessSubjectAsync" hoặc "GetAccessibleSubjectIdsAsync" trong file QuestionsController.cs
- Tìm keyword: "IValidatableObject" hoặc "CorrectOptionIndex" hoặc "CorrectTextAnswer" trong file QuestionFormViewModel.cs

### Logic chính nằm ở đâu

- `QuestionsController.Index(...)`: danh sách và filter theo môn.
- `QuestionsController.Create(GET/POST)`: tạo câu hỏi.
- `QuestionsController.Edit(GET/POST)`: sửa câu hỏi.
- `QuestionFormViewModel.Validate(...)`: validation theo loại câu hỏi.
- `BuildOptions(...)`: chuyển 4 ô nhập đáp án thành `QuestionOption`.

### Luồng xử lý cần nhớ

#### Validation dữ liệu câu hỏi

`QuestionFormViewModel.Validate(...)` là chỗ rất quan trọng:

- Nếu là `MultipleChoice`:
  - Bắt buộc phải chọn `CorrectOptionIndex`.
  - 4 đáp án không được để trống.
- Nếu là `ShortAnswer`:
  - Bắt buộc nhập `CorrectTextAnswer`.

#### Tạo câu hỏi

1. `Create(GET)` mở form và nạp danh sách môn được phép truy cập.
2. `Create(POST)` kiểm tra `ModelState`.
3. Gọi `CanAccessSubjectAsync(model.SubjectId)` để tránh teacher sửa môn không thuộc quyền.
4. Tạo `Question`.
5. Nếu là trắc nghiệm thì `BuildOptions(model)` sinh `QuestionOption`.
6. Lưu vào DB.

#### Sửa câu hỏi

1. Tải `Question` kèm `Options`.
2. Kiểm tra quyền với `CanAccessSubjectAsync(...)`.
3. Khi cập nhật, xóa `QuestionOptions` cũ.
4. Gọi lại `BuildOptions(model)` để tạo option mới.

### Nếu bị hỏi “phân biệt câu trắc nghiệm và câu tự luận nằm ở đâu”

Trả lời:

- Enum nằm ở `Common/QuestionType.cs`.
- Validation theo loại nằm ở `QuestionFormViewModel.Validate(...)`.
- Lưu đáp án trắc nghiệm hay text answer nằm trong `QuestionsController.Create/Edit`.

---

## 4.9. Quản lý kỳ thi

### Chức năng làm gì

- Tạo kỳ thi thuộc một môn học.
- Cấu hình thời gian thi.
- Chọn cách sinh đề theo số câu hoặc tổng điểm.
- Bật/tắt công khai cho thí sinh.
- Chọn có đảo đáp án hay không.
- Xem chi tiết kỳ thi và danh sách bài làm.

### Mở file theo thứ tự

1. `ThiTracNghiem.Web/Views/ExamSessions/Index.cshtml`
2. `ThiTracNghiem.Web/Views/ExamSessions/Form.cshtml`
3. `ThiTracNghiem.Web/Views/ExamSessions/Details.cshtml`
4. `ThiTracNghiem.Web/Models/ExamSessions/ExamSessionFormViewModel.cs`
5. `ThiTracNghiem.Web/Controllers/ExamSessionsController.cs`
6. `ThiTracNghiem.Web/Common/ExamAssemblyMode.cs`
7. `ThiTracNghiem.Web/Entities/ExamSession.cs`
8. `ThiTracNghiem.Web/Data/ApplicationDbContext.cs`

### Từ khóa tìm nhanh

- Tìm keyword: "class ExamSessionsController" hoặc "ValidateSessionTargetsAsync" hoặc "AssemblyMode" hoặc "TargetQuestionCount" hoặc "TargetScore" trong toàn bộ project

### Logic chính nằm ở đâu

- `ExamSessionsController.Index(...)`: danh sách kỳ thi.
- `ExamSessionsController.Create(GET/POST)`: tạo kỳ thi.
- `ExamSessionsController.Edit(GET/POST)`: sửa kỳ thi.
- `ExamSessionsController.Details(int id)`: chi tiết kỳ thi.
- `ExamSessionFormViewModel.Validate(...)`: validation thời gian và mode.
- `ValidateSessionTargetsAsync(...)`: đối chiếu mục tiêu với kho câu hỏi thực tế.

### Luồng xử lý cần nhớ

#### Validation cơ bản

Trong `ExamSessionFormViewModel.Validate(...)`:

- `EndsAt` phải sau `StartsAt`.
- Nếu mode là `QuestionCount` thì phải có `TargetQuestionCount > 0`.
- Nếu mode là `TotalScore` thì phải có `TargetScore > 0`.

#### Validation đối chiếu kho câu hỏi

Trong `ExamSessionsController.ValidateSessionTargetsAsync(...)`:

- Đếm số câu hỏi active của môn.
- Tính tổng điểm toàn bộ câu hỏi active.
- Nếu `TargetQuestionCount` vượt quá số câu hiện có thì báo lỗi.
- Nếu `TargetScore` lớn hơn tổng điểm kho câu hỏi thì báo lỗi.

#### Tạo kỳ thi

1. Teacher/Admin mở form.
2. Chọn môn, thời lượng, thời gian, cách sinh đề.
3. `Create(POST)` gọi `ValidateSessionTargetsAsync`.
4. Nếu hợp lệ thì tạo `ExamSession`.
5. `CreatedByUserId` lấy từ user đăng nhập hiện tại.

### Nếu bị hỏi “cách sinh đề được cấu hình ở đâu”

Trả lời:

- Cấu hình mode nằm ở `ExamSession.AssemblyMode`.
- Dữ liệu nhập từ `ExamSessionFormViewModel`.
- Xử lý thực sự khi sinh đề nằm trong `Services/ExamGenerationService.cs`.

---

## 4.10. Sinh đề thi tự động

### Chức năng làm gì

- Lấy kho câu hỏi của môn.
- Trộn thứ tự câu hỏi.
- Sinh bộ câu hỏi cho bài làm theo mode của kỳ thi.
- Có thể đảo thứ tự đáp án.
- Đóng băng snapshot câu hỏi vào `ExamAttemptQuestion` để bài đã thi không bị ảnh hưởng khi ngân hàng câu hỏi thay đổi sau này.

### Mở file theo thứ tự

1. `ThiTracNghiem.Web/Controllers/ExamsController.cs`
2. `ThiTracNghiem.Web/Services/ExamGenerationService.cs`
3. `ThiTracNghiem.Web/Common/ExamAssemblyMode.cs`
4. `ThiTracNghiem.Web/Entities/ExamSession.cs`
5. `ThiTracNghiem.Web/Entities/Question.cs`
6. `ThiTracNghiem.Web/Entities/ExamAttemptQuestion.cs`

### Từ khóa tìm nhanh

- Tìm keyword: "BuildAttemptQuestions" hoặc "BuildByQuestionCount" hoặc "BuildByTotalScore" hoặc "CreateAttemptQuestion" hoặc "Shuffle" trong file ExamGenerationService.cs
- Tìm keyword: "BuildAttemptQuestions" trong file ExamsController.cs

### Logic chính nằm ở đâu

- Điểm gọi service: `ExamsController.Start(int sessionId)`.
- Logic sinh đề: `ExamGenerationService.BuildAttemptQuestions(...)`.

### Luồng xử lý cần nhớ

#### Điểm vào

Trong `ExamsController.Start(...)`:

1. Lấy kỳ thi theo `sessionId`.
2. Kiểm tra published.
3. Kiểm tra đang nằm trong thời gian cho phép thi.
4. Kiểm tra sinh viên đã có bài làm trước đó chưa.
5. Nếu chưa có thì gọi `examGenerationService.BuildAttemptQuestions(...)`.

#### Trong service

`BuildAttemptQuestions(...)`:

1. Kiểm tra kho câu hỏi có rỗng không.
2. Gọi `Shuffle(...)` để xáo thứ tự câu hỏi.
3. Tùy `AssemblyMode`:
   - `BuildByQuestionCount(...)`
   - `BuildByTotalScore(...)`
4. Với từng câu đã chọn, gọi `CreateAttemptQuestion(...)` để snapshot thành `ExamAttemptQuestion`.

#### Sinh theo số câu

`BuildByQuestionCount(...)`:

- Lấy `TargetQuestionCount`.
- Kiểm tra kho có đủ số câu không.
- Lấy `Take(target)`.

#### Sinh theo tổng điểm

`BuildByTotalScore(...)`:

- Lấy `TargetScore`.
- Dùng dictionary để lưu các tổ hợp điểm có thể tạo.
- Ưu tiên:
  - đúng bằng target
  - nếu không có thì lấy mức gần nhất nhỏ hơn
  - nếu vẫn không có thì lấy mức gần nhất lớn hơn

#### Đảo đáp án

Trong `CreateAttemptQuestion(...)`:

- Nếu là trắc nghiệm thì lấy `Options`.
- Nếu `RandomizeOptions = true` thì xáo đáp án bằng `Shuffle(options)`.
- Sau đó lưu `OptionsJson` và `CorrectOptionIndex`.

### Nếu bị hỏi “vì sao bài thi vẫn giữ nguyên dù ngân hàng câu hỏi sửa sau đó”

Trả lời:

“Vì khi bắt đầu làm bài, hệ thống không dùng trực tiếp bảng `Question` để hiển thị nữa mà snapshot nội dung câu hỏi sang `ExamAttemptQuestion`. Tức là mỗi bài thi có một bản sao dữ liệu riêng.”

---

## 4.11. Bắt đầu làm bài thi

### Chức năng làm gì

- Sinh viên bấm “Bắt đầu thi”.
- Hệ thống tạo một `ExamAttempt` duy nhất cho sinh viên trong kỳ thi đó.
- Nếu đã có attempt rồi thì không tạo lại.

### Mở file theo thứ tự

1. `ThiTracNghiem.Web/Views/Dashboard/Index.cshtml`
2. `ThiTracNghiem.Web/Controllers/ExamsController.cs`
3. `ThiTracNghiem.Web/Services/ExamGenerationService.cs`
4. `ThiTracNghiem.Web/Entities/ExamAttempt.cs`
5. `ThiTracNghiem.Web/Data/ApplicationDbContext.cs`

### Từ khóa tìm nhanh

- Tìm keyword: "Start(int sessionId)" hoặc "ExamAttempts" hoặc "DueAt" hoặc "TotalPossibleScore" trong file ExamsController.cs
- Tìm keyword: "HasIndex(x => new { x.ExamSessionId, x.StudentUserId }).IsUnique" trong file ApplicationDbContext.cs

### Logic chính nằm ở đâu

- `ExamsController.Start(int sessionId)`.
- Unique attempt nằm ở `ApplicationDbContext` với index `(ExamSessionId, StudentUserId)`.

### Luồng xử lý cần nhớ

1. Lấy user hiện tại bằng `User.GetUserId()`.
2. Đọc `ExamSession`.
3. Kiểm tra:
   - kỳ thi có tồn tại không
   - đã publish chưa
   - có đang trong thời gian thi không
4. Tìm `existingAttempt`.
5. Nếu đã có:
   - đang làm dở thì chuyển sang `Take`
   - đã nộp thì chuyển sang `Result`
6. Nếu chưa có:
   - gọi service sinh đề
   - tạo `ExamAttempt`
   - đặt `StartedAt`, `DueAt`, `Status = InProgress`
   - tính `TotalPossibleScore`

### Nếu bị hỏi “vì sao một sinh viên không thể tạo 2 bài trong cùng 1 kỳ thi”

Trả lời:

- Kiểm tra nghiệp vụ ở `ExamsController.Start(...)`.
- Chống trùng ở mức DB bằng unique index `(ExamSessionId, StudentUserId)` trong `ApplicationDbContext`.

---

## 4.12. Màn hình làm bài thi

### Chức năng làm gì

- Hiển thị các câu hỏi đã được sinh cho bài làm.
- Hiển thị thời gian còn lại.
- Cho phép sinh viên chọn đáp án hoặc nhập câu trả lời.

### Mở file theo thứ tự

1. `ThiTracNghiem.Web/Views/Exams/Take.cshtml`
2. `ThiTracNghiem.Web/Models/Exams/TakeExamViewModel.cs`
3. `ThiTracNghiem.Web/Controllers/ExamsController.cs`

### Từ khóa tìm nhanh

- Tìm keyword: "Take(int attemptId)" hoặc "RemainingSeconds" hoặc "DeserializeOptions" trong file ExamsController.cs
- Tìm keyword: "TakeExamViewModel" hoặc "TakeExamQuestionViewModel" trong thư mục Models/Exams

### Logic chính nằm ở đâu

- `ExamsController.Take(int attemptId)`.
- `TakeExamViewModel`: dữ liệu render ra giao diện.

### Luồng xử lý cần nhớ

1. Dùng `LoadOwnedAttemptAsync(attemptId)` để chắc chắn bài này thuộc đúng sinh viên hiện tại.
2. Nếu trạng thái không còn `InProgress` thì chuyển sang `Result`.
3. Nếu quá `DueAt` thì tự động chấm nộp bằng `FinalizeAttempt(attempt, null)`.
4. Nếu còn thời gian thì map `ExamAttemptQuestion` thành `TakeExamViewModel`.
5. `RemainingSeconds` được tính từ `DueAt - DateTime.Now`.

### Nếu bị hỏi “đáp án lựa chọn lấy từ đâu”

Trả lời:

- Được snapshot dưới dạng JSON trong `ExamAttemptQuestion.OptionsJson`.
- Khi hiển thị sẽ parse bằng `DeserializeOptions(...)` trong `ExamsController`.

---

## 4.13. Nộp bài thi

### Chức năng làm gì

- Nhận dữ liệu bài làm từ form.
- Ghi nhận đáp án sinh viên.
- Chấm điểm tự động.
- Cập nhật trạng thái bài thi.

### Mở file theo thứ tự

1. `ThiTracNghiem.Web/Views/Exams/Take.cshtml`
2. `ThiTracNghiem.Web/Models/Exams/TakeExamSubmissionViewModel.cs`
3. `ThiTracNghiem.Web/Models/Exams/TakeExamViewModel.cs`
4. `ThiTracNghiem.Web/Controllers/ExamsController.cs`
5. `ThiTracNghiem.Web/Entities/ExamAttempt.cs`
6. `ThiTracNghiem.Web/Entities/ExamAttemptQuestion.cs`

### Từ khóa tìm nhanh

- Tìm keyword: "Submit(" hoặc "FinalizeAttempt(" hoặc "Normalize(" trong file ExamsController.cs

### Logic chính nằm ở đâu

- `ExamsController.Submit(TakeExamSubmissionViewModel model)`.
- `ExamsController.FinalizeAttempt(...)`.

### Luồng xử lý cần nhớ

1. Nhận `AttemptId` và danh sách `Questions`.
2. Nạp bài thi bằng `LoadOwnedAttemptAsync`.
3. Nếu bài không còn ở trạng thái `InProgress` thì không cho nộp lại.
4. Gọi `FinalizeAttempt(...)`.
5. Lưu DB.
6. Chuyển sang màn hình kết quả.

---

## 4.14. Chấm điểm tự động

### Chức năng làm gì

- Chấm đúng/sai cho từng câu.
- Tính điểm từng câu.
- Tính tổng điểm bài thi.
- Xác định trạng thái nộp đúng giờ hay hết giờ.

### Mở file theo thứ tự

1. `ThiTracNghiem.Web/Controllers/ExamsController.cs`
2. `ThiTracNghiem.Web/Common/QuestionType.cs`
3. `ThiTracNghiem.Web/Entities/ExamAttemptQuestion.cs`

### Từ khóa tìm nhanh

- Tìm keyword: "private static void FinalizeAttempt" hoặc "Normalize(" hoặc "AwardedPoints" hoặc "AutoScoredPoints" hoặc "FinalScore" trong file ExamsController.cs

### Logic chính nằm ở đâu

- Private method `FinalizeAttempt(ExamAttempt attempt, List<TakeExamAnswerInputViewModel>? inputs)`.

### Cách chấm của hệ thống

#### Với câu trắc nghiệm

- So sánh `SelectedOptionIndex` với `CorrectOptionIndex`.
- Nếu trùng thì `IsCorrect = true`, nhận toàn bộ điểm.
- Nếu sai thì `AwardedPoints = 0`.

#### Với câu tự nhập

- Lấy text sinh viên nhập.
- Chuẩn hóa bằng `Normalize(...)`:
  - `Trim()`
  - chuyển sang chữ hoa
  - bỏ khoảng trắng
- So sánh với `CorrectTextAnswer` cũng sau khi normalize.

#### Sau khi chấm xong

- `AutoScoredPoints = tổng AwardedPoints`
- `FinalScore = AutoScoredPoints`
- `SubmittedAt = DateTime.Now`
- `Status = Submitted` hoặc `Expired` tùy thời điểm nộp

### Nếu bị hỏi “câu tự luận ngắn chấm như thế nào”

Trả lời:

“Hiện tại đây là câu tự nhập ngắn và hệ thống chấm tự động theo chuỗi sau khi chuẩn hóa, không phải chấm tự luận mở. Hàm xử lý nằm ở `Normalize(...)` và `FinalizeAttempt(...)` trong `ExamsController`.”

---

## 4.15. Tự động nộp khi hết giờ

### Chức năng làm gì

- Nếu sinh viên còn đang ở màn hình làm bài nhưng thời gian đã hết, hệ thống sẽ tự nộp.

### Mở file theo thứ tự

1. `ThiTracNghiem.Web/Controllers/ExamsController.cs`
2. `ThiTracNghiem.Web/Views/Exams/Take.cshtml`

### Từ khóa tìm nhanh

- Tìm keyword: "DateTime.Now > attempt.DueAt" hoặc "Bài thi đã tự động nộp" hoặc "Expired" trong file ExamsController.cs

### Logic chính nằm ở đâu

- Trong `ExamsController.Take(...)`.

### Luồng xử lý

1. Khi mở lại trang làm bài, controller kiểm tra `DateTime.Now > attempt.DueAt`.
2. Nếu đã quá giờ:
   - gọi `FinalizeAttempt(attempt, null)`
   - lưu DB
   - báo `TempData["ErrorMessage"]`
   - chuyển sang `Result`

### Lưu ý khi giải thích

Đây là cơ chế auto-submit ở phía server khi request quay lại trang làm bài hoặc nộp bài. Không phải background scheduler riêng.

---

## 4.16. Xem kết quả bài thi

### Chức năng làm gì

- Hiển thị điểm bài thi.
- Hiển thị đáp án đã chọn.
- Hiển thị đáp án đúng.
- Hiển thị giải thích của từng câu.

### Mở file theo thứ tự

1. `ThiTracNghiem.Web/Views/Exams/Result.cshtml`
2. `ThiTracNghiem.Web/Models/Exams/ExamResultViewModel.cs`
3. `ThiTracNghiem.Web/Models/Exams/ExamQuestionResultViewModel.cs`
4. `ThiTracNghiem.Web/Controllers/ExamsController.cs`

### Từ khóa tìm nhanh

- Tìm keyword: "Result(int attemptId)" hoặc "ExamResultViewModel" hoặc "ExamQuestionResultViewModel" trong toàn bộ project

### Logic chính nằm ở đâu

- `ExamsController.Result(int attemptId)`.

### Luồng xử lý

1. Load attempt thuộc sinh viên hiện tại.
2. Map toàn bộ dữ liệu sang `ExamResultViewModel`.
3. Mỗi câu map sang `ExamQuestionResultViewModel`.
4. View hiển thị:
   - câu hỏi
   - đáp án đúng
   - đáp án sinh viên
   - đúng/sai
   - điểm nhận được
   - giải thích

---

## 4.17. Xem chi tiết kỳ thi và danh sách bài làm

### Chức năng làm gì

- Cho teacher/admin xem chi tiết cấu hình kỳ thi.
- Xem danh sách sinh viên đã làm bài trong kỳ thi đó.

### Mở file theo thứ tự

1. `ThiTracNghiem.Web/Views/ExamSessions/Details.cshtml`
2. `ThiTracNghiem.Web/Controllers/ExamSessionsController.cs`
3. `ThiTracNghiem.Web/Entities/ExamSession.cs`
4. `ThiTracNghiem.Web/Entities/ExamAttempt.cs`

### Từ khóa tìm nhanh

- Tìm keyword: "Details(int id)" hoặc "ThenInclude(x => x!.StudentUser)" trong file ExamSessionsController.cs

### Logic chính

- `ExamSessionsController.Details(int id)`:
  - `Include(x => x.Subject)`
  - `Include(x => x.Attempts)`
  - `ThenInclude(x => x.StudentUser)`

---

## 4.18. Validation dữ liệu phía server và client

### Chức năng làm gì

- Bắt dữ liệu sai trước khi lưu DB.
- Chống gửi form thiếu thông tin.
- Hiển thị lỗi ngay trên giao diện.

### Mở file theo thứ tự

1. `ThiTracNghiem.Web/Models/...`
2. `ThiTracNghiem.Web/Views/Shared/_ValidationScriptsPartial.cshtml`
3. `ThiTracNghiem.Web/Controllers/...`
4. `ThiTracNghiem.Web/Program.cs`

### Từ khóa tìm nhanh

- Tìm keyword: "Required(" hoặc "StringLength(" hoặc "Range(" hoặc "IValidatableObject" hoặc "ValidationResult" trong thư mục Models
- Tìm keyword: "ModelState" trong thư mục Controllers
- Tìm keyword: "AutoValidateAntiforgeryTokenAttribute" trong file Program.cs

### Logic chính nằm ở đâu

- Data annotation nằm trong các `ViewModel`.
- Validation phức tạp nằm trong:
  - `QuestionFormViewModel.Validate(...)`
  - `ExamSessionFormViewModel.Validate(...)`
- Controller dùng `ModelState.IsValid` để chặn lưu.
- `Program.cs` thêm `AutoValidateAntiforgeryTokenAttribute` để tự động kiểm tra anti-forgery token cho POST.

### Câu trả lời mẫu khi bị hỏi

“Validation được làm ở cả model lẫn controller. Model dùng data annotation và `IValidatableObject`, controller dùng `ModelState.IsValid`, còn POST được bảo vệ thêm bằng anti-forgery filter khai báo trong `Program.cs`.”

---

## 4.19. Cấu trúc dữ liệu và ràng buộc database

### Chức năng làm gì

- Định nghĩa các bảng chính.
- Cấu hình quan hệ giữa các bảng.
- Tạo unique index để tránh dữ liệu trùng.

### Mở file theo thứ tự

1. `ThiTracNghiem.Web/Entities/AppUser.cs`
2. `ThiTracNghiem.Web/Entities/Subject.cs`
3. `ThiTracNghiem.Web/Entities/Question.cs`
4. `ThiTracNghiem.Web/Entities/QuestionOption.cs`
5. `ThiTracNghiem.Web/Entities/ExamSession.cs`
6. `ThiTracNghiem.Web/Entities/ExamAttempt.cs`
7. `ThiTracNghiem.Web/Entities/ExamAttemptQuestion.cs`
8. `ThiTracNghiem.Web/Data/ApplicationDbContext.cs`

### Từ khóa tìm nhanh

- Tìm keyword: "HasIndex" hoặc "HasOne" hoặc "WithMany" hoặc "OnDelete" hoặc "DbSet<" trong file ApplicationDbContext.cs

### Những ràng buộc quan trọng cần nhớ

- `Users.Username` là unique.
- `Subjects.Code` là unique.
- `ExamAttempts` unique theo cặp `(ExamSessionId, StudentUserId)`.
- `Subject -> Questions` là cascade delete.
- `Subject -> ExamSessions` là cascade delete.
- `ExamAttempt -> ExamAttemptQuestions` là cascade delete.
- Các quan hệ tới user dùng `DeleteBehavior.Restrict` để tránh xóa dây chuyền user liên quan.

---

## 4.20. Dữ liệu mẫu và tài khoản demo

### Chức năng làm gì

- Tạo dữ liệu ban đầu để chạy demo ngay sau khi khởi động.

### Mở file theo thứ tự

1. `ThiTracNghiem.Web/Data/DatabaseInitializer.cs`
2. `ThiTracNghiem.Web/Views/Account/Login.cshtml`

### Từ khóa tìm nhanh

- Tìm keyword: "UserSeed" hoặc "SubjectSeed" hoặc "giangvien1" hoặc "thisinh1" hoặc "PasswordHasher" trong file DatabaseInitializer.cs và file Login.cshtml

### Logic chính nằm ở đâu

- `DatabaseInitializer.InitializeAsync(...)`
- Các record seed như `UserSeed`, `SubjectSeed`

### Khi bị hỏi nên trả lời

“Dữ liệu demo không nhập tay từng bản ghi mà được seed trong `DatabaseInitializer.cs`, bao gồm user, subject, question, exam session và attempt mẫu.”

---

## 5. Cách trả lời cực nhanh khi bị chỉ vào một chức năng bất kỳ

Bạn có thể dùng mẫu trả lời sau:

### Mẫu 1

“Phần giao diện của chức năng này nằm ở `Views/...`, phần nhận request và điều phối xử lý nằm ở `Controllers/...`, validation nằm ở `Models/...ViewModel.cs`, còn nghiệp vụ lõi nằm ở `Services/...` hoặc private method trong controller.”

### Mẫu 2

“Để mở nhanh em sẽ vào `Controller` trước, tìm action tương ứng như `Create`, `Edit`, `Start`, `Take`, `Submit`, `Result`. Từ action đó em lần tiếp sang `ViewModel`, `Service` và `Entity`.”

### Mẫu 3

"Nếu không nhớ file, em dùng search theo tên action, ví dụ `Start(`, `Submit(`, `BuildAttemptQuestions`, `ValidateSessionTargetsAsync` là sẽ ra ngay logic xử lý."

---

## 6. Gợi ý thứ tự mở file khi demo trực tiếp

Nếu đang bị hỏi trực tiếp trên máy, thứ tự mở tối ưu là:

1. `Program.cs`
2. Controller của chức năng đang nói tới
3. ViewModel của chức năng đó
4. Service nếu chức năng có nghiệp vụ riêng
5. `ApplicationDbContext.cs`
6. Entity liên quan
7. View giao diện

Ví dụ:

- Hỏi đăng nhập: `AccountController` -> `LoginViewModel` -> `AppUser` -> `Program.cs`
- Hỏi tạo câu hỏi: `QuestionsController` -> `QuestionFormViewModel` -> `Question` + `QuestionOption`
- Hỏi sinh đề: `ExamsController.Start` -> `ExamGenerationService` -> `ExamSession` -> `ExamAttemptQuestion`
- Hỏi chấm điểm: `ExamsController.Submit` -> `FinalizeAttempt` -> `Normalize`

---

## 7. Tóm tắt một câu cho từng nhóm chức năng

- Đăng nhập, đăng xuất: `AccountController`
- Dashboard theo vai trò: `DashboardController`
- Quản lý tài khoản: `UsersController`
- Quản lý môn học: `SubjectsController`
- Quản lý câu hỏi: `QuestionsController`
- Quản lý kỳ thi: `ExamSessionsController`
- Sinh đề, bắt đầu thi, nộp bài, kết quả: `ExamsController`
- Thuật toán sinh đề: `ExamGenerationService`
- Validation đầu vào: `Models/...ViewModel.cs`
- Ràng buộc dữ liệu: `ApplicationDbContext.cs`
- Seed dữ liệu mẫu: `DatabaseInitializer.cs`

---

## 8. Kết luận

Nếu cần chỉ ra “chức năng nằm ở đâu”, gần như luôn bắt đầu từ `Controller`. Sau đó:

- cần giao diện thì mở `Views`
- cần validation thì mở `Models`
- cần nghiệp vụ lõi thì mở `Services`
- cần quan hệ dữ liệu thì mở `Entities` và `ApplicationDbContext`

Với project này, các điểm quan trọng nhất để thuộc lòng là:

- `AccountController`
- `QuestionsController`
- `ExamSessionsController`
- `ExamsController`
- `ExamGenerationService`
- `ApplicationDbContext`

Chỉ cần nắm chắc 6 điểm này là bạn có thể lần ra gần như toàn bộ logic của đồ án.
