# AGENT PROMPT — SPRINT 6 + SPRINT 7

## SOURCE OF TRUTH (MANDATORY)

Read these docs before writing any code:
- `02_BusinessRules.md` — BR-601→609 (Apply), BR-701→706 (Application status), BR-801→803 (Favorite), BR-901→903 (Notification), BR-206 (CV delete restriction)
- `03_DatabaseDesign.md` — Application, FavoriteJob, Notification entities
- `04_ApiSpecification.md` — /api/applications, /api/favorites, /api/notifications endpoints
- `09_CodingStandards.md` — naming, async, DTO, repository, service rules
- `10_ProjectStructure.md` — folder structure
---


## CONTEXT

Tiếp theo Sprint 4+5 đã hoàn thành. Hiện tại đã có:
- Auth, Profile, Skill, Company, Job API hoạt động
- Entities: đủ các entity đến `Job`, `JobSkill`
- Migrations: `InitialCreate`, `AddCandidateProfile`, `AddCompany`, `AddJob`

Sprint 6 implement **Application Module** — Candidate ứng tuyển, Employer xử lý hồ sơ.
Sprint 7 implement **Favorite Jobs** — Candidate lưu và quản lý việc làm yêu thích.

---

## QUY TẮC BẮT BUỘC

Tuân thủ đầy đủ coding standards từ Sprint trước.

---

## BƯỚC 1 — ENTITIES

**Tạo `Enums/ApplicationStatus.cs`:**

```csharp
public enum ApplicationStatus
{
    Pending   = 0,
    Reviewing = 1,
    Interview = 2,
    Accepted  = 3,
    Rejected  = 4
}
```

**Tạo `Entities/Application.cs`:**

```csharp
public class Application
{
    public Guid Id { get; set; }
    public Guid JobId { get; set; }
    public Guid CandidateId { get; set; }
    public Guid CVId { get; set; }
    public string? CoverLetter { get; set; }
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
    public DateTime AppliedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public Job Job { get; set; } = null!;
    public User Candidate { get; set; } = null!;
    public CV CV { get; set; } = null!;
}
```

**Tạo `Entities/FavoriteJob.cs`:**

```csharp
public class FavoriteJob
{
    public Guid CandidateId { get; set; }
    public Guid JobId { get; set; }
    public DateTime CreatedAt { get; set; }

    public User Candidate { get; set; } = null!;
    public Job Job { get; set; } = null!;
}
```

---

## BƯỚC 2 — DBCONTEXT UPDATE

**Thêm vào `ApplicationDbContext.cs`:**

```csharp
public DbSet<Application> Applications { get; set; }
public DbSet<FavoriteJob> FavoriteJobs { get; set; }
```

**Fluent API config:**

- `Application`:
  - `Status` → HasConversion<int>()
  - `CoverLetter` → không giới hạn
  - `JobId`, `CandidateId`, `CVId` → FK

- `FavoriteJob`:
  - Composite PK: `CandidateId + JobId`

---

## BƯỚC 3 — MIGRATIONS

```
Add-Migration AddApplication
Update-Database

Add-Migration AddFavoriteJob
Update-Database
```

---

## BƯỚC 4 — CvRepository UPDATE

**Cập nhật `CvRepository.cs`** — implement đầy đủ `IsUsedInActiveApplicationAsync`:

```csharp
public async Task<bool> IsUsedInActiveApplicationAsync(Guid cvId)
{
    var activeStatuses = new[] {
        (int)ApplicationStatus.Pending,
        (int)ApplicationStatus.Reviewing,
        (int)ApplicationStatus.Interview
    };
    return await _context.Applications
        .AnyAsync(a => a.CVId == cvId && activeStatuses.Contains((int)a.Status));
}
```

---

## BƯỚC 5 — DTOs

**Tạo `DTOs/Application/ApplyJobRequest.cs`:**
- JobId (Guid, required)
- CVId (Guid, required)
- CoverLetter (string?)

**Tạo `DTOs/Application/UpdateApplicationStatusRequest.cs`:**
- Status (string, required) — "Reviewing" | "Interview" | "Accepted" | "Rejected"

**Tạo `DTOs/Application/ApplicationResponse.cs`:**
- Id, JobId, JobTitle, CompanyName, CompanyLogoUrl
- CVId, CVFileName
- CoverLetter
- Status (string — tên trạng thái)
- AppliedAt, UpdatedAt

**Tạo `DTOs/Application/ApplicantResponse.cs`** (dành cho Employer xem):
- Id (ApplicationId)
- CandidateId, CandidateFullName, CandidateEmail, CandidateAvatarUrl
- CVId, CVFileName, CVFileUrl
- CoverLetter
- Status (string)
- AppliedAt, UpdatedAt

---

## BƯỚC 6 — VALIDATORS

**Tạo `Validators/Application/ApplyJobRequestValidator.cs`:**
- JobId: NotEmpty
- CVId: NotEmpty

**Tạo `Validators/Application/UpdateApplicationStatusRequestValidator.cs`:**
- Status: NotEmpty, Must be one of "Reviewing", "Interview", "Accepted", "Rejected"

---

## BƯỚC 7 — REPOSITORIES

**Tạo `Repositories/Interfaces/IApplicationRepository.cs`:**

```csharp
public interface IApplicationRepository
{
    Task<Application?> GetByIdAsync(Guid id);
    Task<Application?> GetByIdWithDetailsAsync(Guid id);
    Task<bool> HasAppliedAsync(Guid jobId, Guid candidateId);
    Task<(List<Application> Items, int Total)> GetByCandidateIdAsync(Guid candidateId, int page, int pageSize, ApplicationStatus? status);
    Task<(List<Application> Items, int Total)> GetByJobIdAsync(Guid jobId, int page, int pageSize);
    Task AddAsync(Application application);
    Task UpdateAsync(Application application);
}
```

**Tạo `Repositories/Interfaces/IFavoriteJobRepository.cs`:**

```csharp
public interface IFavoriteJobRepository
{
    Task<bool> IsFavoriteAsync(Guid candidateId, Guid jobId);
    Task<(List<FavoriteJob> Items, int Total)> GetByCandidateIdAsync(Guid candidateId, int page, int pageSize);
    Task AddAsync(FavoriteJob favorite);
    Task RemoveAsync(Guid candidateId, Guid jobId);
}
```

**Tạo implementations** `ApplicationRepository.cs`, `FavoriteJobRepository.cs`.

---

## BƯỚC 8 — SERVICES

**Tạo `Services/Interfaces/IApplicationService.cs`:**

```csharp
public interface IApplicationService
{
    Task<ApplicationResponse> ApplyAsync(ApplyJobRequest request);
    Task<PaginationResponse<ApplicationResponse>> GetMyApplicationsAsync(int page, int pageSize, string? status);
    Task<PaginationResponse<ApplicantResponse>> GetApplicantsByJobAsync(Guid jobId, int page, int pageSize);
    Task<ApplicationResponse> UpdateStatusAsync(Guid id, UpdateApplicationStatusRequest request);
}
```

**Tạo `Services/Implementations/ApplicationService.cs`** với business logic:

- `ApplyAsync`:
  - Kiểm tra role = Candidate → ForbiddenException
  - Lấy Job → NotFoundException
  - Kiểm tra Job Status = Published → BusinessException "Tin tuyển dụng không còn nhận hồ sơ"
  - Kiểm tra Job không bị ẩn (`IsHidden = false`) → BusinessException
  - Kiểm tra Job chưa hết hạn (`ExpiredDate > DateTime.UtcNow`) → BusinessException
  - Kiểm tra chưa apply Job này trước đó → BusinessException "Bạn đã ứng tuyển vị trí này rồi" (409)
  - Kiểm tra CV thuộc Candidate hiện tại → ForbiddenException
  - Tạo Application với `Status = Pending`, `AppliedAt = DateTime.UtcNow`
  - **Tạo Notification cho Employer**: "Có ứng viên mới ứng tuyển vào [JobTitle]"

- `GetMyApplicationsAsync`:
  - Lấy candidateId từ `ICurrentUserService`
  - Filter theo status nếu có
  - Map sang `ApplicationResponse`

- `GetApplicantsByJobAsync`:
  - Lấy Job → NotFoundException
  - Kiểm tra Job thuộc Company của Employer hiện tại → ForbiddenException
  - Trả về danh sách `ApplicantResponse`

- `UpdateStatusAsync`:
  - Lấy Application → NotFoundException
  - Kiểm tra Job thuộc Company của Employer hiện tại → ForbiddenException
  - Validate luồng chuyển đổi hợp lệ:

```
Pending   → Reviewing
Reviewing → Interview
Reviewing → Rejected
Interview → Accepted
Interview → Rejected
```

  - Accepted, Rejected là trạng thái cuối → BusinessException nếu cố update tiếp
  - Không cho phép nhảy cóc → BusinessException "Chuyển trạng thái không hợp lệ"
  - **Tạo Notification cho Candidate**: "Hồ sơ của bạn tại [CompanyName] đã được cập nhật: [NewStatus]"

**Tạo `Services/Interfaces/IFavoriteService.cs`:**

```csharp
public interface IFavoriteService
{
    Task AddAsync(Guid jobId);
    Task RemoveAsync(Guid jobId);
    Task<PaginationResponse<JobResponse>> GetMyFavoritesAsync(int page, int pageSize);
}
```

**Tạo `Services/Implementations/FavoriteService.cs`** với business logic:

- `AddAsync`:
  - Kiểm tra Job tồn tại → NotFoundException
  - Kiểm tra chưa lưu → BusinessException "Đã lưu việc làm này rồi" (409)
  - Thêm FavoriteJob

- `RemoveAsync`:
  - Kiểm tra đang có trong favorites → NotFoundException
  - Xóa FavoriteJob

- `GetMyFavoritesAsync`:
  - Lấy candidateId từ `ICurrentUserService`
  - Include Job + Company + JobSkills.Skill
  - Map sang `JobResponse`

---

## BƯỚC 9 — NOTIFICATION SERVICE (nội bộ)

Sprint này cần tạo Notification khi Apply và khi Update Status. Tạo Notification entity và service cơ bản ngay trong Sprint này.

**Tạo `Entities/Notification.cs`:**

```csharp
public class Notification
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public bool IsRead { get; set; } = false;
    public DateTime? ReadAt { get; set; }
    public DateTime CreatedAt { get; set; }

    public User User { get; set; } = null!;
}
```

**Thêm DbSet:**

```csharp
public DbSet<Notification> Notifications { get; set; }
```

**Migration:**

```
Add-Migration AddNotification
Update-Database
```

**Tạo `Repositories/Interfaces/INotificationRepository.cs`:**

```csharp
public interface INotificationRepository
{
    Task<(List<Notification> Items, int Total)> GetByUserIdAsync(Guid userId, int page, int pageSize, bool? isRead);
    Task<Notification?> GetByIdAsync(Guid id);
    Task AddAsync(Notification notification);
    Task UpdateAsync(Notification notification);
    Task MarkAllAsReadAsync(Guid userId);
}
```

**Tạo `Services/Interfaces/INotificationService.cs`:**

```csharp
public interface INotificationService
{
    Task CreateAsync(Guid userId, string title, string content);
    Task<PaginationResponse<NotificationResponse>> GetMyNotificationsAsync(int page, int pageSize, bool? isRead);
    Task MarkAsReadAsync(Guid id);
    Task MarkAllAsReadAsync();
}
```

**Tạo `Services/Implementations/NotificationService.cs`** — implement đầy đủ.

**Tạo `DTOs/Notification/NotificationResponse.cs`:**
- Id, Title, Content, IsRead, ReadAt, CreatedAt

**Tạo `Controllers/NotificationController.cs`:**

```
GET /api/notifications                → GetMyNotificationsAsync  [Authorize]
PUT /api/notifications/{id}/read      → MarkAsReadAsync          [Authorize]
PUT /api/notifications/read-all       → MarkAllAsReadAsync       [Authorize]
```

---

## BƯỚC 10 — CONTROLLERS

**Tạo `Controllers/ApplicationController.cs`:**

```
POST /api/applications                   → ApplyAsync                [Authorize(Candidate)]
GET  /api/applications/my                → GetMyApplicationsAsync    [Authorize(Candidate)]
GET  /api/applications/job/{jobId}       → GetApplicantsByJobAsync   [Authorize(Employer)]
PUT  /api/applications/{id}/status       → UpdateStatusAsync         [Authorize(Employer)]
```

Query params cho `/my`: `page`, `pageSize`, `status` (optional string).

**Tạo `Controllers/FavoriteController.cs`:**

```
POST   /api/favorites/{jobId}  → AddAsync              [Authorize(Candidate)]
DELETE /api/favorites/{jobId}  → RemoveAsync           [Authorize(Candidate)]
GET    /api/favorites          → GetMyFavoritesAsync   [Authorize(Candidate)]
```

---

## BƯỚC 11 — AUTOMAPPER

**Cập nhật `MappingProfile.cs`:**

```csharp
CreateMap<Application, ApplicationResponse>()
    .ForMember(dest => dest.JobTitle,       opt => opt.MapFrom(src => src.Job.Title))
    .ForMember(dest => dest.CompanyName,    opt => opt.MapFrom(src => src.Job.Company.Name))
    .ForMember(dest => dest.CompanyLogoUrl, opt => opt.MapFrom(src => src.Job.Company.LogoUrl))
    .ForMember(dest => dest.CVFileName,     opt => opt.MapFrom(src => src.CV.FileName))
    .ForMember(dest => dest.Status,         opt => opt.MapFrom(src => src.Status.ToString()));

CreateMap<Application, ApplicantResponse>()
    .ForMember(dest => dest.CandidateFullName,  opt => opt.MapFrom(src => src.Candidate.FullName))
    .ForMember(dest => dest.CandidateEmail,     opt => opt.MapFrom(src => src.Candidate.Email))
    .ForMember(dest => dest.CandidateAvatarUrl, opt => opt.MapFrom(src => src.Candidate.AvatarUrl))
    .ForMember(dest => dest.CVFileName,         opt => opt.MapFrom(src => src.CV.FileName))
    .ForMember(dest => dest.CVFileUrl,          opt => opt.MapFrom(src => src.CV.FileUrl))
    .ForMember(dest => dest.Status,             opt => opt.MapFrom(src => src.Status.ToString()));

CreateMap<Notification, NotificationResponse>();
```

---

## BƯỚC 12 — PROGRAM.CS UPDATE

```csharp
builder.Services.AddScoped<IApplicationRepository, ApplicationRepository>();
builder.Services.AddScoped<IFavoriteJobRepository, FavoriteJobRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<IApplicationService, ApplicationService>();
builder.Services.AddScoped<IFavoriteService, FavoriteService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
```

---

## BƯỚC 13 — FRONTEND

### Application

**Tạo `src/modules/application/types/Application.ts`:**

```typescript
export type ApplicationStatusLabel = 'Pending' | 'Reviewing' | 'Interview' | 'Accepted' | 'Rejected'

export interface ApplicationResponse {
  id: string
  jobId: string
  jobTitle: string
  companyName: string
  companyLogoUrl?: string
  cvId: string
  cvFileName: string
  coverLetter?: string
  status: ApplicationStatusLabel
  appliedAt: string
  updatedAt?: string
}

export interface ApplicantResponse {
  id: string
  candidateId: string
  candidateFullName: string
  candidateEmail: string
  candidateAvatarUrl?: string
  cvId: string
  cvFileName: string
  cvFileUrl: string
  coverLetter?: string
  status: ApplicationStatusLabel
  appliedAt: string
  updatedAt?: string
}

export interface ApplyJobRequest {
  jobId: string
  cvId: string
  coverLetter?: string
}
```

**Tạo `src/modules/application/api/applicationApi.ts`**.

**Tạo `src/modules/application/pages/MyApplicationsPage.vue`:**
- Hiển thị danh sách Application của Candidate
- Filter theo Status (tab hoặc dropdown)
- Badge màu theo Status: Pending=xám, Reviewing=xanh dương, Interview=vàng, Accepted=xanh lá, Rejected=đỏ
- Tên Job link sang JobDetailPage

**Tạo `src/modules/application/components/ApplyModal.vue`:**
- Được gọi từ JobDetailPage
- Dropdown chọn CV (từ danh sách CV của Candidate)
- Textarea CoverLetter
- Nút Submit

**Tạo `src/modules/application/pages/ApplicantListPage.vue`** (Employer):
- Hiển thị danh sách ứng viên cho một Job cụ thể
- Thông tin Candidate, CV link download, CoverLetter
- Dropdown thay đổi Status (chỉ hiển thị các status hợp lệ theo luồng)

**Cập nhật `JobDetailPage.vue`:**
- Nút "Ứng tuyển ngay" mở `ApplyModal.vue`
- Hiển thị "Đã ứng tuyển" nếu Candidate đã apply

### Favorite

**Tạo `src/modules/favorite/api/favoriteApi.ts`**.

**Tạo `src/modules/favorite/pages/FavoriteJobsPage.vue`:**
- Danh sách Job đã lưu (dùng JobCard)
- Nút bỏ lưu

**Cập nhật `JobCard.vue`:**
- Thêm nút bookmark (toggle favorite)
- Hiển thị trạng thái đã lưu

### Notification

**Tạo `src/modules/notification/api/notificationApi.ts`**.

**Tạo `src/modules/notification/components/NotificationDropdown.vue`:**
- Icon chuông với badge số lượng chưa đọc
- Dropdown hiển thị 5 notification mới nhất
- Click vào → đánh dấu đã đọc
- Link "Xem tất cả"

**Tạo `src/modules/notification/pages/NotificationPage.vue`:**
- Danh sách tất cả notifications
- Nút "Đánh dấu tất cả đã đọc"
- Filter: Tất cả / Chưa đọc

**Cập nhật `notificationStore.ts`:**
- `notifications`, `unreadCount`
- `fetchNotifications()`, `markAsRead()`, `markAllAsRead()`

**Cập nhật router:**

```typescript
// candidate.routes.ts
{ path: '/applications',       component: MyApplicationsPage,  meta: { requiresAuth: true, roles: ['Candidate'] } },
{ path: '/favorites',          component: FavoriteJobsPage,    meta: { requiresAuth: true, roles: ['Candidate'] } },
{ path: '/notifications',      component: NotificationPage,    meta: { requiresAuth: true } },

// employer.routes.ts
{ path: '/jobs/:id/applicants', component: ApplicantListPage,  meta: { requiresAuth: true, roles: ['Employer'] } },
```

---

## KẾT QUẢ CUỐI CÙNG

**Backend:**
- [ ] Migrations `AddApplication`, `AddFavoriteJob`, `AddNotification` chạy thành công
- [ ] `POST /api/applications` — Candidate apply được Job hợp lệ
- [ ] Apply trùng → 409
- [ ] Apply Job hết hạn / đóng / bị ẩn → 400
- [ ] `GET /api/applications/my` trả đúng danh sách của Candidate
- [ ] `GET /api/applications/job/{id}` chỉ Employer owner xem được
- [ ] `PUT /api/applications/{id}/status` theo đúng luồng Pending→Reviewing→...
- [ ] Nhảy cóc trạng thái → 400
- [ ] Update trạng thái tạo Notification cho đúng đối tượng
- [ ] Apply tạo Notification cho Employer
- [ ] `POST /api/favorites/{jobId}` lưu được, lưu trùng → 409
- [ ] `GET /api/favorites` phân trang
- [ ] CV đang dùng trong Application active không xóa được → 400

**Frontend:**
- [ ] ApplyModal chọn CV, nhập cover letter, submit
- [ ] MyApplicationsPage hiển thị đúng, filter theo status
- [ ] ApplicantListPage Employer thấy đúng applicants
- [ ] Dropdown Status chỉ hiển thị transition hợp lệ
- [ ] FavoriteJobsPage toggle bookmark hoạt động
- [ ] NotificationDropdown hiển thị unread count
- [ ] Notification đánh dấu đã đọc hoạt động

---

## SUGGESTED COMMIT

```
feat(sprint6): application module — apply, view applications, update status, notifications
feat(sprint7): favorite jobs — save, remove, list favorites
db: add AddApplication, AddFavoriteJob, AddNotification migrations
```