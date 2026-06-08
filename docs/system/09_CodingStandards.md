# 09_CodingStandards.md

# CODING STANDARDS

## 1. Mục tiêu

Tài liệu này định nghĩa quy tắc coding cho toàn bộ dự án:

```text
Vue 3
ASP.NET Core
Entity Framework Core
SQL Server
```

Mục tiêu:

* Code thống nhất
* Dễ bảo trì
* Dễ review
* AI Agent sinh code nhất quán

---

# 2. Naming Convention

## Class

Sử dụng:

```text
PascalCase
```

Ví dụ:

```csharp
User

Company

JobService

ApplicationRepository
```

---

## Interface

Prefix:

```text
I
```

Ví dụ:

```csharp
IUserService

IJobRepository

IAuthService
```

---

## Method

Sử dụng:

```text
PascalCase
```

Ví dụ:

```csharp
GetByIdAsync()

CreateAsync()

UpdateAsync()
```

---

## Variable

Sử dụng:

```text
camelCase
```

Ví dụ:

```csharp
userId

jobTitle

companyName
```

---

## Constant

Sử dụng:

```text
UPPER_CASE
```

Ví dụ:

```csharp
MAX_FILE_SIZE

DEFAULT_PAGE_SIZE
```

---

# 3. Folder Naming

Backend:

```text
Controllers

Services

Repositories

Entities

DTOs
```

---

Frontend:

```text
components

composables

stores

views

layouts
```

---

# 4. Entity Standards

## Primary Key

Luôn dùng:

```csharp
Id
```

Ví dụ:

```csharp
public Guid Id { get; set; }
```

---

## Foreign Key

```csharp
UserId

CompanyId

JobId
```

---

Không sử dụng:

```csharp
User_Id

ID_User

Company_Id
```

---

# 5. DTO Standards

## Request

```text
CreateJobRequest

UpdateJobRequest

LoginRequest
```

---

## Response

```text
JobResponse

UserResponse

CompanyResponse
```

---

Không trả Entity trực tiếp ra API.

---

# 6. API Standards

## Route

Sử dụng:

```text
/api/jobs

/api/companies
```

---

Không dùng:

```text
/api/GetJobs

/api/CreateJob
```

---

## HTTP Methods

GET

```http
/api/jobs
```

---

POST

```http
/api/jobs
```

---

PUT

```http
/api/jobs/{id}
```

---

DELETE

```http
/api/jobs/{id}
```

---

# 7. Async Standards

Tất cả thao tác database phải Async.

Ví dụ:

```csharp
await _context.Users.ToListAsync();
```

---

Method phải có hậu tố:

```text
Async
```

Ví dụ:

```csharp
GetByIdAsync

CreateAsync

DeleteAsync
```

---

# 8. Repository Standards

Repository chỉ xử lý:

```text
CRUD

Query

Database Access
```

---

Không xử lý:

```text
Business Logic
```

---

Sai:

```csharp
if(job.ExpiredAt < DateTime.UtcNow)
{
}
```

---

Đúng:

```csharp
JobService
```

xử lý Business Rule.

---

# 9. Service Standards

Service chứa:

```text
Validation

Business Rules

Authorization Rules

Workflow
```

---

Ví dụ:

```csharp
ApplyJobAsync()
```

Service sẽ:

```text
Kiểm tra CV

Kiểm tra Job

Kiểm tra Apply trùng

Tạo Application
```

---

# 10. Controller Standards

Controller:

```text
Mỏng nhất có thể
```

---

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

Không viết:

```csharp
Business Logic

LINQ Query

Validation
```

trong Controller.

---

# 11. Exception Standards

Tạo Exception riêng.

Ví dụ:

```csharp
NotFoundException

BusinessException

ForbiddenException
```

---

Không throw:

```csharp
throw new Exception();
```

---

# 12. Response Standards

API Response chuẩn.

```csharp
public class ApiResponse<T>
{
    public bool Success { get; set; }

    public string Message { get; set; }

    public T Data { get; set; }
}
```

---

Ví dụ:

```json
{
  "success": true,
  "message": "Success",
  "data": {}
}
```

---

# 13. Pagination Standards

Request:

```csharp
public class PaginationRequest
{
    public int Page { get; set; }

    public int PageSize { get; set; }
}
```

---

Response:

```csharp
public class PaginationResponse<T>
{
    public IEnumerable<T> Items { get; set; }

    public int Page { get; set; }

    public int TotalPages { get; set; }

    public int TotalItems { get; set; }
}
```

---

# 14. Logging Standards

Log các hành động quan trọng.

Ví dụ:

```text
Login

Create Job

Update Job

Apply Job

Lock User
```

---

Không log:

```text
Password

JWT

Refresh Token
```

---

# 15. Validation Standards

Sử dụng:

```text
FluentValidation
```

---

Ví dụ:

```csharp
RuleFor(x => x.Email)
    .NotEmpty()
    .EmailAddress();
```

---

Không validate trong Controller.

---

# 16. Vue Component Standards

Tên file:

```text
PascalCase
```

Ví dụ:

```text
JobCard.vue

CompanyDetail.vue
```

---

# 17. Pinia Standards

Store chỉ chứa:

```text
Authentication

Global State

Shared State
```

---

Không lưu:

```text
Danh sách Job Search

Danh sách Applicant
```

nếu chỉ dùng ở một màn hình.

---

# 18. Composable Standards

Tên:

```text
useSomething
```

Ví dụ:

```text
useAuth

usePagination

useJobSearch
```

---

Composable xử lý:

```text
Logic tái sử dụng
```

---

# 19. Git Standards

Branch:

```text
main

develop

feature/*
```

Ví dụ:

```text
feature/auth-module

feature/job-module

feature/company-module
```

---

Commit:

```text
feat:

fix:

refactor:

docs:
```

Ví dụ:

```text
feat: add login api

fix: validate duplicate email

docs: update api specification
```

---

# 20. Definition of Done

Một task được xem là hoàn thành khi:

* Code chạy được
* Không có lỗi build
* Validation đầy đủ
* API test thành công
* UI hoạt động
* Không còn TODO
* Commit vào Git

---

# AI AGENT RULES

Khi AI sinh code phải tuân thủ:

* Async/Await
* Repository Pattern
* Service Layer
* DTO Pattern
* FluentValidation
* AutoMapper
* JWT Authentication
* Không viết Business Logic trong Controller
* Không trả Entity trực tiếp từ API
* Không dùng SQL Raw Query nếu EF Core xử lý được

---
