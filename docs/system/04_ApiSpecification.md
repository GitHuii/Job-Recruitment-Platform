# 04_ApiSpecification.md

# API SPECIFICATION

Base URL

```text
/api
```

Response chuẩn cho toàn bộ hệ thống.

```json
{
  "success": true,
  "message": "Success",
  "data": {}
}
```

Response lỗi.

```json
{
  "success": false,
  "message": "Validation Error",
  "errors": []
}
```

---

# 1. AUTH MODULE

Route

```text
/api/auth
```

---

## Register

### POST `/api/auth/register`

**Rate Limit:** 3 lần / phút / IP

### Request

```json
{
  "email": "candidate@gmail.com",
  "password": "Password123",
  "confirmPassword": "Password123",
  "fullName": "Nguyen Van A",
  "role": "Candidate"
}
```

### Response 201

```json
{
  "success": true,
  "message": "Đăng ký thành công"
}
```

---

## Login

### POST `/api/auth/login`

**Rate Limit:** 5 lần / phút / IP

### Request

```json
{
  "email": "candidate@gmail.com",
  "password": "Password123"
}
```

### Response 200

```json
{
  "accessToken": "...",
  "refreshToken": "...",
  "expiresIn": 900
}
```

---

## Refresh Token

### POST `/api/auth/refresh-token`

### Request

```json
{
  "refreshToken": "..."
}
```

### Response 200

```json
{
  "accessToken": "...",
  "refreshToken": "...",
  "expiresIn": 900
}
```

---

## Logout

### POST `/api/auth/logout`

**Authorization Required**

Revoke Refresh Token hiện tại của user.

---

## Change Password

### PUT `/api/auth/change-password`

**Authorization Required**

### Request

```json
{
  "currentPassword": "OldPass123",
  "newPassword": "NewPass456",
  "confirmNewPassword": "NewPass456"
}
```

### Response 200

```json
{
  "success": true,
  "message": "Đổi mật khẩu thành công"
}
```

Sau khi đổi mật khẩu thành công, toàn bộ Refresh Token của User bị revoke.

---

# 2. PROFILE MODULE

Route

```text
/api/profile
```

---

## Get Profile

### GET `/api/profile`

**Authorization Required**

### Response 200

```json
{
  "success": true,
  "data": {
    "userId": "...",
    "fullName": "Nguyen Van A",
    "email": "candidate@gmail.com",
    "phoneNumber": "0123456789",
    "avatarUrl": "...",
    "summary": "...",
    "education": "...",
    "experience": "...",
    "experienceYear": 2,
    "expectedSalary": 20000000,
    "address": "Ha Noi",
    "skills": [
      { "id": 1, "name": "C#" },
      { "id": 2, "name": "ASP.NET Core" }
    ],
    "cvs": [
      {
        "id": "...",
        "fileName": "CV_NguyenVanA.pdf",
        "fileUrl": "...",
        "fileSize": 204800,
        "isDefault": true,
        "createdAt": "2025-01-01T00:00:00Z"
      }
    ]
  }
}
```

---

## Update Profile

### PUT `/api/profile`

**Authorization Required**

### Request

```json
{
  "fullName": "Nguyen Van A",
  "phoneNumber": "0123456789",
  "summary": "...",
  "education": "...",
  "experience": "...",
  "experienceYear": 2,
  "expectedSalary": 20000000,
  "address": "Ha Noi"
}
```

---

## Upload Avatar

### POST `/api/profile/avatar`

**Authorization Required**

Content-Type: `multipart/form-data`

Validation: jpg, jpeg, png | tối đa 5MB | kiểm tra MIME type thực tế.

---

## Upload CV

### POST `/api/profile/cv`

**Authorization Required**

Content-Type: `multipart/form-data`

Validation: pdf, doc, docx | tối đa 10MB | kiểm tra MIME type thực tế.

---

## Get CVs

### GET `/api/profile/cvs`

**Authorization Required**

### Response 200

```json
{
  "success": true,
  "data": [
    {
      "id": "...",
      "fileName": "CV_NguyenVanA.pdf",
      "fileUrl": "...",
      "fileSize": 204800,
      "isDefault": true,
      "createdAt": "2025-01-01T00:00:00Z"
    }
  ]
}
```

---

## Set Default CV

### PUT `/api/profile/cv/{id}/set-default`

**Authorization Required**

Candidate chỉ được set default CV của chính mình.

---

## Delete CV

### DELETE `/api/profile/cv/{id}`

**Authorization Required**

Candidate chỉ được xóa CV của chính mình.

Không cho phép xóa CV đang được dùng trong Application chưa kết thúc (Status: Pending, Reviewing, Interview).

---

## Add Skill

### POST `/api/profile/skills`

**Authorization Required**

### Request

```json
{
  "skillId": 1
}
```

---

## Remove Skill

### DELETE `/api/profile/skills/{skillId}`

**Authorization Required**

---

# 3. SKILL MODULE

Route

```text
/api/skills
```

---

## Get Skills

### GET `/api/skills`

Public endpoint.

### Query

```text
?keyword=vue
```

### Response 200

```json
{
  "success": true,
  "data": [
    { "id": 1, "name": "C#" },
    { "id": 2, "name": "ASP.NET Core" }
  ]
}
```

---

## Get Skill By Id

### GET `/api/skills/{id}`

Public endpoint.

### Response 200

```json
{
  "success": true,
  "data": {
    "id": 1,
    "name": "C#"
  }
}
```

---

## Create Skill

### POST `/api/skills`

**Admin Only**

### Request

```json
{
  "name": "ASP.NET Core"
}
```

---

## Update Skill

### PUT `/api/skills/{id}`

**Admin Only**

### Request

```json
{
  "name": "ASP.NET Core 9"
}
```

---

## Delete Skill

### DELETE `/api/skills/{id}`

**Admin Only**

Không cho phép xóa Skill đang được sử dụng bởi Job hoặc Candidate.

---

# 4. COMPANY MODULE

Route

```text
/api/companies
```

---

## Create Company

### POST `/api/companies`

**Employer Only**

### Request

```json
{
  "name": "ABC Software",
  "description": "...",
  "website": "https://abc.com",
  "address": "Ha Noi",
  "employeeCount": 50
}
```

---

## Get My Companies

### GET `/api/companies/mine`

**Employer Only**

Trả về danh sách công ty mà Employer hiện tại sở hữu.

---

## Get Companies (Public)

### GET `/api/companies`

### Query

```text
?page=1&pageSize=20&keyword=abc
```

---

## Get Company Detail

### GET `/api/companies/{id}`

Public endpoint.

### Response 200

```json
{
  "success": true,
  "data": {
    "id": "...",
    "name": "ABC Software",
    "logoUrl": "...",
    "website": "https://abc.com",
    "address": "Ha Noi",
    "description": "...",
    "employeeCount": 50,
    "isVerified": true,
    "isDisabled": false,
    "createdAt": "2025-01-01T00:00:00Z"
  }
}
```

---

## Update Company

### PUT `/api/companies/{id}`

**Employer Only** (chỉ owner)

---

## Delete Company

### DELETE `/api/companies/{id}`

**Employer Only** (chỉ owner)

Soft delete. Không cho phép xóa nếu Company còn Job đang Published.

---

## Upload Company Logo

### POST `/api/companies/{id}/logo`

**Employer Only** (chỉ owner)

Content-Type: `multipart/form-data`

Validation: jpg, jpeg, png | tối đa 5MB | kiểm tra MIME type thực tế.

---

# 5. JOB MODULE

Route

```text
/api/jobs
```

---

## Create Job

### POST `/api/jobs`

**Employer Only**

### Request

```json
{
  "companyId": "...",
  "title": "Backend Developer",
  "description": "...",
  "requirement": "...",
  "benefit": "...",
  "salaryMin": 15000000,
  "salaryMax": 25000000,
  "location": "Ha Noi",
  "experienceYear": 2,
  "quantity": 3,
  "expiredDate": "2026-12-31",
  "skillIds": [1, 2, 3]
}
```

---

## Update Job

### PUT `/api/jobs/{id}`

**Employer Only** (chỉ owner)

---

## Delete Job

### DELETE `/api/jobs/{id}`

**Employer Only** (chỉ owner)

Soft delete. Không cho phép xóa Job đã có Application.

---

## Get Job Detail

### GET `/api/jobs/{id}`

**ViewCount**: tăng 1 mỗi khi endpoint này được gọi, bất kể người dùng đã đăng nhập hay chưa.

### Response 200

```json
{
  "success": true,
  "data": {
    "id": "...",
    "title": "Backend Developer",
    "description": "...",
    "requirement": "...",
    "benefit": "...",
    "salaryMin": 15000000,
    "salaryMax": 25000000,
    "location": "Ha Noi",
    "experienceYear": 2,
    "quantity": 3,
    "expiredDate": "2026-12-31T00:00:00Z",
    "viewCount": 42,
    "status": 1,
    "isHidden": false,
    "skills": [
      { "id": 1, "name": "C#" }
    ],
    "company": {
      "id": "...",
      "name": "ABC Software",
      "logoUrl": "...",
      "isVerified": true
    },
    "createdAt": "2025-01-01T00:00:00Z"
  }
}
```

---

## Search Jobs

### GET `/api/jobs`

### Query Parameters

```text
page            int       default: 1
pageSize        int       default: 20
keyword         string    tìm trong Title, Description
location        string
skillId         int
salaryMin       decimal
salaryMax       decimal
experienceYear  int
sort            string    newest|salary_desc|salary_asc|most_viewed
```

Chỉ trả về Job có Status = Published, IsHidden = false, ExpiredDate > now.

---

## Publish Job

### PUT `/api/jobs/{id}/publish`

**Employer Only** (chỉ owner)

Chuyển Status từ Draft sang Published.

---

## Close Job

### PUT `/api/jobs/{id}/close`

**Employer Only** (chỉ owner)

Chuyển Status sang Closed. Không nhận hồ sơ mới.

---

# 6. APPLICATION MODULE

Route

```text
/api/applications
```

---

## Apply Job

### POST `/api/applications`

**Candidate Only**

### Request

```json
{
  "jobId": "...",
  "cvId": "...",
  "coverLetter": "..."
}
```

---

## Get My Applications

### GET `/api/applications/my`

**Candidate Only**

### Query

```text
?page=1&pageSize=20&status=Pending
```

---

## Get Applicants By Job

### GET `/api/applications/job/{jobId}`

**Employer Only** (chỉ owner của Job)

---

## Update Application Status

### PUT `/api/applications/{id}/status`

**Employer Only** (chỉ owner của Job tương ứng)

### Request

```json
{
  "status": "Interview"
}
```

Các chuyển đổi hợp lệ:

```text
Pending → Reviewing
Reviewing → Interview
Reviewing → Rejected
Interview → Accepted
Interview → Rejected
```

---

# 7. FAVORITE JOB MODULE

Route

```text
/api/favorites
```

---

## Add Favorite

### POST `/api/favorites/{jobId}`

**Candidate Only**

---

## Remove Favorite

### DELETE `/api/favorites/{jobId}`

**Candidate Only**

---

## Get Favorites

### GET `/api/favorites`

**Candidate Only**

### Query

```text
?page=1&pageSize=20
```

---

# 8. NOTIFICATION MODULE

Route

```text
/api/notifications
```

---

## Get Notifications

### GET `/api/notifications`

**Authorization Required**

### Query

```text
?page=1&pageSize=20&isRead=false
```

---

## Mark As Read

### PUT `/api/notifications/{id}/read`

**Authorization Required**

---

## Mark All As Read

### PUT `/api/notifications/read-all`

**Authorization Required**

---

# 9. DASHBOARD MODULE

Route

```text
/api/dashboard
```

---

## Candidate Dashboard

### GET `/api/dashboard/candidate`

**Candidate Only**

### Response 200

```json
{
  "success": true,
  "data": {
    "totalApplications": 0,
    "pendingApplications": 0,
    "reviewingApplications": 0,
    "interviewApplications": 0,
    "acceptedApplications": 0,
    "rejectedApplications": 0
  }
}
```

---

## Employer Dashboard

### GET `/api/dashboard/employer`

**Employer Only**

### Response 200

```json
{
  "success": true,
  "data": {
    "totalCompanies": 0,
    "totalJobs": 0,
    "totalApplications": 0,
    "totalCandidates": 0
  }
}
```

`totalCandidates` = số Candidate phân biệt đã apply vào Job thuộc Company của Employer.

---

## Admin Dashboard

### GET `/api/dashboard/admin`

**Admin Only**

### Response 200

```json
{
  "success": true,
  "data": {
    "totalUsers": 0,
    "totalCompanies": 0,
    "totalJobs": 0,
    "totalApplications": 0
  }
}
```

---

# 10. ADMIN MODULE

Route

```text
/api/admin
```

**Admin Only** cho toàn bộ module.

---

## Get Users

### GET `/api/admin/users`

### Query

```text
?page=1&pageSize=20&keyword=nguyen&role=Candidate&isActive=true
```

---

## Get User Detail

### GET `/api/admin/users/{id}`

### Response 200

```json
{
  "success": true,
  "data": {
    "id": "...",
    "email": "user@gmail.com",
    "fullName": "Nguyen Van A",
    "phoneNumber": "0123456789",
    "avatarUrl": "...",
    "role": "Candidate",
    "isActive": true,
    "createdAt": "2025-01-01T00:00:00Z"
  }
}
```

---

## Lock User

### PUT `/api/admin/users/{id}/lock`

Đặt `IsActive = false` và revoke toàn bộ Refresh Token của User.

---

## Unlock User

### PUT `/api/admin/users/{id}/unlock`

Đặt `IsActive = true`.

---

## Get Companies (Admin)

### GET `/api/admin/companies`

### Query

```text
?page=1&pageSize=20&keyword=abc&isVerified=true&isDisabled=false
```

---

## Verify Company

### PUT `/api/admin/companies/{id}/verify`

Đặt `IsVerified = true`.

---

## Disable Company

### PUT `/api/admin/companies/{id}/disable`

Đặt `IsDisabled = true`. Company bị disabled không thể đăng tuyển mới.

---

## Enable Company

### PUT `/api/admin/companies/{id}/enable`

Đặt `IsDisabled = false`. Khôi phục khả năng đăng tuyển của Company.

---

## Get Jobs (Admin)

### GET `/api/admin/jobs`

### Query

```text
?page=1&pageSize=20&keyword=developer&isHidden=false
```

---

## Hide Job

### PUT `/api/admin/jobs/{id}/hide`

Đặt `IsHidden = true`. Job không xuất hiện trên Search.

---

## Unhide Job

### PUT `/api/admin/jobs/{id}/unhide`

Đặt `IsHidden = false`. Job xuất hiện lại trên kết quả tìm kiếm.

---

# 11. AUDIT LOG MODULE

Route

```text
/api/admin/audit-logs
```

**Admin Only**

---

## Get Audit Logs

### GET `/api/admin/audit-logs`

### Query

```text
?page=1&pageSize=20&userId=...&action=LOGIN&fromDate=2025-01-01&toDate=2025-12-31
```

### Response 200

```json
{
  "success": true,
  "data": {
    "items": [
      {
        "id": "...",
        "userId": "...",
        "userEmail": "admin@system.local",
        "action": "LOGIN",
        "description": "User admin@system.local logged in",
        "ipAddress": "127.0.0.1",
        "createdAt": "2025-01-01T00:00:00Z"
      }
    ],
    "page": 1,
    "pageSize": 20,
    "totalItems": 100,
    "totalPages": 5
  }
}
```

---

# PAGINATION STANDARD

Tất cả API danh sách sử dụng format:

```json
{
  "items": [],
  "page": 1,
  "pageSize": 20,
  "totalItems": 100,
  "totalPages": 5
}
```

---

# HTTP STATUS CODE STANDARD

```text
200 OK
201 Created
400 Bad Request
401 Unauthorized
403 Forbidden
404 Not Found
409 Conflict
422 Unprocessable Entity (Validation Error)
429 Too Many Requests (Rate Limit)
500 Internal Server Error
```

---

# API VERSION

```text
v1
```

Tất cả endpoint hiện tại thuộc Version 1 của hệ thống.