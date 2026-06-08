\# AGENT PROMPT — SYSTEM TEST \& CODE REVIEW



\## SOURCE OF TRUTH (MANDATORY)



Read ALL docs before doing anything:

\- `02\_BusinessRules.md` — toàn bộ business rules

\- `03\_DatabaseDesign.md` — schema, relationships, constraints

\- `04\_ApiSpecification.md` — endpoints, request/response format

\- `09\_CodingStandards.md` — coding conventions

\- `10\_ProjectStructure.md` — folder structure



\---



\## MỤC TIÊU



Thực hiện \*\*2 phases\*\*:



1\. \*\*PHASE 1 — API TEST\*\*: Tự động gọi HTTP requests, kiểm tra response đúng với `04\_ApiSpecification.md` và `02\_BusinessRules.md`

2\. \*\*PHASE 2 — CODE REVIEW\*\*: Đọc source code, đối chiếu với toàn bộ docs, phát hiện sai sót



Sau khi hoàn thành cả 2 phases, xuất \*\*báo cáo tổng hợp\*\* dạng markdown.



\---



\## SETUP



Backend: `http://localhost:5000`

Frontend: `http://localhost:5173`



Tài khoản test:

```

Admin:      admin@system.local   / Admin@123456

Employer1:  employer1@test.com   / Test@123456

Employer2:  employer2@test.com   / Test@123456

Candidate1: candidate1@test.com  / Test@123456

Candidate2: candidate2@test.com  / Test@123456

Candidate3: candidate3@test.com  / Test@123456  (chưa apply job nào)

```



Trước khi bắt đầu, kiểm tra backend và frontend đang chạy:

```bash

curl -s http://localhost:5000/swagger/v1/swagger.json | head -5

curl -s http://localhost:5173 | head -5

```



Nếu một trong hai không chạy → dừng lại, báo lỗi ngay.



\---



\## PHASE 1 — API TEST



Chạy từng test case theo thứ tự. Với mỗi test:

\- Gọi HTTP request bằng `curl`

\- Kiểm tra status code

\- Kiểm tra response body đúng format `{ success, message, data }`

\- Ghi kết quả: ✅ PASS hoặc ❌ FAIL (kèm response thực tế nếu fail)



Lưu token vào biến shell để dùng xuyên suốt:

```bash

\# Sau khi login thành công, lưu token:

ADMIN\_TOKEN="..."

EMP1\_TOKEN="..."

EMP2\_TOKEN="..."

CAN1\_TOKEN="..."

CAN2\_TOKEN="..."

CAN3\_TOKEN="..."

```



\---



\### MODULE 1 — AUTH



\#### TC-AUTH-001: Đăng ký Candidate thành công

```

POST /api/auth/register

Body: { email: "newcandidate@test.com", password: "Test@123456",

&#x20;       confirmPassword: "Test@123456", fullName: "New Candidate", role: "Candidate" }

Expected: 201, success=true

```



\#### TC-AUTH-002: Đăng ký email trùng → lỗi

```

POST /api/auth/register

Body: { email: "candidate1@test.com", ... }

Expected: 400, success=false

```



\#### TC-AUTH-003: Đăng ký role Admin → bị từ chối

```

POST /api/auth/register

Body: { ..., role: "Admin" }

Expected: 400, success=false

```



\#### TC-AUTH-004: Đăng ký mật khẩu yếu → lỗi validation

```

POST /api/auth/register

Body: { ..., password: "123456", confirmPassword: "123456" }

Expected: 422

```



\#### TC-AUTH-005: Login Admin thành công → lưu ADMIN\_TOKEN

```

POST /api/auth/login

Body: { email: "admin@system.local", password: "Admin@123456" }

Expected: 200, có accessToken và refreshToken

```



\#### TC-AUTH-006: Login Employer1 → lưu EMP1\_TOKEN

```

POST /api/auth/login

Body: { email: "employer1@test.com", password: "Test@123456" }

Expected: 200

```



\#### TC-AUTH-007: Login Employer2 → lưu EMP2\_TOKEN

```

POST /api/auth/login

Body: { email: "employer2@test.com", password: "Test@123456" }

Expected: 200

```



\#### TC-AUTH-008: Login Candidate1 → lưu CAN1\_TOKEN

```

POST /api/auth/login

Body: { email: "candidate1@test.com", password: "Test@123456" }

Expected: 200

```



\#### TC-AUTH-009: Login Candidate2 → lưu CAN2\_TOKEN

\#### TC-AUTH-010: Login Candidate3 → lưu CAN3\_TOKEN



\#### TC-AUTH-011: Login sai mật khẩu → lỗi

```

POST /api/auth/login

Body: { email: "candidate1@test.com", password: "WrongPass" }

Expected: 400, success=false

```



\#### TC-AUTH-012: Refresh token hoạt động

```

POST /api/auth/refresh-token

Body: { refreshToken: "<refreshToken từ TC-AUTH-008>" }

Expected: 200, có accessToken mới

```



\#### TC-AUTH-013: Đổi mật khẩu sai current password → lỗi

```

PUT /api/auth/change-password

Authorization: Bearer CAN1\_TOKEN

Body: { currentPassword: "WrongPass", newPassword: "NewPass@123", confirmNewPassword: "NewPass@123" }

Expected: 400

```



\#### TC-AUTH-014: Không có token gọi protected endpoint → 401

```

GET /api/profile

Expected: 401

```



\---



\### MODULE 2 — PROFILE



\#### TC-PROFILE-001: Lấy profile Candidate1

```

GET /api/profile

Authorization: Bearer CAN1\_TOKEN

Expected: 200, có fullName, skills, cvs

```



\#### TC-PROFILE-002: Cập nhật profile

```

PUT /api/profile

Authorization: Bearer CAN1\_TOKEN

Body: { fullName: "Le Van Updated", experienceYear: 3, expectedSalary: 25000000, address: "Ha Noi" }

Expected: 200

```



\#### TC-PROFILE-003: Thêm skill đã có → lỗi duplicate

```

POST /api/profile/skills

Authorization: Bearer CAN1\_TOKEN

Body: { skillId: 1 }  (Candidate1 đã có C#)

Expected: 400 hoặc 409

```



\#### TC-PROFILE-004: Thêm skill không tồn tại → 404

```

POST /api/profile/skills

Authorization: Bearer CAN1\_TOKEN

Body: { skillId: 9999 }

Expected: 404

```



\#### TC-PROFILE-005: Xóa skill

```

DELETE /api/profile/skills/1

Authorization: Bearer CAN1\_TOKEN

Expected: 200

```



\#### TC-PROFILE-006: Lấy danh sách CV

```

GET /api/profile/cvs

Authorization: Bearer CAN1\_TOKEN

Expected: 200, có ít nhất 1 CV với isDefault=true

```



\#### TC-PROFILE-007: Set default CV

```

PUT /api/profile/cv/<cvId của Candidate1>/set-default

Authorization: Bearer CAN1\_TOKEN

Expected: 200

Verify: GET /api/profile/cvs → chỉ 1 CV có isDefault=true

```



\#### TC-PROFILE-008: Xóa CV đang dùng trong Application active → lỗi

```

DELETE /api/profile/cv/<CV của Candidate1 đang dùng trong Application Reviewing>

Authorization: Bearer CAN1\_TOKEN

Expected: 400, message nói CV đang được sử dụng

Business Rule: BR-206

```



\#### TC-PROFILE-009: Employer gọi profile endpoint → vẫn trả về (profile của employer)

```

GET /api/profile

Authorization: Bearer EMP1\_TOKEN

Expected: 200 (Employer cũng có profile)

```



\---



\### MODULE 3 — SKILL



\#### TC-SKILL-001: Lấy danh sách skill (public)

```

GET /api/skills

Expected: 200, có ít nhất 12 skills

```



\#### TC-SKILL-002: Filter skill theo keyword

```

GET /api/skills?keyword=vue

Expected: 200, kết quả chứa "VueJS"

```



\#### TC-SKILL-003: Candidate tạo skill → 403

```

POST /api/skills

Authorization: Bearer CAN1\_TOKEN

Body: { name: "New Skill" }

Expected: 403

```



\#### TC-SKILL-004: Admin tạo skill mới

```

POST /api/skills

Authorization: Bearer ADMIN\_TOKEN

Body: { name: "Redis" }

Expected: 201

```



\#### TC-SKILL-005: Tạo skill trùng tên (case-insensitive) → lỗi

```

POST /api/skills

Authorization: Bearer ADMIN\_TOKEN

Body: { name: "redis" }

Expected: 400, BR-502

```



\#### TC-SKILL-006: Xóa skill đang được dùng → lỗi

```

DELETE /api/skills/1  (C# đang được dùng)

Authorization: Bearer ADMIN\_TOKEN

Expected: 400, BR-505

```



\---



\### MODULE 4 — COMPANY



\#### TC-COMPANY-001: Lấy danh sách company (public)

```

GET /api/companies

Expected: 200, có pagination

```



\#### TC-COMPANY-002: Lấy company của Employer1

```

GET /api/companies/mine

Authorization: Bearer EMP1\_TOKEN

Expected: 200, có 2 companies (TechViet Solutions, DevPro Academy)

```



\#### TC-COMPANY-003: Candidate lấy /mine → 403

```

GET /api/companies/mine

Authorization: Bearer CAN1\_TOKEN

Expected: 403

```



\#### TC-COMPANY-004: Employer2 sửa company của Employer1 → 403

```

PUT /api/companies/<id TechViet Solutions>

Authorization: Bearer EMP2\_TOKEN

Body: { name: "Hacked Company" }

Expected: 403, BR-302

```



\#### TC-COMPANY-005: Tạo company mới (Employer1)

```

POST /api/companies

Authorization: Bearer EMP1\_TOKEN

Body: { name: "New Company Test", address: "Ha Noi" }

Expected: 201

```



\#### TC-COMPANY-006: Xem detail company (public)

```

GET /api/companies/<id TechViet Solutions>

Expected: 200, có isVerified=true

```



\---



\### MODULE 5 — JOB



\#### TC-JOB-001: Search jobs (public) — chỉ trả Published + NotHidden + NotExpired

```

GET /api/jobs

Expected: 200, không có Job Draft (J4) và không có Job Closed (J6)

Verify: Status của tất cả items trả về đều = 1 (Published)

Business Rule: BR-406

```



\#### TC-JOB-002: Search theo keyword

```

GET /api/jobs?keyword=backend

Expected: 200, kết quả chứa "Backend Developer .NET"

```



\#### TC-JOB-003: Filter theo skillId

```

GET /api/jobs?skillId=3

Expected: 200, tất cả jobs trả về đều có VueJS trong skills

```



\#### TC-JOB-004: Sort theo lương cao nhất

```

GET /api/jobs?sort=salary\_desc

Expected: 200, SalaryMax giảm dần

```



\#### TC-JOB-005: Xem job detail → ViewCount tăng

```

GET /api/jobs/<id J1>

Gọi 3 lần

Expected: ViewCount tăng 3 sau 3 lần gọi

Business Rule: US-305 — ViewCount tăng mỗi lần xem

```



\#### TC-JOB-006: Employer1 tạo job với SalaryMin > SalaryMax → lỗi

```

POST /api/jobs

Authorization: Bearer EMP1\_TOKEN

Body: { companyId: "<TechViet>", title: "Test", salaryMin: 30000000, salaryMax: 10000000,

&#x20;       expiredDate: "2027-01-01", experienceYear: 1 }

Expected: 422, BR-404

```



\#### TC-JOB-007: Employer1 tạo job với ExpiredDate trong quá khứ → lỗi

```

POST /api/jobs

Authorization: Bearer EMP1\_TOKEN

Body: { ..., expiredDate: "2020-01-01" }

Expected: 422, BR-403

```



\#### TC-JOB-008: Employer2 sửa job của Employer1 → 403

```

PUT /api/jobs/<id J1>

Authorization: Bearer EMP2\_TOKEN

Expected: 403, BR-408

```



\#### TC-JOB-009: Publish job (J4 Draft → Published)

```

PUT /api/jobs/<id J4>/publish

Authorization: Bearer EMP1\_TOKEN

Expected: 200

Verify: GET /api/jobs → J4 xuất hiện trong kết quả

```



\#### TC-JOB-010: Employer tạo job thuộc company của người khác → lỗi

```

POST /api/jobs

Authorization: Bearer EMP1\_TOKEN

Body: { companyId: "<StartupHub của Employer2>", title: "Test Job", ... }

Expected: 403, BR-401

```



\---



\### MODULE 6 — APPLICATION



\#### TC-APP-001: Candidate3 apply J1 (chưa apply trước đó)

```

POST /api/applications

Authorization: Bearer CAN3\_TOKEN

Body: { jobId: "<J1>", cvId: "<CV của Candidate3>", coverLetter: "Test apply" }

Expected: 201, status=Pending

Business Rule: BR-609

```



\#### TC-APP-002: Candidate3 apply J1 lần 2 → 409

```

POST /api/applications

Authorization: Bearer CAN3\_TOKEN

Body: { jobId: "<J1>", cvId: "<CV của Candidate3>" }

Expected: 409, BR-605

```



\#### TC-APP-003: Apply job đã Closed (J6) → lỗi

```

POST /api/applications

Authorization: Bearer CAN3\_TOKEN

Body: { jobId: "<J6 Closed>", cvId: "<CV Candidate3>" }

Expected: 400, BR-607

```



\#### TC-APP-004: Apply job Draft (J4 — nếu chưa publish lại) → lỗi

```

Expected: 400, BR-606 hoặc BR-407

```



\#### TC-APP-005: Employer apply job → 403

```

POST /api/applications

Authorization: Bearer EMP1\_TOKEN

Expected: 403, BR-602

```



\#### TC-APP-006: Candidate1 xem applications của mình

```

GET /api/applications/my

Authorization: Bearer CAN1\_TOKEN

Expected: 200, có 2 applications (J1-Reviewing, J3-Pending)

```



\#### TC-APP-007: Employer1 xem applicants của J1

```

GET /api/applications/job/<J1>

Authorization: Bearer EMP1\_TOKEN

Expected: 200, có ít nhất 2 applicants (Candidate1, Candidate2)

```



\#### TC-APP-008: Employer2 xem applicants của J1 (không phải của mình) → 403

```

GET /api/applications/job/<J1>

Authorization: Bearer EMP2\_TOKEN

Expected: 403, BR-702

```



\#### TC-APP-009: Chuyển trạng thái hợp lệ Pending → Reviewing

```

PUT /api/applications/<AP2 Candidate1-J3 Pending>/status

Authorization: Bearer EMP1\_TOKEN

Body: { status: "Reviewing" }

Expected: 200

```



\#### TC-APP-010: Nhảy cóc trạng thái Pending → Interview → lỗi

```

PUT /api/applications/<application Pending>/status

Authorization: Bearer EMP1\_TOKEN

Body: { status: "Interview" }

Expected: 400, BR-704

```



\#### TC-APP-011: Update trạng thái Rejected (cuối) → lỗi

```

PUT /api/applications/<AP4 Candidate2-J1 đã Rejected>/status

Authorization: Bearer EMP1\_TOKEN

Body: { status: "Reviewing" }

Expected: 400, BR-706

```



\#### TC-APP-012: Verify notification được tạo khi apply

```

Sau TC-APP-001, kiểm tra:

GET /api/notifications

Authorization: Bearer EMP1\_TOKEN

Expected: có notification mới "Ứng viên mới cho Backend Developer .NET"

Business Rule: BR-901

```



\#### TC-APP-013: Verify notification được tạo khi update status

```

Sau TC-APP-009, kiểm tra:

GET /api/notifications

Authorization: Bearer CAN1\_TOKEN

Expected: có notification mới về trạng thái thay đổi

Business Rule: BR-902

```



\---



\### MODULE 7 — FAVORITE



\#### TC-FAV-001: Candidate3 lưu J2

```

POST /api/favorites/<J2>

Authorization: Bearer CAN3\_TOKEN

Expected: 200

```



\#### TC-FAV-002: Lưu trùng → 409

```

POST /api/favorites/<J2>

Authorization: Bearer CAN3\_TOKEN

Expected: 409, BR-802

```



\#### TC-FAV-003: Xem danh sách favorites

```

GET /api/favorites

Authorization: Bearer CAN3\_TOKEN

Expected: 200, có J2 vừa lưu

```



\#### TC-FAV-004: Xóa favorite

```

DELETE /api/favorites/<J2>

Authorization: Bearer CAN3\_TOKEN

Expected: 200

Verify: GET /api/favorites → J2 không còn

```



\#### TC-FAV-005: Employer lưu job → 403

```

POST /api/favorites/<J1>

Authorization: Bearer EMP1\_TOKEN

Expected: 403, BR-601 (chỉ Candidate)

```



\---



\### MODULE 8 — NOTIFICATION



\#### TC-NOTIF-001: Lấy notifications của Candidate2

```

GET /api/notifications

Authorization: Bearer CAN2\_TOKEN

Expected: 200, có 2 notifications chưa đọc

```



\#### TC-NOTIF-002: Mark một notification là đã đọc

```

PUT /api/notifications/<id>/read

Authorization: Bearer CAN2\_TOKEN

Expected: 200

Verify: GET /api/notifications → notification đó có isRead=true

```



\#### TC-NOTIF-003: Mark all as read

```

PUT /api/notifications/read-all

Authorization: Bearer CAN2\_TOKEN

Expected: 200

Verify: GET /api/notifications?isRead=false → trả về 0 items

```



\---



\### MODULE 9 — DASHBOARD



\#### TC-DASH-001: Candidate1 dashboard

```

GET /api/dashboard/candidate

Authorization: Bearer CAN1\_TOKEN

Expected: 200

Verify: totalApplications >= 2, reviewingApplications >= 1

Business Rule: BR-1001

```



\#### TC-DASH-002: Employer1 dashboard

```

GET /api/dashboard/employer

Authorization: Bearer EMP1\_TOKEN

Expected: 200

Verify: totalCompanies=2, totalJobs>=4

Business Rule: BR-1002

```



\#### TC-DASH-003: Admin dashboard

```

GET /api/dashboard/admin

Authorization: Bearer ADMIN\_TOKEN

Expected: 200, có totalUsers, totalCompanies, totalJobs, totalApplications

Business Rule: BR-1003

```



\#### TC-DASH-004: Candidate gọi employer dashboard → 403

```

GET /api/dashboard/employer

Authorization: Bearer CAN1\_TOKEN

Expected: 403

```



\---



\### MODULE 10 — ADMIN



\#### TC-ADMIN-001: Lấy danh sách users

```

GET /api/admin/users

Authorization: Bearer ADMIN\_TOKEN

Expected: 200, pagination, có đủ các user test

```



\#### TC-ADMIN-002: Filter users theo role

```

GET /api/admin/users?role=Candidate

Authorization: Bearer ADMIN\_TOKEN

Expected: 200, tất cả items có role=Candidate

```



\#### TC-ADMIN-003: Lock Candidate3

```

PUT /api/admin/users/<Candidate3 id>/lock

Authorization: Bearer ADMIN\_TOKEN

Expected: 200

```



\#### TC-ADMIN-004: Candidate3 login sau khi bị lock → 400

```

POST /api/auth/login

Body: { email: "candidate3@test.com", password: "Test@123456" }

Expected: 400, BR-002

```



\#### TC-ADMIN-005: Refresh token của Candidate3 bị revoke ngay khi bị lock

```

POST /api/auth/refresh-token

Body: { refreshToken: "<CAN3 refresh token cũ>" }

Expected: 400 hoặc 401, BR-005

```



\#### TC-ADMIN-006: Unlock Candidate3

```

PUT /api/admin/users/<Candidate3 id>/unlock

Authorization: Bearer ADMIN\_TOKEN

Expected: 200

Verify: Candidate3 login được lại

```



\#### TC-ADMIN-007: Admin tự lock mình → lỗi

```

PUT /api/admin/users/<Admin id>/lock

Authorization: Bearer ADMIN\_TOKEN

Expected: 400, BR-003

```



\#### TC-ADMIN-008: Verify company

```

PUT /api/admin/companies/<DevPro Academy id>/verify

Authorization: Bearer ADMIN\_TOKEN

Expected: 200

Verify: GET /api/companies/<id> → isVerified=true

```



\#### TC-ADMIN-009: Disable company

```

PUT /api/admin/companies/<DevPro Academy id>/disable

Authorization: Bearer ADMIN\_TOKEN

Expected: 200

```



\#### TC-ADMIN-010: Employer1 tạo job thuộc company bị disabled → lỗi

```

POST /api/jobs

Authorization: Bearer EMP1\_TOKEN

Body: { companyId: "<DevPro Academy id>", title: "Test", ... }

Expected: 400, BR-305

```



\#### TC-ADMIN-011: Enable company lại

```

PUT /api/admin/companies/<DevPro Academy id>/enable

Authorization: Bearer ADMIN\_TOKEN

Expected: 200

```



\#### TC-ADMIN-012: Hide job J3

```

PUT /api/admin/jobs/<J3 id>/hide

Authorization: Bearer ADMIN\_TOKEN

Expected: 200

Verify: GET /api/jobs → J3 không xuất hiện, BR-406

```



\#### TC-ADMIN-013: Unhide job J3

```

PUT /api/admin/jobs/<J3 id>/unhide

Authorization: Bearer ADMIN\_TOKEN

Expected: 200

Verify: GET /api/jobs → J3 xuất hiện lại

```



\#### TC-ADMIN-014: Non-admin gọi admin endpoint → 403

```

GET /api/admin/users

Authorization: Bearer EMP1\_TOKEN

Expected: 403

```



\#### TC-ADMIN-015: Lấy audit logs

```

GET /api/admin/audit-logs

Authorization: Bearer ADMIN\_TOKEN

Expected: 200, pagination, có ít nhất 3 records từ seed data

```



\#### TC-ADMIN-016: Filter audit log theo action

```

GET /api/admin/audit-logs?action=LOGIN

Authorization: Bearer ADMIN\_TOKEN

Expected: 200, tất cả records có action=LOGIN

```



\---



\## PHASE 2 — CODE REVIEW



Sau khi chạy xong API tests, đọc source code và kiểm tra các mục sau.



\### 2.1 — PROJECT STRUCTURE



Đối chiếu với `10\_ProjectStructure.md`:



\- \[ ] Kiểm tra tất cả Controllers có trong `Controllers/` theo spec

\- \[ ] Kiểm tra Services có đủ Interface + Implementation

\- \[ ] Kiểm tra Repositories có đủ Interface + Implementation

\- \[ ] Kiểm tra DTOs được tổ chức đúng theo module

\- \[ ] Kiểm tra Validators có đủ cho từng Request DTO

\- \[ ] Frontend: modules structure đúng với spec

\- \[ ] Frontend: router files tách đúng theo role



\### 2.2 — CODING STANDARDS



Đối chiếu với `09\_CodingStandards.md`:



\- \[ ] \*\*Controller mỏng\*\*: Không có business logic, LINQ, hay validation trong Controller

\- \[ ] \*\*Async/Await\*\*: Tất cả DB operations đều async

\- \[ ] \*\*DTO Pattern\*\*: Không có endpoint nào trả Entity trực tiếp

\- \[ ] \*\*Custom Exceptions\*\*: Không có `throw new Exception()` — phải dùng `NotFoundException`, `BusinessException`, `ForbiddenException`

\- \[ ] \*\*Naming\*\*: PascalCase cho Class/Method, camelCase cho variable, prefix `I` cho Interface

\- \[ ] \*\*No Raw SQL\*\*: Không có raw SQL string trong code

\- \[ ] Frontend: Không có `axios.get()` trực tiếp trong component — phải qua API service

\- \[ ] Frontend: Store chỉ chứa auth state và global state



\### 2.3 — BUSINESS RULES COMPLIANCE



Đối chiếu với `02\_BusinessRules.md` — kiểm tra từng rule quan trọng có được implement trong code:



\*\*Auth:\*\*

\- \[ ] BR-102: Password validation (min 8 ký tự, hoa, thường, số) trong Validator

\- \[ ] BR-105: Rate limiting đã được config trong Program.cs

\- \[ ] BR-106: Sau đổi mật khẩu → revoke tất cả refresh token



\*\*Profile:\*\*

\- \[ ] BR-205: Set default CV → reset tất cả CV còn lại về false

\- \[ ] BR-206: Định nghĩa "active application" đúng (Pending/Reviewing/Interview)



\*\*Job:\*\*

\- \[ ] BR-406: Search filter đúng (Published + NotHidden + NotExpired)

\- \[ ] BR-404: SalaryMin ≤ SalaryMax được validate



\*\*Application:\*\*

\- \[ ] BR-704: State machine đúng — có dictionary/switch kiểm tra luồng hợp lệ

\- \[ ] BR-706: Accepted/Rejected là final state



\*\*Admin:\*\*

\- \[ ] BR-005: Lock user → revoke ALL refresh tokens ngay lập tức

\- \[ ] BR-003: Admin không tự lock mình



\### 2.4 — SECURITY CHECKLIST



\- \[ ] Tất cả protected endpoints có `\[Authorize]`

\- \[ ] Role-based endpoints có đúng policy (`\[Authorize(Roles = "Admin")]`, v.v.)

\- \[ ] Ownership check: Employer chỉ sửa được resource của mình

\- \[ ] File upload: kiểm tra magic bytes (không chỉ extension)

\- \[ ] JWT Secret không hardcode trong code — phải từ config/environment

\- \[ ] `appsettings.Development.json` có trong `.gitignore`



\### 2.5 — DATABASE DESIGN COMPLIANCE



Đối chiếu với `03\_DatabaseDesign.md`:



\- \[ ] Tất cả Entities có đúng fields theo spec

\- \[ ] `CandidateProfile` có field `ExperienceYear` (int)

\- \[ ] `Company` có cả `IsVerified` và `IsDisabled` (2 fields riêng biệt)

\- \[ ] `AuditLog` không có `IsDeleted`, `UpdatedAt` (immutable)

\- \[ ] `Notification` không có `IsDeleted`

\- \[ ] `User` không kế thừa `BaseEntity` — có fields riêng

\- \[ ] Query filters (`HasQueryFilter`) cho các entity có `IsDeleted`

\- \[ ] `CV.IsDefault`: chỉ một CV có IsDefault=true tại một thời điểm



\### 2.6 — API SPEC COMPLIANCE



Đối chiếu với `04\_ApiSpecification.md`:



\- \[ ] Response format đúng `{ success, message, data }`

\- \[ ] Pagination response đúng `{ items, page, pageSize, totalItems, totalPages }`

\- \[ ] `GET /api/dashboard/employer` response có field `totalCompanies`

\- \[ ] `GET /api/profile` response có cả `skills` và `cvs`

\- \[ ] `GET /api/jobs/{id}` tăng ViewCount với mọi request

\- \[ ] HTTP status codes đúng theo spec (201 cho create, 409 cho conflict, v.v.)



\### 2.7 — FRONTEND COMPLIANCE



Đối chiếu với `06\_FrontendArchitecture.md`:



\- \[ ] `axiosClient.ts` có refresh token interceptor với race condition handling (`isRefreshing` flag)

\- \[ ] Access Token lưu in-memory (Pinia store), KHÔNG lưu localStorage

\- \[ ] Refresh Token lưu localStorage

\- \[ ] Route guard kiểm tra cả `requiresAuth` và `roles`

\- \[ ] Khi reload trang → tự động refresh token và restore session

\- \[ ] Error handling tập trung trong interceptor (401→refresh, 403→/403, 500→toast)



\---



\## PHASE 3 — BÁO CÁO TỔNG HỢP



Sau khi hoàn thành cả 2 phases, xuất file báo cáo `TEST\_REPORT.md` với nội dung:



```markdown

\# TEST REPORT — Job Recruitment Platform

Generated: <datetime>



\## SUMMARY

\- Total API Tests: X

\- Passed: X ✅

\- Failed: X ❌

\- Code Review Issues: X



\## PHASE 1 — API TEST RESULTS



\### Passed ✅

\- TC-AUTH-001: ...

\- ...



\### Failed ❌

\- TC-XXX-XXX: <mô tả lỗi>

&#x20; - Expected: ...

&#x20; - Actual: ...

&#x20; - Response: ...



\## PHASE 2 — CODE REVIEW ISSUES



\### Critical 🔴 (phải sửa trước khi deploy)

\- \[ ] <issue>: <file>, <line>, <mô tả>



\### Warning 🟡 (nên sửa)

\- \[ ] <issue>



\### Info 🔵 (gợi ý cải thiện)

\- \[ ] <issue>



\## BUSINESS RULES VIOLATIONS

List các BR nào bị vi phạm (nếu có)



\## RECOMMENDED FIXES

Với mỗi issue Critical, đề xuất cách sửa cụ thể.

```



Lưu file vào: `docs/TEST\_REPORT.md`



\---



\## LƯU Ý QUAN TRỌNG



1\. \*\*Chạy tests theo thứ tự\*\* — nhiều test phụ thuộc vào kết quả của test trước (token, IDs).

2\. \*\*Lưu IDs thực tế\*\* từ seed data hoặc từ response của các test trước vào biến shell.

3\. \*\*Không dừng khi gặp lỗi\*\* — ghi lại FAIL và tiếp tục test các case khác.

4\. \*\*Với Code Review\*\* — đọc file thực tế trong codebase, không suy đoán.

5\. \*\*Báo cáo phải khách quan\*\* — ghi đúng những gì thực sự xảy ra.

