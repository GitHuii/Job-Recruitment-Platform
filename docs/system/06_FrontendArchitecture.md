# 06_FrontendArchitecture.md

## 1. Mục tiêu

Frontend được xây dựng bằng:

- Vue 3
- Composition API
- Vue Router
- Pinia
- Axios
- Tailwind CSS

Kiến trúc:

```text
Feature-Based Architecture
```

Mục tiêu:

- Dễ mở rộng
- Dễ bảo trì
- Đồng bộ với Backend
- AI Agent dễ hiểu và sinh code

---

## 2. Kiến trúc tổng thể

```text
View
 ↓
Composable
 ↓
API Service
 ↓
Axios Client
 ↓
ASP.NET Core API
```

Ví dụ:

```text
JobListPage.vue
      ↓
useJob.ts
      ↓
jobApi.ts
      ↓
axiosClient.ts
      ↓
/api/jobs
```

---

## 3. Cấu trúc thư mục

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

## 4. Modules Structure

Mỗi nghiệp vụ được tách riêng.

```text
modules
│
├── auth
├── profile
├── skill
├── company
├── job
├── application
├── favorite
├── notification
└── admin
```

Ví dụ module Job:

```text
job
│
├── api
├── components
├── pages
├── types
└── composables
```

---

## 5. API Layer

Thư mục:

```text
src/api
```

Danh sách file:

```text
axiosClient.ts
authApi.ts
profileApi.ts
skillApi.ts
jobApi.ts
companyApi.ts
applicationApi.ts
favoriteApi.ts
notificationApi.ts
dashboardApi.ts
adminApi.ts
```

---

### axiosClient.ts

Cấu hình chung:

```text
BaseURL
JWT Token (từ memory store)
Refresh Token
Interceptors (Request + Response)
Refresh Token Queue (tránh race condition)
```

---

## 6. Token Storage Strategy

### Nguyên tắc bảo mật

**Access Token**: Lưu trong Pinia store (in-memory). Không lưu trong `localStorage` hay `sessionStorage` để tránh XSS.

**Refresh Token**: Lưu trong `localStorage` với lưu ý XSS mitigation. Trong môi trường production nên dùng `httpOnly cookie` nếu backend hỗ trợ.

```typescript
// authStore.ts
const accessToken = ref<string | null>(null)  // in-memory only

// localStorage chỉ dùng cho refreshToken
localStorage.setItem('refreshToken', token)
```

### Khi reload trang

Vì Access Token lưu in-memory, khi reload sẽ mất. Flow:

```text
App mount
  ↓
Đọc refreshToken từ localStorage
  ↓
Gọi POST /api/auth/refresh-token
  ↓
Nhận Access Token mới → lưu vào store
  ↓
Load user info
```

---

## 7. Refresh Token Queue (Chống Race Condition)

Khi nhiều request đồng thời nhận 401, chỉ gọi refresh-token **một lần** duy nhất.

```typescript
// axiosClient.ts
let isRefreshing = false
let failedQueue: Array<{
  resolve: (token: string) => void
  reject: (err: unknown) => void
}> = []

function processQueue(error: unknown, token: string | null) {
  failedQueue.forEach(p => {
    if (error) p.reject(error)
    else p.resolve(token!)
  })
  failedQueue = []
}

axiosClient.interceptors.response.use(
  response => response,
  async error => {
    const originalRequest = error.config

    if (error.response?.status === 401 && !originalRequest._retry) {
      if (isRefreshing) {
        return new Promise((resolve, reject) => {
          failedQueue.push({ resolve, reject })
        }).then(token => {
          originalRequest.headers['Authorization'] = `Bearer ${token}`
          return axiosClient(originalRequest)
        })
      }

      originalRequest._retry = true
      isRefreshing = true

      try {
        const newToken = await refreshAccessToken()
        processQueue(null, newToken)
        originalRequest.headers['Authorization'] = `Bearer ${newToken}`
        return axiosClient(originalRequest)
      } catch (err) {
        processQueue(err, null)
        authStore.logout()
        router.push('/login')
        return Promise.reject(err)
      } finally {
        isRefreshing = false
      }
    }

    return Promise.reject(error)
  }
)
```

---

## 8. Type Definitions

Thư mục:

```text
src/types
```

Danh sách file:

```text
ApiResponse.ts
Pagination.ts
User.ts
Job.ts
Company.ts
Application.ts
Skill.ts
Notification.ts
AuditLog.ts
Dashboard.ts
```

Ví dụ:

```typescript
export interface Job {
  id: string
  title: string
  location: string
  salaryMin?: number
  salaryMax?: number
  status: JobStatus
  isHidden: boolean
  expiredDate: string
}

export enum JobStatus {
  Draft = 0,
  Published = 1,
  Closed = 2
}

export enum ApplicationStatus {
  Pending = 0,
  Reviewing = 1,
  Interview = 2,
  Accepted = 3,
  Rejected = 4
}
```

---

## 9. State Management

Sử dụng Pinia.

### authStore

Quản lý:

```text
User info
Access Token (in-memory)
Refresh Token (sync với localStorage)
isAuthenticated
```

### profileStore

Quản lý:

```text
CandidateProfile
CV list
Skills
```

### notificationStore

Quản lý:

```text
Notifications
Unread Count
```

Không đưa toàn bộ dữ liệu hệ thống vào Pinia.

Chỉ lưu:

```text
Authentication state
Global shared data (notifications, unread count)
```

---

## 10. Routing

Thư mục:

```text
router
│
├── index.ts
├── candidate.routes.ts
├── employer.routes.ts
└── admin.routes.ts
```

### Candidate Routes

```text
/                      → JobListPage (public)
/jobs/:id              → JobDetailPage (public)
/login                 → LoginPage
/register              → RegisterPage
/profile               → ProfilePage (auth)
/profile/cv            → CvManagementPage (auth)
/applications          → MyApplicationsPage (auth)
/favorites             → FavoriteJobsPage (auth)
/dashboard/candidate   → CandidateDashboardPage (auth)
/notifications         → NotificationPage (auth)
```

### Employer Routes

```text
/dashboard/employer    → EmployerDashboardPage (auth)
/companies             → MyCompaniesPage (auth)
/companies/create      → CompanyCreatePage (auth)
/companies/:id/edit    → CompanyEditPage (auth)
/jobs/create           → JobCreatePage (auth)
/jobs/:id/edit         → JobEditPage (auth)
/jobs/:id/applicants   → ApplicantListPage (auth)
```

### Admin Routes

```text
/admin/dashboard       → AdminDashboardPage (auth)
/admin/users           → UserManagementPage (auth)
/admin/companies       → CompanyManagementPage (auth)
/admin/jobs            → JobManagementPage (auth)
/admin/skills          → SkillManagementPage (auth)
/admin/audit-logs      → AuditLogPage (auth)
```

---

## 11. Route Guards

Kiểm tra:

```text
Authentication (requiresAuth)
Authorization (roles)
```

Ví dụ meta:

```typescript
{
  path: '/admin',
  meta: {
    requiresAuth: true,
    roles: ['Admin']
  }
}

{
  path: '/dashboard/employer',
  meta: {
    requiresAuth: true,
    roles: ['Employer']
  }
}
```

Guard trong `router/index.ts`:

```typescript
router.beforeEach((to, from, next) => {
  const auth = useAuthStore()

  if (to.meta.requiresAuth && !auth.isAuthenticated) {
    return next('/login')
  }

  if (to.meta.roles && !to.meta.roles.includes(auth.role)) {
    return next('/403')
  }

  next()
})
```

---

## 12. Layout System

### PublicLayout

```text
Header (navigation, login/register)
Job Search
Home
Job Detail
Company Detail
```

### CandidateLayout

```text
Profile
Applications
Favorites
Notifications
Dashboard
```

### EmployerLayout

```text
Company Management
Job Management
Applicant Management
Dashboard
```

### AdminLayout

```text
Dashboard
User Management
Company Management
Job Management
Skill Management
Audit Logs
```

---

## 13. Reusable Components

Thư mục:

```text
components/common
```

Danh sách:

```text
BaseButton.vue
BaseInput.vue
BaseSelect.vue
BaseModal.vue
BasePagination.vue
BaseTable.vue
BaseLoading.vue
BaseAlert.vue
BaseBadge.vue
BaseToast.vue
```

---

## 14. Business Components

```text
JobCard.vue
CompanyCard.vue
ApplicationCard.vue
NotificationItem.vue
SkillTag.vue
CvItem.vue
```

---

## 15. Composables

Thư mục:

```text
composables
```

Shared:

```text
useAuth.ts
usePagination.ts
useDebounce.ts
useConfirm.ts
useToast.ts
useFileUpload.ts
```

Module-specific:

```text
useJobSearch.ts
useApplyJob.ts
useCompany.ts
useMyCompanies.ts
useCvManagement.ts
useApplicationStatus.ts
useSkills.ts
useAuditLogs.ts
```

---

## 16. Authentication Flow

### Login

```text
Login
 ↓
POST /api/auth/login
 ↓
Lưu AccessToken vào authStore (in-memory)
 ↓
Lưu RefreshToken vào localStorage
 ↓
Load User Info
 ↓
Redirect theo Role (Dashboard)
```

### Refresh Token

```text
401 Response
 ↓
Kiểm tra isRefreshing flag
 ↓
Nếu đang refresh → queue request
 ↓
Nếu chưa → gọi POST /api/auth/refresh-token
 ↓
Nhận Access Token mới → cập nhật store
 ↓
Xử lý queue (retry tất cả request đang chờ)
```

### Logout

```text
POST /api/auth/logout (revoke refresh token)
 ↓
Xóa accessToken khỏi store
 ↓
Xóa refreshToken khỏi localStorage
 ↓
Redirect /login
```

---

## 17. Skill Module

Thư mục:

```text
modules/skill
│
├── api
│   └── skillApi.ts
│
├── pages
│   └── SkillManagementPage.vue    (Admin only)
│
├── composables
│   └── useSkills.ts
│
└── types
    └── Skill.ts
```

### skillApi.ts

```typescript
export const skillApi = {
  getAll: (keyword?: string) =>
    axiosClient.get('/api/skills', { params: { keyword } }),

  create: (data: CreateSkillRequest) =>
    axiosClient.post('/api/skills', data),

  update: (id: number, data: UpdateSkillRequest) =>
    axiosClient.put(`/api/skills/${id}`, data),

  delete: (id: number) =>
    axiosClient.delete(`/api/skills/${id}`),
}
```

---

## 18. File Upload

Áp dụng:

```text
Avatar (profile)
CV (profile)
Company Logo
```

Content-Type: `multipart/form-data`

Composable `useFileUpload.ts`:

```typescript
export function useFileUpload() {
  const upload = async (
    file: File,
    endpoint: string,
    fieldName = 'file'
  ) => {
    const formData = new FormData()
    formData.append(fieldName, file)
    return axiosClient.post(endpoint, formData)
  }

  return { upload }
}
```

Không lưu file blob trong Pinia. Chỉ lưu URL sau khi upload thành công.

---

## 19. Search & Filter

Module Job Search hỗ trợ:

```text
Keyword
Location
Skill
Salary (min/max)
Experience
Sort (newest | salary_desc | salary_asc | most_viewed)
```

URL format:

```text
/jobs?keyword=vue&location=hanoi&skillId=1&salaryMin=10000000&sort=newest
```

Dùng Vue Router để sync filter với URL — hỗ trợ bookmark và share.

---

## 20. Pagination

Chuẩn toàn hệ thống:

```typescript
interface PaginationResponse<T> {
  items: T[]
  page: number
  pageSize: number
  totalItems: number
  totalPages: number
}
```

Component dùng chung: `BasePagination.vue`

---

## 21. Error Handling

Không xử lý lỗi trong từng component. Tập trung trong Axios Interceptor.

```text
401 → Refresh token → retry hoặc redirect /login
403 → Redirect /403
404 → Hiển thị Not Found
500 → Hiển thị Toast "Lỗi hệ thống"
429 → Hiển thị Toast "Quá nhiều yêu cầu"
```

Hiển thị: Toast Notification (`useToast`).

---

## 22. UI Library Strategy

Sử dụng: Tailwind CSS

Không dùng: Bootstrap

Có thể bổ sung PrimeVue cho:

```text
DataTable
Dialog
Dropdown
DatePicker
```

---

## 23. Coding Conventions

### Component

```text
PascalCase — JobCard.vue, CompanyDetail.vue
```

### Composable

```text
useSomething — useAuth.ts, useJobSearch.ts
```

### API

```text
camelCase — jobApi.ts, authApi.ts
```

### Store

```text
camelCase + Store suffix — authStore.ts, notificationStore.ts
```

---

## 24. Development Workflow

Khi xây dựng một module mới:

```text
1. Đọc ApiSpecification
↓
2. Tạo Type (types/*.ts)
↓
3. Tạo API Service (api/*.ts hoặc module/api/*.ts)
↓
4. Tạo Composable
↓
5. Tạo Page
↓
6. Tạo Components
↓
7. Thêm Route
↓
8. Test API
↓
9. Hoàn thiện UI
```

---

## 25. MVP Frontend Modules

Ưu tiên triển khai theo thứ tự:

```text
1.  Authentication (Login, Register, Change Password)
2.  Job Search
3.  Job Detail
4.  Profile (bao gồm CV Management đầy đủ)
5.  Apply Job
6.  Company Management
7.  Job Management (Employer)
8.  Application Management
9.  Favorite Jobs
10. Dashboard (Candidate, Employer, Admin)
11. Notification
12. Admin (User, Company, Job, Skill)
13. Audit Log (Admin)
```