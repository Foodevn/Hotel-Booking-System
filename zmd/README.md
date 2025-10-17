# 🏨 Hotel Booking System - Tài liệu tổng hợp

## 📚 Danh sách tài liệu

Hệ thống Hotel Booking System bao gồm các tài liệu hướng dẫn chi tiết sau:

### 1. 🔐 Authentication System
**File**: [AUTHENTICATION_README.md](./AUTHENTICATION_README.md)

**Nội dung**:
- Hệ thống đăng nhập/đăng ký
- Phân quyền Admin/Customer
- Cookie Authentication
- Session Management

### 2. 📝 Logger System (Singleton Pattern)
**File**: [LOGGER_README.md](./LOGGER_README.md)

**Nội dung**:
- Singleton Pattern implementation
- Ghi log tất cả thao tác
- File log theo ngày
- Log format và cấu trúc

### 3. 🏭 Room Factory Pattern
**File**: [ROOMFACTORY_README.md](./ROOMFACTORY_README.md)

**Nội dung**:
- Factory Pattern implementation
- Tạo phòng động theo loại
- Base Room types
- Factory methods

### 4. 🏠 Room Management (CRUD)
**File**: [ROOM_MANAGEMENT_README.md](./ROOM_MANAGEMENT_README.md)

**Nội dung**:
- CRUD đầy đủ cho quản lý phòng
- 3 cách tạo phòng (Manual, Factory, Bulk)
- Filter, Search, Statistics
- Repository & Service Pattern

### 5. 💳 Strategy Pattern - Payment Processing
**File**: [STRATEGY_PATTERN_README.md](./STRATEGY_PATTERN_README.md)

**Nội dung**:
- Strategy Pattern implementation
- Payment strategies (Cash, Credit Card, Bank Transfer)
- Dynamic algorithm selection
- Fee calculation & validation

### 6. 🛡️ Proxy Pattern - Access Control & Caching
**File**: [PROXY_PATTERN_README.md](./PROXY_PATTERN_README.md)

**Nội dung**:
- Protection Proxy (access control)
- Virtual Proxy (caching, lazy loading)
- Logging Proxy (audit trail)
- Performance optimization

### 7. 🔌 Adapter Pattern - Payment Gateway Integration
**File**: [ADAPTER_PATTERN_README.md](./ADAPTER_PATTERN_README.md)

**Nội dung**:
- Adapter Pattern implementation
- Integrate external payment gateways (Stripe, VNPay)
- Unified interface for incompatible APIs
- Easy to add new gateways

### 8. 🎨 Design Patterns Summary
**File**: [DESIGN_PATTERNS_SUMMARY.md](./DESIGN_PATTERNS_SUMMARY.md)

**Nội dung**:
- Tổng hợp 9 Design Patterns
- Cách sử dụng từng pattern
- Pattern interactions
- SOLID principles

### 9. 📖 All Patterns Quick Reference
**File**: [ALL_PATTERNS_QUICK_REFERENCE.md](./ALL_PATTERNS_QUICK_REFERENCE.md)

**Nội dung**:
- Quick reference cho tất cả patterns
- Code examples
- When to use guide
- Best practices

---

## 🎯 Tính năng chính

### ✅ Đã hoàn thành

1. **Authentication & Authorization**
   - ✅ Đăng nhập/Đăng ký
   - ✅ Phân quyền Admin/Customer
   - ✅ Cookie Authentication
   - ✅ Session Management

2. **Logger System**
   - ✅ Singleton Pattern
   - ✅ Ghi log tất cả thao tác
   - ✅ File log theo ngày
   - ✅ Multiple log levels

3. **Room Management**
   - ✅ CRUD đầy đủ (Create, Read, Update, Delete)
   - ✅ Factory Pattern để tạo phòng
   - ✅ Tạo hàng loạt (Bulk Create)
   - ✅ Filter & Search
   - ✅ Statistics Dashboard
   - ✅ Change Room Status

4. **Design Patterns**
   - ✅ Repository Pattern
   - ✅ Service Layer Pattern
   - ✅ Factory Pattern
   - ✅ Singleton Pattern
   - ✅ Decorator Pattern
   - ✅ Proxy Pattern
   - ✅ Strategy Pattern

5. **Views & UI**
   - ✅ Admin Dashboard
   - ✅ Customer Dashboard
   - ✅ Room Management Views (7 views)
   - ✅ Login/Register Views
   - ✅ Responsive Design (Bootstrap 5)

---

## 🏗️ Kiến trúc hệ thống

### Projects Structure
```
Hotel Booking System/
├── Hotel Booking System/       # Main Web Application
│   ├── Controllers/            # MVC Controllers
│   ├── Views/                  # Razor Views
│   ├── Services/               # Business Logic Layer
│   ├── Logs/                   # Log files
│   └── wwwroot/                # Static files
│
├── Models/                     # Domain Models
│   ├── Factories/              # Factory Pattern
│   ├── RoomTypes/              # Room Type Classes
│   └── ViewModels/             # View Models
│
└── DataAccess/                 # Data Access Layer
    ├── Data/                   # DbContext
    ├── Repository/             # Repository Pattern
    └── Migrations/             # EF Migrations
```

### Patterns & Practices
- **Repository Pattern**: Tách biệt data access
- **Service Layer**: Business logic layer
- **Factory Pattern**: Dynamic room creation
- **Singleton Pattern**: Logger instance
- **Decorator Pattern**: Enhance PaymentService với logging & caching
- **Proxy Pattern**: Access control, caching, và logging cho services
- **Strategy Pattern**: Payment processing strategies
- **Dependency Injection**: ASP.NET Core DI
- **MVC Pattern**: Model-View-Controller

---

## 🚀 Hướng dẫn chạy

### Prerequisites
- .NET 8.0 SDK
- SQL Server (LocalDB hoặc SQL Server)
- Visual Studio 2022 hoặc VS Code

### Bước 1: Clone/Open Project
```powershell
cd "c:\Users\Administrator\source\repos\Hotel Booking System"
```

### Bước 2: Restore packages
```powershell
dotnet restore
```

### Bước 3: Database Migration (nếu cần)
```powershell
cd DataAccess
dotnet ef database update
```

### Bước 4: Build
```powershell
cd "Hotel Booking System"
dotnet build
```

### Bước 5: Run
```powershell
dotnet run
```

### Bước 6: Truy cập
```
URL: http://localhost:5032
```

---

## 👥 Tài khoản mặc định

### Admin Account
```
Username: admin
Password: admin123
Role: Admin
```

### Customer Account
```
Username: customer
Password: customer123
Role: Customer
```

*(Lưu ý: Kiểm tra trong migration/seed data để xác nhận)*

---

## 📖 Hướng dẫn sử dụng

### Cho Admin

1. **Đăng nhập** với tài khoản Admin
2. Chọn **"Quản lý phòng"** từ Dashboard
3. Các chức năng:
   - Xem danh sách phòng
   - Tạo phòng mới (3 cách)
   - Chỉnh sửa phòng
   - Xóa phòng
   - Đổi trạng thái
   - Xem thống kê

### Cho Customer

1. **Đăng nhập** với tài khoản Customer
2. Dashboard hiển thị thông tin cá nhân
3. Các chức năng:
   - Xem danh sách phòng
   - Đặt phòng (nếu có)
   - Xem lịch sử đặt phòng

---

## 🔧 Configuration

### Database Connection
**File**: `appsettings.json`
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=HotelBookingDB;Trusted_Connection=true"
  }
}
```

### Authentication
**File**: `Program.cs`
```csharp
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options => {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
    });
```

### Dependency Injection
**File**: `Program.cs`
```csharp
// DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRoomRepository, RoomRepository>();
// ...

// Services
builder.Services.AddScoped<IRoomService, RoomService>();
```

---

## 📊 Database Schema

### Tables
- **Users**: User accounts (Admin/Customer)
- **Rooms**: Room information
- **Bookings**: Booking records
- **Payments**: Payment information

### Relationships
```
Users (1) -----> (N) Bookings
Rooms (1) -----> (N) Bookings
Bookings (1) --> (1) Payment
```

---

## 🎨 Views Structure

### Admin Views
- `/Admin/Index` - Admin Dashboard
- `/Room/Index` - Room List & Statistics
- `/Room/Create` - Create Room (Manual)
- `/Room/CreateFromFactory` - Create Room (Factory)
- `/Room/BulkCreate` - Bulk Create Rooms
- `/Room/Edit/{id}` - Edit Room
- `/Room/Details/{id}` - Room Details
- `/Room/Delete/{id}` - Delete Room Confirmation
- `/Log/Index` - View Logs

### Customer Views
- `/Customer/Index` - Customer Dashboard
- `/Customer/BookingHistory` - Booking History (if available)

### Public Views
- `/Account/Login` - Login Page
- `/Account/Register` - Register Page
- `/Home/Index` - Home Page

---

## 📝 Logging

### Log Location
```
Hotel Booking System/Logs/log_YYYYMMDD.txt
```

### Log Format
```
========================================
Timestamp: 2025-10-08 16:28:23.891
Level: INFO
Source: RoomController
UserId: 1 | Username: admin
Action: Create Room
Message: Created room 101 - Type: Single
========================================
```

### Log Levels
- **INFO**: Normal operations
- **WARNING**: Warning messages
- **ERROR**: Error messages

---

## 🧪 Testing Checklist

### Authentication
- [ ] Đăng nhập Admin
- [ ] Đăng nhập Customer
- [ ] Đăng ký tài khoản mới
- [ ] Đăng xuất
- [ ] Access Denied khi không có quyền

### Room Management (Admin)
- [ ] Xem danh sách phòng
- [ ] Tạo phòng thủ công
- [ ] Tạo phòng từ Factory
- [ ] Tạo hàng loạt (5-10 phòng)
- [ ] Filter theo loại/trạng thái/giá
- [ ] Chỉnh sửa phòng
- [ ] Xem chi tiết phòng
- [ ] Đổi trạng thái phòng
- [ ] Xóa phòng (với xác nhận)
- [ ] Xem statistics

### Logging
- [ ] Kiểm tra file log được tạo
- [ ] Log ghi đúng user action
- [ ] Log format đúng

---

## 🐛 Troubleshooting

### Lỗi thường gặp

1. **Database Connection Error**
   - Kiểm tra connection string trong `appsettings.json`
   - Đảm bảo SQL Server đang chạy
   - Chạy migration: `dotnet ef database update`

2. **Authentication Error**
   - Xóa cookies và đăng nhập lại
   - Kiểm tra seed data trong migration

3. **Build Error**
   - Clean solution: `dotnet clean`
   - Restore packages: `dotnet restore`
   - Rebuild: `dotnet build`

4. **View Error**
   - Kiểm tra model binding
   - Kiểm tra ViewData/ViewBag
   - Check browser console (F12)

---

## 📈 Future Enhancements (Tính năng tương lai)

- [ ] Booking Management System
- [ ] Payment Integration
- [ ] Email Notifications
- [ ] Report Generation (PDF/Excel)
- [ ] Real-time Availability Check
- [ ] Multi-language Support
- [ ] Advanced Search & Filters
- [ ] Room Image Upload
- [ ] Review & Rating System
- [ ] Dashboard Charts & Analytics

---

## 📞 Support

### Tài liệu tham khảo
- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [Entity Framework Core](https://docs.microsoft.com/ef/core)
- [Bootstrap 5](https://getbootstrap.com/docs/5.0)

### Log Files
- Kiểm tra `Logs/log_YYYYMMDD.txt` để debug
- Browser Console (F12) cho lỗi client-side

---

## ✨ Credits

**Design Patterns Applied**:
- Repository Pattern
- Service Layer Pattern
- Factory Pattern
- Singleton Pattern (Logger)

**Technologies Used**:
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- Bootstrap 5
- jQuery

---

**Hotel Booking System v1.0** 🏨

*Hệ thống quản lý đặt phòng khách sạn hoàn chỉnh với đầy đủ tính năng CRUD và các mẫu thiết kế*

---

Chúc bạn sử dụng hệ thống thành công! 🎉
