# Product Management System

## 📌 Giới thiệu
Product Management System là hệ thống quản lý sản phẩm đơn giản, bao gồm:
- Quản lý **Loại sản phẩm (Category)**
- Quản lý **Sản phẩm (Product)**
- Hỗ trợ **thêm / sửa / xóa / phân trang**
- Backend xây dựng bằng **ASP.NET Core Web API**
- Frontend sử dụng **HTML, Bootstrap, JavaScript**
- Cơ sở dữ liệu sử dụng **SQL Server**

---

## 🏗️ Kiến trúc hệ thống
Frontend (HTML + JS)
|
| REST API
v
Backend (ASP.NET Core Web API)
|
v
Database (SQL Server)

yaml
Sao chép mã

---

## 📂 Cấu trúc thư mục

product-management-system
│
├── database
│ └── create_database.sql
│
├── ProductManagement.API
│ ├── Controllers
│ ├── Services
│ ├── Repositories
│ ├── Models
│ ├── Data
│ └── appsettings.json
│
└── README
      ├── README.md


yaml
Sao chép mã

---

## 🛠 Công nghệ sử dụng

### Backend
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server

### Frontend
- HTML5
- Bootstrap 5
- JavaScript (Fetch API)
- SweetAlert2

---

## 🗄️ Database

Hệ thống sử dụng **SQL Server**.  
Script tạo database nằm tại:

database/create_database.sql

yaml
Sao chép mã

Script bao gồm:
- Tạo database
- Tạo bảng Categories
- Tạo bảng Products
- Thiết lập khóa ngoại

---

## ▶️ Hướng dẫn chạy Backend

### 1. Tạo database
- Mở **SQL Server Management Studio (SSMS)**
- Mở file `database/create_database.sql`
- Execute script để tạo database và bảng

### 2. Cấu hình kết nối DB
Mở file `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=ProductManagementDB;Trusted_Connection=True;TrustServerCertificate=True"
}