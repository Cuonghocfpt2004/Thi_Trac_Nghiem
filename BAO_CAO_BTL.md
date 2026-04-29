# BÁO CÁO BÀI TẬP LỚN

## Thông tin chung

| Mục | Nội dung |
|---|---|
| Tên đề tài | Website Thi Trắc Nghiệm Trực Tuyến |
| Môn học | Lập trình Web |
| Công nghệ chính | ASP.NET Core MVC, Entity Framework Core, SQL Server |
| Nhóm / Sinh viên | [Điền họ tên, mã sinh viên, lớp] |
| Giảng viên hướng dẫn | [Điền tên giảng viên] |
| Năm học | [Điền năm học] |

> Ghi chú: file này được soạn theo đúng tinh thần của mẫu `LTWeb.CẤU TRÚC QUYỂN BÁO CÁO.docx`. Khi đưa sang Word, người dùng chỉ cần chỉnh định dạng, chèn ảnh chụp màn hình thực tế và cập nhật thông tin cá nhân/nhóm.

---

# CHƯƠNG 1: GIỚI THIỆU CHUNG

## 1.1. Giới thiệu bài toán

Trong bối cảnh học tập trực tuyến ngày càng phổ biến, nhu cầu tổ chức thi và kiểm tra qua web tăng mạnh. Các hình thức kiểm tra truyền thống bằng giấy có nhiều hạn chế như:

- Khó quản lý số lượng lớn thí sinh.
- Mất thời gian chấm bài thủ công.
- Khó tạo nhiều mã đề khác nhau.
- Khó thống kê kết quả theo từng môn học hoặc từng người học.
- Dễ phát sinh sai sót khi nhập điểm hoặc tổng hợp kết quả.

Đề tài “Website Thi Trắc Nghiệm Trực Tuyến” được xây dựng nhằm giải quyết các vấn đề trên bằng cách số hóa toàn bộ quy trình:

- Quản lý tài khoản người dùng.
- Quản lý môn học.
- Quản lý ngân hàng câu hỏi.
- Tạo kỳ thi theo cấu hình cụ thể.
- Sinh đề ngẫu nhiên cho từng lượt thi.
- Cho phép làm bài trực tiếp trên trình duyệt.
- Chấm điểm tự động.
- Lưu kết quả và xem lại bài làm.

Điểm nổi bật của đề tài là hệ thống không chỉ hỗ trợ câu hỏi trắc nghiệm nhiều lựa chọn, mà còn hỗ trợ thêm câu hỏi tự nhập đáp án ngắn. Nhờ đó, website phù hợp hơn với nhiều kiểu nội dung kiểm tra khác nhau.

Ngoài ra, đề tài còn chú trọng đến tính phân quyền. Các vai trò chính trong hệ thống gồm:

- `Admin`: quản trị toàn bộ hệ thống.
- `Teacher`: quản lý các môn học, câu hỏi, kỳ thi trong phạm vi được giao.
- `Student`: tham gia làm bài thi và xem kết quả.

Như vậy, bài toán không chỉ là “làm bài thi online” mà còn là một hệ thống quản trị thi cử quy mô nhỏ nhưng đầy đủ các thành phần chính của một ứng dụng web nghiệp vụ.

## 1.2. Đánh giá các đề tài/sản phẩm tương tự, liên quan

Khi khảo sát các hệ thống liên quan, có thể thấy có ba nhóm sản phẩm phổ biến:

### 1.2.1. Các website luyện thi trắc nghiệm trực tuyến

Ví dụ điển hình là các website chuyên cho người học làm bài online theo chủ đề, môn học hoặc đề thi mẫu. Nhóm này có ưu điểm:

- Giao diện đơn giản, tập trung vào trải nghiệm làm bài.
- Hỗ trợ nhiều đề thi và nhiều nhóm kiến thức.
- Người dùng dễ tiếp cận, ít thao tác.

Tuy nhiên, hạn chế thường gặp là:

- Thiên về phía người học hơn là phía quản trị nội dung.
- Chức năng quản lý môn học và quản lý câu hỏi không phải lúc nào cũng mở rộng tốt.
- Khó tùy biến sâu theo mô hình phân quyền của một đơn vị đào tạo.

### 1.2.2. Các hệ thống LMS như Moodle

Nhóm hệ thống này mạnh ở tính đầy đủ và có khả năng triển khai quy mô lớn:

- Có quản lý người dùng, khóa học, bài kiểm tra.
- Có thống kê và nhiều loại hoạt động học tập.
- Có mức độ tùy chỉnh cao.

Nhược điểm:

- Giao diện và luồng thao tác có thể phức tạp với bài tập lớn môn học.
- Cấu hình ban đầu nặng hơn.
- Phạm vi chức năng lớn hơn yêu cầu của bài toán nên có thể gây rối nếu chỉ cần một hệ thống thi trắc nghiệm gọn.

### 1.2.3. Các công cụ kiểm tra đơn giản như Google Forms

Ưu điểm:

- Tạo biểu mẫu cực nhanh.
- Dễ sử dụng.
- Phù hợp với kiểm tra đơn giản hoặc khảo sát.

Nhược điểm:

- Hạn chế về phân quyền nghiệp vụ.
- Không chuyên biệt cho quản lý ngân hàng câu hỏi theo môn học.
- Khó mô hình hóa kỳ thi với các tiêu chí như sinh đề theo số câu hoặc tổng điểm.

### 1.2.4. Đánh giá vị trí của đề tài

So với các sản phẩm trên, đề tài này được định vị ở mức:

- Gọn hơn hệ thống LMS lớn.
- Chuyên biệt hơn các công cụ khảo sát đơn giản.
- Có cấu trúc quản trị nội dung tốt hơn các website chỉ phục vụ luyện đề.

Nói cách khác, hệ thống được thiết kế đúng với mục tiêu của một bài tập lớn: vừa có phần quản trị, vừa có phần vận hành thi trực tuyến, vừa thể hiện được thiết kế dữ liệu, bảo mật cơ bản và xử lý nghiệp vụ web.

## 1.3. Mục tiêu của đề tài

Mục tiêu tổng quát của đề tài là xây dựng một website thi trắc nghiệm trực tuyến có thể chạy được trên nền web, đáp ứng đầy đủ các chức năng cốt lõi của bài toán.

Các mục tiêu cụ thể gồm:

### 1.3.1. Mục tiêu chức năng

- Xây dựng hệ thống đăng nhập và phân quyền.
- Quản lý tài khoản người dùng.
- Quản lý môn học.
- Quản lý ngân hàng câu hỏi theo từng môn.
- Hỗ trợ ít nhất hai loại câu hỏi:
  - Trắc nghiệm.
  - Tự nhập đáp án.
- Quản lý kỳ thi.
- Sinh đề ngẫu nhiên theo:
  - Số câu mục tiêu.
  - Tổng điểm mục tiêu.
- Cho phép học sinh làm bài thi online trong thời gian giới hạn.
- Tự động chấm điểm và hiển thị kết quả.

### 1.3.2. Mục tiêu kỹ thuật

- Sử dụng ASP.NET Core MVC để triển khai website.
- Sử dụng SQL Server để lưu trữ dữ liệu.
- Tổ chức code theo mô hình rõ ràng, dễ bảo trì.
- Tách logic nghiệp vụ sinh đề thành service riêng.
- Có validation ở cả client-side và server-side.
- Có bảo vệ anti-forgery cho form POST.
- Có hash mật khẩu thay vì lưu plain text.

### 1.3.3. Mục tiêu trải nghiệm người dùng

- Giao diện dễ nhìn, dễ thao tác.
- Responsive cơ bản trên desktop và mobile.
- Hiển thị rõ vai trò và luồng thao tác của từng nhóm người dùng.
- Các màn hình quản trị có danh sách, bộ lọc, form nhập liệu rõ ràng.

## 1.4. Phân công nhiệm vụ

Nếu nhóm có nhiều thành viên, có thể dùng bảng sau để điền:

| STT | Họ tên | Mã sinh viên | Công việc phụ trách |
|---|---|---|---|
| 1 | [Điền] | [Điền] | Phân tích yêu cầu, xây dựng CSDL, phần đăng nhập, dashboard |
| 2 | [Điền] | [Điền] | Quản lý môn học, quản lý câu hỏi |
| 3 | [Điền] | [Điền] | Quản lý kỳ thi, luồng làm bài và kết quả |
| 4 | [Điền] | [Điền] | Giao diện, kiểm thử, hoàn thiện tài liệu |

Nếu làm cá nhân, có thể trình bày như sau:

- Sinh viên thực hiện toàn bộ các phần:
  - Phân tích yêu cầu.
  - Thiết kế dữ liệu.
  - Lập trình backend.
  - Lập trình giao diện.
  - Kiểm thử chức năng.
  - Viết báo cáo.

---

# CHƯƠNG 2: XÁC ĐỊNH YÊU CẦU

## 2.1. Yêu cầu chức năng

Hệ thống cần đáp ứng các yêu cầu chức năng sau:

### 2.1.1. Nhóm chức năng xác thực và phân quyền

- Người dùng có thể đăng nhập bằng tài khoản.
- Người dùng có thể đăng xuất.
- Hệ thống nhận diện vai trò của người dùng.
- Hệ thống chỉ hiển thị chức năng phù hợp với từng vai trò.

### 2.1.2. Nhóm chức năng quản lý tài khoản

- Admin xem danh sách tài khoản.
- Admin lọc tài khoản theo vai trò và trạng thái.
- Admin tạo tài khoản mới.
- Admin chỉnh sửa thông tin tài khoản.
- Admin có thể đặt lại mật khẩu bằng cách nhập mật khẩu mới.

### 2.1.3. Nhóm chức năng quản lý môn học

- Admin và Teacher xem danh sách môn học.
- Admin xem toàn bộ môn học.
- Teacher chỉ xem môn học mình phụ trách.
- Admin và Teacher có thể thêm môn học.
- Admin và Teacher có thể sửa môn học.
- Admin có thể phân công giáo viên phụ trách.
- Có trang chi tiết môn học hiển thị:
  - Thông tin môn học.
  - Danh sách câu hỏi.
  - Danh sách kỳ thi.

### 2.1.4. Nhóm chức năng quản lý câu hỏi

- Admin và Teacher xem danh sách câu hỏi.
- Có thể lọc câu hỏi theo môn học.
- Có thể tạo câu hỏi mới.
- Có thể sửa câu hỏi.
- Hỗ trợ:
  - Câu hỏi trắc nghiệm 4 lựa chọn.
  - Câu hỏi tự nhập đáp án.
- Có thể khai báo giải thích cho đáp án.
- Có thể bật/tắt trạng thái hoạt động của câu hỏi.

### 2.1.5. Nhóm chức năng quản lý kỳ thi

- Admin và Teacher xem danh sách kỳ thi.
- Có thể lọc kỳ thi theo môn học.
- Có thể tạo kỳ thi mới.
- Có thể sửa kỳ thi.
- Kỳ thi có các thông tin:
  - Môn thi.
  - Tên kỳ thi.
  - Mô tả.
  - Thời lượng.
  - Thời gian bắt đầu.
  - Thời gian kết thúc.
  - Chế độ sinh đề.
  - Trạng thái công khai.
  - Có đảo đáp án hay không.

### 2.1.6. Nhóm chức năng làm bài thi

- Student xem các kỳ thi đang mở.
- Student bắt đầu thi.
- Mỗi student chỉ có 1 attempt cho 1 kỳ thi.
- Nếu đang làm dở, student quay lại đúng attempt cũ.
- Nếu đã nộp bài, student không được tạo attempt mới.
- Khi làm bài:
  - Hệ thống hiển thị thời gian còn lại.
  - Hệ thống hiển thị danh sách câu hỏi.
  - Student chọn đáp án hoặc nhập đáp án.
- Khi hết giờ:
  - Bài thi tự động nộp.

### 2.1.7. Nhóm chức năng chấm điểm và kết quả

- Hệ thống tự chấm sau khi nộp bài.
- Hệ thống tính điểm từng câu.
- Hệ thống tính tổng điểm bài làm.
- Hệ thống hiển thị:
  - Trạng thái bài thi.
  - Điểm đạt được.
  - Đáp án đúng/sai.
  - Giải thích đáp án (nếu có).

## 2.2. Yêu cầu phi chức năng

### 2.2.1. Yêu cầu về công nghệ

- Hệ thống phải được xây dựng bằng ASP.NET.
- Dữ liệu phải lưu bằng SQL Server.

### 2.2.2. Yêu cầu về giao diện

- Giao diện rõ ràng, dễ thao tác.
- Có responsive cơ bản.
- Có tính nhất quán giữa các trang.

### 2.2.3. Yêu cầu về hiệu năng

- Tốc độ phản hồi phải đủ nhanh với quy mô bài tập lớn.
- Truy vấn phải có sắp xếp, lọc và phân trang ở các danh sách chính.

### 2.2.4. Yêu cầu về độ đúng nghiệp vụ

- Không cho teacher truy cập dữ liệu ngoài phạm vi môn học của mình.
- Không cho student xem bài thi của người khác.
- Không cho student thi ngoài thời gian cho phép.
- Không cho tạo kỳ thi với target vượt quá kho câu hỏi.

### 2.2.5. Yêu cầu về an toàn hệ thống

- Không lưu mật khẩu dạng văn bản thuần.
- Form POST cần chống CSRF.
- Các chức năng quan trọng cần phân quyền.
- Không được chỉ ẩn menu mà phải chặn cả đường dẫn truy cập trực tiếp.

---

# CHƯƠNG 3: PHÂN TÍCH & THIẾT KẾ

## 3.1. Phân tích hệ thống về chức năng

### 3.1.1. Tác nhân trong hệ thống

Hệ thống có 3 tác nhân chính:

- `Admin`
- `Teacher`
- `Student`

### 3.1.2. Vai trò của từng tác nhân

#### Admin

- Quản lý tài khoản.
- Quản lý toàn bộ môn học.
- Quản lý toàn bộ câu hỏi.
- Quản lý toàn bộ kỳ thi.
- Theo dõi tổng quan hệ thống.

#### Teacher

- Quản lý các môn học được giao.
- Quản lý câu hỏi thuộc các môn đó.
- Quản lý kỳ thi thuộc các môn đó.
- Theo dõi lịch sử làm bài của sinh viên trong các kỳ thi liên quan.

#### Student

- Đăng nhập hệ thống.
- Xem danh sách kỳ thi đang mở.
- Tham gia làm bài.
- Xem kết quả.

### 3.1.3. Các ca sử dụng chính

#### Use case nhóm Admin

- Đăng nhập.
- Xem dashboard.
- Quản lý tài khoản.
- Quản lý môn học.
- Quản lý câu hỏi.
- Quản lý kỳ thi.

#### Use case nhóm Teacher

- Đăng nhập.
- Xem dashboard.
- Quản lý môn học trong phạm vi được giao.
- Quản lý câu hỏi trong phạm vi được giao.
- Quản lý kỳ thi trong phạm vi được giao.

#### Use case nhóm Student

- Đăng nhập.
- Xem kỳ thi đang mở.
- Bắt đầu thi.
- Làm bài.
- Nộp bài.
- Xem kết quả.

### 3.1.4. Luồng chức năng tổng quát

Luồng tổng quát của hệ thống:

1. Người dùng đăng nhập.
2. Hệ thống xác định vai trò.
3. Hệ thống chuyển người dùng đến dashboard tương ứng.
4. Nếu là Admin hoặc Teacher:
   - Quản trị dữ liệu hệ thống.
5. Nếu là Student:
   - Chọn kỳ thi.
   - Làm bài.
   - Nhận kết quả.

## 3.2. Phân tích và thiết kế hệ thống về dữ liệu

### 3.2.1. Danh sách thực thể chính

Hệ thống sử dụng 7 thực thể chính:

1. `AppUser`
2. `Subject`
3. `Question`
4. `QuestionOption`
5. `ExamSession`
6. `ExamAttempt`
7. `ExamAttemptQuestion`

### 3.2.2. Quan hệ giữa các thực thể

- Một `AppUser` có thể phụ trách nhiều `Subject`.
- Một `Subject` có nhiều `Question`.
- Một `Question` có nhiều `QuestionOption`.
- Một `Subject` có nhiều `ExamSession`.
- Một `ExamSession` có nhiều `ExamAttempt`.
- Một `ExamAttempt` có nhiều `ExamAttemptQuestion`.

### 3.2.3. Mô hình dữ liệu mức nghiệp vụ

Có thể mô tả logic dữ liệu như sau:

- `AppUser` là gốc của xác thực và phân quyền.
- `Subject` là trục chính để gom nội dung.
- `Question` thuộc về `Subject`.
- `ExamSession` cũng thuộc về `Subject`.
- Khi student bắt đầu thi, hệ thống không dùng trực tiếp `Question` để chấm, mà tạo snapshot sang `ExamAttemptQuestion`.
- Kết quả thực tế được lưu ở `ExamAttempt`.

### 3.2.4. Ý nghĩa thiết kế snapshot đề thi

Đây là một quyết định thiết kế rất quan trọng.

Nếu hệ thống chỉ lưu khóa ngoại về câu hỏi gốc mà không snapshot nội dung, thì:

- Sau này giáo viên sửa nội dung câu hỏi.
- Hoặc sửa đáp án đúng.
- Thì bài thi cũ có thể bị sai kết quả hoặc sai lịch sử hiển thị.

Để tránh điều đó, hệ thống lưu sang `ExamAttemptQuestion` các dữ liệu:

- Nội dung câu hỏi.
- Danh sách đáp án.
- Đáp án đúng.
- Giải thích.
- Điểm số.

Nhờ vậy, bài thi sau khi được sinh ra là độc lập với ngân hàng câu hỏi gốc.

### 3.2.5. Một số ràng buộc dữ liệu quan trọng

- `Username` unique.
- `Subject.Code` unique.
- `ExamAttempt` unique theo `(ExamSessionId, StudentUserId)`.
- Các cột text chính có giới hạn độ dài.
- Các quan hệ dùng `DeleteBehavior` phù hợp để tránh mất dữ liệu không kiểm soát.

## 3.3. Thiết kế hệ thống về giao diện

### 3.3.1. Nguyên tắc thiết kế giao diện

Hệ thống được thiết kế theo các nguyên tắc:

- Dễ dùng.
- Dễ quét thông tin.
- Hành động chính luôn nổi bật.
- Tách rõ khu vực quản trị và khu vực làm bài.
- Ưu tiên luồng thao tác ngắn.

### 3.3.2. Cấu trúc giao diện tổng

Giao diện được tổ chức theo:

- `Layout` dùng chung:
  - Header
  - Menu điều hướng
  - Khu vực hiển thị thông báo
  - Footer
- Các trang nội dung bên trong:
  - Trang chủ
  - Đăng nhập
  - Dashboard
  - Các trang danh sách
  - Các trang form
  - Trang làm bài
  - Trang kết quả

### 3.3.3. Thiết kế theo vai trò

#### Với Admin/Teacher

- Giao diện thiên về quản trị:
  - Card thông tin
  - Bảng dữ liệu
  - Form nhập liệu
  - Bộ lọc và phân trang

#### Với Student

- Giao diện thiên về tác vụ thi:
  - Danh sách kỳ thi có thể dự
  - Đồng hồ đếm ngược
  - Câu hỏi hiển thị rõ ràng
  - Nút nộp bài dễ thấy

### 3.3.4. Responsive

Giao diện có responsive cơ bản:

- Trên desktop:
  - Bố cục chia cột rõ.
- Trên mobile:
  - Các block chuyển về 1 cột.
  - Các card, form, bảng được co giãn phù hợp.

## 3.4. Thiết kế đảm bảo an toàn cho hệ thống

### 3.4.1. Bảo vệ xác thực

- Đăng nhập qua cookie authentication.
- Cookie có thời hạn 8 giờ.
- Có phân biệt user theo claim.

### 3.4.2. Bảo vệ mật khẩu

- Không lưu mật khẩu plain text.
- Dùng `PasswordHasher<AppUser>` để băm mật khẩu.

### 3.4.3. Bảo vệ form

- Toàn bộ form `POST` được áp `AutoValidateAntiforgeryToken`.
- Điều này giảm nguy cơ CSRF.

### 3.4.4. Bảo vệ dữ liệu theo quyền

- Admin có quyền toàn cục.
- Teacher chỉ được thao tác trong phạm vi subject phụ trách.
- Student chỉ được thao tác với attempt của chính mình.

### 3.4.5. Bảo vệ luồng thi

- Chỉ được thi nếu kỳ thi đã publish.
- Chỉ được thi trong khung thời gian hợp lệ.
- Mỗi student chỉ có 1 attempt/1 kỳ thi.
- Nếu hết giờ thì hệ thống tự nộp.

---

# CHƯƠNG 4: MỘT SỐ CHỨC NĂNG CHÍNH

> Theo mẫu, mỗi người trình bày tối thiểu 2 chức năng (web page) do mình phụ trách. Trong báo cáo này, phần minh họa được trình bày theo hướng đầy đủ hơn để có thể dùng trực tiếp cho bài nộp.  
> Ở mỗi mục dưới đây, cần chèn ảnh chụp thực tế sau khi chạy project:
>
> - Ảnh giao diện Desktop
> - Ảnh giao diện Mobile
>
> Có thể chụp từ chính project đang chạy và thay vào vị trí placeholder.

## 4.1. Trang chủ

### 4.1.1. Mục đích

Trang chủ là điểm bắt đầu của người dùng khi truy cập hệ thống. Mục tiêu của trang này là:

- Giới thiệu tổng quan đề tài.
- Nêu các nhóm người dùng chính.
- Nêu các chức năng trọng tâm.
- Điều hướng người dùng đến trang đăng nhập hoặc dashboard.

### 4.1.2. Hình ảnh thực tế của trang

- `[Chèn Hình 4.1 - Trang chủ trên Desktop]`
- `[Chèn Hình 4.2 - Trang chủ trên Mobile]`

### 4.1.3. Mã lệnh phía client

File chính:

- `Views/Home/Index.cshtml`
- `wwwroot/css/site.css`

Điểm nổi bật phía client:

- Dùng Razor View để hiển thị nội dung động như số lượng môn học, số câu hỏi, số kỳ thi.
- Sử dụng các khối giao diện:
  - `hero-panel`
  - `metric-card`
  - `process-card`
- Dùng điều kiện:
  - Nếu đã đăng nhập thì hiện nút vào dashboard.
  - Nếu chưa đăng nhập thì hiện nút đăng nhập.

Đoạn mã tiêu biểu:

```cshtml
@if (User.Identity?.IsAuthenticated == true)
{
    <a class="btn btn-accent" asp-controller="Dashboard" asp-action="Index">Vào bảng điều khiển</a>
}
else
{
    <a class="btn btn-accent" asp-controller="Account" asp-action="Login">Đăng nhập hệ thống</a>
}
```

### 4.1.4. Mã lệnh xử lý tương ứng phía server

Luồng server cho trang chủ đến từ:

- `HomeController`

Phía server cần chuẩn bị các biến thống kê để view hiển thị:

- `ViewBag.SubjectCount`
- `ViewBag.QuestionCount`
- `ViewBag.ExamSessionCount`

Ý nghĩa:

- View chỉ chịu trách nhiệm trình bày.
- Controller chịu trách nhiệm truy vấn dữ liệu và gán biến.

## 4.2. Trang đăng nhập

### 4.2.1. Mục đích

Trang đăng nhập là cổng vào hệ thống cho cả ba vai trò:

- Admin
- Teacher
- Student

Trang này cần đảm bảo:

- Dễ nhập liệu.
- Có validation.
- Có thông báo lỗi đúng khi sai tài khoản hoặc mật khẩu.
- Sau khi đăng nhập, hệ thống chuyển đúng về dashboard hoặc trang được yêu cầu trước đó.

### 4.2.2. Hình ảnh thực tế của trang

- `[Chèn Hình 4.3 - Trang đăng nhập trên Desktop]`
- `[Chèn Hình 4.4 - Trang đăng nhập trên Mobile]`

### 4.2.3. Mã lệnh phía client

File chính:

- `Views/Account/Login.cshtml`

Đặc điểm:

- Sử dụng `asp-for` để bind dữ liệu.
- Có `asp-validation-summary` để hiển thị lỗi tổng quát.
- Có `_ValidationScriptsPartial` để bật validation phía client.

Đoạn mã tiêu biểu:

```cshtml
<form asp-action="Login" method="post" class="mt-4">
    <input asp-for="ReturnUrl" type="hidden" />
    <div asp-validation-summary="ModelOnly" class="text-danger mb-3"></div>

    <div class="mb-3">
        <label asp-for="Username" class="form-label">Tên đăng nhập</label>
        <input asp-for="Username" class="form-control form-control-lg" />
        <span asp-validation-for="Username" class="text-danger"></span>
    </div>
</form>
```

### 4.2.4. Mã lệnh xử lý tương ứng phía server

File:

- `Controllers/AccountController.cs`

Các bước xử lý:

1. Kiểm tra `ModelState`.
2. Normalize username.
3. Tìm user active trong database.
4. Verify password hash.
5. Tạo `ClaimsIdentity`.
6. Gọi `SignInAsync`.
7. Redirect theo `ReturnUrl` hoặc về dashboard.

Đoạn mã tiêu biểu:

```csharp
var verifyResult = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);
if (verifyResult == PasswordVerificationResult.Failed)
{
    ModelState.AddModelError(string.Empty, "Tài khoản hoặc mật khẩu không đúng.");
    return View(model);
}
```

Đoạn tạo claim:

```csharp
var claims = new List<Claim>
{
    new(ClaimTypes.NameIdentifier, user.Id.ToString()),
    new(ClaimTypes.Name, user.Username),
    new(ClaimTypes.GivenName, user.FullName),
    new(ClaimTypes.Role, user.Role),
};
```

## 4.3. Trang tạo/sửa câu hỏi

### 4.3.1. Mục đích

Trang này phục vụ Admin và Teacher quản lý ngân hàng câu hỏi.

Trang phải đáp ứng:

- Nhập được câu hỏi theo môn học.
- Chọn loại câu hỏi.
- Nhập điểm số.
- Nhập giải thích.
- Nếu là trắc nghiệm thì nhập 4 đáp án và chọn đáp án đúng.
- Nếu là tự nhập thì nhập đáp án đúng dạng text.

### 4.3.2. Hình ảnh thực tế của trang

- `[Chèn Hình 4.5 - Form câu hỏi trên Desktop]`
- `[Chèn Hình 4.6 - Form câu hỏi trên Mobile]`

### 4.3.3. Mã lệnh phía client

File:

- `Views/Questions/Form.cshtml`

Điểm quan trọng phía client:

- Dùng `asp-for` và `Html.GetEnumSelectList<QuestionType>()`.
- Có hai block giao diện:
  - Block cho trắc nghiệm.
  - Block cho tự nhập.
- JavaScript inline sẽ ẩn/hiện block theo loại câu hỏi.

Đoạn mã JavaScript tiêu biểu:

```html
<script>
    (() => {
        const typeSelect = document.getElementById("Type");
        const choiceBlock = document.querySelector("[data-choice-block]");
        const shortAnswerBlock = document.querySelector("[data-short-answer-block]");

        const updateVisibility = () => {
            const isShortAnswer = typeSelect.value === "@((int)QuestionType.ShortAnswer)";
            choiceBlock.style.display = isShortAnswer ? "none" : "";
            shortAnswerBlock.style.display = isShortAnswer ? "" : "none";
        };

        updateVisibility();
        typeSelect.addEventListener("change", updateVisibility);
    })();
</script>
```

Ý nghĩa:

- Giao diện phản ứng ngay khi người dùng đổi loại câu hỏi.
- Tránh việc hiển thị cùng lúc quá nhiều trường không cần thiết.

### 4.3.4. Mã lệnh xử lý tương ứng phía server

Files:

- `Models/Questions/QuestionFormViewModel.cs`
- `Controllers/QuestionsController.cs`

Validation ở ViewModel:

- Nếu là trắc nghiệm:
  - Bắt buộc chọn đáp án đúng.
  - 4 đáp án không được để trống.
- Nếu là tự nhập:
  - Bắt buộc có `CorrectTextAnswer`.

Đoạn code tiêu biểu ở ViewModel:

```csharp
if (Type == QuestionType.ShortAnswer && string.IsNullOrWhiteSpace(CorrectTextAnswer))
{
    yield return new ValidationResult("Bạn cần nhập đáp án đúng cho câu tự nhập.", [nameof(CorrectTextAnswer)]);
}
```

Đoạn xử lý tạo câu hỏi:

```csharp
var question = new Question
{
    SubjectId = model.SubjectId,
    Content = model.Content.Trim(),
    Type = model.Type,
    Points = model.Points,
    CorrectTextAnswer = model.Type == QuestionType.ShortAnswer ? model.CorrectTextAnswer?.Trim() : null,
    Explanation = model.Explanation?.Trim(),
    IsActive = model.IsActive,
    CreatedAt = DateTime.Now,
    Options = BuildOptions(model),
};
```

## 4.4. Trang tạo/sửa kỳ thi

### 4.4.1. Mục đích

Trang này cho phép Admin/Teacher cấu hình kỳ thi.

Thông tin cần nhập:

- Môn thi
- Tên kỳ thi
- Mô tả
- Thời lượng
- Thời gian bắt đầu
- Thời gian kết thúc
- Cách sinh đề
- Số câu mục tiêu hoặc tổng điểm mục tiêu
- Có công khai hay không
- Có đảo đáp án hay không

### 4.4.2. Hình ảnh thực tế của trang

- `[Chèn Hình 4.7 - Form kỳ thi trên Desktop]`
- `[Chèn Hình 4.8 - Form kỳ thi trên Mobile]`

### 4.4.3. Mã lệnh phía client

File:

- `Views/ExamSessions/Form.cshtml`

Điểm mạnh phía client:

- Dùng `datetime-local` cho thời gian bắt đầu và kết thúc.
- Dùng `Html.GetEnumSelectList<ExamAssemblyMode>()`.
- JavaScript ẩn/hiện field theo chế độ sinh đề.

Đoạn JavaScript:

```html
<script>
    (() => {
        const assemblyMode = document.getElementById("AssemblyMode");
        const questionCountBlock = document.querySelector("[data-question-count-block]");
        const targetScoreBlock = document.querySelector("[data-target-score-block]");

        const updateMode = () => {
            const byQuestionCount = assemblyMode.value === "@((int)ExamAssemblyMode.QuestionCount)";
            questionCountBlock.style.display = byQuestionCount ? "" : "none";
            targetScoreBlock.style.display = byQuestionCount ? "none" : "";
        };

        updateMode();
        assemblyMode.addEventListener("change", updateMode);
    })();
</script>
```

### 4.4.4. Mã lệnh xử lý tương ứng phía server

Files:

- `Models/ExamSessions/ExamSessionFormViewModel.cs`
- `Controllers/ExamSessionsController.cs`

Validation tại ViewModel:

- `EndsAt` phải sau `StartsAt`.
- Nếu sinh theo số câu thì phải có `TargetQuestionCount`.
- Nếu sinh theo tổng điểm thì phải có `TargetScore`.

Validation nghiệp vụ tại Controller:

- Không cho target vượt quá kho câu hỏi của môn.

Đoạn code tiêu biểu:

```csharp
if (model.AssemblyMode == ExamAssemblyMode.QuestionCount &&
    model.TargetQuestionCount.HasValue &&
    model.TargetQuestionCount.Value > questionCount)
{
    ModelState.AddModelError(nameof(model.TargetQuestionCount), "Kho câu hỏi hiện không đủ số câu để sinh đề.");
}
```

## 4.5. Trang làm bài thi

### 4.5.1. Mục đích

Đây là trang quan trọng nhất đối với student. Trang làm bài phải:

- Hiển thị thông tin kỳ thi.
- Hiển thị đồng hồ đếm ngược.
- Hiển thị danh sách câu hỏi.
- Cho phép trả lời cả câu trắc nghiệm và câu tự nhập.
- Cho phép nộp bài thủ công.
- Tự nộp khi hết giờ.

### 4.5.2. Hình ảnh thực tế của trang

- `[Chèn Hình 4.9 - Trang làm bài trên Desktop]`
- `[Chèn Hình 4.10 - Trang làm bài trên Mobile]`

### 4.5.3. Mã lệnh phía client

File:

- `Views/Exams/Take.cshtml`

Phía client gồm:

- Form chứa toàn bộ câu trả lời.
- Radio button cho câu trắc nghiệm.
- Input text cho câu tự nhập.
- Đồng hồ đếm ngược bằng JavaScript.

Đoạn code đồng hồ:

```html
<script>
    (() => {
        const countdown = document.getElementById("countdown");
        const form = document.getElementById("exam-form");
        let remaining = @Model.RemainingSeconds;

        const tick = () => {
            const hours = String(Math.floor(remaining / 3600)).padStart(2, "0");
            const minutes = String(Math.floor((remaining % 3600) / 60)).padStart(2, "0");
            const seconds = String(remaining % 60).padStart(2, "0");
            countdown.textContent = `${hours}:${minutes}:${seconds}`;

            if (remaining <= 0) {
                form.submit();
                return;
            }

            remaining -= 1;
            window.setTimeout(tick, 1000);
        };

        tick();
    })();
</script>
```

Ý nghĩa:

- Giao diện luôn cho student biết còn bao nhiêu thời gian.
- Khi thời gian bằng 0, form sẽ submit tự động.

### 4.5.4. Mã lệnh xử lý tương ứng phía server

File:

- `Controllers/ExamsController.cs`

Các điểm quan trọng:

- Action `Start()` sinh attempt đầu tiên.
- Action `Take()` kiểm tra quyền và kiểm tra hết giờ.
- Action `Submit()` nhận dữ liệu và finalize bài thi.

Đoạn logic khi bắt đầu thi:

```csharp
var attemptQuestions = examGenerationService.BuildAttemptQuestions(session, availableQuestions);

var attempt = new ExamAttempt
{
    ExamSessionId = session.Id,
    StudentUserId = currentUserId.Value,
    Status = AttemptStatus.InProgress,
    StartedAt = now,
    DueAt = now.AddMinutes(session.DurationMinutes),
    TotalPossibleScore = attemptQuestions.Sum(x => x.Points),
    Questions = attemptQuestions.ToList(),
};
```

## 4.6. Trang kết quả bài thi

### 4.6.1. Mục đích

Trang kết quả giúp student và giảng viên xem:

- Tổng điểm.
- Thời gian bắt đầu và nộp bài.
- Kết quả đúng/sai từng câu.
- Đáp án đúng.
- Giải thích cho câu hỏi.

### 4.6.2. Hình ảnh thực tế của trang

- `[Chèn Hình 4.11 - Trang kết quả trên Desktop]`
- `[Chèn Hình 4.12 - Trang kết quả trên Mobile]`

### 4.6.3. Mã lệnh phía client

File:

- `Views/Exams/Result.cshtml`

Trang kết quả sử dụng Razor để render:

- Từng câu hỏi.
- Từng đáp án.
- Màu sắc đúng/sai.
- Khối giải thích.

Đoạn mã tiêu biểu:

```cshtml
<span class="badge rounded-pill @(item.IsCorrect ? "text-bg-success" : "text-bg-danger")">
    @(item.IsCorrect ? "Đúng" : "Sai")
</span>
```

Với câu trắc nghiệm:

- Đáp án đúng được tô kiểu `correct`.
- Đáp án chọn sai được tô kiểu `wrong`.

### 4.6.4. Mã lệnh xử lý tương ứng phía server

File:

- `Controllers/ExamsController.cs`

Action `Result()`:

- Load attempt của đúng student.
- Build `ExamResultViewModel`.
- Trả về toàn bộ thông tin cần hiển thị.

Action `FinalizeAttempt(...)`:

- Ghi đáp án người dùng.
- Chấm đúng/sai.
- Tính `AwardedPoints`.
- Tính `AutoScoredPoints`.
- Gán `FinalScore`.

Đoạn chấm điểm tiêu biểu:

```csharp
if (question.Type == QuestionType.MultipleChoice)
{
    question.SelectedOptionIndex = input?.SelectedOptionIndex;
    question.AnswerText = null;
    question.IsCorrect = question.SelectedOptionIndex.HasValue &&
                         question.SelectedOptionIndex == question.CorrectOptionIndex;
}
else
{
    question.AnswerText = input?.AnswerText?.Trim();
    question.SelectedOptionIndex = null;
    question.IsCorrect = Normalize(question.AnswerText) == Normalize(question.CorrectTextAnswer);
}

question.AwardedPoints = question.IsCorrect ? question.Points : 0;
```

---

# CHƯƠNG 5: KẾT LUẬN

## 5.1. Những gì đã hoàn thành

So với mục tiêu đề ra và yêu cầu của bài tập lớn, đề tài đã hoàn thành các phần chính sau:

- Xây dựng được website ASP.NET Core MVC hoàn chỉnh.
- Kết nối và lưu trữ dữ liệu bằng SQL Server.
- Cài đặt được hệ thống xác thực bằng cookie.
- Cài đặt được phân quyền:
  - Admin
  - Teacher
  - Student
- Xây dựng được quản lý:
  - Tài khoản
  - Môn học
  - Câu hỏi
  - Kỳ thi
- Hỗ trợ 2 loại câu hỏi:
  - Trắc nghiệm
  - Tự nhập đáp án
- Xây dựng được cơ chế sinh đề:
  - Theo số câu
  - Theo tổng điểm
- Xây dựng được luồng:
  - Bắt đầu thi
  - Làm bài
  - Tự nộp khi hết giờ
  - Nộp bài thủ công
  - Xem kết quả
- Hoàn thiện dữ liệu seed để demo thực tế.
- Hoàn thiện giao diện responsive cơ bản.
- Hoàn thiện tài liệu kỹ thuật và tài liệu mô tả hệ thống.

## 5.2. Những gì chưa hoàn thành

Một số phần có thể mở rộng thêm nhưng chưa triển khai trong phạm vi bài tập lớn:

- Chưa có chức năng xóa dữ liệu trên giao diện.
- Chưa có upload/import câu hỏi từ file.
- Chưa có dashboard biểu đồ thống kê nâng cao.
- Chưa dùng EF Core Migration trong luồng chạy chính.
- Chưa có phân hệ báo cáo in ấn hoặc export Excel/PDF tự động.
- Chưa có audit log chi tiết cho thao tác người dùng.

Các nội dung trên không làm hệ thống sai yêu cầu chính của đề bài, nhưng là hướng phát triển tiếp theo để hệ thống hoàn thiện hơn.

## 5.3. Đánh giá ưu điểm của website

- Cấu trúc project rõ ràng theo mô hình MVC.
- Dữ liệu được thiết kế hợp lý, có tính mở rộng.
- Có phân quyền và giới hạn phạm vi dữ liệu tương đối chặt chẽ.
- Có cơ chế snapshot đề thi giúp kết quả ổn định.
- Có hỗ trợ nhiều kiểu câu hỏi hơn mức cơ bản.
- Có auto-submit khi hết giờ.
- Có validation ở cả client-side và server-side.
- Giao diện đủ rõ ràng để demo và vận hành ở quy mô nhỏ.

## 5.4. Đánh giá nhược điểm của website

- Chưa có nhiều báo cáo thống kê cho giảng viên và quản trị viên.
- Chưa tối ưu cho quy mô rất lớn.
- Chưa có chức năng nhập dữ liệu hàng loạt.
- Chưa có log lịch sử thao tác quản trị.
- Một số màn hình có thể tiếp tục tinh chỉnh UI/UX sâu hơn nữa.

## 5.5. Hướng phát triển trong tương lai

Nếu tiếp tục phát triển, các hướng mở rộng phù hợp gồm:

1. Bổ sung chức năng xóa mềm và khôi phục dữ liệu.
2. Bổ sung import câu hỏi từ Excel.
3. Bổ sung thống kê theo môn học, theo kỳ thi, theo học sinh.
4. Bổ sung export kết quả.
5. Chuyển từ `EnsureCreated` sang `Migration`.
6. Triển khai logging nghiệp vụ.
7. Tăng cường tối ưu giao diện và trải nghiệm mobile.

---

# TÀI LIỆU THAM KHẢO

1. Microsoft, *ASP.NET Core documentation*.
2. Microsoft, *Entity Framework Core documentation*.
3. Microsoft, *Cookie Authentication in ASP.NET Core*.
4. Bootstrap, *Bootstrap Documentation*.
5. Tài liệu môn học và yêu cầu bài tập lớn của giảng viên.

---

# PHỤ LỤC (nếu có)

## Phụ lục A. Danh sách tài khoản demo

- `admin / Admin@123`
- `giangvien1 / Teacher@123`
- `giangvien2 / Teacher@123`
- `giangvien3 / Teacher@123`
- `thisinh1 / Student@123`
- `thisinh2 / Student@123`

## Phụ lục B. Danh sách file quan trọng trong source code

- `ThiTracNghiem.Web/Program.cs`
- `ThiTracNghiem.Web/Data/ApplicationDbContext.cs`
- `ThiTracNghiem.Web/Data/DatabaseInitializer.cs`
- `ThiTracNghiem.Web/Services/ExamGenerationService.cs`
- `ThiTracNghiem.Web/Controllers/AccountController.cs`
- `ThiTracNghiem.Web/Controllers/DashboardController.cs`
- `ThiTracNghiem.Web/Controllers/SubjectsController.cs`
- `ThiTracNghiem.Web/Controllers/QuestionsController.cs`
- `ThiTracNghiem.Web/Controllers/ExamSessionsController.cs`
- `ThiTracNghiem.Web/Controllers/ExamsController.cs`

## Phụ lục C. Gợi ý hoàn thiện bản nộp cuối

Trước khi nộp báo cáo PDF, nên thực hiện:

1. Điền đầy đủ thông tin sinh viên/nhóm.
2. Chèn ảnh chụp thật cho các trang đã nêu ở Chương 4.
3. Kiểm tra font chữ, căn lề, đánh số hình, đánh số bảng.
4. Chuyển Markdown này sang Word để chỉnh định dạng theo mẫu của khoa.
5. Xuất PDF bản cuối cùng.
