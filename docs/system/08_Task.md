# 08_Task.md

# PROJECT ROADMAP

Dự án:

Job Recruitment Platform

Stack:

* Vue 3
* ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* JWT Authentication

Mục tiêu:

Hoàn thành MVP trong 8 Sprint.

---

# SPRINT 0

## Project Setup

### Backend

* [ ] Tạo Solution ASP.NET Core Web API
* [ ] Cài Entity Framework Core
* [ ] Cài SQL Server Provider
* [ ] Cài AutoMapper
* [ ] Cài FluentValidation
* [ ] Cài JWT Authentication

### Frontend

* [ ] Tạo Vue 3 Project
* [ ] Cài Vue Router
* [ ] Cài Pinia
* [ ] Cài Axios
* [ ] Cài TailwindCSS

### Source Control

* [ ] Tạo Git Repository
* [ ] Commit Initial Project

### Kết quả

```text
Backend chạy được

Frontend chạy được

Swagger hoạt động
```

---

# SPRINT 1

## Database Design & Authentication

### Database

* [ ] Tạo BaseEntity
* [ ] Tạo Role Entity
* [ ] Tạo User Entity
* [ ] Tạo RefreshToken Entity

### DbContext

* [ ] Khai báo DbSet
* [ ] Configure Relationships
* [ ] Configure Indexes

### Seed Data

* [ ] Seed Roles

```text
Admin
Employer
Candidate
```

* [ ] Seed Admin Account (`admin@system.local`)

### Migration

* [ ] Add-Migration InitialCreate
* [ ] Update-Database

### Auth Backend

* [ ] Register API
* [ ] Login API
* [ ] Refresh Token API
* [ ] Logout API
* [ ] Change Password API

### Auth Frontend

* [ ] Login Page
* [ ] Register Page
* [ ] Change Password Page
* [ ] Auth Store
* [ ] Route Guard

### Kết quả

```text
Đăng ký

Đăng nhập

JWT

Refresh Token

Đổi mật khẩu
```

---

# SPRINT 2

## Candidate Profile

### Database

* [ ] CandidateProfile
* [ ] Skill
* [ ] CandidateSkill
* [ ] CV

### Seed Data

* [ ] Seed Skills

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

### Migration

* [ ] Add-Migration AddCandidateProfile
* [ ] Update-Database

### Backend

* [ ] Get Profile
* [ ] Update Profile
* [ ] Upload Avatar
* [ ] Upload CV
* [ ] Get CV List
* [ ] Set Default CV
* [ ] Delete CV
* [ ] Add Skill
* [ ] Remove Skill

### Frontend

* [ ] Profile Page
* [ ] Edit Profile
* [ ] Upload CV
* [ ] CV Management (set default, delete)
* [ ] Skill Selector

### Kết quả

```text
Candidate hoàn thiện hồ sơ

Candidate quản lý CV (upload, set default, xóa)
```

---

# SPRINT 3

## Company Module

### Database

* [ ] Company Entity

### Migration

* [ ] Add-Migration AddCompany
* [ ] Update-Database

### Backend

* [ ] Create Company
* [ ] Update Company
* [ ] Delete Company
* [ ] Upload Logo
* [ ] Get Company Detail
* [ ] Get My Companies

### Frontend

* [ ] Company Form
* [ ] Company Detail
* [ ] Company Management Page

### Kết quả

```text
Employer có Company
```

---

# SPRINT 4

## Job Module

### Database

* [ ] Job
* [ ] JobSkill

### Migration

* [ ] Add-Migration AddJob
* [ ] Update-Database

### Backend

* [ ] Create Job
* [ ] Update Job
* [ ] Delete Job
* [ ] Publish Job
* [ ] Close Job
* [ ] Get Job Detail

### Frontend

* [ ] Job Form
* [ ] Job Detail
* [ ] Employer Job List

### Kết quả

```text
Employer đăng tuyển được
```

---

# SPRINT 5

## Job Search

### Backend

* [ ] Search Jobs
* [ ] Pagination
* [ ] Sort Jobs
* [ ] Filter By Location
* [ ] Filter By Skill
* [ ] Filter By Salary
* [ ] Filter By ExperienceYear

### Frontend

* [ ] Job List Page
* [ ] Search Box
* [ ] Filter Panel
* [ ] Pagination Component

### Kết quả

```text
Candidate tìm việc được
```

---

# SPRINT 6

## Application Module

### Database

* [ ] Application Entity

### Migration

* [ ] Add-Migration AddApplication
* [ ] Update-Database

### Backend

* [ ] Apply Job
* [ ] Get My Applications
* [ ] Get Applicants By Job
* [ ] Update Application Status

### Frontend

* [ ] Apply Modal
* [ ] Application History
* [ ] Applicant Management

### Kết quả

```text
Candidate ứng tuyển được

Employer xử lý hồ sơ được
```

---

# SPRINT 7

## Favorite Jobs

### Database

* [ ] FavoriteJob

### Migration

* [ ] Add-Migration AddFavoriteJob
* [ ] Update-Database

### Backend

* [ ] Add Favorite
* [ ] Remove Favorite
* [ ] Get Favorites

### Frontend

* [ ] Favorite Button
* [ ] Favorite Jobs Page

### Kết quả

```text
Candidate lưu việc làm yêu thích
```

---

# SPRINT 8

## Dashboard

### Backend

#### Candidate Dashboard

* [ ] Total Applications
* [ ] Pending Applications
* [ ] Reviewing Applications
* [ ] Interview Applications
* [ ] Accepted Applications
* [ ] Rejected Applications

#### Employer Dashboard

* [ ] Total Companies
* [ ] Total Jobs
* [ ] Total Applications
* [ ] Total Candidates (distinct)

#### Admin Dashboard

* [ ] Total Users
* [ ] Total Companies
* [ ] Total Jobs
* [ ] Total Applications

### Frontend

* [ ] Candidate Dashboard
* [ ] Employer Dashboard
* [ ] Admin Dashboard

### Kết quả

```text
Dashboard hoạt động
```

---

# SPRINT 9

## Admin Module

### Backend

* [ ] Get Users
* [ ] Get User Detail
* [ ] Lock User
* [ ] Unlock User
* [ ] Get Companies (Admin)
* [ ] Verify Company
* [ ] Disable Company
* [ ] Enable Company
* [ ] Get Jobs (Admin)
* [ ] Hide Job
* [ ] Unhide Job
* [ ] Create Skill
* [ ] Update Skill
* [ ] Delete Skill
* [ ] Get Skills (with search)

### Frontend

* [ ] User Management
* [ ] Company Management (verify, disable, enable)
* [ ] Job Management (hide, unhide)
* [ ] Skill Management Page

### Kết quả

```text
Admin quản trị được hệ thống

Admin quản lý danh mục Skill
```

---

# SPRINT 10

## Notification Module

### Database

* [ ] Notification

### Migration

* [ ] Add-Migration AddNotification
* [ ] Update-Database

### Backend

* [ ] Create Notification (internal — triggered by Apply và Update Status)
* [ ] Get Notifications
* [ ] Mark As Read
* [ ] Mark All As Read

### Frontend

* [ ] Notification Dropdown
* [ ] Notification Page

### Kết quả

```text
Thông báo hoạt động
```

---

# SPRINT 11

## Audit Log

### Database

* [ ] AuditLog

### Migration

* [ ] Add-Migration AddAuditLog
* [ ] Update-Database

### Backend

* [ ] AuditLog Service
* [ ] Log Actions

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

* [ ] Get Audit Logs API (Admin, filter by userId / action / date range)

### Frontend

* [ ] Audit Log Page (Admin)

### Kết quả

```text
Theo dõi lịch sử hệ thống
```

---

# SPRINT 12

## Final Release

### Backend

* [ ] Review Business Rules
* [ ] Review Validation
* [ ] Review Authorization
* [ ] Optimize Queries

### Frontend

* [ ] Responsive UI
* [ ] UX Improvements
* [ ] Loading States
* [ ] Error Handling

### Testing

* [ ] Authentication (Register, Login, Change Password, Refresh, Logout)
* [ ] Job Flow (Create, Publish, Close, Search)
* [ ] Application Flow (Apply, Update Status, Notifications)
* [ ] Admin Flow (Lock/Unlock User, Verify/Disable Company, Hide/Unhide Job, Skill CRUD)
* [ ] Audit Log

### Documentation

* [ ] Update Database Design
* [ ] Update API Specification
* [ ] Update README

### Release

```text
Version 1.0
```

---

# MVP COMPLETION

Hoàn thành sau Sprint 10:

```text
Authentication (bao gồm Change Password)

Profile (bao gồm CV Management đầy đủ)

Company

Job

Search

Application

Favorite

Dashboard

Notification

Admin (bao gồm Skill Management)
```

---

# VERSION 2.0

Các tính năng nâng cao:

* SignalR Realtime Notification
* Email Verification
* Forgot Password
* Redis Cache
* Elasticsearch
* Interview Scheduling
* AI Resume Matching
* Recommendation System