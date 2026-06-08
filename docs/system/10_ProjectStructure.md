# 10_ProjectStructure.md

# PROJECT STRUCTURE

## Overview

Project bao gồm:

```text
Frontend
Backend
Database
Documents
```

Cấu trúc:

```text
JobRecruitmentPlatform
│
├── docs
│
├── backend
│
└── frontend
```

---

# 1. DOCUMENTS

```text
docs
│
├── 01_SystemOverview.md
├── 02_BusinessRules.md
├── 03_DatabaseDesign.md
├── 04_ApiSpecification.md
├── 05_BackendArchitecture.md
├── 06_FrontendArchitecture.md
├── 07_UserStories.md
├── 08_Task.md
├── 09_CodingStandards.md
├── 10_ProjectStructure.md
└── README.md
```

---

# 2. BACKEND STRUCTURE

Project:

```text
backend
│
└── JobRecruitment.API
```

---

## Backend Root

```text
JobRecruitment.API
│
├── Controllers
├── Services
├── Repositories
├── Entities
├── DTOs
├── Data
├── Configurations
├── Validators
├── Mappings
├── Middlewares
├── Helpers
├── Constants
├── Exceptions
├── Extensions
├── wwwroot
├── appsettings.json
└── Program.cs
```

---

# 3. CONTROLLERS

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

# 4. ENTITIES

```text
Entities
│
├── BaseEntity.cs
│
├── Role.cs
├── User.cs
├── RefreshToken.cs
│
├── CandidateProfile.cs
├── Skill.cs
├── CandidateSkill.cs
├── CV.cs
│
├── Company.cs
│
├── Job.cs
├── JobSkill.cs
│
├── Application.cs
│
├── FavoriteJob.cs
│
├── Notification.cs
│
└── AuditLog.cs
```

---

# 5. DATA

```text
Data
│
├── ApplicationDbContext.cs
│
├── Seeders
│   │
│   ├── RoleSeeder.cs
│   ├── SkillSeeder.cs
│   └── AdminSeeder.cs
│
└── Configurations
```

---

# 6. DTO STRUCTURE

```text
DTOs
│
├── Auth
├── User
├── Profile
├── Skill
├── Company
├── Job
├── Application
├── Dashboard
└── Notification
```

---

## Auth DTOs

```text
Auth
│
├── LoginRequest.cs
├── RegisterRequest.cs
├── RefreshTokenRequest.cs
├── ChangePasswordRequest.cs
└── LoginResponse.cs
```

---

## Profile DTOs

```text
Profile
│
├── UpdateProfileRequest.cs
├── ProfileResponse.cs
├── CvResponse.cs
└── AddSkillRequest.cs
```

---

## Skill DTOs

```text
Skill
│
├── CreateSkillRequest.cs
├── UpdateSkillRequest.cs
└── SkillResponse.cs
```

---

## Job DTOs

```text
Job
│
├── CreateJobRequest.cs
├── UpdateJobRequest.cs
├── JobResponse.cs
├── JobDetailResponse.cs
└── JobSearchRequest.cs
```

---

# 7. REPOSITORIES

```text
Repositories
│
├── Interfaces
│
└── Implementations
```

---

## Interfaces

```text
Interfaces
│
├── IUserRepository.cs
├── ISkillRepository.cs
├── ICompanyRepository.cs
├── IJobRepository.cs
├── IApplicationRepository.cs
├── INotificationRepository.cs
└── IAuditLogRepository.cs
```

---

## Implementations

```text
Implementations
│
├── UserRepository.cs
├── SkillRepository.cs
├── CompanyRepository.cs
├── JobRepository.cs
├── ApplicationRepository.cs
├── NotificationRepository.cs
└── AuditLogRepository.cs
```

---

# 8. SERVICES

```text
Services
│
├── Interfaces
│
└── Implementations
```

---

## Interfaces

```text
Interfaces
│
├── IAuthService.cs
├── IProfileService.cs
├── ISkillService.cs
├── ICompanyService.cs
├── IJobService.cs
├── IApplicationService.cs
├── IFavoriteService.cs
├── INotificationService.cs
├── IDashboardService.cs
├── IAdminService.cs
├── IAuditLogService.cs
└── ICurrentUserService.cs
```

---

## Implementations

```text
Implementations
│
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

# 9. VALIDATORS

```text
Validators
│
├── Auth
├── Profile
├── Skill
├── Company
├── Job
└── Application
```

---

Ví dụ:

```text
Auth
│
├── LoginRequestValidator.cs
├── RegisterRequestValidator.cs
└── ChangePasswordRequestValidator.cs

Skill
│
├── CreateSkillRequestValidator.cs
└── UpdateSkillRequestValidator.cs

Job
│
├── CreateJobRequestValidator.cs
└── UpdateJobRequestValidator.cs
```

---

# 10. AUTOMAPPER

```text
Mappings
│
└── MappingProfile.cs
```

---

# 11. EXCEPTIONS

```text
Exceptions
│
├── BusinessException.cs
├── NotFoundException.cs
├── ForbiddenException.cs
└── ValidationException.cs
```

---

# 12. MIDDLEWARES

```text
Middlewares
│
└── ExceptionMiddleware.cs
```

---

# 13. EXTENSIONS

```text
Extensions
│
├── ServiceCollectionExtensions.cs
├── JwtExtensions.cs
└── SwaggerExtensions.cs
```

---

# 14. CONSTANTS

```text
Constants
│
├── AuditActions.cs
├── FileSettings.cs
└── Roles.cs
```

---

# 15. FILE STORAGE

Upload:

```text
wwwroot
│
├── avatars
│
├── cvs
│
└── company-logos
```

---

# 16. FRONTEND STRUCTURE

```text
frontend
│
└── job-recruitment-client
```

---

## Frontend Root

```text
src
│
├── api
├── assets
├── components
├── composables
├── constants
├── layouts
├── modules
├── router
├── stores
├── types
├── utils
├── views
├── App.vue
└── main.ts
```

---

# 17. MODULES

```text
modules
│
├── auth
├── profile
├── company
├── job
├── application
├── favorite
├── notification
└── admin
```

---

# 18. AUTH MODULE

```text
auth
│
├── api
│   └── authApi.ts
│
├── pages
│   ├── LoginPage.vue
│   ├── RegisterPage.vue
│   └── ChangePasswordPage.vue
│
├── composables
│   └── useAuth.ts
│
└── types
    └── Auth.ts
```

---

# 19. JOB MODULE

```text
job
│
├── api
├── pages
├── components
├── composables
└── types
```

---

## Pages

```text
pages
│
├── JobListPage.vue
├── JobDetailPage.vue
├── JobCreatePage.vue
└── JobEditPage.vue
```

---

## Components

```text
components
│
├── JobCard.vue
├── JobFilter.vue
├── JobForm.vue
└── JobSkillSelector.vue
```

---

# 20. SHARED COMPONENTS

```text
components
│
└── common
    │
    ├── BaseButton.vue
    ├── BaseInput.vue
    ├── BaseModal.vue
    ├── BaseTable.vue
    ├── BasePagination.vue
    ├── BaseSelect.vue
    └── BaseLoading.vue
```

---

# 21. STORES

```text
stores
│
├── authStore.ts
├── profileStore.ts
└── notificationStore.ts
```

---

# 22. ROUTER

```text
router
│
├── index.ts
├── admin.routes.ts
├── employer.routes.ts
└── candidate.routes.ts
```

---

# 23. AI AGENT RULES

Khi tạo file mới:

1. Tuân thủ đúng cấu trúc thư mục.
2. Không tạo thư mục ngoài đặc tả.
3. Không duplicate DTO.
4. Không duplicate Service.
5. Không duplicate Repository.
6. Không trả Entity trực tiếp qua API.
7. Mọi API phải có Request DTO và Response DTO.
8. Mọi query database phải đi qua Repository.
9. Mọi Business Logic phải nằm trong Service.
10. Mọi validation phải dùng FluentValidation.
11. SkillController, ISkillService/SkillService, ISkillRepository/SkillRepository phải được tạo cùng lúc — không bỏ sót Skill module.