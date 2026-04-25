# Thi Trac Nghiem Online

Project ASP.NET Core MVC cho bài tập lớn môn Lập trình Web, triển khai theo đề bài:

- Thi trắc nghiệm trực tuyến
- Sinh đề ngẫu nhiên theo số câu hoặc tổng điểm
- Quản lý môn học, câu hỏi, kỳ thi
- Đăng nhập theo tài khoản
- Phân quyền `Admin`, `Teacher`, `Student`
- SQL Server / LocalDB

## 1. Cong nghe

- .NET SDK: `10.0`
- Web framework: `ASP.NET Core MVC`
- ORM: `Entity Framework Core SQL Server`
- Database: `SQL Server LocalDB` mặc định
- UI: Razor Views + Bootstrap + custom CSS

## 2. Cau truc chinh

- `ThiTracNghiem.Web/Controllers`: Controller cho auth, dashboard, quản trị và làm bài
- `ThiTracNghiem.Web/Data`: `ApplicationDbContext`, seed dữ liệu mẫu
- `ThiTracNghiem.Web/Entities`: Entity hệ thống
- `ThiTracNghiem.Web/Models`: ViewModel cho form và màn hình
- `ThiTracNghiem.Web/Services`: Logic sinh đề thi
- `ThiTracNghiem.Web/Views`: Razor views

## 3. Chuc nang da lam

- Đăng nhập bằng cookie auth
- Phân quyền admin, giảng viên, thí sinh
- Quản lý tài khoản
- Quản lý môn học
- Quản lý ngân hàng câu hỏi
- Hỗ trợ 2 loại câu hỏi:
  - Trắc nghiệm chọn đáp án
  - Tự nhập đáp án ngắn
- Quản lý kỳ thi
- Sinh đề theo:
  - Số câu mục tiêu
  - Tổng điểm mục tiêu
- Đảo thứ tự đáp án khi sinh đề
- Mỗi thí sinh có attempt riêng
- Chấm điểm tự động
- Xem kết quả chi tiết sau khi nộp bài

## 4. Du lieu mau seed san

Database được tạo và seed tự động ở lần chạy đầu tiên.

Tai khoan demo:

- `admin / Admin@123`
- `giangvien / Teacher@123`
- `thisinh / Student@123`
- `thisinh2 / Student@123`

Mon va du lieu demo:

- `WEB101 - Lap trinh Web`
- `DB201 - Co so du lieu`
- Bộ câu hỏi mẫu cho `WEB101`
- 2 kỳ thi mẫu:
  - Sinh theo số câu
  - Sinh theo tổng điểm

## 5. Cach chay tu dau

### Buoc 1: Kiem tra phan mem can co

Bạn cần:

- .NET SDK 10 trở lên
- SQL Server LocalDB hoặc SQL Server thường

### Buoc 2: Mo project

```powershell
cd c:\Users\Admin\OneDrive\Máy tính\SP_ALong\Thi_Trac_Nghiem
```

### Buoc 3: Restore package

```powershell
dotnet restore .\ThiTracNghiem.Web\ThiTracNghiem.Web.csproj
```

### Buoc 4: Build

```powershell
dotnet build .\ThiTracNghiem.Web\ThiTracNghiem.Web.csproj
```

### Buoc 5: Run

```powershell
dotnet run --project .\ThiTracNghiem.Web\ThiTracNghiem.Web.csproj
```

Khi chạy lần đầu:

- App sẽ dùng connection string trong `ThiTracNghiem.Web/appsettings.json`
- EF Core sẽ `EnsureCreated()`
- Dữ liệu mẫu sẽ được seed tự động

## 6. Connection string mac dinh

File: `ThiTracNghiem.Web/appsettings.json`

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=ThiTracNghiemDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```

## 7. Neu muon doi sang SQL Server khac

Chỉ cần đổi `DefaultConnection`, ví dụ:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=ThiTracNghiemDb;User Id=sa;Password=YourPassword123!;TrustServerCertificate=True"
}
```

Sau đó chạy lại:

```powershell
dotnet run --project .\ThiTracNghiem.Web\ThiTracNghiem.Web.csproj
```

Huong dan chi tiet hon nam o:

- [DATABASE_SQL_SERVER.md](</c:/Users/Admin/OneDrive/Máy tính/SP_ALong/Thi_Trac_Nghiem/DATABASE_SQL_SERVER.md>)
- [appsettings.SqlServer.example.json](</c:/Users/Admin/OneDrive/Máy tính/SP_ALong/Thi_Trac_Nghiem/ThiTracNghiem.Web/appsettings.SqlServer.example.json>)

## 8. Luu y nghiep vu

- Mỗi thí sinh chỉ có 1 lần thi cho mỗi kỳ thi
- Nếu đang làm dở sẽ quay lại đúng attempt cũ
- Nếu hết giờ, hệ thống tự chấm và chuyển trạng thái `Hết giờ`
- Câu hỏi được snapshot vào attempt để tránh ảnh hưởng nếu ngân hàng câu hỏi bị sửa sau đó

## 9. Bao mat co ban da ap dung

- Cookie authentication
- Role-based authorization
- Anti-forgery token cho toàn bộ form POST
- Không lưu mật khẩu thuần văn bản, dùng `PasswordHasher`
- Hạn chế truy cập dữ liệu theo vai trò và chủ thể sở hữu

## 10. Kiem tra da thuc hien

Tôi đã xác nhận:

- `dotnet build` chạy thành công
- Project biên dịch sạch lỗi C# và Razor
- App khởi động được bằng `dotnet run`
- EF Core tự tạo database `ThiTracNghiemDb`
- Seed dữ liệu mẫu chạy thành công
- Trang chủ trả về `HTTP 200`

Bạn chỉ cần chạy lại trên máy bằng:

```powershell
dotnet run --project .\ThiTracNghiem.Web\ThiTracNghiem.Web.csproj
```

Sau đó đăng nhập bằng các tài khoản mẫu ở trên để kiểm thử từng vai trò.
