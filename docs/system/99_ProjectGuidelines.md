# 99_ProjectGuidelines.md

# PROJECT GUIDELINES

Version: 1.0

Áp dụng cho:

* Vue 3
* ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* JWT Authentication

---

# 1. MỤC TIÊU

Tài liệu này định nghĩa:

* Quy trình phát triển dự án
* Quy tắc làm việc với AI Agent
* Quy tắc Git
* Quy tắc Migration
* Quy tắc Testing
* Definition Of Done

Mọi thành viên hoặc AI Agent phải tuân thủ tài liệu này.

---

# 2. DEVELOPMENT WORKFLOW

Mọi chức năng mới phải được triển khai theo đúng thứ tự:

```text
Business Rules
    ↓
Entity
    ↓
DbSet
    ↓
Fluent API
    ↓
Seed Data (nếu cần)
    ↓
Migration
    ↓
Repository
    ↓
Service
    ↓
Validator
    ↓
Controller
    ↓
Frontend API
    ↓
Page / Component
    ↓
Testing
```

Không được bỏ qua bước.

---

# 3. DATABASE WORKFLOW

Sử dụng:

```text
Entity Framework Core
Code First
```

Không thiết kế database bằng SQL Script.

---

## Quy trình tạo bảng mới

### Bước 1

Tạo Entity.

Ví dụ:

```csharp
public class Job : BaseEntity
{
    public string Title { get; set; }
}
```

### Bước 2

Thêm DbSet.

```csharp
public DbSet<Job> Jobs { get; set; }
```

### Bước 3

Configure Fluent API.

```csharp
modelBuilder.Entity<Job>()
    .Property(x => x.Title)
    .HasMaxLength(200);
```

### Bước 4

Seed Data (nếu cần).

```csharp
modelBuilder.Entity<Skill>()
    .HasData(...);
```

### Bước 5

Tạo Migration.

```powershell
Add-Migration AddJobTable
```

### Bước 6

Update Database.

```powershell
Update-Database
```

---

# 4. MIGRATION RULES

Tên Migration phải có ý nghĩa.

Đúng:

```text
InitialCreate
AddCompanyTable
AddJobTable
AddApplicationTable
SeedSkillsData
```

Sai:

```text
Test1
Update1
Fix123
```

Sau mỗi Migration:

```powershell
Update-Database
```

bắt buộc phải chạy thành công.

---

# 5. API DEVELOPMENT RULES

Mọi API phải có:

### Request DTO

Ví dụ:

```csharp
CreateJobRequest
```

### Response DTO

Ví dụ:

```csharp
JobResponse
```

### Không trả Entity trực tiếp

Sai:

```csharp
return job;
```

Đúng:

```csharp
return _mapper.Map<JobResponse>(job);
```

---

# 6. REPOSITORY RULES

Repository chỉ được phép:

* CRUD
* Query Database
* Include Navigation Properties

Không được:

* Validate Business Rules
* Authorization
* Workflow Logic

Ví dụ sai:

```csharp
if(job.ExpiredDate < DateTime.UtcNow)
{
}
```

Logic này phải nằm trong Service.

---

# 7. SERVICE RULES

Service chịu trách nhiệm:

* Business Logic
* Validation Logic
* Authorization Logic
* Workflow

Ví dụ:

```text
Apply Job
Update Status
Publish Job
Close Job
```

---

# 8. VALIDATION RULES

Sử dụng:

```text
FluentValidation
```

Không validate trong Controller.

Ví dụ:

```csharp
RuleFor(x => x.Title)
    .NotEmpty()
    .MaximumLength(200);
```

---

# 9. CONTROLLER RULES

Controller phải mỏng.

Controller chỉ:

* Nhận Request
* Gọi Service
* Trả Response

Không:

* LINQ Query
* Business Logic
* Database Access

---

# 10. FILE STORAGE RULES

Lưu file tại:

```text
wwwroot
├── avatars
├── cvs
└── company-logos
```

Không lưu file trong database.

Database chỉ lưu:

```text
FileName
FilePath
FileUrl
FileSize
```

Tên file sử dụng:

```csharp
Guid.NewGuid()
```

Cho phép:

```text
Avatar:
jpg, jpeg, png

Logo:
jpg, jpeg, png

CV:
pdf, doc, docx
```

Giới hạn:

```text
Avatar: 5 MB
Logo: 5 MB
CV: 10 MB
```

---

# 11. FRONTEND RULES

Frontend Flow:

```text
Page
 ↓
Composable
 ↓
API Service
 ↓
Axios Client
 ↓
Backend API
```

Không gọi Axios trực tiếp trong Component.

Sai:

```typescript
axios.get(...)
```

Đúng:

```typescript
jobApi.getJobs()
```

---

# 12. TESTING CHECKLIST

## Authentication

* Register Candidate
* Register Employer
* Login
* Refresh Token
* Logout

## Profile

* Update Profile
* Upload Avatar
* Upload CV
* Add Skill
* Remove Skill

## Company

* Create Company
* Update Company
* Upload Logo

## Job

* Create Job
* Update Job
* Publish Job
* Close Job
* Delete Job

## Search

* Search By Keyword
* Filter By Location
* Filter By Skill
* Pagination

## Application

* Apply Job
* View Applications
* Change Status

## Favorite

* Save Job
* Remove Favorite

## Admin

* Lock User
* Unlock User
* Verify Company
* Hide Job

---

# 13. SECURITY CHECKLIST

Mọi API cần kiểm tra:

### Authentication

```text
[Authorize]
```

### Authorization

```text
Admin
Employer
Candidate
```

### Ownership

Ví dụ:

```text
Employer chỉ được sửa Job của chính mình.
Candidate chỉ được sửa Profile của chính mình.
```

### Input Validation

Tất cả Request phải có Validator.

---

# 14. GIT WORKFLOW

Branch chính:

```text
main
```

Feature Branch:

```text
feature/auth
feature/profile
feature/company
feature/job
feature/application
feature/admin
```

Commit Format:

```text
feat:
fix:
refactor:
docs:
db:
```

Ví dụ:

```text
feat(auth): implement jwt authentication

feat(job): implement job management

fix(profile): validate cv upload

docs: update api specification

db: add application table
```

---

# 15. AI AGENT RULES

AI Agent phải:

* Tuân thủ Coding Standards
* Tuân thủ Project Structure
* Tuân thủ Business Rules
* Tuân thủ API Specification
* Sử dụng Async/Await
* Sử dụng DTO Pattern
* Sử dụng Repository Pattern
* Sử dụng Service Layer
* Sử dụng FluentValidation
* Sử dụng AutoMapper

---

# 16. GIT RESTRICTIONS FOR AI

AI Agent KHÔNG được:

```text
git add
git commit
git push
git merge
git rebase
git tag
```

trừ khi người dùng yêu cầu rõ ràng.

AI Agent chỉ được:

* Đề xuất Commit Message
* Đề xuất Branch Name
* Đề xuất Pull Request Description

Người dùng là người duy nhất thực hiện Git Operations.

---

# 17. TASK COMPLETION REPORT

Sau khi hoàn thành một task, AI Agent phải báo cáo theo mẫu:

```text
TASK COMPLETED

Files Created:
- ...

Files Modified:
- ...

Migration:
- ...

Testing:
- ...

Suggested Commit:
- ...
```

---

# 18. DEFINITION OF DONE

Một task chỉ được xem là hoàn thành khi:

### Backend

* Build Success
* Không có lỗi compile
* Migration chạy thành công
* API hoạt động

### Frontend

* Build Success
* UI hoạt động
* Không lỗi Console

### Chức năng

* Đúng Business Rules
* Validation đầy đủ
* Authorization đầy đủ

### Source Code

* Theo Coding Standards
* Theo Project Structure
* Không còn TODO

### Báo cáo

AI Agent phải cung cấp:

```text
Files Created
Files Modified
Testing Result
Suggested Commit
```

---

# 19. MVP COMPLETION CRITERIA

MVP được xem là hoàn thành khi các module sau hoạt động:

* Authentication
* Profile
* Company
* Job
* Search
* Application
* Favorite
* Dashboard
* Notification
* Admin

---

# 20. FUTURE FEATURES

Không triển khai trong giai đoạn MVP:

* SignalR
* Email Verification
* Forgot Password
* Redis Cache
* Elasticsearch
* AI Resume Matching
* Recommendation System
* Interview Scheduling

Chỉ xem xét sau khi hoàn thành MVP.

---

# 21. PROJECT DELIVERY CHECKLIST

Trước khi nghiệm thu:

### Database

* Migration sạch
* Database tạo được từ đầu
* Seed Data hoạt động

### Backend

* Swagger hoạt động
* JWT hoạt động
* API được kiểm thử

### Frontend

* Responsive cơ bản
* Không lỗi Console
* Kết nối API đầy đủ

### Source Code

* Push đầy đủ lên GitHub
* Không chứa file upload
* Không chứa secrets
* Có README

### Documentation

* System Overview
* Business Rules
* Database Design
* API Specification
* Architecture
* Task List

được cập nhật đúng với source code thực tế.

---

# END OF DOCUMENT
