# Nước Sạch Smart Billing

Ứng dụng web ASP.NET Core MVC quản lý thu phí cấp nước sạch, gồm quản lý nhân viên, khách hàng, chỉ số nước, hóa đơn và báo cáo thu phí.

## Công nghệ sử dụng

- ASP.NET Core MVC (.NET 10)
- Entity Framework Core + SQL Server
- Razor Views + Bootstrap

## Chức năng chính

- Đăng nhập và phân quyền `Admin` / `Staff`
- Quản lý tài khoản nhân viên
- Quản lý hồ sơ khách hàng dùng nước
- Cập nhật chỉ số nước theo tháng
- Tự động tạo và cập nhật hóa đơn từ chỉ số nước
- Theo dõi thanh toán hóa đơn
- Tra cứu và báo cáo thu phí theo kỳ

## Cấu trúc hiện tại

- `DuAnNuocSach.Web/`: ứng dụng web chính
- `DuAnNuocSach.Web/Controllers`: controller nghiệp vụ
- `DuAnNuocSach.Web/Views`: giao diện Razor
- `DuAnNuocSach.Web/Models`: view model
- `DuAnNuocSach.Web/Entities`: entity dữ liệu
- `DuAnNuocSach.Web/Data`: `DbContext` và seed dữ liệu
- `DuAnNuocSach.Web/Services`: dịch vụ hỗ trợ nghiệp vụ
- `DuAnNuocSach.Web/Common`: hằng số và tiện ích dùng chung
- `DuAnNuocSach.Web/wwwroot`: tài nguyên tĩnh
- `DbScripts/NuocSachBilling.sql`: script SQL Server tạo DB
- `ThiTracNghiem.slnx`: solution hiện có của repo

## Cấu hình cơ sở dữ liệu

Chuỗi kết nối hiện tại nằm trong:

- `DuAnNuocSach.Web/appsettings.json`

Giá trị mặc định:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=CUONG-2004\\SQLEXPRESS;Database=NuocSachBillingDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;Encrypt=False"
}
```

## Cách dựng database

Có 2 cách:

1. Dùng script SQL:

```powershell
sqlcmd -S "CUONG-2004\SQLEXPRESS" -E -i "DbScripts\NuocSachBilling.sql"
```

2. Chạy app để `DatabaseInitializer` tự tạo/seed dữ liệu mẫu theo code EF.

## Cách chạy project

Chạy bằng lệnh:

```powershell
dotnet run --project DuAnNuocSach.Web\NuocSach.Web.csproj --urls http://localhost:5018
```

Hoặc dùng profile mặc định:

```powershell
dotnet run --project DuAnNuocSach.Web\NuocSach.Web.csproj
```

## Tài khoản mẫu

- `admin / Admin@123`
- `nhanvien1 / Staff@123`
- `nhanvien2 / Staff@123`

## Ghi chú hiện trạng

- Tên namespace trong mã nguồn vẫn còn nhiều chỗ là `ThiTracNghiem.Web` để giữ ổn định code hiện có.
- Trong repo vẫn còn các controller/view cũ như `Exams`, `Questions`, `Subjects`, `ExamSessions` từ bài thi trắc nghiệm.
- Phần web nước sạch đang chạy thực tế theo project `DuAnNuocSach.Web`.
