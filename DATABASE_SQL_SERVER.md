# Hướng dẫn cấu hình SQL Server

## 1. Vị trí cấu hình

Chuỗi kết nối của ứng dụng nằm trong:

- `DuAnNuocSach.Web/appsettings.json`

Ví dụ cấu hình hiện tại:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=CUONG-2004\\SQLEXPRESS;Database=NuocSachBillingDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;Encrypt=False"
}
```

## 2. Database đang sử dụng

- Tên database: `NuocSachBillingDb`
- Project sử dụng: `DuAnNuocSach.Web/NuocSach.Web.csproj`
- Solution hiện có: `ThiTracNghiem.slnx`

## 3. Tạo database bằng script SQL

Script hiện tại:

- `DbScripts/NuocSachBilling.sql`

Chạy bằng `sqlcmd`:

```powershell
sqlcmd -S "CUONG-2004\SQLEXPRESS" -E -i "DbScripts\NuocSachBilling.sql"
```

Nếu dùng instance khác, thay giá trị `-S` cho phù hợp.

## 4. Tạo database bằng cách chạy ứng dụng

Khi khởi động, ứng dụng gọi:

- `DatabaseInitializer.InitializeAsync(...)`

Thành phần này sẽ:

- kiểm tra database,
- tạo bảng theo mô hình EF nếu cần,
- seed dữ liệu mẫu cho tài khoản, khách hàng, chỉ số và hóa đơn.

## 5. Lưu ý khi cấu hình

- Nếu dùng `Trusted_Connection=True`, tài khoản Windows hiện tại phải có quyền với SQL Server.
- Nếu dùng SQL Authentication, đổi chuỗi kết nối sang `User ID` và `Password`.
- Nên giữ `TrustServerCertificate=True` khi chạy cục bộ để tránh lỗi SSL trên máy phát triển.

## 6. Kiểm tra nhanh

Sau khi cấu hình xong, chạy:

```powershell
dotnet run --project DuAnNuocSach.Web\NuocSach.Web.csproj --urls http://localhost:5018
```

Nếu ứng dụng khởi động thành công và truy cập được `http://localhost:5018`, cấu hình SQL Server đã khớp.

## 7. Ghi chú cấu trúc hiện tại

- Database đang phục vụ bài toán nước sạch của project `DuAnNuocSach.Web`.
- Trong repo vẫn còn module cũ của bài thi trắc nghiệm, nhưng không phải phần DB chính đang được tài liệu này mô tả.
