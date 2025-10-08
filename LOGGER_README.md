# Hệ thống Logger với Singleton Pattern

## 📋 Tổng quan

Hệ thống Logger được xây dựng theo **Singleton Design Pattern**, đảm bảo chỉ có một instance duy nhất trong toàn bộ ứng dụng. Logger tự động ghi log vào file theo ngày và hỗ trợ nhiều mức độ logging khác nhau.

## 🎯 Singleton Pattern

### Đặc điểm
- **Private Constructor**: Ngăn tạo instance từ bên ngoài
- **Lazy Initialization**: Instance được tạo khi cần thiết
- **Thread-Safe**: Sử dụng `Lazy<T>` và `lock` để đảm bảo thread-safe
- **Global Access Point**: Truy cập qua `Logger.Instance`

### Implementation
```csharp
public sealed class Logger
{
    // Thread-safe Singleton instance
    private static readonly Lazy<Logger> _instance = new Lazy<Logger>(() => new Logger());
    
    // Lock object for file writing
    private static readonly object _lock = new object();
    
    // Private constructor
    private Logger() { ... }
    
    // Public access point
    public static Logger Instance => _instance.Value;
}
```

## 📊 Các mức độ Log

### 1. INFO
```csharp
Logger.Instance.LogInfo("Application started", "Program");
```

### 2. WARNING
```csharp
Logger.Instance.LogWarning("Invalid login attempt", "AccountController");
```

### 3. ERROR
```csharp
Logger.Instance.LogError("Database error", "UserRepository", exception);
```

### 4. DEBUG
```csharp
Logger.Instance.LogDebug("Debug information", "ServiceName");
```

### 5. AUTH (Authentication/Authorization)
```csharp
Logger.Instance.LogAuth("Login", userId, email, success);
```

### 6. DATABASE
```csharp
Logger.Instance.LogDatabase("INSERT", "Users", "New user created");
```

### 7. USER_ACTION
```csharp
Logger.Instance.LogUserAction(userId, userName, "View Report", "Details...");
```

## 📁 Cấu trúc File Log

### Vị trí
- Thư mục: `Logs/` (tự động tạo nếu chưa tồn tại)
- Format tên file: `log_yyyyMMdd.txt` (VD: `log_20251008.txt`)
- Mỗi ngày sẽ có một file log riêng

### Format nội dung
```
========================================
Timestamp: 2025-10-08 14:30:25.123
Level: INFO
Source: AccountController
Message: User logged in successfully
========================================
```

## 🔧 Các chức năng

### 1. Ghi Log cơ bản
```csharp
Logger.Instance.LogInfo("Message", "Source");
Logger.Instance.LogWarning("Warning message", "Source");
Logger.Instance.LogError("Error message", "Source", exception);
```

### 2. Xem Logs
```csharp
// Xem logs hôm nay
string todayLogs = Logger.Instance.GetTodayLogs();

// Xem logs theo ngày
string logs = Logger.Instance.GetLogsByDate(DateTime.Parse("2025-10-08"));
```

### 3. Quản lý Logs
```csharp
// Lấy danh sách tất cả file logs
string[] logFiles = Logger.Instance.GetAllLogFiles();

// Xóa logs cũ (giữ lại 30 ngày gần nhất)
Logger.Instance.CleanOldLogs(30);
```

## 🖥️ Giao diện Web Admin

### Truy cập
- URL: `/Log/Index`
- Quyền: Chỉ Admin (Role: "Admin")

### Tính năng
1. **Xem logs theo ngày**: Chọn ngày cụ thể để xem
2. **Tìm kiếm**: Tìm kiếm từ khóa trong logs
3. **Tải xuống**: Download file log về máy
4. **Xóa logs cũ**: Xóa logs cũ hơn X ngày
5. **Danh sách files**: Xem tất cả file logs có sẵn

## 📝 Ví dụ sử dụng

### Trong Controller
```csharp
public class AccountController : Controller
{
    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        var user = _userRepository.GetUserByEmail(model.Email);
        
        if (user == null)
        {
            // Log failed login
            Logger.Instance.LogAuth("Login", "Unknown", model.Email, false);
            Logger.Instance.LogWarning($"Failed login for: {model.Email}", "AccountController");
            return View(model);
        }
        
        // Log successful login
        Logger.Instance.LogAuth("Login", user.Id.ToString(), user.Email, true);
        Logger.Instance.LogInfo($"User {user.Name} logged in", "AccountController");
        
        // ... rest of code
    }
}
```

### Trong Repository
```csharp
public class UserRepository : IUserRepository
{
    public void Add(User user)
    {
        try
        {
            _db.Users.Add(user);
            _db.SaveChanges();
            
            Logger.Instance.LogDatabase("INSERT", "Users", $"User ID: {user.Id}");
            Logger.Instance.LogInfo($"User created: {user.Email}", "UserRepository");
        }
        catch (Exception ex)
        {
            Logger.Instance.LogError("Failed to create user", "UserRepository", ex);
            throw;
        }
    }
}
```

## 🔍 Log trong hệ thống

### Application Startup
- Ghi log khi application khởi động
- Ghi log khi cấu hình services
- Ghi log khi application sẵn sàng

### Authentication
- Đăng nhập thành công/thất bại
- Đăng ký tài khoản mới
- Đăng xuất
- Truy cập bị từ chối (Access Denied)

### User Actions
- Admin truy cập dashboard
- Customer xem bookings
- Xem/Tải logs
- Các thao tác CRUD

### Database Operations
- INSERT, UPDATE, DELETE operations
- Query executions
- Transaction errors

## ⚙️ Cấu hình nâng cao

### Thay đổi thư mục logs
Sửa trong constructor của `Logger.cs`:
```csharp
private Logger()
{
    _logDirectory = Path.Combine("D:\\CustomLogs");  // Custom path
    // ...
}
```

### Tự động xóa logs cũ
Thêm vào `Program.cs`:
```csharp
// Xóa logs cũ hơn 30 ngày khi start app
Logger.Instance.CleanOldLogs(30);
```

### Log rotation
Files được tự động tạo theo ngày, không cần cấu hình thêm.

## 🎨 Ưu điểm của Singleton Pattern

1. **Single Instance**: Chỉ một instance trong toàn ứng dụng
2. **Global Access**: Truy cập từ bất kỳ đâu qua `Logger.Instance`
3. **Lazy Loading**: Tạo instance khi cần thiết
4. **Thread-Safe**: An toàn trong môi trường đa luồng
5. **Resource Efficient**: Không tốn tài nguyên tạo nhiều instance

## 🔒 Thread Safety

- Sử dụng `Lazy<T>` với default mode (thread-safe)
- Lock object `_lock` khi ghi file
- Đảm bảo an toàn khi nhiều request đồng thời

## 📊 Performance

- Ghi log bất đồng bộ (non-blocking)
- File I/O được optimize với lock
- Console output cho development
- Minimal overhead

## 🚀 Best Practices

1. **Luôn log errors**: Ghi lại mọi exception
2. **Log user actions**: Theo dõi hành vi người dùng
3. **Log authentication**: Bảo mật và audit
4. **Meaningful messages**: Messages rõ ràng, có context
5. **Clean old logs**: Định kỳ xóa logs cũ
6. **Source parameter**: Luôn chỉ rõ nguồn gốc log

## 📖 Tài liệu tham khảo

- [Singleton Pattern - Microsoft](https://docs.microsoft.com/en-us/dotnet/api/system.lazy-1)
- [Logging in ASP.NET Core](https://docs.microsoft.com/en-us/aspnet/core/fundamentals/logging/)
- [Design Patterns: Singleton](https://refactoring.guru/design-patterns/singleton)
