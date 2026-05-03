# Báo cáo bài tập lớn: Nước Sạch Smart Billing

## 1. Mục tiêu dự án

Xây dựng phần mềm quản lý thu phí cấp nước sạch cho doanh nghiệp vận hành, hỗ trợ:

- quản lý nhân viên,
- quản lý khách hàng,
- cập nhật chỉ số nước hàng tháng,
- tính tiền nước,
- phát hành và theo dõi hóa đơn,
- tra cứu và báo cáo doanh thu.

## 2. Giải pháp thực hiện

Hệ thống được phát triển dưới dạng ứng dụng web bằng:

- ASP.NET Core MVC (.NET 10)
- Entity Framework Core
- SQL Server

Thiết kế tập trung vào hai nhóm người dùng chính:

- quản trị viên,
- nhân viên vận hành.

## 3. Cấu trúc hệ thống hiện tại

Ứng dụng chính nằm trong thư mục:

- `DuAnNuocSach.Web`

Các thành phần chính:

- `Controllers`: xử lý luồng nghiệp vụ
- `Views`: giao diện Razor
- `Models`: view model cho form và báo cáo
- `Entities`: mô hình dữ liệu
- `Data`: `DbContext` và seed dữ liệu
- `Services`: lớp hỗ trợ nghiệp vụ
- `Common`: thành phần dùng chung
- `wwwroot`: tài nguyên tĩnh như CSS, JS, thư viện giao diện
- `NuocSach.Web.csproj`: project đang chạy

Ngoài ra, script SQL Server nằm tại:

- `DbScripts/NuocSachBilling.sql`

## 4. Các chức năng đã triển khai

- Đăng nhập và phân quyền `Admin` / `Staff`
- Quản lý tài khoản nhân viên
- Quản lý hồ sơ khách hàng
- Cập nhật chỉ số tiêu thụ nước theo tháng
- Tự động sinh hóa đơn từ dữ liệu chỉ số
- Theo dõi tình trạng thanh toán hóa đơn
- Báo cáo thu phí theo tháng và khoảng thời gian

## 5. Cơ sở dữ liệu

Database sử dụng:

- `NuocSachBillingDb`

Chuỗi kết nối được cấu hình trong:

- `DuAnNuocSach.Web/appsettings.json`

Hệ thống hỗ trợ:

- tạo schema bằng script SQL,
- hoặc để ứng dụng tự seed dữ liệu mẫu khi khởi động.

## 6. Kết quả hiện tại

Phần mềm đã ở trạng thái có thể chạy và thao tác thực tế:

- build thành công,
- chạy được trên môi trường cục bộ,
- có dữ liệu mẫu,
- giao diện tiếng Việt có dấu,
- có đầy đủ các màn hình chính cho bài toán nước sạch.

## 7. Ghi chú hiện trạng

- Trong mã nguồn vẫn còn một số module cũ thuộc bài thi trắc nghiệm như `Exams`, `Questions`, `Subjects`, `ExamSessions`.
- Namespace `ThiTracNghiem.Web` vẫn còn được giữ ở nhiều file để tránh phát sinh refactor lớn trong giai đoạn hoàn thiện bài.
