# 03_DatabaseDesign.md

# DATABASE DESIGN

## 1. Database Information

Database Engine:

```text
SQL Server
```

ORM:

```text
Entity Framework Core
```

Approach:

```text
Code First
```

Migration Strategy:

```text
Add-Migration
Update-Database
```

---

# 2. Entity Relationship Overview

```text
Role
 │
 └── User
         │
         ├── CandidateProfile
         │       │
         │       ├── CandidateSkill
         │       └── CV
         │
         ├── Company
         │       │
         │       └── Job
         │               │
         │               ├── JobSkill
         │               ├── Application
         │               └── FavoriteJob
         │
         ├── Notification
         │
         └── AuditLog
```

---

# 3. Base Entity

Tất cả Entity kế thừa từ BaseEntity (trừ User, AuditLog, Notification — xem ghi chú từng entity).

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

---

# 4. Role

## Mục đích

Quản lý vai trò người dùng.

## Fields

| Field | Type         | Required |
| ----- | ------------ | -------- |
| Id    | int          | Yes      |
| Name  | nvarchar(50) | Yes      |

---

## Seed Data

```text
1 - Admin
2 - Employer
3 - Candidate
```

---

# 5. User

## Mục đích

Lưu thông tin tài khoản.

## Fields

| Field        | Type          | Ghi chú           |
| ------------ | ------------- | ----------------- |
| Id           | Guid          | PK                |
| Email        | nvarchar(255) | Unique, required  |
| PasswordHash | nvarchar(max) | BCrypt hash       |
| FullName     | nvarchar(255) | required          |
| PhoneNumber  | nvarchar(20)  |                   |
| AvatarUrl    | nvarchar(500) |                   |
| IsActive     | bit           | default: true     |
| RoleId       | int           | FK → Role         |
| CreatedAt    | datetime      | required          |
| UpdatedAt    | datetime?     |                   |

## Ghi chú

User không kế thừa BaseEntity mà có fields riêng (không cần `IsDeleted` vì không xóa user).

---

## Relationships

```text
Role 1 - N User
```

---

## Indexes

```text
Email UNIQUE
```

---

# 6. RefreshToken

## Fields

| Field     | Type          | Ghi chú               |
| --------- | ------------- | --------------------- |
| Id        | Guid          | PK                    |
| UserId    | Guid          | FK → User             |
| Token     | nvarchar(max) |                       |
| ExpiresAt | datetime      |                       |
| RevokedAt | datetime?     | null = chưa bị revoke |
| CreatedAt | datetime      |                       |

---

## Relationships

```text
User 1 - N RefreshToken
```

---

## Ghi chú

Khi Admin lock User hoặc User đổi mật khẩu, set `RevokedAt = DateTime.UtcNow` cho toàn bộ token của User đó.

---

# 7. CandidateProfile

## Mục đích

Thông tin hồ sơ ứng viên.

## Fields

| Field          | Type          | Ghi chú                        |
| -------------- | ------------- | ------------------------------ |
| Id             | Guid          | PK                             |
| UserId         | Guid          | FK → User, Unique              |
| DateOfBirth    | date?         |                                |
| Address        | nvarchar(500) |                                |
| Education      | nvarchar(max) |                                |
| Experience     | nvarchar(max) | Mô tả kinh nghiệm (text)       |
| ExperienceYear | int           | Số năm kinh nghiệm (số nguyên) |
| ExpectedSalary | decimal(18,2) |                                |
| Summary        | nvarchar(max) |                                |

---

## Relationships

```text
User 1 - 1 CandidateProfile
```

---

# 8. Skill

## Mục đích

Danh mục kỹ năng — do Admin quản lý.

## Fields

| Field | Type          |
| ----- | ------------- |
| Id    | int           |
| Name  | nvarchar(100) |

---

## Indexes

```text
Name UNIQUE (case-insensitive collation)
```

---

## Seed Data

```text
1  - C#
2  - ASP.NET Core
3  - VueJS
4  - SQL Server
5  - Entity Framework Core
6  - Git
7  - Docker
8  - REST API
9  - JavaScript
10 - TypeScript
11 - HTML
12 - CSS
```

---

# 9. CandidateSkill

## Mục đích

Liên kết Candidate với Skill.

## Fields

| Field              | Type |
| ------------------ | ---- |
| CandidateProfileId | Guid |
| SkillId            | int  |

---

## Primary Key

```text
CandidateProfileId + SkillId
```

---

## Relationships

```text
CandidateProfile N - N Skill
```

---

# 10. CV

## Mục đích

Lưu nhiều CV cho một ứng viên.

## Fields

| Field              | Type          | Ghi chú                     |
| ------------------ | ------------- | --------------------------- |
| Id                 | Guid          | PK                          |
| CandidateProfileId | Guid          | FK → CandidateProfile       |
| FileName           | nvarchar(255) | Tên gốc (hiển thị cho user) |
| FileUrl            | nvarchar(500) | Path trên server            |
| FileSize           | bigint        | Bytes                       |
| IsDefault          | bit           | Chỉ một CV được IsDefault   |
| CreatedAt          | datetime      |                             |

---

## Relationships

```text
CandidateProfile 1 - N CV
```

---

## Ghi chú

Khi set `IsDefault = true` cho một CV, phải đồng thời set `IsDefault = false` cho tất cả CV còn lại của cùng CandidateProfile.

CV đang được dùng trong Application chưa kết thúc (Status: Pending, Reviewing, Interview) không được phép xóa (theo BR-206).

---

# 11. Company

## Mục đích

Thông tin doanh nghiệp.

## Fields

| Field         | Type          | Ghi chú                                                   |
| ------------- | ------------- | --------------------------------------------------------- |
| Id            | Guid          | PK                                                        |
| OwnerId       | Guid          | FK → User (Employer)                                      |
| Name          | nvarchar(255) | required                                                  |
| LogoUrl       | nvarchar(500) |                                                           |
| Website       | nvarchar(255) |                                                           |
| Address       | nvarchar(500) |                                                           |
| Description   | nvarchar(max) |                                                           |
| EmployeeCount | int           |                                                           |
| IsVerified    | bit           | default: false — Admin xác minh company hợp lệ            |
| IsDisabled    | bit           | default: false — Admin vô hiệu hóa company vi phạm        |
| IsDeleted     | bit           | default: false                                            |
| DeletedAt     | datetime?     |                                                           |
| CreatedAt     | datetime      |                                                           |
| UpdatedAt     | datetime?     |                                                           |

---

## Ghi chú

`IsVerified` và `IsDisabled` là hai trạng thái độc lập:

* `IsVerified = true` — Admin đã xác nhận công ty hợp lệ.
* `IsDisabled = true` — Admin đã vô hiệu hóa công ty vi phạm. Công ty bị disabled không thể đăng tuyển mới.

---

## Relationships

```text
User 1 - N Company (một Employer có thể sở hữu nhiều Company)
```

---

# 12. Job

## Mục đích

Tin tuyển dụng.

## Fields

| Field          | Type          | Ghi chú                        |
| -------------- | ------------- | ------------------------------ |
| Id             | Guid          | PK                             |
| CompanyId      | Guid          | FK → Company                   |
| Title          | nvarchar(255) | required                       |
| Description    | nvarchar(max) |                                |
| Requirement    | nvarchar(max) |                                |
| Benefit        | nvarchar(max) |                                |
| SalaryMin      | decimal(18,2) |                                |
| SalaryMax      | decimal(18,2) |                                |
| Location       | nvarchar(255) |                                |
| ExperienceYear | int           | Số năm kinh nghiệm yêu cầu     |
| Quantity       | int           |                                |
| ExpiredDate    | datetime      |                                |
| ViewCount      | int           | default: 0                     |
| Status         | int           | 0=Draft, 1=Published, 2=Closed |
| IsHidden       | bit           | default: false                 |
| IsDeleted      | bit           | default: false                 |
| DeletedAt      | datetime?     |                                |
| CreatedAt      | datetime      |                                |
| UpdatedAt      | datetime?     |                                |

---

## Job Status

```text
0 Draft
1 Published
2 Closed
```

---

## Relationships

```text
Company 1 - N Job
```

---

## Ghi chú

`IsHidden` do Admin quản lý. Job có `IsHidden = true` không xuất hiện trong Search dù Status = Published.

---

# 13. JobSkill

## Mục đích

Liên kết Job với Skill.

## Fields

| Field   | Type |
| ------- | ---- |
| JobId   | Guid |
| SkillId | int  |

---

## Primary Key

```text
JobId + SkillId
```

---

## Relationships

```text
Job N - N Skill
```

---

# 14. Application

## Mục đích

Hồ sơ ứng tuyển.

## Fields

| Field       | Type          | Ghi chú                 |
| ----------- | ------------- | ----------------------- |
| Id          | Guid          | PK                      |
| JobId       | Guid          | FK → Job                |
| CandidateId | Guid          | FK → User               |
| CVId        | Guid          | FK → CV                 |
| CoverLetter | nvarchar(max) |                         |
| Status      | int           | 0=Pending ... 4=Rejected|
| AppliedAt   | datetime      |                         |
| UpdatedAt   | datetime?     |                         |

---

## Application Status

```text
0 Pending
1 Reviewing
2 Interview
3 Accepted
4 Rejected
```

## Luồng chuyển đổi hợp lệ

```text
Pending    → Reviewing
Reviewing  → Interview
Reviewing  → Rejected
Interview  → Accepted
Interview  → Rejected
```

Accepted và Rejected là trạng thái cuối, không chuyển đổi tiếp.

---

## Relationships

```text
Job 1 - N Application
User 1 - N Application (Candidate)
CV 1 - N Application
```

---

# 15. FavoriteJob

## Mục đích

Việc làm yêu thích.

## Fields

| Field       | Type     | Ghi chú   |
| ----------- | -------- | --------- |
| CandidateId | Guid     | FK → User |
| JobId       | Guid     | FK → Job  |
| CreatedAt   | datetime |           |

---

## Primary Key

```text
CandidateId + JobId
```

---

## Relationships

```text
Candidate N - N Job
```

---

# 16. Notification

## Mục đích

Thông báo hệ thống.

## Fields

| Field     | Type          | Ghi chú        |
| --------- | ------------- | -------------- |
| Id        | Guid          | PK             |
| UserId    | Guid          | FK → User      |
| Title     | nvarchar(255) |                |
| Content   | nvarchar(max) |                |
| IsRead    | bit           | default: false |
| ReadAt    | datetime?     |                |
| CreatedAt | datetime      |                |

---

## Ghi chú

Notification không kế thừa BaseEntity và không có `IsDeleted` — notification chỉ được đánh dấu đã đọc, không xóa.

---

## Relationships

```text
User 1 - N Notification
```

---

# 17. AuditLog

## Mục đích

Lưu lịch sử thao tác. Không được chỉnh sửa hay xóa.

## Fields

| Field       | Type          | Ghi chú       |
| ----------- | ------------- | ------------- |
| Id          | Guid          | PK            |
| UserId      | Guid          | FK → User     |
| Action      | nvarchar(100) | Xem danh sách |
| Description | nvarchar(max) |               |
| IpAddress   | nvarchar(50)  |               |
| CreatedAt   | datetime      |               |

---

## Action Values

```text
LOGIN
CHANGE_PASSWORD
CREATE_JOB
UPDATE_JOB
DELETE_JOB
APPLY_JOB
LOCK_USER
UNLOCK_USER
VERIFY_COMPANY
DISABLE_COMPANY
HIDE_JOB
UNHIDE_JOB
```

---

## Ghi chú

AuditLog không kế thừa BaseEntity — không có `IsDeleted`, `UpdatedAt`. Immutable by design.

---

## Relationships

```text
User 1 - N AuditLog
```

---

# 18. File Storage Strategy

## Nguyên tắc

Không lưu file trực tiếp trong SQL Server.

Không sử dụng:

```csharp
byte[]
varbinary(max)
```

Database chỉ lưu:

```text
FileName
FileUrl
FileSize
```

---

## Storage Structure

```text
wwwroot
│
├── avatars
│
├── company-logos
│
└── cvs
```

---

## Naming Strategy

Tên file lưu trên server sử dụng `Guid.NewGuid()` để tránh conflict và path traversal.

Ví dụ:

```text
d8f65e83-1f2d-4c9d-88b2-f2aeb8f46f01.jpg
e97b12f2-49bc-47dd-a57f-a43d5f6639b0.pdf
```

---

## File Validation

Kiểm tra cả extension và MIME type thực tế (magic bytes):

| Loại   | Extension      | Magic Bytes (Hex)       |
| ------ | -------------- | ----------------------- |
| JPEG   | .jpg, .jpeg    | FF D8 FF                |
| PNG    | .png           | 89 50 4E 47             |
| PDF    | .pdf           | 25 50 44 46             |
| DOC    | .doc           | D0 CF 11 E0             |
| DOCX   | .docx          | 50 4B 03 04 (ZIP-based) |

---

## Maximum Size

```text
Avatar: 5 MB
Logo:   5 MB
CV:     10 MB
```

---

## Git Strategy

Không commit file upload.

```gitignore
backend/JobRecruitment.API/wwwroot/avatars/*
backend/JobRecruitment.API/wwwroot/company-logos/*
backend/JobRecruitment.API/wwwroot/cvs/*
!backend/JobRecruitment.API/wwwroot/avatars/.gitkeep
!backend/JobRecruitment.API/wwwroot/company-logos/.gitkeep
!backend/JobRecruitment.API/wwwroot/cvs/.gitkeep
```

---

# 19. Migration Roadmap

```text
InitialCreate           (Role, User, RefreshToken)
  └─ Seed: RoleSeeder, AdminSeeder

AddCandidateProfile     (CandidateProfile, Skill, CandidateSkill, CV)
  └─ Seed: SkillSeeder

AddCompany              (Company)

AddJob                  (Job, JobSkill)

AddApplication          (Application)

AddFavoriteJob          (FavoriteJob)

AddNotification         (Notification)

AddAuditLog             (AuditLog)
```

---

# 20. MVP Database Scope

Các bảng bắt buộc:

```text
Role
User
RefreshToken

CandidateProfile
Skill
CandidateSkill
CV

Company

Job
JobSkill

Application

FavoriteJob

Notification

AuditLog
```