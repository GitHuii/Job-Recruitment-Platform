# Job Recruitment Platform

Hệ thống tuyển dụng việc làm trực tuyến kết nối nhanh chóng và hiệu quả giữa **Ứng viên (Candidate)** và **Nhà tuyển dụng (Employer)**.

> [!NOTE]  
> Dự án này được phát triển thông qua việc sử dụng công cụ **Antigravity** để nghiên cứu, thực hành và học cách tương tác với **AI Agent** trong việc xây dựng và phát triển phần mềm thực tế.

---

## 🚀 Tính năng chính

Hệ thống được thiết kế với 3 phân quyền chính cùng các nghiệp vụ cụ thể:

### 1. Ứng viên (Candidate)
* **Quản lý hồ sơ**: Cập nhật thông tin cá nhân, kỹ năng, kinh nghiệm.
* **Quản lý CV**: Hỗ trợ tải lên (upload) nhiều CV, đặt CV mặc định và xóa CV.
* **Tìm kiếm & Lọc việc làm**: Tìm kiếm theo từ khóa, lọc theo địa điểm, mức lương, kinh nghiệm và kỹ năng.
* **Ứng tuyển trực tuyến**: Nộp hồ sơ ứng tuyển kèm CV đã tải lên và thư giới thiệu.
* **Danh sách yêu thích**: Lưu các bài đăng tuyển dụng quan tâm.

### 2. Nhà tuyển dụng (Employer)
* **Quản lý công ty**: Tạo mới và quản lý thông tin các công ty/doanh nghiệp sở hữu (một nhà tuyển dụng có thể có nhiều công ty).
* **Đăng tuyển dụng**: Tạo, chỉnh sửa, đóng hoặc xóa các tin tuyển dụng.
* **Quản lý ứng viên**: Xem danh sách hồ sơ ứng tuyển, tải CV ứng viên, đánh giá và cập nhật trạng thái hồ sơ ứng tuyển (Pending, Reviewing, Interview, Accepted, Rejected).

### 3. Quản trị viên (Admin)
* **Tổng quan**: Theo dõi hoạt động toàn hệ thống qua các chỉ số thống kê (Dashboard).
* **Quản lý người dùng & công ty**: Kích hoạt, khóa tài khoản người dùng hoặc phê duyệt/vô hiệu hóa các công ty.
* **Quản lý tin tuyển dụng**: Ẩn các bài đăng vi phạm chính sách.
* **Quản lý danh mục**: Định nghĩa và quản lý danh mục kỹ năng (Skills).
* **Bảo mật hệ thống**: Xem nhật ký hoạt động (Audit Log).

---

## 🛠️ Công nghệ sử dụng

Hệ thống sử dụng các công nghệ hiện đại và tuân thủ các tiêu chuẩn coding chuẩn mực:

| Thành phần | Công nghệ / Thư viện sử dụng |
| :--- | :--- |
| **Backend** | ASP.NET Core Web API (.NET 9), Entity Framework Core |
| **Frontend** | Vue 3 (Composition API), Vite, Tailwind CSS v4, Pinia, Vue Router, Axios, Lucide Vue |
| **Database** | SQL Server |
| **Bảo mật & Tiện ích** | JWT Authentication (Access Token & Refresh Token), FluentValidation, AutoMapper, AspNetCoreRateLimit, BCrypt Password Hashing |

---

## 📁 Cấu trúc dự án

Dự án được tổ chức theo cấu trúc rõ ràng:

```text
JobRecruitmentPlatform
│
├── docs/                      # Tài liệu phân tích thiết kế hệ thống
│   └── system/                # Chi tiết thiết kế database, API, luồng nghiệp vụ...
│
├── backend/                   # Mã nguồn phía máy chủ
│   └── JobRecruitment.API/    # ASP.NET Core Web API
│
└── frontend/                  # Mã nguồn phía giao diện người dùng
    └── job-recruitment-client/# Vue 3 SPA sử dụng Vite & TailwindCSS
```

> [!TIP]
> Bạn có thể tham khảo tài liệu chi tiết các phân hệ tại thư mục `docs/system`:
> - [Thiết kế Database](docs/system/03_DatabaseDesign.md)
> - [Đặc tả API](docs/system/04_ApiSpecification.md)
> - [Kiến trúc Backend](docs/system/05_BackendArchitecture.md)
> - [Kiến trúc Frontend](docs/system/06_FrontendArchitecture.md)

---

## 💻 Hướng dẫn chạy dự án

### Yêu cầu hệ thống
* Cài đặt [.NET SDK 9.0](https://dotnet.microsoft.com/download/dotnet/9.0)
* Cài đặt [Node.js](https://nodejs.org/) (phiên bản LTS khuyến nghị)
* Cài đặt [SQL Server](https://www.microsoft.com/sql-server)

### 1. Cấu hình & Chạy Backend

1. Di chuyển vào thư mục backend API:
   ```bash
   cd backend/JobRecruitment.API
   ```
2. Cấu hình chuỗi kết nối cơ sở dữ liệu trong file `appsettings.json` (mặc định kết nối tới `localhost` với database `JobRecruitmentDb`).
3. Khởi tạo Database và Seed dữ liệu mẫu:
   ```bash
   dotnet ef database update
   ```
4. Khởi động API Server:
   ```bash
   dotnet run
   ```
   *Mặc định API sẽ chạy trên cổng `https://localhost:7077` hoặc `http://localhost:5246`. Bạn có thể truy cập `/swagger` để xem tài liệu API Swagger.*

### 2. Cấu hình & Chạy Frontend

1. Di chuyển vào thư mục frontend:
   ```bash
   cd frontend/job-recruitment-client
   ```
2. Cài đặt các gói thư viện phụ thuộc:
   ```bash
   npm install
   ```
3. Tạo file cấu hình môi trường `.env.development` từ file ví dụ:
   ```bash
   cp .env.example .env.development
   ```
   *Đảm bảo `VITE_API_URL` trỏ đúng về cổng của backend API.*
4. Chạy ứng dụng ở chế độ phát triển:
   ```bash
   npm run dev
   ```
   *Truy cập ứng dụng tại địa chỉ hiển thị trong terminal (mặc định là `http://localhost:5173`).*

---

## 🤝 Về việc sử dụng Antigravity & AI Agent

Dự án này là một môi trường học tập lý tưởng về phát triển ứng dụng Fullstack kết hợp với các kỹ năng tương tác với AI Agent thông minh. Bằng cách sử dụng **Antigravity**, lập trình viên có thể:
- Thực hành viết các Prompt đặc tả tính năng phức tạp để huấn luyện AI.
- Học cách cộng tác cặp (Pair Programming) với AI Agent để debug lỗi, thiết kế luồng, viết unit test và triển khai code chuẩn mực.
- Trải nghiệm quy trình phát triển dự án tăng tốc (AI-assisted development) với độ chính xác cao nhờ tuân thủ nghiêm ngặt các hướng dẫn thiết kế có sẵn.
