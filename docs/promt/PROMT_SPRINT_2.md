# AGENT PROMPT — SPRINT 2

## CONTEXT

Tiếp theo Sprint 1 đã hoàn thành. Hiện tại hệ thống đã có:
- Auth API hoạt động (Register, Login, Refresh Token, Logout, Change Password)
- Entities: `BaseEntity`, `Role`, `User`, `RefreshToken`
- Migration: `InitialCreate` đã chạy thành công
- Frontend: Login, Register, Change Password pages hoạt động

Sprint này implement **Candidate Profile Module** — bao gồm cập nhật hồ sơ, upload avatar, quản lý CV (upload, set default, xóa), quản lý kỹ năng.

---

## QUY TẮC BẮT BUỘC

Giống Sprint 1 — tuân thủ đầy đủ:
1. Async/Await toàn bộ
2. Repository Pattern — query DB chỉ trong Repository
3. Service Layer — Business Logic chỉ trong Service
4. DTO Pattern — không trả Entity ra API
5. FluentValidation — không validate trong Controller
6. AutoMapper — map Entity ↔ DTO
7. Controller mỏng
8. Custom Exceptions (`NotFoundException`, `BusinessException`, `ForbiddenException`)

---

## BƯỚC 1 — ENTITIES

**Tạo `Entities/CandidateProfile.cs`:**

```csharp
public class CandidateProfile : BaseEntity
{
    public Guid UserId { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Address { get; set; }
    public string? Education { get; set; }
    public string? Experience { get; set; }
    public int ExperienceYear { get; set; }
    public decimal? ExpectedSalary { get; set; }
    public string? Summary { get; set; }

    public User User { get; set; } = null!;
    public ICollection<CandidateSkill> CandidateSkills { get; set; } = new List<CandidateSkill>();
    public ICollection<CV> CVs { get; set; } = new List<CV>();
}
```

**Tạo `Entities/Skill.cs`:**

```csharp
public class Skill
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<CandidateSkill> CandidateSkills { get; set; } = new List<CandidateSkill>();
    public ICollection<JobSkill> JobSkills { get; set; } = new List<JobSkill>();
}
```

> Ghi chú: `JobSkill` chưa tạo — khai báo navigation property nhưng chưa implement. Sẽ tạo ở Sprint 4.

**Tạo `Entities/CandidateSkill.cs`:**

```csharp
public class CandidateSkill
{
    public Guid CandidateProfileId { get; set; }
    public int SkillId { get; set; }

    public CandidateProfile CandidateProfile { get; set; } = null!;
    public Skill Skill { get; set; } = null!;
}
```

**Tạo `Entities/CV.cs`:**

```csharp
public class CV
{
    public Guid Id { get; set; }
    public Guid CandidateProfileId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public bool IsDefault { get; set; }
    public DateTime CreatedAt { get; set; }

    public CandidateProfile CandidateProfile { get; set; } = null!;
    public ICollection<Application> Applications { get; set; } = new List<Application>();
}
```

> Ghi chú: `Application` chưa tạo — khai báo navigation property nhưng chưa implement. Sẽ tạo ở Sprint 6.

---

## BƯỚC 2 — DBCONTEXT UPDATE

**Thêm vào `ApplicationDbContext.cs`:**

```csharp
public DbSet<CandidateProfile> CandidateProfiles { get; set; }
public DbSet<Skill> Skills { get; set; }
public DbSet<CandidateSkill> CandidateSkills { get; set; }
public DbSet<CV> CVs { get; set; }
```

**Fluent API config:**

- `CandidateProfile`:
  - `UserId` → Unique index (1-1 với User)
  - `ExpectedSalary` → HasColumnType("decimal(18,2)")
  - `Address` → MaxLength(500)
  - `IsDeleted` filter: `HasQueryFilter(x => !x.IsDeleted)`

- `Skill`:
  - `Name` → MaxLength(100), Required, Unique index (case-insensitive — dùng collation `SQL_Latin1_General_CP1_CI_AS`)

- `CandidateSkill`:
  - Composite PK: `CandidateProfileId + SkillId`

- `CV`:
  - `FileName` → MaxLength(255)
  - `FileUrl` → MaxLength(500)

**Seed Skills:**

```csharp
modelBuilder.Entity<Skill>().HasData(
    new Skill { Id = 1,  Name = "C#" },
    new Skill { Id = 2,  Name = "ASP.NET Core" },
    new Skill { Id = 3,  Name = "VueJS" },
    new Skill { Id = 4,  Name = "SQL Server" },
    new Skill { Id = 5,  Name = "Entity Framework Core" },
    new Skill { Id = 6,  Name = "Git" },
    new Skill { Id = 7,  Name = "Docker" },
    new Skill { Id = 8,  Name = "REST API" },
    new Skill { Id = 9,  Name = "JavaScript" },
    new Skill { Id = 10, Name = "TypeScript" },
    new Skill { Id = 11, Name = "HTML" },
    new Skill { Id = 12, Name = "CSS" }
);
```

---

## BƯỚC 3 — MIGRATION

```
Add-Migration AddCandidateProfile
Update-Database
```

Xác nhận 4 bảng mới được tạo: `CandidateProfiles`, `Skills`, `CandidateSkills`, `CVs`.

---

## BƯỚC 4 — HELPERS

**Tạo `Helpers/FileHelper.cs`** với các method:

```csharp
// Kiểm tra MIME type thực tế bằng magic bytes
public static bool IsValidImage(IFormFile file)
// Kiểm tra CV (pdf, doc, docx) bằng magic bytes
public static bool IsValidCv(IFormFile file)
// Trả về extension hợp lệ từ magic bytes
public static string GetExtensionFromMagicBytes(byte[] bytes)
```

Magic bytes cần check:
- JPEG: `FF D8 FF`
- PNG: `89 50 4E 47`
- PDF: `25 50 44 46`
- DOC: `D0 CF 11 E0`
- DOCX: `50 4B 03 04`

**Tạo `Constants/FileSettings.cs`:**

```csharp
public static class FileSettings
{
    public const long MaxAvatarSize  = 5 * 1024 * 1024;  // 5 MB
    public const long MaxLogoSize    = 5 * 1024 * 1024;  // 5 MB
    public const long MaxCvSize      = 10 * 1024 * 1024; // 10 MB

    public const string AvatarFolder  = "avatars";
    public const string LogoFolder     = "company-logos";
    public const string CvFolder       = "cvs";
}
```

---

## BƯỚC 5 — DTOs

**Tạo `DTOs/Profile/UpdateProfileRequest.cs`:**
- FullName (string, required, max 255)
- PhoneNumber (string?, max 20)
- Summary (string?)
- Education (string?)
- Experience (string?)
- ExperienceYear (int, min 0)
- ExpectedSalary (decimal?, min 0)
- Address (string?, max 500)

**Tạo `DTOs/Profile/ProfileResponse.cs`:**
- UserId, FullName, Email, PhoneNumber, AvatarUrl
- Summary, Education, Experience, ExperienceYear, ExpectedSalary, Address
- Skills: `List<SkillResponse>`
- CVs: `List<CvResponse>`

**Tạo `DTOs/Profile/CvResponse.cs`:**
- Id, FileName, FileUrl, FileSize, IsDefault, CreatedAt

**Tạo `DTOs/Profile/AddSkillRequest.cs`:**
- SkillId (int, required)

**Tạo `DTOs/Skill/SkillResponse.cs`:**
- Id (int), Name (string)

**Tạo `DTOs/Skill/CreateSkillRequest.cs`:**
- Name (string, required, max 100)

**Tạo `DTOs/Skill/UpdateSkillRequest.cs`:**
- Name (string, required, max 100)

---

## BƯỚC 6 — VALIDATORS

**Tạo `Validators/Profile/UpdateProfileRequestValidator.cs`:**
- FullName: NotEmpty, MaxLength(255)
- PhoneNumber: MaxLength(20) khi có giá trị
- ExperienceYear: GreaterThanOrEqualTo(0)
- ExpectedSalary: GreaterThanOrEqualTo(0) khi có giá trị
- Address: MaxLength(500) khi có giá trị

**Tạo `Validators/Skill/CreateSkillRequestValidator.cs`:**
- Name: NotEmpty, MaxLength(100)

**Tạo `Validators/Skill/UpdateSkillRequestValidator.cs`:**
- Name: NotEmpty, MaxLength(100)

---

## BƯỚC 7 — REPOSITORIES

**Tạo `Repositories/Interfaces/IProfileRepository.cs`:**

```csharp
public interface IProfileRepository
{
    Task<CandidateProfile?> GetByUserIdAsync(Guid userId);
    Task<CandidateProfile?> GetByUserIdWithDetailsAsync(Guid userId); // include Skills, CVs
    Task AddAsync(CandidateProfile profile);
    Task UpdateAsync(CandidateProfile profile);
}
```

**Tạo `Repositories/Interfaces/ICvRepository.cs`:**

```csharp
public interface ICvRepository
{
    Task<List<CV>> GetByProfileIdAsync(Guid profileId);
    Task<CV?> GetByIdAsync(Guid id);
    Task AddAsync(CV cv);
    Task UpdateAsync(CV cv);
    Task DeleteAsync(CV cv);
    Task ResetDefaultAsync(Guid profileId); // set IsDefault=false cho tất cả CV của profile
    Task<bool> IsUsedInActiveApplicationAsync(Guid cvId); // kiểm tra CV đang dùng trong Application active
}
```

**Tạo `Repositories/Interfaces/ISkillRepository.cs`:**

```csharp
public interface ISkillRepository
{
    Task<List<Skill>> GetAllAsync(string? keyword = null);
    Task<Skill?> GetByIdAsync(int id);
    Task<bool> NameExistsAsync(string name, int? excludeId = null);
    Task AddAsync(Skill skill);
    Task UpdateAsync(Skill skill);
    Task DeleteAsync(Skill skill);
    Task<bool> IsUsedByJobOrCandidateAsync(int skillId);
}
```

**Tạo implementations tương ứng** (`ProfileRepository.cs`, `CvRepository.cs`, `SkillRepository.cs`).

Lưu ý `IsCvUsedInActiveApplicationAsync`:
- Active Application = Status thuộc `{0=Pending, 1=Reviewing, 2=Interview}`
- Bảng `Applications` chưa tồn tại → trả về `false` tạm thời, sẽ implement đầy đủ ở Sprint 6

---

## BƯỚC 8 — SERVICES

**Tạo `Services/Interfaces/IProfileService.cs`:**

```csharp
public interface IProfileService
{
    Task<ProfileResponse> GetProfileAsync();
    Task<ProfileResponse> UpdateProfileAsync(UpdateProfileRequest request);
    Task<string> UploadAvatarAsync(IFormFile file);
    Task<CvResponse> UploadCvAsync(IFormFile file);
    Task<List<CvResponse>> GetCvsAsync();
    Task SetDefaultCvAsync(Guid cvId);
    Task DeleteCvAsync(Guid cvId);
    Task AddSkillAsync(int skillId);
    Task RemoveSkillAsync(int skillId);
}
```

**Tạo `Services/Implementations/ProfileService.cs`** với business logic:

- `GetProfileAsync`:
  - Lấy userId từ `ICurrentUserService`
  - GetByUserIdWithDetails (include Skills, CVs)
  - Nếu chưa có profile → tự động tạo profile trống rồi trả về
  - Map sang `ProfileResponse` (gộp cả User info: FullName, Email, AvatarUrl từ User entity)

- `UpdateProfileAsync`:
  - Lấy userId từ `ICurrentUserService`
  - Update CandidateProfile
  - Update `User.FullName` nếu thay đổi
  - Set `UpdatedAt = DateTime.UtcNow`

- `UploadAvatarAsync`:
  - Kiểm tra kích thước ≤ 5MB
  - Kiểm tra magic bytes (JPEG hoặc PNG)
  - Lưu file vào `wwwroot/avatars/{Guid.NewGuid()}.{ext}`
  - Xóa file avatar cũ nếu có
  - Update `User.AvatarUrl`
  - Trả về URL mới

- `UploadCvAsync`:
  - Kiểm tra kích thước ≤ 10MB
  - Kiểm tra magic bytes (PDF, DOC, DOCX)
  - Lưu file vào `wwwroot/cvs/{Guid.NewGuid()}.{ext}`
  - Tạo CV record với `IsDefault = false`
  - Nếu đây là CV đầu tiên → set `IsDefault = true` tự động
  - Trả về `CvResponse`

- `SetDefaultCvAsync`:
  - Kiểm tra CV thuộc profile của user hiện tại → ForbiddenException nếu không phải
  - Reset tất cả CV của profile về `IsDefault = false`
  - Set CV được chọn `IsDefault = true`

- `DeleteCvAsync`:
  - Kiểm tra CV thuộc profile của user hiện tại → ForbiddenException
  - Kiểm tra CV không đang dùng trong Application active → BusinessException
  - Xóa file vật lý khỏi wwwroot
  - Xóa record CV khỏi DB

- `AddSkillAsync`:
  - Kiểm tra Skill tồn tại → NotFoundException
  - Kiểm tra chưa có trong profile → BusinessException "Kỹ năng đã được thêm"
  - Thêm CandidateSkill

- `RemoveSkillAsync`:
  - Kiểm tra Skill đang có trong profile → NotFoundException
  - Xóa CandidateSkill

**Tạo `Services/Interfaces/ISkillService.cs`:**

```csharp
public interface ISkillService
{
    Task<List<SkillResponse>> GetAllAsync(string? keyword = null);
    Task<SkillResponse> GetByIdAsync(int id);
    Task<SkillResponse> CreateAsync(CreateSkillRequest request);
    Task<SkillResponse> UpdateAsync(int id, UpdateSkillRequest request);
    Task DeleteAsync(int id);
}
```

**Tạo `Services/Implementations/SkillService.cs`** với business logic:

- `CreateAsync`: Kiểm tra tên trùng (case-insensitive) → BusinessException
- `UpdateAsync`: Kiểm tra tồn tại, kiểm tra tên trùng (exclude id hiện tại)
- `DeleteAsync`: Kiểm tra đang được dùng bởi Job hoặc Candidate → BusinessException

---

## BƯỚC 9 — CONTROLLERS

**Tạo `Controllers/ProfileController.cs`:**

```
GET    /api/profile                    → GetProfileAsync          [Authorize]
PUT    /api/profile                    → UpdateProfileAsync        [Authorize]
POST   /api/profile/avatar             → UploadAvatarAsync         [Authorize]
POST   /api/profile/cv                 → UploadCvAsync             [Authorize]
GET    /api/profile/cvs                → GetCvsAsync               [Authorize]
PUT    /api/profile/cv/{id}/set-default → SetDefaultCvAsync        [Authorize]
DELETE /api/profile/cv/{id}            → DeleteCvAsync             [Authorize]
POST   /api/profile/skills             → AddSkillAsync             [Authorize]
DELETE /api/profile/skills/{skillId}   → RemoveSkillAsync          [Authorize]
```

**Tạo `Controllers/SkillController.cs`:**

```
GET    /api/skills          → GetAllAsync    [AllowAnonymous]
GET    /api/skills/{id}     → GetByIdAsync   [AllowAnonymous]
POST   /api/skills          → CreateAsync    [Authorize(Admin)]
PUT    /api/skills/{id}     → UpdateAsync    [Authorize(Admin)]
DELETE /api/skills/{id}     → DeleteAsync    [Authorize(Admin)]
```

---

## BƯỚC 10 — AUTOMAPPER

**Cập nhật `Mappings/MappingProfile.cs`** — thêm:

```csharp
CreateMap<CandidateProfile, ProfileResponse>()
    .ForMember(dest => dest.FullName,   opt => opt.MapFrom(src => src.User.FullName))
    .ForMember(dest => dest.Email,      opt => opt.MapFrom(src => src.User.Email))
    .ForMember(dest => dest.AvatarUrl,  opt => opt.MapFrom(src => src.User.AvatarUrl))
    .ForMember(dest => dest.Skills,     opt => opt.MapFrom(src => src.CandidateSkills.Select(cs => cs.Skill)))
    .ForMember(dest => dest.CVs,        opt => opt.MapFrom(src => src.CVs));

CreateMap<CV, CvResponse>();
CreateMap<Skill, SkillResponse>();
```

---

## BƯỚC 11 — PROGRAM.CS UPDATE

**Thêm vào `Program.cs`:**

```csharp
builder.Services.AddScoped<IProfileRepository, ProfileRepository>();
builder.Services.AddScoped<ICvRepository, CvRepository>();
builder.Services.AddScoped<ISkillRepository, SkillRepository>();
builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<ISkillService, SkillService>();
```

---

## BƯỚC 12 — FRONTEND

**Tạo `src/modules/profile/types/Profile.ts`:**

```typescript
export interface ProfileResponse {
  userId: string
  fullName: string
  email: string
  phoneNumber?: string
  avatarUrl?: string
  summary?: string
  education?: string
  experience?: string
  experienceYear: number
  expectedSalary?: number
  address?: string
  skills: SkillResponse[]
  cvs: CvResponse[]
}

export interface UpdateProfileRequest {
  fullName: string
  phoneNumber?: string
  summary?: string
  education?: string
  experience?: string
  experienceYear: number
  expectedSalary?: number
  address?: string
}

export interface CvResponse {
  id: string
  fileName: string
  fileUrl: string
  fileSize: number
  isDefault: boolean
  createdAt: string
}

export interface SkillResponse {
  id: number
  name: string
}
```

**Tạo `src/modules/profile/api/profileApi.ts`:**

```typescript
export const profileApi = {
  getProfile: () => axiosClient.get('/profile'),
  updateProfile: (data: UpdateProfileRequest) => axiosClient.put('/profile', data),
  uploadAvatar: (file: File) => { /* FormData */ },
  uploadCv: (file: File) => { /* FormData */ },
  getCvs: () => axiosClient.get('/profile/cvs'),
  setDefaultCv: (id: string) => axiosClient.put(`/profile/cv/${id}/set-default`),
  deleteCv: (id: string) => axiosClient.delete(`/profile/cv/${id}`),
  addSkill: (skillId: number) => axiosClient.post('/profile/skills', { skillId }),
  removeSkill: (skillId: number) => axiosClient.delete(`/profile/skills/${skillId}`),
}
```

**Tạo `src/modules/profile/api/skillApi.ts`:**

```typescript
export const skillApi = {
  getAll: (keyword?: string) => axiosClient.get('/skills', { params: { keyword } }),
  getById: (id: number) => axiosClient.get(`/skills/${id}`),
  create: (data: CreateSkillRequest) => axiosClient.post('/skills', data),
  update: (id: number, data: UpdateSkillRequest) => axiosClient.put(`/skills/${id}`, data),
  delete: (id: number) => axiosClient.delete(`/skills/${id}`),
}
```

**Tạo `src/modules/profile/pages/ProfilePage.vue`:**
- Hiển thị thông tin hồ sơ (fullName, email, phone, address, summary, education, experience, expectedSalary)
- Nút Edit mở form chỉnh sửa inline hoặc modal
- Hiển thị avatar với nút upload
- Hiển thị danh sách kỹ năng với nút thêm/xóa
- Link sang CV Management page

**Tạo `src/modules/profile/pages/CvManagementPage.vue`:**
- Hiển thị danh sách CV (tên file, kích thước, badge "Mặc định")
- Nút Upload CV mới (chỉ pdf/doc/docx, max 10MB, validate phía client trước khi gửi)
- Nút Set Default
- Nút Xóa (disable nếu CV đang dùng trong Application active — backend sẽ báo lỗi)
- Hiển thị toast thông báo kết quả

**Tạo `src/modules/profile/composables/useProfile.ts`:**
- `profile`, `loading`, `error`
- `fetchProfile()`, `updateProfile()`, `uploadAvatar()`, `uploadCv()`, `setDefaultCv()`, `deleteCv()`, `addSkill()`, `removeSkill()`

**Cập nhật `src/router/candidate.routes.ts`** — thêm:

```typescript
{ path: '/profile', component: ProfilePage, meta: { requiresAuth: true } },
{ path: '/profile/cv', component: CvManagementPage, meta: { requiresAuth: true } },
```

---

## KẾT QUẢ CUỐI CÙNG

**Backend:**
- [ ] `dotnet build` không lỗi
- [ ] Migration `AddCandidateProfile` chạy thành công
- [ ] `GET /api/profile` trả về đúng format
- [ ] `PUT /api/profile` cập nhật thành công
- [ ] `POST /api/profile/avatar` upload ảnh, reject file không phải image
- [ ] `POST /api/profile/cv` upload CV, reject file không hợp lệ
- [ ] `PUT /api/profile/cv/{id}/set-default` chỉ một CV default tại một thời điểm
- [ ] `DELETE /api/profile/cv/{id}` xóa được CV không active
- [ ] `POST /api/profile/skills` thêm skill, không thêm trùng
- [ ] `DELETE /api/profile/skills/{id}` xóa skill thành công
- [ ] `GET /api/skills` trả về danh sách, filter theo keyword
- [ ] `POST /api/skills` chỉ Admin mới tạo được
- [ ] Tài khoản không phải Admin gọi POST/PUT/DELETE `/api/skills` → 403

**Frontend:**
- [ ] ProfilePage hiển thị đúng thông tin
- [ ] Upload avatar preview ngay sau khi upload thành công
- [ ] CvManagementPage: upload, set default, xóa hoạt động
- [ ] Skill selector hiển thị danh sách từ API, thêm/xóa thành công

---

## SUGGESTED COMMIT

```
feat(sprint2): candidate profile module — profile, avatar, cv management, skills
db: add AddCandidateProfile migration
```