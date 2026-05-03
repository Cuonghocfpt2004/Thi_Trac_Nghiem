# Hướng dẫn tra cứu chức năng

## 1. Đăng nhập hệ thống

- Mở ứng dụng web
- Truy cập trang đăng nhập
- Sử dụng một trong các tài khoản mẫu:
  - `admin / Admin@123`
  - `nhanvien1 / Staff@123`
  - `nhanvien2 / Staff@123`

Sau khi đăng nhập, người dùng được chuyển đến trang `Trung tâm điều hành`.

## 2. Trung tâm điều hành

Menu:

- `Điều hành`

Chức năng:

- xem tổng số nhân viên,
- xem số khách hàng,
- xem số bản ghi chỉ số tháng hiện tại,
- xem số hóa đơn chưa thanh toán,
- xem nhanh chỉ số và hóa đơn gần đây.

## 3. Quản lý nhân viên

Menu:

- `Nhân viên`

Chức năng:

- thêm tài khoản nhân viên,
- chỉnh sửa vai trò và trạng thái hoạt động,
- lọc theo vai trò và trạng thái.

Lưu ý:

- Chức năng này chủ yếu dành cho `Admin`.

## 4. Quản lý khách hàng

Menu:

- `Khách hàng`

Chức năng:

- thêm khách hàng mới,
- sửa hồ sơ khách hàng,
- khóa hồ sơ,
- tìm kiếm theo mã khách hàng, họ tên, địa chỉ, số đồng hồ.

## 5. Cập nhật chỉ số nước

Menu:

- `Ghi chỉ số`

Chức năng:

- tạo bản ghi chỉ số theo kỳ tháng,
- sửa bản ghi chỉ số,
- xóa bản ghi khi chưa phát sinh thanh toán hoàn tất,
- lọc theo tháng và từ khóa.

Hệ thống tự động:

- tính sản lượng tiêu thụ,
- tính tổng tiền,
- tạo hoặc cập nhật hóa đơn tương ứng.

## 6. Theo dõi hóa đơn

Menu:

- `Hóa đơn`

Chức năng:

- xem danh sách hóa đơn,
- lọc theo kỳ tháng,
- lọc theo trạng thái thanh toán,
- xem chi tiết hóa đơn,
- cập nhật hạn thanh toán,
- đánh dấu đã thu hoặc chuyển về chưa thu.

## 7. Báo cáo thu phí

Menu:

- `Báo cáo`

Chức năng:

- lọc theo từ khóa,
- lọc theo khoảng tháng,
- lọc theo trạng thái thanh toán,
- xem tổng số hóa đơn,
- xem tổng sản lượng tiêu thụ,
- xem doanh thu đã thu và chưa thu.

## 8. Các tệp liên quan

- `DuAnNuocSach.Web/Controllers`: luồng xử lý chức năng
- `DuAnNuocSach.Web/Views`: giao diện người dùng
- `DuAnNuocSach.Web/Data`: cấu hình dữ liệu và seed dữ liệu mẫu
- `DuAnNuocSach.Web/Services`: dịch vụ hỗ trợ
- `DbScripts/NuocSachBilling.sql`: script tạo database SQL Server

## 9. Lưu ý về cấu trúc repo

- Các chức năng nước sạch nằm ở các nhóm `Customers`, `MeterReadings`, `Bills`, `Reports`, `Users`, `Dashboard`, `Account`.
- Repo vẫn còn các nhóm cũ `Exams`, `Questions`, `Subjects`, `ExamSessions`; đây không phải luồng chính của hệ thống nước sạch hiện tại.
