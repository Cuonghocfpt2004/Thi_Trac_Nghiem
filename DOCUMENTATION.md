# Tài liệu hệ thống Nước Sạch Smart Billing

## 1. Tổng quan

Hệ thống hỗ trợ quản lý thu phí cấp nước sạch cho đơn vị vận hành, bao gồm:

- quản lý tài khoản nhân viên,
- quản lý hồ sơ khách hàng,
- cập nhật chỉ số tiêu thụ nước hàng tháng,
- phát hành và theo dõi hóa đơn,
- tổng hợp báo cáo thu phí.

Ứng dụng được xây dựng theo mô hình web ASP.NET Core MVC và sử dụng SQL Server làm cơ sở dữ liệu.

## 2. Kiến trúc ứng dụng

Ứng dụng chính nằm trong thư mục:

- `DuAnNuocSach.Web`

Các thành phần chính:

- `Program.cs`: cấu hình ứng dụng, middleware, authentication và routing
- `Data/ApplicationDbContext.cs`: khai báo mô hình dữ liệu EF Core
- `Data/DatabaseInitializer.cs`: tạo dữ liệu mẫu khi khởi động
- `Controllers`: xử lý luồng nghiệp vụ theo từng chức năng
- `Views`: giao diện Razor
- `Models`: view model cho form và báo cáo
- `Entities`: entity dữ liệu lưu trong SQL Server
- `Services`: lớp dịch vụ hỗ trợ xử lý nghiệp vụ
- `Common`: hằng số và thành phần dùng chung
- `wwwroot`: CSS, JS và thư viện giao diện
- `NuocSach.Web.csproj`: project web đang sử dụng
- `../ThiTracNghiem.slnx`: solution hiện có của repo

## 3. Các nhóm chức năng hiện tại

### 3.1. Tài khoản và phân quyền

- Đăng nhập bằng Cookie Authentication
- Vai trò chính: `Admin`, `Staff`
- `Admin` có thể quản lý nhân viên

### 3.2. Khách hàng

- Thêm, sửa, khóa hồ sơ khách hàng
- Quản lý mã khách hàng, địa chỉ, số đồng hồ, đơn giá
- Tìm kiếm theo mã, tên, địa chỉ, số điện thoại, số đồng hồ

### 3.3. Chỉ số nước

- Nhập chỉ số cũ, chỉ số mới theo tháng
- Tính sản lượng tiêu thụ
- Tính tổng tiền nước
- Tự động đồng bộ hóa đơn

### 3.4. Hóa đơn

- Liệt kê hóa đơn theo tháng
- Lọc theo trạng thái thanh toán
- Sửa hạn thanh toán, ghi chú
- Đánh dấu đã thanh toán / chưa thanh toán

### 3.5. Báo cáo

- Lọc theo từ khóa
- Lọc theo khoảng tháng
- Lọc theo trạng thái thanh toán
- Tổng hợp số lượng hóa đơn, tổng tiêu thụ, tổng doanh thu, đã thu, chưa thu

## 4. Cơ sở dữ liệu

Tên database mặc định:

- `NuocSachBillingDb`

Chuỗi kết nối hiện tại:

- `DuAnNuocSach.Web/appsettings.json`

Script SQL hỗ trợ:

- `DbScripts/NuocSachBilling.sql`

Script này tạo các bảng chính:

- `Users`
- `Customers`
- `MeterReadings`
- `WaterBills`

Ngoài ra có các stored procedure cơ bản phục vụ CRUD và báo cáo.

## 5. Cách chạy hệ thống

### Chạy bằng project web

```powershell
dotnet run --project DuAnNuocSach.Web\NuocSach.Web.csproj --urls http://localhost:5018
```

### Truy cập trình duyệt

- `http://localhost:5018`

## 6. Tài khoản mẫu

- `admin / Admin@123`
- `nhanvien1 / Staff@123`
- `nhanvien2 / Staff@123`

## 7. Hiện trạng kỹ thuật cần lưu ý

- Phần web nước sạch hiện đã hoạt động theo cấu trúc mới `DuAnNuocSach.Web`.
- Trong mã nguồn vẫn còn một số thư mục/file cũ của bài thi trắc nghiệm như `Exams`, `Questions`, `Subjects`, `ExamSessions`.
- Namespace vẫn còn dùng tên `ThiTracNghiem.Web` ở nhiều file để tránh gây đứt gãy khi refactor lớn.
