\# AGENT PROMPT — SPRINT 4 + SPRINT 5



\## CONTEXT



Tiếp theo Sprint 3 đã hoàn thành. Hiện tại đã có:

\- Auth, Profile, Skill, Company API hoạt động

\- Entities: `BaseEntity`, `Role`, `User`, `RefreshToken`, `CandidateProfile`, `Skill`, `CandidateSkill`, `CV`, `Company`

\- Migrations: `InitialCreate`, `AddCandidateProfile`, `AddCompany`



Sprint 4 implement \*\*Job Module\*\* (Employer tạo/sửa/xóa/publish/close Job).

Sprint 5 implement \*\*Job Search\*\* (Candidate tìm kiếm, filter, sort, phân trang).



Gộp 2 sprint vì cùng entity và logic liên quan chặt chẽ.



\---



\## QUY TẮC BẮT BUỘC



Tuân thủ đầy đủ coding standards từ Sprint trước.



\---



\## BƯỚC 1 — ENTITIES



\*\*Tạo `Entities/Job.cs`:\*\*



```csharp

public class Job

{

&#x20;   public Guid Id { get; set; }

&#x20;   public Guid CompanyId { get; set; }

&#x20;   public string Title { get; set; } = string.Empty;

&#x20;   public string? Description { get; set; }

&#x20;   public string? Requirement { get; set; }

&#x20;   public string? Benefit { get; set; }

&#x20;   public decimal? SalaryMin { get; set; }

&#x20;   public decimal? SalaryMax { get; set; }

&#x20;   public string? Location { get; set; }

&#x20;   public int ExperienceYear { get; set; }

&#x20;   public int? Quantity { get; set; }

&#x20;   public DateTime ExpiredDate { get; set; }

&#x20;   public int ViewCount { get; set; } = 0;

&#x20;   public JobStatus Status { get; set; } = JobStatus.Draft;

&#x20;   public bool IsHidden { get; set; } = false;

&#x20;   public bool IsDeleted { get; set; } = false;

&#x20;   public DateTime? DeletedAt { get; set; }

&#x20;   public DateTime CreatedAt { get; set; }

&#x20;   public DateTime? UpdatedAt { get; set; }



&#x20;   public Company Company { get; set; } = null!;

&#x20;   public ICollection<JobSkill> JobSkills { get; set; } = new List<JobSkill>();

&#x20;   public ICollection<Application> Applications { get; set; } = new List<Application>();

&#x20;   public ICollection<FavoriteJob> FavoriteJobs { get; set; } = new List<FavoriteJob>();

}

```



> `Application` và `FavoriteJob` chưa tạo — khai báo navigation property, implement Sprint 6 và 7.



\*\*Tạo `Entities/JobSkill.cs`:\*\*



```csharp

public class JobSkill

{

&#x20;   public Guid JobId { get; set; }

&#x20;   public int SkillId { get; set; }



&#x20;   public Job Job { get; set; } = null!;

&#x20;   public Skill Skill { get; set; } = null!;

}

```



\*\*Tạo `Enums/JobStatus.cs`:\*\*



```csharp

public enum JobStatus

{

&#x20;   Draft     = 0,

&#x20;   Published = 1,

&#x20;   Closed    = 2

}

```



\---



\## BƯỚC 2 — DBCONTEXT UPDATE



\*\*Thêm vào `ApplicationDbContext.cs`:\*\*



```csharp

public DbSet<Job> Jobs { get; set; }

public DbSet<JobSkill> JobSkills { get; set; }

```



\*\*Fluent API config:\*\*



\- `Job.Title` → MaxLength(255), Required

\- `Job.Location` → MaxLength(255)

\- `Job.SalaryMin` → HasColumnType("decimal(18,2)")

\- `Job.SalaryMax` → HasColumnType("decimal(18,2)")

\- `Job.Status` → HasConversion<int>()

\- `Job.CompanyId` → FK → Company

\- Query filter: `HasQueryFilter(x => !x.IsDeleted)`



\- `JobSkill`:

&#x20; - Composite PK: `JobId + SkillId`



\---



\## BƯỚC 3 — MIGRATION



```

Add-Migration AddJob

Update-Database

```



\---



\## BƯỚC 4 — DTOs



\*\*Tạo `DTOs/Job/CreateJobRequest.cs`:\*\*

\- CompanyId (Guid, required)

\- Title (string, required, max 255)

\- Description (string?)

\- Requirement (string?)

\- Benefit (string?)

\- SalaryMin (decimal?, min 0)

\- SalaryMax (decimal?, min 0)

\- Location (string?, max 255)

\- ExperienceYear (int, min 0)

\- Quantity (int?, min 1)

\- ExpiredDate (DateTime, required)

\- SkillIds (List\\<int\\>?)



\*\*Tạo `DTOs/Job/UpdateJobRequest.cs`:\*\*

\- Giống CreateJobRequest (không có CompanyId — không cho đổi company)



\*\*Tạo `DTOs/Job/JobResponse.cs`:\*\*

\- Id, Title, Location, SalaryMin, SalaryMax, ExperienceYear

\- Status (JobStatus), IsHidden

\- ExpiredDate, ViewCount, CreatedAt

\- CompanyId, CompanyName, CompanyLogoUrl, IsCompanyVerified

\- Skills: `List<SkillResponse>`



\*\*Tạo `DTOs/Job/JobDetailResponse.cs`:\*\*

\- Kế thừa tất cả từ `JobResponse`, thêm:

\- Description, Requirement, Benefit, Quantity

\- Company: `CompanyResponse` (object đầy đủ)



\*\*Tạo `DTOs/Job/JobSearchRequest.cs`:\*\*

\- Page (int, default 1)

\- PageSize (int, default 20, max 50)

\- Keyword (string?)

\- Location (string?)

\- SkillId (int?)

\- SalaryMin (decimal?)

\- SalaryMax (decimal?)

\- ExperienceYear (int?)

\- Sort (string?) — "newest" | "salary\_desc" | "salary\_asc" | "most\_viewed"



\---



\## BƯỚC 5 — VALIDATORS



\*\*Tạo `Validators/Job/CreateJobRequestValidator.cs`:\*\*

\- CompanyId: NotEmpty

\- Title: NotEmpty, MaxLength(255)

\- ExperienceYear: GreaterThanOrEqualTo(0)

\- Quantity: GreaterThan(0) khi có giá trị

\- ExpiredDate: GreaterThan(DateTime.UtcNow.Date) — phải lớn hơn ngày hiện tại

\- SalaryMin: GreaterThanOrEqualTo(0) khi có giá trị

\- SalaryMax: GreaterThanOrEqualTo(SalaryMin) khi cả hai có giá trị



\*\*Tạo `Validators/Job/UpdateJobRequestValidator.cs`:\*\*

\- Giống Create (không có CompanyId)



\---



\## BƯỚC 6 — REPOSITORY



\*\*Tạo `Repositories/Interfaces/IJobRepository.cs`:\*\*



```csharp

public interface IJobRepository

{

&#x20;   Task<Job?> GetByIdAsync(Guid id);

&#x20;   Task<Job?> GetByIdWithDetailsAsync(Guid id); // include Company, JobSkills.Skill

&#x20;   Task<(List<Job> Items, int Total)> SearchAsync(JobSearchRequest request);

&#x20;   Task<List<Job>> GetByCompanyIdAsync(Guid companyId);

&#x20;   Task AddAsync(Job job);

&#x20;   Task UpdateAsync(Job job);

&#x20;   Task<bool> HasApplicationsAsync(Guid jobId);

}

```



\*\*Tạo `Repositories/Implementations/JobRepository.cs`:\*\*



`SearchAsync` phải:

\- Filter: `Status = Published`, `IsHidden = false`, `ExpiredDate > DateTime.UtcNow`, `IsDeleted = false`

\- Filter keyword: chứa trong Title HOẶC Description (case-insensitive)

\- Filter location: chứa trong Location (case-insensitive)

\- Filter skillId: join JobSkills

\- Filter salaryMin/Max: chỉ filter nếu có giá trị

\- Filter experienceYear: `ExperienceYear <= request.ExperienceYear` (phù hợp trình độ)

\- Sort:

&#x20; - `newest` → OrderBy CreatedAt DESC

&#x20; - `salary\_desc` → OrderBy SalaryMax DESC

&#x20; - `salary\_asc` → OrderBy SalaryMin ASC

&#x20; - `most\_viewed` → OrderBy ViewCount DESC

&#x20; - default → newest

\- Pagination: Skip + Take



\---



\## BƯỚC 7 — SERVICE



\*\*Tạo `Services/Interfaces/IJobService.cs`:\*\*



```csharp

public interface IJobService

{

&#x20;   Task<JobResponse> CreateAsync(CreateJobRequest request);

&#x20;   Task<JobResponse> UpdateAsync(Guid id, UpdateJobRequest request);

&#x20;   Task DeleteAsync(Guid id);

&#x20;   Task<JobDetailResponse> GetByIdAsync(Guid id);

&#x20;   Task PublishAsync(Guid id);

&#x20;   Task CloseAsync(Guid id);

&#x20;   Task<PaginationResponse<JobResponse>> SearchAsync(JobSearchRequest request);

&#x20;   Task<List<JobResponse>> GetByCompanyIdAsync(Guid companyId);

}

```



\*\*Tạo `Services/Implementations/JobService.cs`\*\* với business logic:



\- `CreateAsync`:

&#x20; - Kiểm tra Company tồn tại + thuộc Employer hiện tại → NotFoundException / ForbiddenException

&#x20; - Kiểm tra Company không bị disabled → BusinessException

&#x20; - Validate SalaryMin ≤ SalaryMax (nếu cả hai có giá trị)

&#x20; - Validate ExpiredDate > DateTime.UtcNow

&#x20; - Tạo Job với `Status = Draft`

&#x20; - Thêm JobSkills nếu có SkillIds



\- `UpdateAsync`:

&#x20; - Kiểm tra Job tồn tại → NotFoundException

&#x20; - Kiểm tra Job thuộc Company của Employer hiện tại → ForbiddenException

&#x20; - Update thông tin + cập nhật JobSkills (xóa cũ, thêm mới)



\- `DeleteAsync`:

&#x20; - Kiểm tra tồn tại + owner → NotFoundException / ForbiddenException

&#x20; - Kiểm tra không có Application → BusinessException nếu có

&#x20; - Soft delete



\- `GetByIdAsync`:

&#x20; - Tăng `ViewCount += 1` (luôn tăng, không phân biệt auth)

&#x20; - Trả về `JobDetailResponse`



\- `PublishAsync`:

&#x20; - Kiểm tra tồn tại + owner

&#x20; - Kiểm tra Company không bị disabled → BusinessException

&#x20; - Chuyển Status = Published



\- `CloseAsync`:

&#x20; - Kiểm tra tồn tại + owner

&#x20; - Chuyển Status = Closed



\- `SearchAsync`:

&#x20; - Gọi repository SearchAsync

&#x20; - Map sang JobResponse, tính TotalPages



\---



\## BƯỚC 8 — CONTROLLER



\*\*Tạo `Controllers/JobController.cs`:\*\*



```

POST   /api/jobs              → CreateAsync       \[Authorize(Employer)]

PUT    /api/jobs/{id}         → UpdateAsync       \[Authorize(Employer)]

DELETE /api/jobs/{id}         → DeleteAsync       \[Authorize(Employer)]

GET    /api/jobs/{id}         → GetByIdAsync      \[AllowAnonymous]

GET    /api/jobs              → SearchAsync       \[AllowAnonymous]

PUT    /api/jobs/{id}/publish → PublishAsync      \[Authorize(Employer)]

PUT    /api/jobs/{id}/close   → CloseAsync        \[Authorize(Employer)]

```



`SearchAsync` nhận `\[FromQuery] JobSearchRequest request`.



\---



\## BƯỚC 9 — AUTOMAPPER



\*\*Cập nhật `MappingProfile.cs`:\*\*



```csharp

CreateMap<Job, JobResponse>()

&#x20;   .ForMember(dest => dest.CompanyName,     opt => opt.MapFrom(src => src.Company.Name))

&#x20;   .ForMember(dest => dest.CompanyLogoUrl,  opt => opt.MapFrom(src => src.Company.LogoUrl))

&#x20;   .ForMember(dest => dest.IsCompanyVerified, opt => opt.MapFrom(src => src.Company.IsVerified))

&#x20;   .ForMember(dest => dest.Skills,          opt => opt.MapFrom(src => src.JobSkills.Select(js => js.Skill)));



CreateMap<Job, JobDetailResponse>()

&#x20;   .IncludeBase<Job, JobResponse>()

&#x20;   .ForMember(dest => dest.Company, opt => opt.MapFrom(src => src.Company));

```



\---



\## BƯỚC 10 — PROGRAM.CS UPDATE



```csharp

builder.Services.AddScoped<IJobRepository, JobRepository>();

builder.Services.AddScoped<IJobService, JobService>();

```



\---



\## BƯỚC 11 — FRONTEND



\*\*Tạo `src/modules/job/types/Job.ts`:\*\*



```typescript

export enum JobStatus {

&#x20; Draft     = 0,

&#x20; Published = 1,

&#x20; Closed    = 2

}



export interface JobResponse {

&#x20; id: string

&#x20; title: string

&#x20; location?: string

&#x20; salaryMin?: number

&#x20; salaryMax?: number

&#x20; experienceYear: number

&#x20; status: JobStatus

&#x20; isHidden: boolean

&#x20; expiredDate: string

&#x20; viewCount: number

&#x20; createdAt: string

&#x20; companyId: string

&#x20; companyName: string

&#x20; companyLogoUrl?: string

&#x20; isCompanyVerified: boolean

&#x20; skills: SkillResponse\[]

}



export interface JobDetailResponse extends JobResponse {

&#x20; description?: string

&#x20; requirement?: string

&#x20; benefit?: string

&#x20; quantity?: number

&#x20; company: CompanyResponse

}



export interface CreateJobRequest {

&#x20; companyId: string

&#x20; title: string

&#x20; description?: string

&#x20; requirement?: string

&#x20; benefit?: string

&#x20; salaryMin?: number

&#x20; salaryMax?: number

&#x20; location?: string

&#x20; experienceYear: number

&#x20; quantity?: number

&#x20; expiredDate: string

&#x20; skillIds?: number\[]

}



export type UpdateJobRequest = Omit<CreateJobRequest, 'companyId'>



export interface JobSearchRequest {

&#x20; page?: number

&#x20; pageSize?: number

&#x20; keyword?: string

&#x20; location?: string

&#x20; skillId?: number

&#x20; salaryMin?: number

&#x20; salaryMax?: number

&#x20; experienceYear?: number

&#x20; sort?: 'newest' | 'salary\_desc' | 'salary\_asc' | 'most\_viewed'

}

```



\*\*Tạo `src/modules/job/api/jobApi.ts`:\*\*



```typescript

export const jobApi = {

&#x20; create: (data: CreateJobRequest) => axiosClient.post('/jobs', data),

&#x20; update: (id: string, data: UpdateJobRequest) => axiosClient.put(`/jobs/${id}`, data),

&#x20; delete: (id: string) => axiosClient.delete(`/jobs/${id}`),

&#x20; getById: (id: string) => axiosClient.get(`/jobs/${id}`),

&#x20; search: (params: JobSearchRequest) => axiosClient.get('/jobs', { params }),

&#x20; publish: (id: string) => axiosClient.put(`/jobs/${id}/publish`),

&#x20; close: (id: string) => axiosClient.put(`/jobs/${id}/close`),

}

```



\*\*Tạo `src/modules/job/pages/JobListPage.vue`\*\* (public — trang chủ):

\- Search box (keyword)

\- Filter panel: Location (text), Skill (dropdown từ API), Salary (min/max), ExperienceYear

\- Sort dropdown: Mới nhất / Lương cao nhất / Lương thấp nhất / Xem nhiều nhất

\- Danh sách `JobCard.vue`

\- `BasePagination.vue`

\- Sync filter với URL query params (hỗ trợ bookmark)



\*\*Tạo `src/modules/job/components/JobCard.vue`:\*\*

\- Logo công ty, tên công ty, badge "Đã xác minh"

\- Tiêu đề Job

\- Địa điểm, mức lương, kinh nghiệm

\- Danh sách Skill tags

\- Ngày hết hạn

\- Link sang `/jobs/:id`



\*\*Tạo `src/modules/job/components/JobFilter.vue`:\*\*

\- Nhận props: currentFilters

\- Emit: filter-change

\- Input: keyword, location, skillId (select), salaryMin, salaryMax, experienceYear, sort



\*\*Tạo `src/modules/job/pages/JobDetailPage.vue`:\*\*

\- Load job detail

\- Hiển thị đầy đủ: title, description, requirement, benefit, salary, location, skills, company info

\- Nút "Ứng tuyển ngay" (disabled nếu chưa đăng nhập hoặc không phải Candidate)

\- Nút "Lưu" (FavoriteJob — implement Sprint 7)

\- ViewCount tăng tự động khi load page



\*\*Tạo `src/modules/job/pages/JobCreatePage.vue`\*\* (Employer):

\- Form tạo Job

\- Dropdown chọn Company (từ danh sách company của Employer)

\- MultiSelect Skills

\- DatePicker cho ExpiredDate

\- Validate SalaryMin ≤ SalaryMax phía client



\*\*Tạo `src/modules/job/pages/JobEditPage.vue`\*\* (Employer):

\- Load Job hiện tại

\- Form edit

\- Nút Publish / Close



\*\*Tạo `src/modules/job/pages/EmployerJobListPage.vue`\*\* (Employer):

\- Hiển thị tất cả Job của Employer (không lọc theo Status)

\- Filter theo Status: Draft / Published / Closed

\- Nút Edit, Delete, Publish/Close



\*\*Tạo `src/modules/job/composables/useJobSearch.ts`:\*\*

\- `jobs`, `pagination`, `loading`, `filters`

\- `search()`, `updateFilter()`, `changePage()`

\- Sync filters với `useRoute` + `useRouter`



\*\*Tạo `src/modules/job/composables/useJobManagement.ts`\*\* (Employer):

\- `createJob()`, `updateJob()`, `deleteJob()`, `publishJob()`, `closeJob()`



\*\*Cập nhật router:\*\*



```typescript

// candidate.routes.ts (public)

{ path: '/',            component: JobListPage },

{ path: '/jobs/:id',    component: JobDetailPage },



// employer.routes.ts

{ path: '/jobs/create',      component: JobCreatePage,       meta: { requiresAuth: true, roles: \['Employer'] } },

{ path: '/jobs/:id/edit',    component: JobEditPage,         meta: { requiresAuth: true, roles: \['Employer'] } },

{ path: '/employer/jobs',    component: EmployerJobListPage, meta: { requiresAuth: true, roles: \['Employer'] } },

```



\---



\## KẾT QUẢ CUỐI CÙNG



\*\*Backend:\*\*

\- \[ ] `dotnet build` không lỗi

\- \[ ] Migration `AddJob` chạy thành công

\- \[ ] `POST /api/jobs` tạo Job (chỉ Employer, Company phải là của mình)

\- \[ ] `GET /api/jobs/{id}` public, ViewCount tăng mỗi lần gọi

\- \[ ] `GET /api/jobs` search/filter/sort/phân trang chỉ trả Published+NotHidden+NotExpired

\- \[ ] `PUT /api/jobs/{id}/publish` chuyển Draft → Published

\- \[ ] `PUT /api/jobs/{id}/close` chuyển sang Closed

\- \[ ] `DELETE /api/jobs/{id}` chỉ xóa được Job chưa có Application

\- \[ ] Employer không thể sửa Job của Employer khác → 403

\- \[ ] SalaryMin > SalaryMax → 422

\- \[ ] ExpiredDate < hôm nay → 422



\*\*Frontend:\*\*

\- \[ ] JobListPage: search, filter, sort, phân trang hoạt động

\- \[ ] Filter đồng bộ với URL query params

\- \[ ] JobDetailPage hiển thị đầy đủ thông tin

\- \[ ] JobCreatePage tạo được Job mới

\- \[ ] JobEditPage sửa + publish/close hoạt động

\- \[ ] EmployerJobListPage hiển thị đúng danh sách Job của Employer



\---



\## SUGGESTED COMMIT



```

feat(sprint4): job module — create, update, delete, publish, close

feat(sprint5): job search — keyword, filter, sort, pagination

db: add AddJob migration

```

