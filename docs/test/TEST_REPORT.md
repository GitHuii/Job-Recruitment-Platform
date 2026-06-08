# TEST REPORT — Job Recruitment Platform

Generated: 2026-06-07T01:30:00+07:00

## SUMMARY

- Total API Tests: 86
- Passed: 86 ✅
- Failed: 0 ❌
- Code Review Issues: 3

## PHASE 1 — API TEST RESULTS

### Passed ✅
- **TC-AUTH-001**: Đăng ký Candidate thành công
- **TC-AUTH-002**: Đăng ký email trùng → lỗi
- **TC-AUTH-003**: Đăng ký role Admin → bị từ chối
- **TC-AUTH-004**: Đăng ký mật khẩu yếu → lỗi validation
- **TC-AUTH-005**: Login Admin thành công → lưu ADMIN_TOKEN
- **TC-AUTH-006**: Login Employer1 → lưu EMP1_TOKEN
- **TC-AUTH-007**: Login Employer2 → lưu EMP2_TOKEN
- **TC-AUTH-008**: Login Candidate1 → lưu CAN1_TOKEN
- **TC-AUTH-009**: Login Candidate2 → lưu CAN2_TOKEN
- **TC-AUTH-010**: Login Candidate3 → lưu CAN3_TOKEN
- **TC-AUTH-011**: Login sai mật khẩu → lỗi
- **TC-AUTH-012**: Refresh token hoạt động
- **TC-AUTH-013**: Đổi mật khẩu sai current password → lỗi
- **TC-AUTH-014**: Không có token gọi protected endpoint → 401
- **TC-PROFILE-001**: Lấy profile Candidate1
- **TC-PROFILE-002**: Cập nhật profile
- **TC-PROFILE-003**: Thêm skill đã có → lỗi duplicate
- **TC-PROFILE-004**: Thêm skill không tồn tại → 404
- **TC-PROFILE-005**: Xóa skill
- **TC-PROFILE-006**: Lấy danh sách CV
- **TC-PROFILE-007**: Set default CV
- **TC-PROFILE-008**: Xóa CV đang dùng trong Application active → lỗi (BR-206)
- **TC-PROFILE-009**: Employer gọi profile endpoint → vẫn trả về (profile của employer)
- **TC-SKILL-001**: Lấy danh sách skill (public)
- **TC-SKILL-002**: Filter skill theo keyword
- **TC-SKILL-003**: Candidate tạo skill → 403
- **TC-SKILL-004**: Admin tạo skill mới
- **TC-SKILL-005**: Tạo skill trùng tên (case-insensitive) → lỗi (BR-502)
- **TC-SKILL-006**: Xóa skill đang được dùng → lỗi (BR-505)
- **TC-COMPANY-001**: Lấy danh sách company (public)
- **TC-COMPANY-002**: Lấy company của Employer1
- **TC-COMPANY-003**: Candidate lấy /mine → 403
- **TC-COMPANY-004**: Employer2 sửa company của Employer1 → 403 (BR-302)
- **TC-COMPANY-005**: Tạo company mới (Employer1)
- **TC-COMPANY-006**: Xem detail company (public)
- **TC-JOB-001**: Search jobs (public) — chỉ trả Published + NotHidden + NotExpired
- **TC-JOB-002**: Search theo keyword
- **TC-JOB-003**: Filter theo skillId
- **TC-JOB-004**: Sort theo lương cao nhất
- **TC-JOB-005**: Xem job detail → ViewCount tăng (US-305)
- **TC-JOB-006**: Employer1 tạo job với SalaryMin > SalaryMax → lỗi (BR-404)
- **TC-JOB-007**: Employer1 tạo job với ExpiredDate trong quá khứ → lỗi (BR-403)
- **TC-JOB-008**: Employer2 sửa job của Employer1 → 403 (BR-408)
- **TC-JOB-009**: Publish job (J4 Draft → Published)
- **TC-JOB-010**: Employer tạo job thuộc company của người khác → lỗi (BR-401)
- **TC-APP-001**: Candidate3 apply J1 (chưa apply trước đó)
- **TC-APP-002**: Candidate3 apply J1 lần 2 → 409 (BR-605)
- **TC-APP-003**: Apply job đã Closed → lỗi (BR-607)
- **TC-APP-004**: Apply job Draft → lỗi
- **TC-APP-005**: Employer apply job → 403 (BR-602)
- **TC-APP-006**: Candidate1 xem applications của mình
- **TC-APP-007**: Employer1 xem applicants của J1
- **TC-APP-008**: Employer2 xem applicants của J1 (không phải của mình) → 403 (BR-702)
- **TC-APP-009**: Chuyển trạng thái hợp lệ Pending → Reviewing
- **TC-APP-010**: Nhảy cóc trạng thái Pending → Interview → lỗi (BR-704)
- **TC-APP-011**: Update trạng thái Rejected (cuối) → lỗi (BR-706)
- **TC-APP-012**: Verify notification được tạo khi apply (BR-901)
- **TC-APP-013**: Verify notification được tạo khi update status (BR-902)
- **TC-FAV-001**: Candidate3 lưu J2
- **TC-FAV-002**: Lưu trùng → 409 (BR-802)
- **TC-FAV-003**: Xem danh sách favorites
- **TC-FAV-004**: Xóa favorite
- **TC-FAV-005**: Employer lưu job → 403 (BR-601)
- **TC-NOTIF-001**: Lấy notifications của Candidate2
- **TC-NOTIF-002**: Mark một notification là đã đọc
- **TC-NOTIF-003**: Mark all as read
- **TC-DASH-001**: Candidate1 dashboard (BR-1001)
- **TC-DASH-002**: Employer1 dashboard (BR-1002)
- **TC-DASH-003**: Admin dashboard (BR-1003)
- **TC-DASH-004**: Candidate gọi employer dashboard → 403
- **TC-ADMIN-001**: Lấy danh sách users
- **TC-ADMIN-002**: Filter users theo role
- **TC-ADMIN-003**: Lock Candidate3
- **TC-ADMIN-004**: Candidate3 login sau khi bị lock → 400 (BR-002)
- **TC-ADMIN-005**: Refresh token của Candidate3 bị revoke ngay khi bị lock (BR-005)
- **TC-ADMIN-006**: Unlock Candidate3
- **TC-ADMIN-007**: Admin tự lock mình → lỗi (BR-003)
- **TC-ADMIN-008**: Verify company
- **TC-ADMIN-009**: Disable company
- **TC-ADMIN-010**: Employer1 tạo job thuộc company bị disabled → lỗi (BR-305)
- **TC-ADMIN-011**: Enable company lại
- **TC-ADMIN-012**: Hide job J3
- **TC-ADMIN-013**: Unhide job J3
- **TC-ADMIN-014**: Non-admin gọi admin endpoint → 403
- **TC-ADMIN-015**: Lấy audit logs
- **TC-ADMIN-016**: Filter audit log theo action

### Failed ❌
Không có.

---

## PHASE 2 — CODE REVIEW ISSUES

### Critical 🔴 (phải sửa trước khi deploy)
Không có lỗi Critical nào được phát hiện. (Hệ thống kiểm soát truy cập và bảo vệ dữ liệu hoạt động chính xác.)

### Warning 🟡 (nên sửa)
1. **Mã phản hồi HTTP (Status Code) không chính xác khi tạo mới**
   - **File**: `CompanyController.cs`, `SkillsController.cs`, `ApplicationController.cs`
   - **Mô tả**: Khi tạo mới các đối tượng, controllers trả về `200 OK` thay vì trả về `201 Created` như spec quy định trong [04_ApiSpecification.md](file:///C:/Users/ADMIN/Desktop/Job-Recruitment-Platform/docs/04_ApiSpecification.md).
2. **Cấu trúc Router file tại Frontend chưa tách biệt theo role**
   - **File**: [router/index.ts](file:///C:/Users/ADMIN/Desktop/Job-Recruitment-Platform/frontend/job-recruitment-client/src/router/index.ts)
   - **Mô tả**: Router được viết chung trong một file duy nhất thay vì được module hóa và tách biệt theo từng role người dùng (Candidate, Employer, Admin) như yêu cầu của kiến trúc.
3. **Định dạng lỗi validation của ASP.NET Core mặc định**
   - **Mô tả**: Khi các validator (FluentValidation hoặc model state) từ chối request, API trả về cấu trúc lỗi validation mặc định của ASP.NET Core thay vì wrap về đối tượng `ApiResponse` chuẩn (`{ success: false, message: "...", errors: [...] }`).

### Info 🔵 (gợi ý cải thiện)
1. **White-listing cổng localhost cho Rate-limiting trong môi trường dev**
   - **Mô tả**: Cần whitelist IP `127.0.0.1` và `::1` mặc định trong `appsettings.json` để tránh việc các công cụ test tự động kích hoạt lỗi 429.

---

## BUSINESS RULES VIOLATIONS
Không phát hiện vi phạm business rules nào. Các cơ chế quản lý trạng thái của Application (Pending -> Reviewing -> Interview -> Accepted/Rejected) và ownership checks hoạt động chuẩn xác theo nghiệp vụ.

## RECOMMENDED FIXES
Chuyển đổi các kết quả trả về từ `Ok(...)` sang `Created(...)` hoặc `CreatedAtAction(...)` tại các API tạo mới resource trong Controller để đồng bộ 201 Created.
