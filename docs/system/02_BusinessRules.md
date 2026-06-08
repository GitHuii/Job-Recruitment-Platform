# 02_BusinessRules.md

# BUSINESS RULES

Tài liệu này định nghĩa toàn bộ quy tắc nghiệp vụ của hệ thống tuyển dụng việc làm.

---

# 1. QUY TẮC CHUNG

## BR-001

Mỗi tài khoản chỉ được sở hữu một địa chỉ email duy nhất.

### Validation

* Email không được trùng.
* Email phải đúng định dạng.

---

## BR-002

Tài khoản bị khóa không được phép đăng nhập.

### Áp dụng

* Candidate
* Employer

---

## BR-003

Admin không được phép bị khóa bởi chính mình.

---

## BR-004

Mọi thao tác yêu cầu đăng nhập phải sử dụng JWT hợp lệ.

---

## BR-005

Khi Admin khóa một User, toàn bộ Refresh Token của User đó phải bị revoke ngay lập tức.

Không cho phép User bị khóa lấy lại Access Token mới thông qua Refresh Token cũ.

---

# 2. ĐĂNG KÝ VÀ ĐĂNG NHẬP

## BR-101

Người dùng phải lựa chọn vai trò khi đăng ký.

Vai trò:

* Candidate
* Employer

Không cho phép tự đăng ký Admin.

---

## BR-102

Mật khẩu phải thỏa mãn:

* Tối thiểu 8 ký tự
* Có chữ thường
* Có chữ hoa
* Có số

Ví dụ hợp lệ:

```text
Abc12345
```

---

## BR-103

Email đã tồn tại không được phép đăng ký.

---

## BR-104

Đăng nhập chỉ thành công khi:

* Email tồn tại
* Mật khẩu chính xác
* Tài khoản chưa bị khóa

---

## BR-105

Rate Limiting áp dụng cho Auth endpoints.

```text
Login:    5 lần / phút / IP
Register: 3 lần / phút / IP
```

Vượt quá giới hạn trả về HTTP 429.

---

## BR-106

Đổi mật khẩu yêu cầu:

* Cung cấp mật khẩu hiện tại (để xác minh)
* Mật khẩu mới phải thỏa BR-102
* Mật khẩu mới không được trùng mật khẩu cũ

Sau khi đổi mật khẩu thành công, toàn bộ Refresh Token của User đó bị revoke.

---

# 3. HỒ SƠ ỨNG VIÊN

## BR-201

Candidate chỉ được chỉnh sửa hồ sơ của chính mình.

---

## BR-202

Candidate chỉ được upload file CV có định dạng:

* PDF
* DOC
* DOCX

---

## BR-203

Kích thước CV tối đa:

```text
10 MB
```

---

## BR-204

Một Candidate có thể sở hữu nhiều CV.

---

## BR-205

Tại một thời điểm chỉ có một CV mặc định (`IsDefault = true`).

Khi set một CV làm mặc định, các CV còn lại tự động tắt `IsDefault`.

---

## BR-206

Candidate có thể xóa CV của mình.

CV đang được sử dụng trong một Application **chưa kết thúc** không được phép xóa.

**Định nghĩa "chưa kết thúc"**: Application có Status thuộc một trong các trạng thái:

```text
Pending
Reviewing
Interview
```

Application có Status là `Accepted` hoặc `Rejected` được coi là **đã kết thúc** — CV có thể xóa.

---

## BR-207

Candidate có thể cập nhật:

* Kỹ năng
* Học vấn
* Kinh nghiệm (`ExperienceYear`)
* Mức lương mong muốn

---

# 4. QUẢN LÝ CÔNG TY

## BR-301

Employer phải tạo công ty trước khi đăng tuyển.

---

## BR-302

Employer chỉ được quản lý công ty do mình tạo.

---

## BR-303

Tên công ty không được để trống.

---

## BR-304

Website công ty là tùy chọn.

---

## BR-305

Công ty bị vô hiệu hóa (`IsDisabled = true`) sẽ không được phép:

* Đăng tuyển mới
* Chỉnh sửa bài tuyển dụng

---

## BR-306

Một Employer có thể sở hữu nhiều Company.

---

## BR-307

Company có Job đang Published không được phép xóa.

Nếu muốn xóa Company, Employer phải Close hoặc xóa tất cả Job trước.

---

# 5. TUYỂN DỤNG

## BR-401

Employer chỉ được tạo Job thuộc công ty của mình.

---

## BR-402

Job phải có các thông tin bắt buộc:

* Tiêu đề
* Mô tả
* Địa điểm
* Số năm kinh nghiệm
* Hạn tuyển

---

## BR-403

Ngày hết hạn phải lớn hơn ngày hiện tại.

---

## BR-404

SalaryMin không được lớn hơn SalaryMax.

---

## BR-405

Job phải thuộc một công ty.

---

## BR-406

Job chỉ được hiển thị trên kết quả tìm kiếm khi:

* Status = Published
* Chưa bị Admin ẩn (IsHidden = false)
* Chưa hết hạn

---

## BR-407

Job hết hạn sẽ không cho phép ứng tuyển.

---

## BR-408

Employer chỉ được sửa Job do mình tạo.

---

## BR-409

Employer chỉ được xóa Job do mình tạo.

Job đã có Application không được phép xóa vật lý, chỉ soft delete.

---

## BR-410

Job đã đóng tuyển dụng không nhận thêm hồ sơ.

---

# 6. KỸ NĂNG

## BR-501

Skill được quản lý tập trung bởi Admin.

Ví dụ:

```text
C#
ASP.NET Core
VueJS
SQL Server
Docker
```

---

## BR-502

Không cho phép tạo Skill trùng tên (không phân biệt hoa thường).

---

## BR-503

Một Job có thể yêu cầu nhiều Skill.

---

## BR-504

Một Candidate có thể sở hữu nhiều Skill.

---

## BR-505

Admin có thể sửa tên Skill và xóa Skill.

Skill đang được sử dụng bởi Job hoặc Candidate không được phép xóa.

---

# 7. ỨNG TUYỂN

## BR-601

Chỉ Candidate mới được ứng tuyển.

---

## BR-602

Employer không được ứng tuyển.

---

## BR-603

Admin không được ứng tuyển.

---

## BR-604

Candidate phải có ít nhất một CV trước khi Apply.

---

## BR-605

Một Candidate chỉ được ứng tuyển một lần cho cùng một Job.

Ví dụ:

```text
Candidate A apply Job #100 lần 1 → thành công
Candidate A apply Job #100 lần 2 → từ chối (409 Conflict)
```

---

## BR-606

Không cho phép Apply Job đã hết hạn.

---

## BR-607

Không cho phép Apply Job đã đóng.

---

## BR-608

Không cho phép Apply Job bị ẩn bởi Admin.

---

## BR-609

Khi Apply thành công:

```text
Application.Status = Pending
```

---

# 8. QUẢN LÝ HỒ SƠ ỨNG TUYỂN

## BR-701

Employer chỉ xem được hồ sơ ứng tuyển của Job thuộc công ty mình.

---

## BR-702

Employer không được xem hồ sơ Job của công ty khác.

---

## BR-703

Employer có quyền thay đổi trạng thái hồ sơ.

---

## BR-704

Các trạng thái hợp lệ và luồng chuyển đổi:

```text
Pending → Reviewing
Reviewing → Interview
Reviewing → Rejected
Interview → Accepted
Interview → Rejected
```

Không được nhảy cóc trạng thái ngoài luồng trên.

---

## BR-705

Không cho phép cập nhật trạng thái ngoài danh sách trên.

---

## BR-706

Accepted và Rejected là trạng thái cuối.

Không được cập nhật tiếp sau khi đã đạt một trong hai trạng thái này.

---

# 9. YÊU THÍCH VIỆC LÀM

## BR-801

Candidate có thể lưu nhiều Job.

---

## BR-802

Không lưu trùng Job yêu thích.

---

## BR-803

Candidate chỉ quản lý danh sách yêu thích của chính mình.

---

# 10. THÔNG BÁO

## BR-901

Khi Candidate Apply:

Tạo thông báo cho Employer sở hữu Job đó.

---

## BR-902

Khi Employer thay đổi trạng thái Application:

Tạo thông báo cho Candidate tương ứng.

---

## BR-903

Thông báo có trạng thái:

```text
Read
Unread
```

---

# 11. DASHBOARD

## BR-1001

Candidate chỉ xem dữ liệu của chính mình.

---

## BR-1002

Employer chỉ xem dữ liệu các công ty của mình.

---

## BR-1003

Admin xem toàn hệ thống.

---

# 12. PHÂN QUYỀN

## Candidate

Được phép:

* Quản lý hồ sơ
* Upload / Xóa / Set default CV
* Apply Job
* Lưu / Bỏ lưu Job
* Đổi mật khẩu

Không được phép:

* Tạo Job
* Tạo Company
* Quản trị hệ thống

---

## Employer

Được phép:

* Tạo / Sửa Company của mình
* Tạo / Sửa / Xóa Job của mình
* Quản lý Applicant của Job mình
* Đổi mật khẩu

Không được phép:

* Quản lý hệ thống
* Xem Job / Applicant của Employer khác

---

## Admin

Được phép:

* Quản lý User (khóa / mở khóa)
* Quản lý Company (duyệt / vô hiệu hóa / bật lại)
* Quản lý Job (ẩn / bỏ ẩn)
* Quản lý Skill (CRUD đầy đủ)
* Xem Audit Log
* Xem Dashboard toàn hệ thống

---

# 13. QUẢN TRỊ HỆ THỐNG

## BR-1101

Admin có thể khóa User.

Khi khóa: toàn bộ Refresh Token của User bị revoke ngay lập tức (theo BR-005).

---

## BR-1102

Admin có thể mở khóa User.

---

## BR-1103

Admin có thể ẩn Job vi phạm (`IsHidden = true`).

Job bị ẩn không xuất hiện trên kết quả tìm kiếm dù Status = Published.

Admin cũng có thể bỏ ẩn Job (`IsHidden = false`) để Job xuất hiện lại trên kết quả tìm kiếm.

---

## BR-1104

Admin có thể vô hiệu hóa Company vi phạm.

* Vô hiệu hóa: `IsDisabled = true`
* Kích hoạt lại: `IsDisabled = false`

`IsDisabled` và `IsVerified` là hai trạng thái độc lập:

| Field        | Ý nghĩa                                           |
| ------------ | ------------------------------------------------- |
| `IsVerified` | Admin đã xác minh company là hợp lệ               |
| `IsDisabled` | Admin đã vô hiệu hóa company vì vi phạm           |

Một Company có thể `IsVerified = true` nhưng vẫn bị `IsDisabled = true` (đã duyệt trước, bị khóa sau).

---

## BR-1105

Admin có thể tạo, sửa, xóa Skill trong danh mục.

Skill đang được dùng không được xóa (theo BR-505).

---

# 14. AUDIT LOG

## BR-1201

Các hành động phải ghi log:

* Đăng nhập (LOGIN)
* Đổi mật khẩu (CHANGE_PASSWORD)
* Tạo Job (CREATE_JOB)
* Sửa Job (UPDATE_JOB)
* Xóa Job (DELETE_JOB)
* Apply Job (APPLY_JOB)
* Khóa User (LOCK_USER)
* Mở khóa User (UNLOCK_USER)
* Duyệt Company (VERIFY_COMPANY)
* Vô hiệu hóa Company (DISABLE_COMPANY)
* Ẩn Job (HIDE_JOB)
* Bỏ ẩn Job (UNHIDE_JOB)

---

## BR-1202

Audit Log không được chỉnh sửa hoặc xóa.

---

# 15. QUY TẮC XÓA DỮ LIỆU

## BR-1301

Không xóa cứng dữ liệu nghiệp vụ.

Sử dụng:

```text
IsDeleted
DeletedAt
```

---

## BR-1302

Job đã có Application không được xóa vật lý.

---

## BR-1303

User đã phát sinh giao dịch không được xóa vật lý.

---

# 16. BẢO MẬT FILE UPLOAD

## BR-1401

File upload phải kiểm tra MIME type thực tế bằng cách đọc magic bytes, không chỉ dựa vào extension.

Ví dụ: file đặt tên `.pdf` nhưng nội dung thực là `.exe` phải bị từ chối.

---

## BR-1402

Tên file lưu trên server phải dùng `Guid.NewGuid()`, không giữ tên gốc của người dùng.

---

## BR-1403

Các loại file được phép:

| Loại     | Extension          | MIME Type                                                          |
| -------- | ------------------ | ------------------------------------------------------------------ |
| Avatar   | jpg, jpeg, png     | image/jpeg, image/png                                              |
| Logo     | jpg, jpeg, png     | image/jpeg, image/png                                              |
| CV       | pdf, doc, docx     | application/pdf, application/msword, application/vnd.openxmlformats |

---

## BR-1404

Giới hạn kích thước:

```text
Avatar: 5 MB
Logo:   5 MB
CV:     10 MB
```

---

# 17. QUY TẮC PHI CHỨC NĂNG

## BR-1501

Mọi API phải hỗ trợ Async.

---

## BR-1502

Danh sách dữ liệu phải hỗ trợ Pagination.

Áp dụng:

* Jobs
* Companies
* Applications
* Users
* Notifications
* Audit Logs

---

## BR-1503

Mọi dữ liệu đầu vào phải được Validate bằng FluentValidation.

---

## BR-1504

Mọi Exception nghiệp vụ phải được xử lý bởi Global Exception Middleware.

---

## BR-1505

JWT Secret phải được lưu trong Environment Variables hoặc dotnet user-secrets.

Không được hardcode hoặc commit vào Git.

---

## BR-1506

CORS phải được cấu hình với whitelist domain cụ thể.

Không dùng `AllowAnyOrigin` trong môi trường production.