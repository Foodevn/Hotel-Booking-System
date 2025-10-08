# Hướng dẫn sử dụng hệ thống đăng nhập

## Cài đặt

1. **Chạy Migration để cập nhật database**:
```powershell
Add-Migration AddAuthenticationSystem
Update-Database
```

2. **Chạy ứng dụng**:
```powershell
dotnet run --project "Hotel Booking System"
```

## Tài khoản demo

### Tài khoản Admin
- **Email**: admin@hotel.com
- **Password**: Admin@123
- **Quyền**: Truy cập Admin Dashboard, quản lý phòng, đặt phòng, người dùng, thanh toán

### Tài khoản Customer
- **Email**: john@gmail.com
- **Password**: User@123
- **Quyền**: Đặt phòng, xem đặt phòng của mình, cập nhật thông tin cá nhân

## Các tính năng đã triển khai

### 1. Authentication (Xác thực)
- ✅ Đăng ký tài khoản mới (mặc định role: Customer)
- ✅ Đăng nhập với email và password
- ✅ Đăng xuất
- ✅ Remember Me (ghi nhớ đăng nhập)
- ✅ Access Denied page

### 2. Authorization (Phân quyền)
- ✅ Role-based authorization (Admin, Customer)
- ✅ Protected routes với [Authorize] attribute
- ✅ Redirect tự động theo role sau khi đăng nhập

### 3. Admin Dashboard
- Quản lý phòng
- Quản lý đặt phòng
- Quản lý người dùng
- Quản lý thanh toán
- Thống kê tổng quan

### 4. Customer Dashboard
- Đặt phòng mới
- Xem danh sách đặt phòng
- Quản lý thông tin cá nhân

### 5. UI/UX
- ✅ Bootstrap 5
- ✅ Bootstrap Icons
- ✅ Responsive design
- ✅ Validation messages (tiếng Việt)
- ✅ Navigation menu động theo role
- ✅ User dropdown menu

## Cấu trúc Code

### Controllers
- `AccountController`: Xử lý đăng nhập, đăng ký, đăng xuất
- `AdminController`: Dashboard và quản lý cho Admin
- `CustomerController`: Dashboard và chức năng cho Customer

### Models
- `LoginViewModel`: Form đăng nhập
- `RegisterViewModel`: Form đăng ký
- `User`: Entity model

### Views
- `/Account/Login.cshtml`: Trang đăng nhập
- `/Account/Register.cshtml`: Trang đăng ký
- `/Account/AccessDenied.cshtml`: Trang từ chối truy cập
- `/Admin/Index.cshtml`: Admin dashboard
- `/Customer/Index.cshtml`: Customer dashboard

### Authentication Configuration
- Cookie-based authentication
- Login path: `/Account/Login`
- Logout path: `/Account/Logout`
- Access denied path: `/Account/AccessDenied`
- Session timeout: 2 hours (có thể kéo dài với Remember Me)

## Lưu ý bảo mật

⚠️ **Quan trọng**: Code hiện tại lưu mật khẩu dạng plain text. Trong production, cần:
1. Hash password bằng BCrypt hoặc ASP.NET Core Identity
2. Thêm HTTPS
3. Implement CSRF protection (đã có [ValidateAntiForgeryToken])
4. Thêm rate limiting cho login
5. Implement account lockout sau nhiều lần đăng nhập sai

## Mở rộng

Để mở rộng hệ thống, bạn có thể:
1. Thêm Email confirmation
2. Thêm Forgot Password
3. Thêm Two-Factor Authentication
4. Implement ASP.NET Core Identity
5. Thêm OAuth (Google, Facebook login)
