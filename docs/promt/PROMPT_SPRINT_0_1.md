SOURCE OF TRUTH (MANDATORY):
You must strictly follow all project documentation:
- 01_SystemOverview.md
- 02_BusinessRules.md
- 03_DatabaseDesign.md
- 04_ApiSpecification
- 05_BackendArchitecture
- 06_FrontendArchitecture.md
- 07_UserStories.md
- 08_Task.md
- 09_CodingStandards.md
- 10_ProjectStructure.md
- 11_FrontendUIGuidelines
- 99_ProjectGuidelines.md

If there is any conflict between assumptions and documents, DOCUMENTS ALWAYS WIN.

# AGENT PROMPT — SPRINT 0 + SPRINT 1

## CONTEXT

Bạn là AI Agent thực hiện task cho dự án **Job Recruitment Platform**.

Stack:
- Backend: ASP.NET Core Web API (.NET 9), Entity Framework Core, SQL Server, JWT, FluentValidation, AutoMapper
- Frontend: Vue 3 + Vite, Vue Router, Pinia, Axios, TailwindCSS

Cấu trúc thư mục hiện tại:
```
JobRecruitmentPlatform/
├── backend/
│   └── JobRecruitment.API/     ← ASP.NET Core project đã tạo sẵn, còn trống
└── frontend/
    └── job-recruitment-client/ ← Vue 3 + Vite project đã tạo sẵn, còn trống
```

---

## QUY TẮC BẮT BUỘC (đọc kỹ trước khi làm)

1. **Async/Await** toàn bộ — mọi thao tác database phải dùng async.
2. **Repository Pattern** — query database chỉ được phép trong Repository.
3. **Service Layer** — Business Logic, Validation, Authorization chỉ được phép trong Service.
4. **DTO Pattern** — không trả Entity trực tiếp ra API. Mọi API phải có Request DTO và Response DTO.
5. **FluentValidation** — không validate trong Controller.
6. **AutoMapper** — dùng để map Entity ↔ DTO.
7. **Controller mỏng** — Controller chỉ nhận request, gọi service, trả response.
8. **Custom Exceptions** — dùng `NotFoundException`, `BusinessException`, `ForbiddenException`. Không dùng `throw new Exception()`.
9. **Không Raw SQL** — dùng EF Core, không viết SQL thuần trừ khi EF không xử lý được.
10. **Naming**: Class/Method = PascalCase, variable = camelCase, interface prefix = `I`.

---

## SPRINT 0 — PROJECT SETUP

### Mục tiêu
Cài đặt đầy đủ dependencies và cấu hình cơ bản cho cả backend và frontend.

---

### BACKEND SETUP

**Cài các NuGet packages sau vào `JobRecruitment.API`:**

```
Microsoft.EntityFrameworkCore
Microsoft.EntityFrameworkCore.SqlServer
Microsoft.EntityFrameworkCore.Tools
Microsoft.EntityFrameworkCore.Design
AutoMapper
AutoMapper.Extensions.Microsoft.DependencyInjection
FluentValidation
FluentValidation.AspNetCore
FluentValidation.DependencyInjectionExtensions
Microsoft.AspNetCore.Authentication.JwtBearer
BCrypt.Net-Next
AspNetCoreRateLimit
```

**Tạo cấu trúc thư mục trong `JobRecruitment.API`:**

```
Controllers/
Services/
  Interfaces/
  Implementations/
Repositories/
  Interfaces/
  Implementations/
Entities/
DTOs/
  Auth/
  Profile/
  Skill/
  Company/
  Job/
  Application/
  Dashboard/
  Notification/
Data/
  Seeders/
Validators/
  Auth/
Mappings/
Middlewares/
Helpers/
Constants/
Exceptions/
Extensions/
wwwroot/
  avatars/
  cvs/
  company-logos/
```

Tạo file `.gitkeep` trong `wwwroot/avatars/`, `wwwroot/cvs/`, `wwwroot/company-logos/`.

**Tạo `appsettings.json`** với cấu trúc:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=JobRecruitmentDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "JwtSettings": {
    "Secret": "REPLACE_WITH_ENV_VARIABLE",
    "Issuer": "JobRecruitmentAPI",
    "Audience": "JobRecruitmentClient",
    "AccessTokenExpirationMinutes": 15,
    "RefreshTokenExpirationDays": 7
  },
  "IpRateLimiting": {
    "EnableEndpointRateLimiting": true,
    "StackBlockedRequests": false,
    "GeneralRules": []
  }
}
```

**Tạo `appsettings.Development.json`** (JwtSecret thật để dev local):

```json
{
  "JwtSettings": {
    "Secret": "dev-super-secret-key-minimum-32-characters-long"
  }
}
```

**Cập nhật `.gitignore`** — đảm bảo có:

```
**/wwwroot/avatars/*
**/wwwroot/cvs/*
**/wwwroot/company-logos/*
!**/.gitkeep
**/appsettings.Development.json
```

---

### FRONTEND SETUP

**Cài các packages sau vào `job-recruitment-client`:**

```
vue-router
pinia
axios
@vueuse/core
```

**Cài TailwindCSS** theo đúng hướng dẫn Vite + Vue 3:

```
tailwindcss
@tailwindcss/vite
```

**Tạo cấu trúc thư mục trong `src/`:**

```
src/
  api/
    axiosClient.ts
  assets/
  components/
    common/
  composables/
  constants/
  layouts/
  modules/
    auth/
      api/
      pages/
      composables/
      types/
    profile/
    company/
    job/
    application/
    favorite/
    notification/
    admin/
  router/
    index.ts
  stores/
    authStore.ts
  types/
  utils/
  views/
```

**Tạo `src/api/axiosClient.ts`** — cấu hình Axios cơ bản:

```typescript
import axios from 'axios'

const axiosClient = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000/api',
  headers: {
    'Content-Type': 'application/json'
  }
})

export default axiosClient
```

(Interceptors sẽ được bổ sung ở Sprint sau khi có auth store.)

**Tạo `.env.development`:**

```
VITE_API_BASE_URL=http://localhost:5000/api
```

**Tạo `.env.example`:**

```
VITE_API_BASE_URL=http://localhost:5000/api
```

**Cập nhật `.gitignore`** — thêm:

```
.env.development
.env.production
```

---

### KẾT QUẢ SPRINT 0

- [ ] Backend build thành công, không lỗi
- [ ] Swagger chạy được tại `/swagger`
- [ ] Frontend `npm run dev` chạy được
- [ ] Cấu trúc thư mục đúng theo spec

---

## SPRINT 1 — DATABASE DESIGN & AUTHENTICATION

### Mục tiêu
Tạo database schema cho Auth, seed dữ liệu ban đầu, implement toàn bộ Auth API.

---

### BƯỚC 1 — ENTITIES

**Tạo `Entities/BaseEntity.cs`:**

```csharp
public abstract class BaseEntity
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
}
```

**Tạo `Entities/Role.cs`:**

```csharp
public class Role
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ICollection<User> Users { get; set; } = new List<User>();
}
```

**Tạo `Entities/User.cs`:**

```csharp
public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? AvatarUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public int RoleId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public Role Role { get; set; } = null!;
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
```

**Tạo `Entities/RefreshToken.cs`:**

```csharp
public class RefreshToken
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public DateTime CreatedAt { get; set; }

    public User User { get; set; } = null!;
}
```

---

### BƯỚC 2 — CONSTANTS & EXCEPTIONS

**Tạo `Constants/Roles.cs`:**

```csharp
public static class Roles
{
    public const string Admin = "Admin";
    public const string Employer = "Employer";
    public const string Candidate = "Candidate";
}
```

**Tạo `Constants/AuditActions.cs`:**

```csharp
public static class AuditActions
{
    public const string LOGIN           = "LOGIN";
    public const string CHANGE_PASSWORD = "CHANGE_PASSWORD";
    public const string CREATE_JOB      = "CREATE_JOB";
    public const string UPDATE_JOB      = "UPDATE_JOB";
    public const string DELETE_JOB      = "DELETE_JOB";
    public const string APPLY_JOB       = "APPLY_JOB";
    public const string LOCK_USER       = "LOCK_USER";
    public const string UNLOCK_USER     = "UNLOCK_USER";
    public const string VERIFY_COMPANY  = "VERIFY_COMPANY";
    public const string DISABLE_COMPANY = "DISABLE_COMPANY";
    public const string HIDE_JOB        = "HIDE_JOB";
    public const string UNHIDE_JOB      = "UNHIDE_JOB";
}
```

**Tạo `Exceptions/NotFoundException.cs`:**

```csharp
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}
```

**Tạo `Exceptions/BusinessException.cs`:**

```csharp
public class BusinessException : Exception
{
    public BusinessException(string message) : base(message) { }
}
```

**Tạo `Exceptions/ForbiddenException.cs`:**

```csharp
public class ForbiddenException : Exception
{
    public ForbiddenException(string message) : base(message) { }
}
```

---

### BƯỚC 3 — API RESPONSE STANDARD

**Tạo `DTOs/ApiResponse.cs`:**

```csharp
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }

    public static ApiResponse<T> Ok(T data, string message = "Success")
        => new() { Success = true, Message = message, Data = data };

    public static ApiResponse<T> Fail(string message)
        => new() { Success = false, Message = message };
}

public class PaginationResponse<T>
{
    public IEnumerable<T> Items { get; set; } = new List<T>();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalItems { get; set; }
    public int TotalPages { get; set; }
}
```

---

### BƯỚC 4 — DBCONTEXT

**Tạo `Data/ApplicationDbContext.cs`** với:
- DbSet cho: `Users`, `Roles`, `RefreshTokens`
- Fluent API config:
  - `User.Email` → Unique index, MaxLength(255)
  - `User.FullName` → MaxLength(255), Required
  - `User.PasswordHash` → Required
  - `Role.Name` → MaxLength(50), Required
- Seed Roles: `{ Id=1, Name="Admin" }`, `{ Id=2, Name="Employer" }`, `{ Id=3, Name="Candidate" }`
- Seed Admin user:
  - Email: `admin@system.local`
  - PasswordHash: BCrypt hash của `Admin@123456`
  - FullName: `System Admin`
  - RoleId: 1
  - IsActive: true
  - Id: dùng Guid cố định để migration idempotent

---

### BƯỚC 5 — MIGRATION

```
Add-Migration InitialCreate
Update-Database
```

Xác nhận database tạo thành công với 3 bảng: `Roles`, `Users`, `RefreshTokens`.

---

### BƯỚC 6 — AUTH DTOs

**Tạo `DTOs/Auth/RegisterRequest.cs`:**
- Email (string, required)
- Password (string, required)
- ConfirmPassword (string, required)
- FullName (string, required)
- Role (string, required) — chỉ chấp nhận "Candidate" hoặc "Employer"

**Tạo `DTOs/Auth/LoginRequest.cs`:**
- Email (string, required)
- Password (string, required)

**Tạo `DTOs/Auth/LoginResponse.cs`:**
- AccessToken (string)
- RefreshToken (string)
- ExpiresIn (int) — 900 giây

**Tạo `DTOs/Auth/RefreshTokenRequest.cs`:**
- RefreshToken (string, required)

**Tạo `DTOs/Auth/ChangePasswordRequest.cs`:**
- CurrentPassword (string, required)
- NewPassword (string, required)
- ConfirmNewPassword (string, required)

---

### BƯỚC 7 — VALIDATORS

**Tạo `Validators/Auth/RegisterRequestValidator.cs`** với rules:
- Email: NotEmpty, EmailAddress
- Password: NotEmpty, MinimumLength(8), phải có chữ hoa, chữ thường, số (dùng Regex hoặc Must)
- ConfirmPassword: phải bằng Password
- FullName: NotEmpty, MaximumLength(255)
- Role: NotEmpty, Must be "Candidate" or "Employer"

**Tạo `Validators/Auth/LoginRequestValidator.cs`** với rules:
- Email: NotEmpty, EmailAddress
- Password: NotEmpty

**Tạo `Validators/Auth/ChangePasswordRequestValidator.cs`** với rules:
- CurrentPassword: NotEmpty
- NewPassword: NotEmpty, MinimumLength(8), có chữ hoa + thường + số
- ConfirmNewPassword: phải bằng NewPassword

---

### BƯỚC 8 — REPOSITORY

**Tạo `Repositories/Interfaces/IUserRepository.cs`:**

```csharp
public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id);
    Task<User?> GetByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);
    Task AddAsync(User user);
    Task UpdateAsync(User user);
    Task<List<RefreshToken>> GetActiveRefreshTokensAsync(Guid userId);
    Task RevokeAllRefreshTokensAsync(Guid userId);
    Task AddRefreshTokenAsync(RefreshToken token);
    Task<RefreshToken?> GetRefreshTokenAsync(string token);
}
```

**Tạo `Repositories/Implementations/UserRepository.cs`** — implement đầy đủ interface trên dùng EF Core + async.

---

### BƯỚC 9 — SERVICE

**Tạo `Services/Interfaces/ICurrentUserService.cs`:**

```csharp
public interface ICurrentUserService
{
    Guid UserId { get; }
    string Email { get; }
    string Role { get; }
    bool IsAuthenticated { get; }
}
```

**Tạo `Services/Implementations/CurrentUserService.cs`** — đọc claims từ `IHttpContextAccessor`.

**Tạo `Services/Interfaces/IAuthService.cs`:**

```csharp
public interface IAuthService
{
    Task RegisterAsync(RegisterRequest request);
    Task<LoginResponse> LoginAsync(LoginRequest request);
    Task<LoginResponse> RefreshTokenAsync(string refreshToken);
    Task LogoutAsync(string refreshToken);
    Task ChangePasswordAsync(ChangePasswordRequest request);
}
```

**Tạo `Services/Implementations/AuthService.cs`** với business logic:

- `RegisterAsync`:
  - Kiểm tra email trùng → throw BusinessException
  - Hash password bằng BCrypt
  - Tạo User với RoleId tương ứng ("Candidate"=3, "Employer"=2)
  - Không cho phép role "Admin"

- `LoginAsync`:
  - Kiểm tra email tồn tại → throw NotFoundException
  - Verify BCrypt hash
  - Kiểm tra `IsActive = true` → throw BusinessException nếu bị khóa
  - Generate Access Token (JWT, 15 phút)
  - Generate Refresh Token (random Guid, 7 ngày)
  - Lưu Refresh Token vào DB

- `RefreshTokenAsync`:
  - Tìm token trong DB
  - Kiểm tra chưa bị revoke, chưa hết hạn
  - Kiểm tra user `IsActive = true`
  - Revoke token cũ, tạo token mới (rotation)
  - Trả về tokens mới

- `LogoutAsync`:
  - Revoke Refresh Token được gửi lên

- `ChangePasswordAsync`:
  - Lấy userId từ `ICurrentUserService`
  - Verify current password
  - Kiểm tra new password không trùng old password
  - Hash password mới
  - Revoke toàn bộ Refresh Token của user

**Tạo `Helpers/JwtHelper.cs`** — generate JWT với claims: `UserId`, `Email`, `Role`.

---

### BƯỚC 10 — EXCEPTION MIDDLEWARE

**Tạo `Middlewares/ExceptionMiddleware.cs`:**

- Catch `NotFoundException` → 404
- Catch `BusinessException` → 400
- Catch `ForbiddenException` → 403
- Catch `ValidationException` (FluentValidation) → 422 với danh sách errors
- Catch `Exception` → 500

Response format dùng `ApiResponse<object>`.

---

### BƯỚC 11 — CONTROLLER

**Tạo `Controllers/AuthController.cs`** với routes:

```
POST /api/auth/register        → RegisterAsync
POST /api/auth/login           → LoginAsync
POST /api/auth/refresh-token   → RefreshTokenAsync
POST /api/auth/logout          → LogoutAsync      [Authorize]
PUT  /api/auth/change-password → ChangePasswordAsync [Authorize]
```

Rate limiting:
- `/register`: 3 lần/phút/IP
- `/login`: 5 lần/phút/IP

---

### BƯỚC 12 — PROGRAM.CS

**Cập nhật `Program.cs`** với đầy đủ:

```
builder.Services.AddDbContext<ApplicationDbContext>(...)
builder.Services.AddAuthentication(JwtBearer)
builder.Services.AddAuthorization với Policies: AdminOnly, EmployerOnly, CandidateOnly
builder.Services.AddHttpContextAccessor()
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>()
builder.Services.AddScoped<IUserRepository, UserRepository>()
builder.Services.AddScoped<IAuthService, AuthService>()
builder.Services.AddAutoMapper(typeof(MappingProfile))
builder.Services.AddFluentValidationAutoValidation()
builder.Services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>()
builder.Services.AddIpRateLimiting()
builder.Services.AddStaticFiles() (cho wwwroot)
app.UseMiddleware<ExceptionMiddleware>()
app.UseIpRateLimiting()
app.UseAuthentication()
app.UseAuthorization()
app.UseStaticFiles()
```

**Tạo `Mappings/MappingProfile.cs`** — để trống, sẽ thêm dần các map khi có thêm entities.

---

### BƯỚC 13 — AUTOMAPPER

Thêm vào `MappingProfile.cs`:

```csharp
CreateMap<User, UserResponse>();
```

---

### BƯỚC 14 — FRONTEND AUTH

**Tạo `src/modules/auth/types/Auth.ts`:**

```typescript
export interface LoginRequest {
  email: string
  password: string
}

export interface RegisterRequest {
  email: string
  password: string
  confirmPassword: string
  fullName: string
  role: 'Candidate' | 'Employer'
}

export interface LoginResponse {
  accessToken: string
  refreshToken: string
  expiresIn: number
}

export interface ChangePasswordRequest {
  currentPassword: string
  newPassword: string
  confirmNewPassword: string
}
```

**Tạo `src/modules/auth/api/authApi.ts`:**

```typescript
import axiosClient from '@/api/axiosClient'
import type { LoginRequest, RegisterRequest, LoginResponse, ChangePasswordRequest } from '../types/Auth'

export const authApi = {
  register: (data: RegisterRequest) =>
    axiosClient.post('/auth/register', data),

  login: (data: LoginRequest) =>
    axiosClient.post<LoginResponse>('/auth/login', data),

  refreshToken: (refreshToken: string) =>
    axiosClient.post<LoginResponse>('/auth/refresh-token', { refreshToken }),

  logout: (refreshToken: string) =>
    axiosClient.post('/auth/logout', { refreshToken }),

  changePassword: (data: ChangePasswordRequest) =>
    axiosClient.put('/auth/change-password', data),
}
```

**Tạo `src/stores/authStore.ts`** với Pinia:
- State: `accessToken` (in-memory, không lưu localStorage), `user` (id, email, fullName, role), `isAuthenticated`
- Actions: `login`, `logout`, `setAccessToken`, `loadUserFromToken`
- Refresh Token lưu vào `localStorage` với key `refreshToken`

**Cập nhật `src/api/axiosClient.ts`** với interceptors:
- Request: đính `Authorization: Bearer {accessToken}` từ authStore
- Response: xử lý 401 → gọi refresh token → retry request gốc
- Xử lý race condition với `isRefreshing` flag và queue

**Tạo `src/modules/auth/pages/LoginPage.vue`:**
- Form: email + password
- Gọi `authApi.login()`
- Lưu token vào store
- Redirect theo role: Admin → `/admin/dashboard`, Employer → `/dashboard/employer`, Candidate → `/`
- Hiển thị lỗi nếu login thất bại

**Tạo `src/modules/auth/pages/RegisterPage.vue`:**
- Form: email, password, confirmPassword, fullName, role (dropdown: Candidate / Employer)
- Gọi `authApi.register()`
- Redirect sang `/login` sau khi đăng ký thành công

**Tạo `src/modules/auth/pages/ChangePasswordPage.vue`:**
- Form: currentPassword, newPassword, confirmNewPassword
- Gọi `authApi.changePassword()`
- Redirect sang `/login` sau khi đổi thành công (vì token bị revoke)

**Tạo `src/router/index.ts`** với route guard:

```typescript
router.beforeEach((to, from, next) => {
  const auth = useAuthStore()
  if (to.meta.requiresAuth && !auth.isAuthenticated) return next('/login')
  if (to.meta.roles && !to.meta.roles.includes(auth.user?.role)) return next('/403')
  next()
})
```

Routes cần có:
```
/login          → LoginPage
/register       → RegisterPage
/change-password → ChangePasswordPage [requiresAuth]
/               → placeholder (sẽ thay bằng JobListPage ở Sprint 5)
/403            → placeholder ForbiddenPage
```

---

## KẾT QUẢ CUỐI CÙNG

Sau khi hoàn thành, kiểm tra:

**Backend:**
- [ ] `dotnet build` không lỗi
- [ ] `Update-Database` chạy thành công
- [ ] Swagger hiển thị đủ 5 endpoints Auth
- [ ] `POST /api/auth/register` tạo được Candidate/Employer
- [ ] `POST /api/auth/login` trả về accessToken + refreshToken
- [ ] `POST /api/auth/refresh-token` hoạt động
- [ ] `POST /api/auth/logout` revoke token
- [ ] `PUT /api/auth/change-password` revoke toàn bộ refresh token sau khi đổi
- [ ] Login với `admin@system.local` / `Admin@123456` thành công
- [ ] Tài khoản bị khóa không login được

**Frontend:**
- [ ] `npm run dev` không lỗi
- [ ] Trang Login hoạt động, redirect đúng theo role
- [ ] Trang Register hoạt động
- [ ] Trang Change Password hoạt động
- [ ] Route guard chặn được trang cần auth

---

## SUGGESTED COMMIT

```
feat(sprint0): project setup — install dependencies, folder structure
feat(sprint1): auth module — register, login, refresh token, logout, change password
db: add InitialCreate migration with Role, User, RefreshToken
```