# Thi Trắc Nghiệm Online

Project ASP.NET Core MVC cho bài tập lớn môn Lập trình Web.

## 1. Đề tài đã đáp ứng

Hệ thống hiện đã bao phủ các yêu cầu cốt lõi của đề bài:

- Thi trắc nghiệm trực tuyến bằng tài khoản đăng nhập riêng cho thí sinh.
- Hỗ trợ 2 loại câu hỏi:
  - Trắc nghiệm chọn đáp án.
  - Tự nhập đáp án ngắn.
- Sinh đề ngẫu nhiên theo:
  - Số câu mục tiêu.
  - Tổng điểm mục tiêu.
- Quản lý môn học, ngân hàng câu hỏi và kỳ thi cho `Admin` và `Teacher`.
- Chấm điểm tự động và xem lại kết quả chi tiết sau khi nộp bài.

## 2. Công nghệ sử dụng

- Nền tảng: `ASP.NET Core MVC` trên `.NET 10`
- CSDL: `MS SQL Server` qua `Entity Framework Core SQL Server`
- Giao diện: `Razor Views`, `Bootstrap`, `CSS tùy biến`
- Xác thực: `Cookie Authentication`

## 3. Phân quyền

- `Admin`
  - Quản lý tài khoản.
  - Quản lý toàn bộ môn học, câu hỏi, kỳ thi.
- `Teacher`
  - Quản lý các môn học mình phụ trách.
  - Quản lý câu hỏi và kỳ thi thuộc các môn đó.
- `Student`
  - Xem kỳ thi đang mở.
  - Bắt đầu thi, nộp bài, xem kết quả.

## 4. Các chức năng chính

- Đăng nhập và đăng xuất.
- Dashboard theo vai trò.
- Quản lý tài khoản.
- Quản lý môn học.
- Quản lý câu hỏi.
- Quản lý kỳ thi.
- Sinh đề tự động theo cấu hình.
- Làm bài thi online có giới hạn thời gian.
- Tự nộp khi hết giờ.
- Chấm điểm tự động.
- Xem lịch sử và kết quả bài làm.

## 5. Bảo mật và yêu cầu kỹ thuật

Project đã có các điểm thường được chấm trong bài tập lớn:

- Phân quyền theo vai trò bằng `[Authorize]`.
- Toàn bộ form `POST` được bảo vệ bởi `AutoValidateAntiforgeryToken`.
- Mật khẩu được băm bằng `PasswordHasher`.
- Truy cập dữ liệu được giới hạn theo vai trò và phạm vi môn học.
- Giao diện responsive dựa trên Bootstrap.
- Có cả kiểm tra client-side và server-side cho form.

## 6. Dữ liệu mẫu

Database được tạo và seed tự động khi chạy lần đầu.

Tài khoản demo:

- `admin / Admin@123`
- `giangvien1 / Teacher@123`
- `giangvien2 / Teacher@123`
- `giangvien3 / Teacher@123`
- `thisinh1 / Student@123`
- `thisinh2 / Student@123`

Ngoài ra còn có thêm dữ liệu mẫu cho nhiều môn học, câu hỏi, kỳ thi và lịch sử bài làm.

## 7. Cách chạy

```powershell
dotnet restore .\ThiTracNghiem.Web\ThiTracNghiem.Web.csproj
dotnet build .\ThiTracNghiem.Web\ThiTracNghiem.Web.csproj
dotnet run --project .\ThiTracNghiem.Web\ThiTracNghiem.Web.csproj
```

Connection string mặc định dùng SQL Server LocalDB trong [ThiTracNghiem.Web/appsettings.json](./ThiTracNghiem.Web/appsettings.json).

## 8. Tài liệu trong repo

- [DOCUMENTATION.md](./DOCUMENTATION.md): mô tả hệ thống và checklist đối chiếu với đề bài.
- [DATABASE_SQL_SERVER.md](./DATABASE_SQL_SERVER.md): hướng dẫn cấu hình SQL Server.

## 9. Lưu ý khi nộp bài

Repo hiện đã sẵn sàng cho phần mã nguồn.

Hai đầu việc nộp bài còn lại cần chuẩn bị ở bước đóng gói:

- Xuất báo cáo PDF theo mẫu của môn học.
- Nén source code thành file ZIP để nộp.
