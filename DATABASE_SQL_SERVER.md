# Dua Database vao SQL Server

Project này **không bắt buộc phải insert tay**.

App đã có sẵn:

- tạo database nếu chưa tồn tại
- tạo toàn bộ bảng
- seed dữ liệu mẫu

Việc của bạn chỉ là trỏ `connection string` sang SQL Server rồi chạy app một lần.

## Cach 1: Cach don gian nhat, de nghi dung

### Buoc 1: Sua connection string

Mở file:

- [appsettings.json](</c:/Users/Admin/OneDrive/Máy tính/SP_ALong/Thi_Trac_Nghiem/ThiTracNghiem.Web/appsettings.json>)

#### Neu dung SQL Server bang Windows Authentication

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=ThiTracNghiemDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

Hoặc nếu instance là `SQLEXPRESS`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=ThiTracNghiemDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

#### Neu dung SQL Server bang tai khoan `sa`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ThiTracNghiemDb;User Id=sa;Password=YourPassword123!;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

### Buoc 2: Chay app

```powershell
dotnet run --project .\ThiTracNghiem.Web\ThiTracNghiem.Web.csproj
```

Khi app chạy lần đầu:

- DB `ThiTracNghiemDb` sẽ được tạo
- bảng sẽ được tạo
- dữ liệu mẫu sẽ được insert tự động

## Du lieu mau duoc seed

Tai khoan:

- `admin / Admin@123`
- `giangvien / Teacher@123`
- `thisinh / Student@123`
- `thisinh2 / Student@123`

Mon hoc:

- `WEB101 - Lập trình Web`
- `DB201 - Cơ sở dữ liệu`

Ngoài ra còn có:

- bộ câu hỏi mẫu cho `WEB101`
- 2 kỳ thi mẫu

## Cach 2: Kiem tra du lieu da vao SQL Server chua

Sau khi chạy app, mở SSMS rồi chạy:

```sql
USE ThiTracNghiemDb;

SELECT COUNT(*) AS UsersCount FROM Users;
SELECT COUNT(*) AS SubjectsCount FROM Subjects;
SELECT COUNT(*) AS QuestionsCount FROM Questions;
SELECT COUNT(*) AS ExamSessionsCount FROM ExamSessions;
```

Bạn cũng có thể kiểm tra nhanh:

```sql
USE ThiTracNghiemDb;

SELECT Id, Username, FullName, Role FROM Users;
SELECT Id, Code, Name FROM Subjects;
SELECT Id, Title, SubjectId FROM ExamSessions;
```

## Neu muon tao lai DB tu dau

Trong SSMS:

```sql
DROP DATABASE IF EXISTS ThiTracNghiemDb;
```

Sau đó chạy lại app:

```powershell
dotnet run --project .\ThiTracNghiem.Web\ThiTracNghiem.Web.csproj
```

App sẽ tự tạo lại toàn bộ.

## Tai sao khong can viet script INSERT tay

Vì project đang dùng `PasswordHasher` để hash mật khẩu người dùng.

Nếu insert tay bằng SQL thuần:

- bạn phải có đúng chuỗi hash
- rất dễ sai
- không cần thiết vì app seed tự động rồi

Do đó cách đúng và sạch nhất là:

1. trỏ connection string vào SQL Server
2. chạy app một lần
3. để app tự tạo và tự insert dữ liệu
