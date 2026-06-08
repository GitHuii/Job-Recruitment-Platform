# 07_UserStories.md

# USER STORIES

## 1. AUTHENTICATION MODULE

---

### US-001

**As a Guest**

I want to register a Candidate account

So that I can apply for jobs.

### Acceptance Criteria

* Email là duy nhất.
* Mật khẩu tối thiểu 8 ký tự, có chữ hoa, chữ thường, số.
* Hệ thống tạo tài khoản thành công.
* Vai trò được gán là Candidate.

---

### US-002

**As a Guest**

I want to register an Employer account

So that I can create a company and post jobs.

### Acceptance Criteria

* Email không được trùng.
* Role = Employer.
* Đăng ký thành công.

---

### US-003

**As a User**

I want to login

So that I can access the system.

### Acceptance Criteria

* Email tồn tại.
* Password chính xác.
* Tài khoản không bị khóa.
* Trả về AccessToken.
* Trả về RefreshToken.

---

### US-004

**As a User**

I want to logout

So that my session is terminated.

### Acceptance Criteria

* Refresh Token bị revoke trên server.
* Access Token không còn hiệu lực sau khi hết hạn.
* Frontend xóa token khỏi store và localStorage.

---

### US-005

**As a User**

I want to change my password

So that I can keep my account secure.

### Acceptance Criteria

* Phải cung cấp mật khẩu hiện tại để xác minh.
* Mật khẩu mới phải đủ mạnh (tối thiểu 8 ký tự, có chữ hoa, chữ thường, số).
* Mật khẩu mới không được trùng mật khẩu cũ.
* Sau khi đổi thành công, toàn bộ Refresh Token bị revoke.
* Hệ thống yêu cầu đăng nhập lại.

---

## 2. PROFILE MODULE

---

### US-101

**As a Candidate**

I want to update my profile

So that employers can view my information.

### Acceptance Criteria

* FullName được cập nhật.
* Education được cập nhật.
* Experience được cập nhật.
* ExpectedSalary được cập nhật.
* Address được cập nhật.

---

### US-102

**As a Candidate**

I want to upload my avatar

So that my profile looks professional.

### Acceptance Criteria

* Chỉ chấp nhận jpg, jpeg, png.
* Kích thước tối đa 5 MB.
* Kiểm tra MIME type thực tế (magic bytes).
* Lưu URL ảnh, hiển thị avatar mới.

---

### US-103

**As a Candidate**

I want to upload multiple CVs

So that I can use different CVs for different jobs.

### Acceptance Criteria

* Upload PDF, DOC, DOCX.
* Kích thước tối đa 10 MB.
* Có thể upload nhiều CV.
* Có thể chọn CV mặc định.

---

### US-104

**As a Candidate**

I want to manage my skills

So that employers know my abilities.

### Acceptance Criteria

* Thêm kỹ năng từ danh sách có sẵn.
* Xóa kỹ năng.
* Không thêm trùng kỹ năng.

---

### US-105

**As a Candidate**

I want to manage my CV list

So that I can organize and remove outdated CVs.

### Acceptance Criteria

* Có thể set một CV làm mặc định.
* Khi set mặc định mới, CV mặc định cũ tự động bỏ.
* Có thể xóa CV không còn dùng.
* Không thể xóa CV đang được dùng trong Application chưa kết thúc.
* Hiển thị danh sách CV với tên file, kích thước, trạng thái mặc định.

---

## 3. COMPANY MODULE

---

### US-201

**As an Employer**

I want to create a company

So that I can recruit candidates.

### Acceptance Criteria

* Name bắt buộc.
* Owner là Employer hiện tại.
* Company được tạo thành công.

---

### US-202

**As an Employer**

I want to edit my company

So that information stays updated.

### Acceptance Criteria

* Chỉ Owner được sửa.
* Dữ liệu cập nhật thành công.
* Không sửa được Company của Employer khác.

---

### US-203

**As an Employer**

I want to upload company logo

So that my company has branding.

### Acceptance Criteria

* Upload ảnh jpg, jpeg, png.
* Kích thước tối đa 5 MB.
* Lưu LogoUrl, hiển thị logo mới.

---

### US-204

**As an Employer**

I want to view all my companies

So that I can manage multiple companies easily.

### Acceptance Criteria

* Chỉ hiển thị Company do Employer hiện tại sở hữu.
* Hiển thị tên, logo, trạng thái (verified/disabled).

---

## 4. JOB MODULE

---

### US-301

**As an Employer**

I want to create a job

So that candidates can apply.

### Acceptance Criteria

* Có tiêu đề, mô tả, địa điểm, hạn tuyển.
* Hạn tuyển phải lớn hơn ngày hiện tại.
* SalaryMin không lớn hơn SalaryMax.
* Thuộc một công ty do Employer sở hữu.
* Mặc định Status = Draft.

---

### US-302

**As an Employer**

I want to edit a job

So that I can update recruitment information.

### Acceptance Criteria

* Chỉ Owner được sửa.
* Job được cập nhật thành công.

---

### US-303

**As an Employer**

I want to publish a job

So that candidates can view it.

### Acceptance Criteria

* Status chuyển thành Published.
* Job xuất hiện trên kết quả tìm kiếm.
* Company không bị disabled.

---

### US-304

**As an Employer**

I want to close a job

So that candidates cannot apply anymore.

### Acceptance Criteria

* Status = Closed.
* Không nhận hồ sơ mới.

---

### US-305

**As a Candidate**

I want to view job details

So that I can evaluate the opportunity.

### Acceptance Criteria

* Hiển thị mô tả, yêu cầu, quyền lợi.
* Hiển thị kỹ năng yêu cầu.
* Hiển thị thông tin công ty.
* Hiển thị mức lương, kinh nghiệm, địa điểm.
* ViewCount tăng mỗi lần xem.

---

## 5. JOB SEARCH MODULE

---

### US-401

**As a Candidate**

I want to search jobs by keyword

So that I can quickly find suitable jobs.

### Acceptance Criteria

* Tìm theo tiêu đề và mô tả.
* Không phân biệt hoa thường.
* Chỉ hiển thị Job Published, chưa hết hạn, không bị ẩn.

---

### US-402

**As a Candidate**

I want to filter jobs by location

So that I can find jobs near me.

### Acceptance Criteria

* Lọc đúng địa điểm.
* Có thể kết hợp với từ khóa và filter khác.

---

### US-403

**As a Candidate**

I want to filter jobs by skill

So that I can find jobs matching my skills.

### Acceptance Criteria

* Hiển thị đúng Job có Skill tương ứng.

---

### US-404

**As a Candidate**

I want to sort jobs

So that I can see the most relevant jobs first.

### Acceptance Criteria

* Sort by: Newest, Highest Salary, Most Viewed.
* Có thể kết hợp sort với filter.

---

## 6. APPLICATION MODULE

---

### US-501

**As a Candidate**

I want to apply for a job

So that employers can review my profile.

### Acceptance Criteria

* Phải có ít nhất một CV.
* Job còn hạn, chưa đóng, không bị ẩn.
* Chưa apply job này trước đó.
* Chọn CV từ danh sách CV đã upload.
* Có thể viết cover letter.
* Status = Pending sau khi apply.

---

### US-502

**As a Candidate**

I want to view my applications

So that I can track recruitment progress.

### Acceptance Criteria

* Hiển thị tất cả hồ sơ đã nộp.
* Hiển thị trạng thái hiện tại.
* Lọc theo trạng thái.

---

### US-503

**As an Employer**

I want to view applicants

So that I can evaluate candidates.

### Acceptance Criteria

* Chỉ xem Job thuộc Company của mình.
* Hiển thị thông tin Candidate, CV, cover letter.
* Xem được CV file.

---

### US-504

**As an Employer**

I want to change application status

So that recruitment progress is tracked.

### Acceptance Criteria

* Luồng hợp lệ: Pending→Reviewing, Reviewing→Interview, Reviewing→Rejected, Interview→Accepted, Interview→Rejected.
* Không nhảy cóc trạng thái.
* Accepted và Rejected là trạng thái cuối, không thay đổi tiếp.
* Candidate nhận thông báo khi trạng thái thay đổi.

---

## 7. FAVORITE JOB MODULE

---

### US-601

**As a Candidate**

I want to save jobs

So that I can revisit them later.

### Acceptance Criteria

* Không lưu trùng.
* Hiển thị trong danh sách Favorites.

---

### US-602

**As a Candidate**

I want to remove saved jobs

So that I can manage my list.

### Acceptance Criteria

* Xóa thành công.
* Không còn xuất hiện trong danh sách.

---

## 8. NOTIFICATION MODULE

---

### US-701

**As an Employer**

I want to receive notifications when candidates apply

So that I can review applications quickly.

### Acceptance Criteria

* Notification được tạo khi có Application mới.
* Trạng thái mặc định là Unread.
* Hiển thị trong dropdown thông báo.

---

### US-702

**As a Candidate**

I want to receive status update notifications

So that I know the recruitment result.

### Acceptance Criteria

* Thông báo được tạo khi Employer thay đổi trạng thái Application.
* Hiển thị trong danh sách thông báo.
* Có thể đánh dấu đã đọc.

---

## 9. DASHBOARD MODULE

---

### US-801

**As a Candidate**

I want to see my statistics

So that I know my application progress.

### Acceptance Criteria

* Total Applications.
* Pending / Reviewing / Interview / Accepted / Rejected count.

---

### US-802

**As an Employer**

I want to see recruitment statistics

So that I can monitor hiring performance.

### Acceptance Criteria

* Total Companies.
* Total Jobs.
* Total Applications.
* Total Candidates (distinct candidate đã apply vào Job thuộc Company của mình).

---

### US-803

**As an Admin**

I want to see system statistics

So that I can monitor platform usage.

### Acceptance Criteria

* Total Users.
* Total Companies.
* Total Jobs.
* Total Applications.

---

## 10. ADMIN MODULE

---

### US-901

**As an Admin**

I want to lock a user

So that I can prevent abuse.

### Acceptance Criteria

* User không đăng nhập được.
* Toàn bộ Refresh Token của User bị revoke ngay lập tức.
* Trạng thái tài khoản cập nhật IsActive = false.

---

### US-902

**As an Admin**

I want to unlock a user

So that the user can continue using the platform.

### Acceptance Criteria

* User đăng nhập được.
* IsActive = true.

---

### US-903

**As an Admin**

I want to verify a company

So that candidates trust the employer.

### Acceptance Criteria

* IsVerified = true.
* Action được ghi vào Audit Log.

---

### US-904

**As an Admin**

I want to hide a job

So that inappropriate jobs are not visible.

### Acceptance Criteria

* Job không xuất hiện trên Job Search.
* IsHidden = true.
* Action được ghi vào Audit Log.

---

### US-905

**As an Admin**

I want to manage skills

So that the skill catalog stays accurate and consistent.

### Acceptance Criteria

* Tạo Skill mới — không trùng tên (case-insensitive).
* Sửa tên Skill.
* Xóa Skill — chỉ được xóa khi Skill không được dùng bởi Job hoặc Candidate.
* Tìm kiếm Skill theo từ khóa.

---

### US-906

**As an Admin**

I want to view audit logs

So that I can monitor system activities and detect abuse.

### Acceptance Criteria

* Xem danh sách các hành động đã được ghi log.
* Lọc theo userId, action type, khoảng thời gian.
* Audit Log không thể chỉnh sửa hoặc xóa.
* Phân trang danh sách.

---

# USER STORY SUMMARY

| Module       | User Stories               |
| ------------ | -------------------------- |
| Auth         | 5 (US-001 đến US-005)      |
| Profile      | 5 (US-101 đến US-105)      |
| Company      | 4 (US-201 đến US-204)      |
| Job          | 5 (US-301 đến US-305)      |
| Search       | 4 (US-401 đến US-404)      |
| Application  | 4 (US-501 đến US-504)      |
| Favorite     | 2 (US-601 đến US-602)      |
| Notification | 2 (US-701 đến US-702)      |
| Dashboard    | 3 (US-801 đến US-803)      |
| Admin        | 6 (US-901 đến US-906)      |

**Tổng số User Stories: 40**