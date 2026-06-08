# AGENT PROMPT — SPRINT 8 + 9 + 10 + 11

## SOURCE OF TRUTH (MANDATORY)

Read these docs before writing any code:
- `02_BusinessRules.md` — BR-1001→1003 (Dashboard), BR-1101→1105 (Admin), BR-1201→1202 (AuditLog), BR-005 (Lock user revoke token)
- `03_DatabaseDesign.md` — AuditLog entity
- `04_ApiSpecification.md` — /api/dashboard, /api/admin, /api/admin/audit-logs endpoints
- `09_CodingStandards.md` — naming, async, DTO, repository, service rules
- `10_ProjectStructure.md` — folder structure
---


## CONTEXT

Tiếp theo Sprint 6+7 đã hoàn thành. Toàn bộ các entity core đã có. Sprint này hoàn thiện:
- Sprint 8: Dashboard (Candidate, Employer, Admin)
- Sprint 9: Admin Module (User, Company, Job management, Skill management)
- Sprint 10+11: AuditLog (entity, service, controller, frontend)

---

## QUY TẮC BẮT BUỘC

Tuân thủ đầy đủ coding standards từ Sprint trước.

---

# SPRINT 8 — DASHBOARD

## BƯỚC 1 — DTOs

**Tạo `DTOs/Dashboard/CandidateDashboardResponse.cs`:**

```csharp
public class CandidateDashboardResponse
{
    public int TotalApplications { get; set; }
    public int PendingApplications { get; set; }
    public int ReviewingApplications { get; set; }
    public int InterviewApplications { get; set; }
    public int AcceptedApplications { get; set; }
    public int RejectedApplications { get; set; }
}
```

**Tạo `DTOs/Dashboard/EmployerDashboardResponse.cs`:**

```csharp
public class EmployerDashboardResponse
{
    public int TotalCompanies { get; set; }
    public int TotalJobs { get; set; }
    public int TotalApplications { get; set; }
    public int TotalCandidates { get; set; } // distinct candidates
}
```

**Tạo `DTOs/Dashboard/AdminDashboardResponse.cs`:**

```csharp
public class AdminDashboardResponse
{
    public int TotalUsers { get; set; }
    public int TotalCompanies { get; set; }
    public int TotalJobs { get; set; }
    public int TotalApplications { get; set; }
}
```

---

## BƯỚC 2 — SERVICE

**Tạo `Services/Interfaces/IDashboardService.cs`:**

```csharp
public interface IDashboardService
{
    Task<CandidateDashboardResponse> GetCandidateDashboardAsync();
    Task<EmployerDashboardResponse> GetEmployerDashboardAsync();
    Task<AdminDashboardResponse> GetAdminDashboardAsync();
}
```

**Tạo `Services/Implementations/DashboardService.cs`** với logic:

- `GetCandidateDashboardAsync`:
  - Lấy candidateId từ ICurrentUserService
  - GroupBy Status, đếm từng loại
  - Dùng EF Core GroupBy hoặc multiple Count queries

- `GetEmployerDashboardAsync`:
  - TotalCompanies: Count Companies của Employer (IsDeleted=false)
  - TotalJobs: Count Jobs thuộc Companies của Employer (IsDeleted=false)
  - TotalApplications: Count Applications của các Jobs đó
  - TotalCandidates: Count **distinct** CandidateId trong Applications của Jobs đó

- `GetAdminDashboardAsync`:
  - TotalUsers: Count Users (không kể IsDeleted nếu có)
  - TotalCompanies: Count Companies (IsDeleted=false)
  - TotalJobs: Count Jobs (IsDeleted=false)
  - TotalApplications: Count tất cả Applications

---

## BƯỚC 3 — CONTROLLER

**Tạo `Controllers/DashboardController.cs`:**

```
GET /api/dashboard/candidate → GetCandidateDashboardAsync  [Authorize(Candidate)]
GET /api/dashboard/employer  → GetEmployerDashboardAsync   [Authorize(Employer)]
GET /api/dashboard/admin     → GetAdminDashboardAsync      [Authorize(Admin)]
```

---

## BƯỚC 4 — PROGRAM.CS UPDATE

```csharp
builder.Services.AddScoped<IDashboardService, DashboardService>();
```

---

## BƯỚC 5 — FRONTEND DASHBOARD

**Tạo `src/modules/auth/pages/CandidateDashboardPage.vue`:**
- 6 stat cards: Total, Pending, Reviewing, Interview, Accepted, Rejected
- Màu: Pending=xám, Reviewing=xanh, Interview=vàng, Accepted=xanh lá, Rejected=đỏ
- Link "Xem danh sách" sang MyApplicationsPage

**Tạo `src/modules/auth/pages/EmployerDashboardPage.vue`:**
- 4 stat cards: Companies, Jobs, Applications, Candidates
- Link "Quản lý công ty", "Quản lý tin tuyển dụng"

**Tạo `src/modules/auth/pages/AdminDashboardPage.vue`:**
- 4 stat cards: Users, Companies, Jobs, Applications
- Link sang các trang quản lý tương ứng

**Cập nhật router:**

```typescript
{ path: '/dashboard/candidate',  component: CandidateDashboardPage,  meta: { requiresAuth: true, roles: ['Candidate'] } },
{ path: '/dashboard/employer',   component: EmployerDashboardPage,   meta: { requiresAuth: true, roles: ['Employer'] } },
{ path: '/admin/dashboard',      component: AdminDashboardPage,      meta: { requiresAuth: true, roles: ['Admin'] } },
```

---

---

# SPRINT 9 — ADMIN MODULE

## BƯỚC 1 — DTOs

**Tạo `DTOs/User/UserResponse.cs`:**
- Id, Email, FullName, PhoneNumber, AvatarUrl, Role, IsActive, CreatedAt

**Tạo `DTOs/Admin/LockUnlockUserResponse.cs`:**
- UserId, IsActive, Message

---

## BƯỚC 2 — SERVICE

**Tạo `Services/Interfaces/IAdminService.cs`:**

```csharp
public interface IAdminService
{
    // Users
    Task<PaginationResponse<UserResponse>> GetUsersAsync(int page, int pageSize, string? keyword, string? role, bool? isActive);
    Task<UserResponse> GetUserByIdAsync(Guid id);
    Task LockUserAsync(Guid id);
    Task UnlockUserAsync(Guid id);

    // Companies
    Task<PaginationResponse<CompanyResponse>> GetCompaniesAsync(int page, int pageSize, string? keyword, bool? isVerified, bool? isDisabled);
    Task VerifyCompanyAsync(Guid id);
    Task DisableCompanyAsync(Guid id);
    Task EnableCompanyAsync(Guid id);

    // Jobs
    Task<PaginationResponse<JobResponse>> GetJobsAsync(int page, int pageSize, string? keyword, bool? isHidden);
    Task HideJobAsync(Guid id);
    Task UnhideJobAsync(Guid id);
}
```

**Tạo `Services/Implementations/AdminService.cs`** với business logic:

- `LockUserAsync`:
  - Kiểm tra User tồn tại → NotFoundException
  - Không cho phép lock chính mình (Admin tự lock mình) → BusinessException
  - Set `IsActive = false`
  - Revoke toàn bộ Refresh Token: gọi `IUserRepository.RevokeAllRefreshTokensAsync(userId)`
  - Ghi AuditLog: action = `LOCK_USER`

- `UnlockUserAsync`:
  - Kiểm tra User tồn tại → NotFoundException
  - Set `IsActive = true`
  - Ghi AuditLog: action = `UNLOCK_USER`

- `VerifyCompanyAsync`:
  - Set `IsVerified = true`
  - Ghi AuditLog: action = `VERIFY_COMPANY`

- `DisableCompanyAsync`:
  - Set `IsDisabled = true`
  - Ghi AuditLog: action = `DISABLE_COMPANY`

- `EnableCompanyAsync`:
  - Set `IsDisabled = false`

- `HideJobAsync`:
  - Set `IsHidden = true`
  - Ghi AuditLog: action = `HIDE_JOB`

- `UnhideJobAsync`:
  - Set `IsHidden = false`
  - Ghi AuditLog: action = `UNHIDE_JOB`

---

## BƯỚC 3 — AUDIT LOG ENTITY & SERVICE

**Tạo `Entities/AuditLog.cs`:**

```csharp
public class AuditLog
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? IpAddress { get; set; }
    public DateTime CreatedAt { get; set; }

    public User User { get; set; } = null!;
}
```

**Thêm DbSet:**

```csharp
public DbSet<AuditLog> AuditLogs { get; set; }
```

**Fluent API:**
- `Action` → MaxLength(100)
- `IpAddress` → MaxLength(50)
- Không có `IsDeleted` — immutable

**Migration:**

```
Add-Migration AddAuditLog
Update-Database
```

**Tạo `Repositories/Interfaces/IAuditLogRepository.cs`:**

```csharp
public interface IAuditLogRepository
{
    Task AddAsync(AuditLog log);
    Task<(List<AuditLog> Items, int Total)> GetPagedAsync(
        int page, int pageSize,
        Guid? userId, string? action,
        DateTime? fromDate, DateTime? toDate);
}
```

**Tạo `Services/Interfaces/IAuditLogService.cs`:**

```csharp
public interface IAuditLogService
{
    Task LogAsync(string action, string? description = null);
    Task<PaginationResponse<AuditLogResponse>> GetPagedAsync(
        int page, int pageSize,
        Guid? userId, string? action,
        DateTime? fromDate, DateTime? toDate);
}
```

`LogAsync` lấy `UserId` và `IpAddress` từ `ICurrentUserService` và `IHttpContextAccessor`.

**Tạo `DTOs/AuditLog/AuditLogResponse.cs`:**
- Id, UserId, UserEmail, Action, Description, IpAddress, CreatedAt

**Cập nhật `AuthService.cs`** — ghi AuditLog cho Login và ChangePassword:
- Login thành công → `IAuditLogService.LogAsync(AuditActions.LOGIN)`
- Change Password → `IAuditLogService.LogAsync(AuditActions.CHANGE_PASSWORD)`

**Cập nhật `JobService.cs`** — ghi AuditLog:
- CreateJob → `CREATE_JOB`
- UpdateJob → `UPDATE_JOB`
- DeleteJob → `DELETE_JOB`

**Cập nhật `ApplicationService.cs`** — ghi AuditLog:
- ApplyJob → `APPLY_JOB`

---

## BƯỚC 4 — CONTROLLER

**Tạo `Controllers/AdminController.cs`** với toàn bộ route Admin Only:

```
GET  /api/admin/users                     → GetUsersAsync
GET  /api/admin/users/{id}                → GetUserByIdAsync
PUT  /api/admin/users/{id}/lock           → LockUserAsync
PUT  /api/admin/users/{id}/unlock         → UnlockUserAsync

GET  /api/admin/companies                 → GetCompaniesAsync
PUT  /api/admin/companies/{id}/verify     → VerifyCompanyAsync
PUT  /api/admin/companies/{id}/disable    → DisableCompanyAsync
PUT  /api/admin/companies/{id}/enable     → EnableCompanyAsync

GET  /api/admin/jobs                      → GetJobsAsync
PUT  /api/admin/jobs/{id}/hide            → HideJobAsync
PUT  /api/admin/jobs/{id}/unhide          → UnhideJobAsync

GET  /api/admin/audit-logs                → GetPagedAsync (AuditLog)
```

---

## BƯỚC 5 — PROGRAM.CS UPDATE

```csharp
builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();
builder.Services.AddScoped<IAuditLogService, AuditLogService>();
builder.Services.AddScoped<IAdminService, AdminService>();
```

---

## BƯỚC 6 — FRONTEND ADMIN

**Tạo `src/modules/admin/api/adminApi.ts`:**

```typescript
export const adminApi = {
  // users
  getUsers: (params) => axiosClient.get('/admin/users', { params }),
  getUserById: (id) => axiosClient.get(`/admin/users/${id}`),
  lockUser: (id) => axiosClient.put(`/admin/users/${id}/lock`),
  unlockUser: (id) => axiosClient.put(`/admin/users/${id}/unlock`),
  // companies
  getCompanies: (params) => axiosClient.get('/admin/companies', { params }),
  verifyCompany: (id) => axiosClient.put(`/admin/companies/${id}/verify`),
  disableCompany: (id) => axiosClient.put(`/admin/companies/${id}/disable`),
  enableCompany: (id) => axiosClient.put(`/admin/companies/${id}/enable`),
  // jobs
  getJobs: (params) => axiosClient.get('/admin/jobs', { params }),
  hideJob: (id) => axiosClient.put(`/admin/jobs/${id}/hide`),
  unhideJob: (id) => axiosClient.put(`/admin/jobs/${id}/unhide`),
  // audit logs
  getAuditLogs: (params) => axiosClient.get('/admin/audit-logs', { params }),
}
```

**Tạo `src/modules/admin/pages/UserManagementPage.vue`:**
- Bảng Users: Email, FullName, Role, IsActive, CreatedAt
- Filter: keyword, role, isActive
- Action: Lock / Unlock (với confirm dialog)
- Badge: Active=xanh, Locked=đỏ

**Tạo `src/modules/admin/pages/CompanyManagementPage.vue`:**
- Bảng Companies: Logo, Name, Owner, IsVerified, IsDisabled
- Filter: keyword, isVerified, isDisabled
- Action: Verify, Disable, Enable
- Badge: Verified=xanh, Disabled=đỏ

**Tạo `src/modules/admin/pages/JobManagementPage.vue`:**
- Bảng Jobs: Title, Company, Status, IsHidden, ExpiredDate
- Filter: keyword, isHidden
- Action: Hide / Unhide

**Tạo `src/modules/admin/pages/SkillManagementPage.vue`:**
- Bảng Skills: Id, Name
- Search theo keyword
- Form inline tạo Skill mới
- Nút Edit (inline edit), Delete
- Không cho xóa Skill đang được dùng → hiển thị tooltip / toast lỗi

**Tạo `src/modules/admin/pages/AuditLogPage.vue`:**
- Bảng AuditLogs: UserEmail, Action, Description, IpAddress, CreatedAt
- Filter: userId (text input), action (dropdown), fromDate, toDate
- Phân trang
- Không có action nào — read only

**Cập nhật `src/layouts/` với AdminLayout** chứa sidebar:
- Dashboard
- Quản lý người dùng
- Quản lý công ty
- Quản lý tin tuyển dụng
- Quản lý kỹ năng
- Audit Log

**Cập nhật router `admin.routes.ts`:**

```typescript
{ path: '/admin/dashboard',    component: AdminDashboardPage,      meta: { requiresAuth: true, roles: ['Admin'] } },
{ path: '/admin/users',        component: UserManagementPage,      meta: { requiresAuth: true, roles: ['Admin'] } },
{ path: '/admin/companies',    component: CompanyManagementPage,   meta: { requiresAuth: true, roles: ['Admin'] } },
{ path: '/admin/jobs',         component: JobManagementPage,       meta: { requiresAuth: true, roles: ['Admin'] } },
{ path: '/admin/skills',       component: SkillManagementPage,     meta: { requiresAuth: true, roles: ['Admin'] } },
{ path: '/admin/audit-logs',   component: AuditLogPage,            meta: { requiresAuth: true, roles: ['Admin'] } },
```

---

## KẾT QUẢ CUỐI CÙNG

**Backend:**
- [ ] `GET /api/dashboard/candidate` trả đúng số liệu theo candidateId
- [ ] `GET /api/dashboard/employer` totalCandidates đếm distinct
- [ ] `GET /api/dashboard/admin` tổng hợp toàn hệ thống
- [ ] `PUT /api/admin/users/{id}/lock` revoke token ngay lập tức, user không login được
- [ ] `PUT /api/admin/users/{id}/unlock` user login được lại
- [ ] Admin không tự lock chính mình → 400
- [ ] `PUT /api/admin/companies/{id}/verify` set IsVerified
- [ ] `PUT /api/admin/companies/{id}/disable` set IsDisabled, Job của company đó không hiện trên search
- [ ] `PUT /api/admin/jobs/{id}/hide` job không xuất hiện trên search
- [ ] `PUT /api/admin/jobs/{id}/unhide` job xuất hiện lại
- [ ] Migration `AddAuditLog` chạy thành công
- [ ] Login ghi AuditLog action=LOGIN
- [ ] LockUser ghi AuditLog action=LOCK_USER
- [ ] `GET /api/admin/audit-logs` filter đúng theo userId, action, date range
- [ ] AuditLog không có endpoint PUT/DELETE

**Frontend:**
- [ ] 3 Dashboard pages hiển thị đúng số liệu
- [ ] UserManagementPage: lock/unlock với confirm dialog
- [ ] CompanyManagementPage: verify/disable/enable hoạt động
- [ ] JobManagementPage: hide/unhide hoạt động
- [ ] SkillManagementPage: CRUD đầy đủ, không xóa được skill đang dùng
- [ ] AuditLogPage: filter và phân trang, read-only

---

## SUGGESTED COMMIT

```
feat(sprint8): dashboard — candidate, employer, admin stats
feat(sprint9): admin module — user management, company, job, skill management
feat(sprint10-11): audit log — entity, service, admin view
db: add AddAuditLog migration
```