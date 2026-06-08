# 05_BackendArchitecture.md

# BACKEND ARCHITECTURE

## 1. Overview

Backend sử dụng:

```text
ASP.NET Core Web API
.NET 9
Entity Framework Core
SQL Server
JWT Authentication
FluentValidation
AutoMapper
```

Kiến trúc:

```text
Presentation Layer
        ↓
Service Layer
        ↓
Repository Layer
        ↓
Entity Framework Core
        ↓
SQL Server
```

---

# 2. Architecture Principles

## Separation Of Concerns

Mỗi Layer chỉ chịu trách nhiệm cho một nhiệm vụ riêng.

```text
Controller
    ↓
Service
    ↓
Repository
    ↓
DbContext
```

---

## Dependency Injection

Toàn bộ Service và Repository phải được đăng ký bằng DI.

Ví dụ:

```csharp
builder.Services.AddScoped<IJobService, JobService>();
builder.Services.AddScoped<IJobRepository, JobRepository>();
builder.Services.AddScoped<ISkillService, SkillService>();
builder.Services.AddScoped<ISkillRepository, SkillRepository>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<IAuditLogService, AuditLogService>();
```

---

## Async First

Mọi thao tác Database phải sử dụng Async.

Ví dụ:

```csharp
await _context.Jobs.ToListAsync();
```

---

# 3. Project Structure

```text
JobRecruitment.API
│
├── Controllers
├── Services
├── Repositories
├── Entities
├── DTOs
├── Data
├── Validators
├── Mappings
├── Exceptions
├── Middlewares
├── Extensions
├── Constants
├── Helpers
├── wwwroot
│
├── appsettings.json
└── Program.cs
```

---

# 4. Layers

## Controller Layer

Chịu trách nhiệm:

```text
Nhận HTTP Request
Trả HTTP Response
Gọi Service
```

Không được:

```text
Business Logic
Database Query
Validation Logic
```

Ví dụ:

```csharp
[HttpPost]
public async Task<IActionResult> Create(
    CreateJobRequest request)
{
    var result =
        await _jobService.CreateAsync(request);

    return Ok(result);
}
```

---

## Service Layer

Chịu trách nhiệm:

```text
Business Logic
Workflow
Authorization (Ownership Check)
Validation Logic
Gọi AuditLogService khi cần
```

Ví dụ:

```text
Apply Job
Publish Job
Close Job
Update Application Status
```

---

## Repository Layer

Chịu trách nhiệm:

```text
CRUD
Database Query
Include Navigation Properties
```

Không được:

```text
Business Logic
Authorization
Workflow
```

---

# 5. Folder Structure

## Controllers

```text
Controllers
│
├── AuthController.cs
├── ProfileController.cs
├── SkillController.cs
├── CompanyController.cs
├── JobController.cs
├── ApplicationController.cs
├── FavoriteController.cs
├── NotificationController.cs
├── DashboardController.cs
└── AdminController.cs
```

---

## Services

```text
Services
│
├── Interfaces
│   ├── IAuthService.cs
│   ├── IProfileService.cs
│   ├── ISkillService.cs
│   ├── ICompanyService.cs
│   ├── IJobService.cs
│   ├── IApplicationService.cs
│   ├── IFavoriteService.cs
│   ├── INotificationService.cs
│   ├── IDashboardService.cs
│   ├── IAdminService.cs
│   ├── IAuditLogService.cs
│   └── ICurrentUserService.cs
│
└── Implementations
    ├── AuthService.cs
    ├── ProfileService.cs
    ├── SkillService.cs
    ├── CompanyService.cs
    ├── JobService.cs
    ├── ApplicationService.cs
    ├── FavoriteService.cs
    ├── NotificationService.cs
    ├── DashboardService.cs
    ├── AdminService.cs
    ├── AuditLogService.cs
    └── CurrentUserService.cs
```

---

## Repositories

```text
Repositories
│
├── Interfaces
│   ├── IUserRepository.cs
│   ├── ISkillRepository.cs
│   ├── ICompanyRepository.cs
│   ├── IJobRepository.cs
│   ├── IApplicationRepository.cs
│   ├── INotificationRepository.cs
│   └── IAuditLogRepository.cs
│
└── Implementations
    ├── UserRepository.cs
    ├── SkillRepository.cs
    ├── CompanyRepository.cs
    ├── JobRepository.cs
    ├── ApplicationRepository.cs
    ├── NotificationRepository.cs
    └── AuditLogRepository.cs
```

---

# 6. ICurrentUserService

## Mục đích

Cung cấp thông tin user hiện tại từ JWT token cho toàn bộ Service Layer mà không cần truyền tham số thủ công.

## Interface

```csharp
public interface ICurrentUserService
{
    Guid UserId { get; }
    string Email { get; }
    string Role { get; }
    bool IsAuthenticated { get; }
}
```

## Implementation

```csharp
public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid UserId =>
        Guid.Parse(_httpContextAccessor.HttpContext!
            .User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public string Email =>
        _httpContextAccessor.HttpContext!
            .User.FindFirstValue(ClaimTypes.Email)!;

    public string Role =>
        _httpContextAccessor.HttpContext!
            .User.FindFirstValue(ClaimTypes.Role)!;

    public bool IsAuthenticated =>
        _httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated ?? false;
}
```

## Đăng ký DI

```csharp
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
```

---

# 7. Ownership Check Pattern

## Nguyên tắc

Mọi thao tác liên quan đến tài nguyên (Job, Company, Application, CV) phải kiểm tra ownership trong Service Layer, không kiểm tra trong Controller.

## Ví dụ — Job Ownership

```csharp
public async Task UpdateAsync(Guid jobId, UpdateJobRequest request)
{
    var job = await _jobRepository.GetByIdAsync(jobId)
        ?? throw new NotFoundException("Job not found");

    if (job.Company.OwnerId != _currentUserService.UserId)
        throw new ForbiddenException("You do not own this job");

    // Business logic tiếp theo...
}
```

## Ví dụ — CV Ownership

```csharp
public async Task DeleteCvAsync(Guid cvId)
{
    var cv = await _cvRepository.GetByIdAsync(cvId)
        ?? throw new NotFoundException("CV not found");

    if (cv.CandidateProfile.UserId != _currentUserService.UserId)
        throw new ForbiddenException("You do not own this CV");

    // Business logic tiếp theo...
}
```

## Áp dụng cho

```text
Job           → Company.OwnerId == CurrentUserId
Company       → OwnerId == CurrentUserId
Application   → Job.Company.OwnerId == CurrentUserId (Employer)
CV            → CandidateProfile.UserId == CurrentUserId
CandidateProfile → UserId == CurrentUserId
```

---

# 8. Authorization Strategy

## Roles

```text
Admin
Employer
Candidate
```

## Authorization Policy

Khai báo Policy thay vì dùng Role string trực tiếp:

```csharp
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly",
        policy => policy.RequireRole("Admin"));

    options.AddPolicy("EmployerOnly",
        policy => policy.RequireRole("Employer"));

    options.AddPolicy("CandidateOnly",
        policy => policy.RequireRole("Candidate"));
});
```

## Sử dụng trong Controller

```csharp
[Authorize(Policy = "EmployerOnly")]
[HttpPost]
public async Task<IActionResult> Create(CreateJobRequest request)
{
    ...
}
```

---

# 9. DbContext

## ApplicationDbContext

```csharp
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<CandidateProfile> CandidateProfiles { get; set; }
    public DbSet<Skill> Skills { get; set; }
    public DbSet<CandidateSkill> CandidateSkills { get; set; }
    public DbSet<CV> CVs { get; set; }
    public DbSet<Company> Companies { get; set; }
    public DbSet<Job> Jobs { get; set; }
    public DbSet<JobSkill> JobSkills { get; set; }
    public DbSet<Application> Applications { get; set; }
    public DbSet<FavoriteJob> FavoriteJobs { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}
```

---

# 10. Fluent API Configuration

Tất cả cấu hình Entity được thực hiện trong `OnModelCreating()`.

Ví dụ:

```csharp
modelBuilder.Entity<User>()
    .HasIndex(x => x.Email)
    .IsUnique();

modelBuilder.Entity<Job>()
    .Property(x => x.Title)
    .HasMaxLength(200);

modelBuilder.Entity<Skill>()
    .HasIndex(x => x.Name)
    .IsUnique();
```

---

# 11. Seed Data Strategy

Seed bằng `HasData()`. Không seed bằng SQL Script.

## Role

```text
Admin
Employer
Candidate
```

## Skill

```text
C#
ASP.NET Core
VueJS
SQL Server
Entity Framework Core
Git
Docker
REST API
JavaScript
TypeScript
HTML
CSS
```

## Admin Account

```text
admin@system.local
```

---

# 12. Migration Strategy

```powershell
Add-Migration InitialCreate
Update-Database
```

---

# 13. Authentication Architecture

## Login Flow

```text
User Login
      ↓
Validate User (Email + Password + IsActive)
      ↓
Generate JWT (Access Token 15 phút)
      ↓
Generate Refresh Token (7 ngày)
      ↓
Save Refresh Token to DB
      ↓
Return Tokens
```

## Token Structure

```text
Access Token:   15 phút
Refresh Token:  7 ngày
```

---

# 14. Validation Strategy

Sử dụng FluentValidation. Không validate trong Controller.

Ví dụ:

```csharp
public class CreateJobRequestValidator
    : AbstractValidator<CreateJobRequest>
{
    public CreateJobRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.ExpiredDate)
            .GreaterThan(DateTime.UtcNow)
            .WithMessage("Expired date must be in the future");

        RuleFor(x => x.SalaryMin)
            .LessThanOrEqualTo(x => x.SalaryMax)
            .When(x => x.SalaryMin.HasValue && x.SalaryMax.HasValue);
    }
}
```

---

# 15. Mapping Strategy

Sử dụng AutoMapper. Không trả Entity trực tiếp ra API.

Ví dụ:

```csharp
CreateMap<Job, JobResponse>();
CreateMap<Job, JobDetailResponse>()
    .ForMember(dest => dest.CompanyName,
        opt => opt.MapFrom(src => src.Company.Name));
CreateMap<Skill, SkillResponse>();
```

---

# 16. Exception Handling

## Custom Exceptions

```text
BusinessException
NotFoundException
ForbiddenException
ValidationException
```

## Middleware

```text
ExceptionMiddleware
```

Flow:

```text
Exception → Middleware → ApiResponse
```

Ví dụ Response:

```json
{
  "success": false,
  "message": "Job not found"
}
```

---

# 17. API Response Standard

```csharp
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public T Data { get; set; }
}

public class PaginationResponse<T>
{
    public IEnumerable<T> Items { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalItems { get; set; }
    public int TotalPages { get; set; }
}
```

---

# 18. AuditLog Service

## Interface

```csharp
public interface IAuditLogService
{
    Task LogAsync(string action, string description);
}
```

## Implementation

```csharp
public class AuditLogService : IAuditLogService
{
    private readonly IAuditLogRepository _repo;
    private readonly ICurrentUserService _currentUser;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public async Task LogAsync(string action, string description)
    {
        var log = new AuditLog
        {
            Id = Guid.NewGuid(),
            UserId = _currentUser.UserId,
            Action = action,
            Description = description,
            IpAddress = _httpContextAccessor.HttpContext?
                .Connection.RemoteIpAddress?.ToString() ?? "unknown",
            CreatedAt = DateTime.UtcNow
        };

        await _repo.AddAsync(log);
    }
}
```

## Tích hợp trong Service

AuditLog được gọi trong Service sau khi hoàn thành action thành công:

```csharp
public async Task<LoginResponse> LoginAsync(LoginRequest request)
{
    // ... validate, generate token ...

    await _auditLogService.LogAsync(
        AuditActions.LOGIN,
        $"User {user.Email} logged in");

    return response;
}
```

## Constants

```csharp
public static class AuditActions
{
    public const string LOGIN            = "LOGIN";
    public const string CHANGE_PASSWORD  = "CHANGE_PASSWORD";
    public const string CREATE_JOB       = "CREATE_JOB";
    public const string UPDATE_JOB       = "UPDATE_JOB";
    public const string DELETE_JOB       = "DELETE_JOB";
    public const string APPLY_JOB        = "APPLY_JOB";
    public const string LOCK_USER        = "LOCK_USER";
    public const string UNLOCK_USER      = "UNLOCK_USER";
    public const string VERIFY_COMPANY   = "VERIFY_COMPANY";
    public const string DISABLE_COMPANY  = "DISABLE_COMPANY";
    public const string HIDE_JOB         = "HIDE_JOB";
}
```

---

# 19. File Storage Strategy

## Storage Location

```text
wwwroot
├── avatars
├── company-logos
└── cvs
```

## Database chỉ lưu

```text
AvatarUrl / LogoUrl / FileUrl / FileName / FileSize
```

Không lưu `byte[]` hay `varbinary(max)`.

## Naming Strategy

```csharp
Guid.NewGuid() + extension
// Ví dụ: 8d4d4d66-7a9f-4b01-8f2c-7e6b1fd2a145.jpg
```

## Allowed Types & Size

```text
Avatar: jpg, jpeg, png — tối đa 5 MB
Logo:   jpg, jpeg, png — tối đa 5 MB
CV:     pdf, doc, docx — tối đa 10 MB
```

## Kiểm tra Magic Bytes

Kiểm tra MIME type thực tế (magic bytes), không chỉ dựa vào extension.

```text
JPEG  → FF D8 FF
PNG   → 89 50 4E 47
PDF   → 25 50 44 46
DOC   → D0 CF 11 E0
DOCX  → 50 4B 03 04
```

---

# 20. Logging Strategy

Log các hành động quan trọng qua `IAuditLogService`.

Không log:

```text
Password
JWT
Refresh Token
PII nhạy cảm (phone, address)
```

Log levels:

```text
Information — hành động bình thường (Login, Create)
Warning     — vi phạm nghiệp vụ (Apply trùng, Job hết hạn)
Error       — exception không mong đợi
```

---

# 21. Dashboard Queries

## Candidate Dashboard

```text
Total Applications
Pending Applications
Reviewing Applications
Interview Applications
Accepted Applications
Rejected Applications
```

## Employer Dashboard

```text
Total Jobs
Total Applications
Total Candidates (distinct Candidate đã apply vào Job thuộc Company của Employer)
Total Companies
```

## Admin Dashboard

```text
Total Users
Total Companies
Total Jobs
Total Applications
```

---

# 22. MVP Modules

```text
Authentication (bao gồm Change Password)
Profile (bao gồm CV management đầy đủ)
Skill (Admin CRUD)
Company
Job
Search
Application
Favorite
Notification
Dashboard
Admin
AuditLog
```

---

# 23. Future Architecture

Không triển khai trong MVP:

```text
SignalR
Redis
Elasticsearch
Background Jobs
Microservices
Message Queue
```