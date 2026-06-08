# 01_SystemOverview.md

# HỆ THỐNG TUYỂN DỤNG VIỆC LÀM TRỰC TUYẾN

## 1. Giới thiệu dự án

### Tên dự án

Job Recruitment Platform

### Mô tả

Hệ thống tuyển dụng việc làm trực tuyến giúp kết nối giữa ứng viên và nhà tuyển dụng.

Ứng viên có thể:

* Tìm kiếm việc làm
* Quản lý hồ sơ cá nhân
* Upload CV
* Ứng tuyển trực tuyến
* Theo dõi trạng thái ứng tuyển

Nhà tuyển dụng có thể:

* Quản lý công ty
* Đăng tin tuyển dụng
* Tiếp nhận hồ sơ ứng viên
* Quản lý quá trình tuyển dụng

Quản trị viên có thể:

* Quản lý người dùng
* Quản lý công ty
* Quản lý bài tuyển dụng
* Theo dõi hoạt động toàn hệ thống

---

# 2. Mục tiêu dự án

Xây dựng hệ thống tuyển dụng có khả năng:

* Quản lý ứng viên
* Quản lý nhà tuyển dụng
* Quản lý công ty
* Quản lý tin tuyển dụng
* Quản lý hồ sơ ứng tuyển
* Quản lý thông báo

Hệ thống được phát triển nhằm mục đích:

* Phục vụ đồ án tốt nghiệp
* Thực hành phát triển hệ thống Fullstack
* Xây dựng Portfolio xin việc vị trí .NET Fullstack Developer

---

# 3. Công nghệ sử dụng

## Frontend

* Vue 3
* Vue Router
* Pinia
* Axios
* Tailwind CSS

## Backend

* ASP.NET Core Web API (.NET 9)
* Entity Framework Core
* JWT Authentication
* FluentValidation
* AutoMapper
* AspNetCoreRateLimit

## Database

* SQL Server

## Triển khai

* Docker
* IIS hoặc Nginx

---

# 4. Đối tượng sử dụng

Hệ thống có 3 nhóm người dùng chính.

## Candidate (Ứng viên)

Là người tìm kiếm việc làm.

Quyền hạn:

* Quản lý hồ sơ cá nhân
* Upload CV / Xóa CV / Set CV mặc định
* Tìm kiếm việc làm
* Lưu việc làm yêu thích
* Ứng tuyển

---

## Employer (Nhà tuyển dụng)

Là doanh nghiệp hoặc cá nhân tuyển dụng.

Quyền hạn:

* Tạo và quản lý công ty của mình
* Đăng tuyển dụng
* Quản lý ứng viên
* Đánh giá hồ sơ

---

## Admin

Quản trị viên hệ thống.

Quyền hạn:

* Quản lý toàn bộ dữ liệu
* Khóa / mở khóa tài khoản
* Quản lý công ty (duyệt, vô hiệu hóa)
* Quản lý tin tuyển dụng (ẩn vi phạm)
* Quản lý danh mục Skill
* Xem thống kê hệ thống
* Xem Audit Log

---

# 5. Kiến trúc hệ thống

Hệ thống được xây dựng theo mô hình Client - Server.

## Frontend

Vue 3 SPA

Chịu trách nhiệm:

* Hiển thị giao diện
* Gửi yêu cầu API
* Quản lý trạng thái người dùng
* Điều hướng ứng dụng

---

## Backend

ASP.NET Core Web API

Chịu trách nhiệm:

* Xử lý nghiệp vụ
* Xác thực JWT
* Phân quyền
* Rate Limiting
* Truy xuất dữ liệu
* Cung cấp API

---

## Database

SQL Server

Chịu trách nhiệm:

* Lưu trữ dữ liệu
* Đảm bảo tính toàn vẹn dữ liệu

---

# 6. Các phân hệ chính

## 6.1 Xác thực và phân quyền

Các chức năng:

* Đăng ký
* Đăng nhập
* Đăng xuất
* Refresh Token
* Đổi mật khẩu

Bảo mật:

* JWT Authentication (Access Token 15 phút)
* Refresh Token (7 ngày)
* Rate Limiting trên Auth endpoints
* CORS whitelist
* HTTPS redirect
* JWT Secret quản lý qua Environment Variables

Vai trò:

* Candidate
* Employer
* Admin

---

## 6.2 Hồ sơ người dùng

Người dùng có thể:

* Cập nhật thông tin cá nhân
* Thay đổi ảnh đại diện
* Cập nhật kỹ năng
* Cập nhật kinh nghiệm
* Upload CV
* Xóa CV
* Set CV mặc định

---

## 6.3 Quản lý công ty

Employer có thể:

* Tạo công ty
* Chỉnh sửa thông tin công ty
* Upload logo công ty
* Xem danh sách công ty của mình
* Quản lý các bài tuyển dụng

Một Employer có thể sở hữu nhiều Company.

Thông tin công ty:

* Tên công ty
* Mô tả
* Website
* Địa chỉ
* Logo

---

## 6.4 Quản lý tuyển dụng

Employer có thể:

* Tạo tin tuyển dụng
* Chỉnh sửa tin tuyển dụng
* Publish / Close tuyển dụng
* Xóa tin tuyển dụng (soft delete, chỉ khi chưa có Application)

Thông tin tuyển dụng:

* Tiêu đề
* Mô tả công việc
* Yêu cầu
* Quyền lợi
* Địa điểm
* Mức lương (min/max)
* Kinh nghiệm
* Kỹ năng yêu cầu

---

## 6.5 Tìm kiếm việc làm

Candidate có thể:

* Tìm kiếm theo từ khóa
* Lọc theo kỹ năng
* Lọc theo địa điểm
* Lọc theo mức lương
* Lọc theo kinh nghiệm

Hệ thống hỗ trợ:

* Search
* Filter
* Sort
* Pagination

---

## 6.6 Quản lý ứng tuyển

Candidate có thể:

* Nộp hồ sơ (chọn CV từ danh sách đã upload)
* Viết thư ứng tuyển
* Theo dõi trạng thái

Employer có thể:

* Xem danh sách ứng viên của Job thuộc công ty mình
* Xem hồ sơ ứng viên
* Cập nhật trạng thái hồ sơ

Trạng thái ứng tuyển:

* Pending → Reviewing → Interview → Accepted / Rejected

Accepted và Rejected là trạng thái cuối, không thay đổi tiếp.

---

## 6.7 Việc làm yêu thích

Candidate có thể:

* Lưu việc làm
* Xóa việc làm khỏi danh sách yêu thích

---

## 6.8 Thông báo

Hệ thống gửi thông báo khi:

* Có hồ sơ ứng tuyển mới (Employer nhận)
* Employer thay đổi trạng thái hồ sơ (Candidate nhận)

---

## 6.9 Dashboard

### Dashboard Candidate

Hiển thị:

* Tổng số hồ sơ đã nộp
* Hồ sơ đang chờ xử lý
* Hồ sơ được chấp nhận
* Hồ sơ bị từ chối

### Dashboard Employer

Hiển thị:

* Tổng số tin tuyển dụng
* Tổng số ứng viên
* Tổng số hồ sơ

### Dashboard Admin

Hiển thị:

* Tổng số người dùng
* Tổng số công ty
* Tổng số việc làm
* Tổng số hồ sơ ứng tuyển

---

# 7. Luồng nghiệp vụ chính

## Luồng ứng viên

Đăng ký
→ Đăng nhập
→ Hoàn thiện hồ sơ
→ Upload CV
→ Tìm kiếm việc làm
→ Ứng tuyển (chọn CV)
→ Theo dõi kết quả

---

## Luồng nhà tuyển dụng

Đăng ký
→ Đăng nhập
→ Tạo công ty
→ Đăng tuyển
→ Nhận hồ sơ
→ Đánh giá ứng viên
→ Cập nhật trạng thái

---

## Luồng quản trị viên

Đăng nhập
→ Theo dõi hệ thống
→ Quản lý dữ liệu
→ Xử lý vi phạm

---

# 8. Các thực thể dữ liệu chính

Core Entities:

* Roles
* Users
* CandidateProfiles
* Skills
* CandidateSkills
* Companies
* Jobs
* JobSkills
* Applications
* CVs
* FavoriteJobs
* RefreshTokens

Extended Entities:

* Notifications
* AuditLogs

---

# 9. Yêu cầu phi chức năng

## Bảo mật

* JWT Authentication + Refresh Token
* Password Hashing (BCrypt)
* Role Based Authorization
* Rate Limiting (Auth endpoints: 5 req/phút/IP)
* CORS whitelist domain cụ thể
* HTTPS redirect bắt buộc
* JWT Secret lưu trong Environment Variables, không commit vào Git
* File upload kiểm tra MIME type thực tế (magic bytes)

## Hiệu năng

* Pagination cho mọi danh sách
* Index Database (Email unique, FK indexes)
* Async/Await toàn bộ

## Khả năng mở rộng

* Clean Architecture
* Repository Pattern
* Service Layer

## Độ tin cậy

* Global Exception Handling Middleware
* Logging
* FluentValidation toàn bộ input

---

# 10. Phạm vi MVP

Phiên bản đầu tiên cần hoàn thành:

* Authentication (bao gồm Change Password)
* Authorization
* Candidate Profile (bao gồm CV management đầy đủ)
* Company Management
* Job Management
* Job Search
* Job Application
* Favorite Jobs
* Dashboard
* Notification
* Admin

---

# 11. Định hướng mở rộng

Các tính năng có thể phát triển trong tương lai:

* Email OTP / Xác thực email
* Quên mật khẩu (Forgot Password)
* SignalR Realtime Notification
* Redis Cache
* Elasticsearch
* AI Resume Matching
* Recommendation System
* Interview Scheduling
* Mobile Application
ENDOFFILE