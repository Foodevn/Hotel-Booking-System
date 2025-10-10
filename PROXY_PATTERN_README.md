# Proxy Pattern - Access Control & Performance

## 📋 Tổng quan

**Proxy Pattern** được áp dụng trong hệ thống Hotel Booking để kiểm soát quyền truy cập (Protection Proxy), cải thiện hiệu suất (Virtual Proxy với caching), và thêm logging tự động.

## 🎯 Proxy Design Pattern

### Định nghĩa
Proxy Pattern là một Structural Design Pattern cung cấp một đại diện (surrogate) hoặc placeholder cho một đối tượng khác để kiểm soát quyền truy cập vào nó.

### Các loại Proxy

#### 1. Protection Proxy (Security Proxy)
- Kiểm soát quyền truy cập dựa trên vai trò người dùng
- Validate permissions trước khi thực hiện operations
- Log mọi attempt truy cập

#### 2. Virtual Proxy (Performance Proxy)
- Lazy loading - chỉ load data khi cần
- Caching - cache kết quả để giảm database calls
- Performance optimization

#### 3. Logging Proxy
- Tự động log mọi method calls
- Track user actions
- Audit trail

## 🏗️ Cấu trúc

### Class Diagram
```
IRoomServiceProxy (Interface)
    ↑
    |
RoomServiceProxy (Proxy)
    ├── IRoomService _realService (Real Subject)
    ├── AccessLevel
    ├── Cache Storage
    └── Logging

IBookingService (Interface)
    ↑
    |
BookingServiceProxy (Proxy)
    ├── IBookingService _realService
    ├── User Info
    └── Access Control
```

### Components

#### 1. Subject Interface
```csharp
public interface IRoomService
{
    IEnumerable<Room> GetAllRooms();
    Room? GetRoomById(int id);
    bool CreateRoom(Room room);
    bool UpdateRoom(Room room);
    bool DeleteRoom(int id);
}
```

#### 2. Real Subject
```csharp
public class RoomService : IRoomService
{
    // Actual implementation
}
```

#### 3. Proxy
```csharp
public class RoomServiceProxy : IRoomServiceProxy
{
    private readonly IRoomService _realService;
    private readonly AccessLevel _accessLevel;
    
    // Cache
    private List<Room>? _cache;
    
    public RoomServiceProxy(IRoomService realService, AccessLevel accessLevel)
    {
        _realService = realService;
        _accessLevel = accessLevel;
    }
    
    public IEnumerable<Room> GetAllRooms()
    {
        // 1. Check access
        if (!HasReadAccess()) return Enumerable.Empty<Room>();
        
        // 2. Check cache
        if (_cache != null) return _cache;
        
        // 3. Load from real service
        _cache = _realService.GetAllRooms().ToList();
        
        // 4. Log
        Logger.Instance.LogInfo("GetAllRooms called");
        
        return _cache;
    }
}
```

## 💡 Implementation Details

### RoomServiceProxy Features

#### 1. Access Control
```csharp
public enum AccessLevel
{
    Guest,      // Read only
    Customer,   // Read + Search
    Admin       // Full access
}

private bool HasReadAccess() => true; // All can read
private bool HasSearchAccess() => _accessLevel >= AccessLevel.Customer;
private bool HasWriteAccess() => _accessLevel == AccessLevel.Admin;
```

#### 2. Caching
```csharp
private List<Room>? _allRoomsCache;
private DateTime _lastCacheUpdate;
private readonly TimeSpan _cacheExpiration = TimeSpan.FromMinutes(10);

private bool IsCacheValid()
{
    return _allRoomsCache != null && 
           (DateTime.Now - _lastCacheUpdate) < _cacheExpiration;
}

public void ClearCache()
{
    _allRoomsCache = null;
    _lastCacheUpdate = DateTime.MinValue;
}
```

#### 3. Automatic Logging
```csharp
private void LogAccess(string operation)
{
    Logger.Instance.LogInfo(
        $"User: {_userName} ({_accessLevel}) - Operation: {operation}", 
        "RoomServiceProxy"
    );
}

public IEnumerable<Room> GetAllRooms()
{
    LogAccess("GetAllRooms");
    // ... rest of code
}
```

#### 4. Cache Statistics
```csharp
private int _cacheHits = 0;
private int _cacheMisses = 0;

public string GetCacheStatistics()
{
    decimal hitRate = (_cacheHits + _cacheMisses) > 0 
        ? (decimal)_cacheHits / (_cacheHits + _cacheMisses) * 100 
        : 0;

    return $"Cache Statistics:\n" +
           $"- Hits: {_cacheHits}\n" +
           $"- Misses: {_cacheMisses}\n" +
           $"- Hit Rate: {hitRate:F2}%";
}
```

### BookingServiceProxy Features

#### 1. Ownership Verification
```csharp
public IEnumerable<Booking> GetCustomerBookings(int userId)
{
    // Users can only view their own bookings (unless Admin)
    if (_userRole != "Admin" && userId.ToString() != _userId)
    {
        Logger.Instance.LogWarning(
            $"User {_userName} attempted to view bookings of another user"
        );
        return Enumerable.Empty<Booking>();
    }

    return _realService.GetCustomerBookings(userId);
}
```

#### 2. Role-Based Access
```csharp
public IEnumerable<Booking> GetAllBookings()
{
    // Only Admin can view all bookings
    if (_userRole != "Admin")
    {
        Logger.Instance.LogWarning(
            $"Non-admin user {_userName} attempted to view all bookings"
        );
        return Enumerable.Empty<Booking>();
    }

    return _realService.GetAllBookings();
}
```

## 📝 Cách sử dụng

### 1. RoomServiceProxy - Basic Usage

```csharp
// Create real service
var realService = new RoomService(roomRepository);

// Create proxy for Guest
var guestProxy = new RoomServiceProxy(
    realService, 
    AccessLevel.Guest,
    "guest123",
    "Guest User"
);

// Guest can read
var rooms = guestProxy.GetAllRooms(); // ✅ Works

// Guest cannot write
var created = guestProxy.CreateRoom(newRoom, "guest123"); // ❌ Access denied
```

### 2. RoomServiceProxy - Admin Usage

```csharp
// Create proxy for Admin
var adminProxy = new RoomServiceProxy(
    realService,
    AccessLevel.Admin,
    "admin123",
    "Admin User"
);

// Admin has full access
var rooms = adminProxy.GetAllRooms();           // ✅ Works
var created = adminProxy.CreateRoom(newRoom, "admin123");  // ✅ Works
var updated = adminProxy.UpdateRoom(room, "admin123");     // ✅ Works
var deleted = adminProxy.DeleteRoom(1, "admin123");        // ✅ Works
```

### 3. RoomServiceProxy - Cache Management

```csharp
var proxy = new RoomServiceProxy(realService, AccessLevel.Customer, "user1", "User");

// First call - cache miss, loads from database
var rooms1 = proxy.GetAllRooms(); 
// Log: "Cache MISS: GetAllRooms (Total misses: 1)"

// Second call - cache hit
var rooms2 = proxy.GetAllRooms();
// Log: "Cache HIT: GetAllRooms (Total hits: 1)"

// After write operation - cache invalidated
proxy.CreateRoom(newRoom, "user1");
// Log: "Cache invalidated due to write operation"

// Next read - cache miss again
var rooms3 = proxy.GetAllRooms();
// Log: "Cache MISS: GetAllRooms (Total misses: 2)"

// View statistics
string stats = proxy.GetCacheStatistics();
Console.WriteLine(stats);
// Output:
// Cache Statistics:
// - Hits: 1
// - Misses: 2
// - Hit Rate: 33.33%
// - Last Update: 2025-10-10 14:30:00
// - Cached Items: 50
```

### 4. BookingServiceProxy Usage

```csharp
// Create proxy for customer
var customerProxy = new BookingServiceProxy(
    bookingService,
    "customer123",
    "Customer",
    "John Doe"
);

// Customer can create their own booking
var booking = new Booking { UserId = 123 }; // matches customer123
var result = customerProxy.CreateBooking(booking, out string error); // ✅ Works

// Customer cannot create booking for others
var otherBooking = new Booking { UserId = 999 };
var result2 = customerProxy.CreateBooking(otherBooking, out error); // ❌ Denied
// error = "Bạn chỉ có thể tạo booking cho chính mình"

// Customer can only view their bookings
var myBookings = customerProxy.GetCustomerBookings(123); // ✅ Works
var otherBookings = customerProxy.GetCustomerBookings(999); // ❌ Returns empty

// Customer cannot update booking status
var updated = customerProxy.UpdateBookingStatus(1, "Confirmed"); // ❌ Denied
```

### 5. Trong Controller

```csharp
public class RoomController : Controller
{
    private readonly IRoomService _roomService;

    public IActionResult Index()
    {
        // Get current user info
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "Anonymous";
        var userName = User.Identity?.Name ?? "Anonymous";
        var userRole = User.IsInRole("Admin") ? AccessLevel.Admin : 
                       User.Identity.IsAuthenticated ? AccessLevel.Customer : 
                       AccessLevel.Guest;

        // Create proxy
        var proxy = new RoomServiceProxy(
            _roomService,
            userRole,
            userId,
            userName
        );

        // Use proxy instead of real service
        var rooms = proxy.GetAllRooms();
        
        // All access checks, caching, logging handled automatically
        return View(rooms);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create(Room room)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var userName = User.Identity?.Name;

        var proxy = new RoomServiceProxy(
            _roomService,
            AccessLevel.Admin,
            userId!,
            userName!
        );

        // Proxy handles access control, logging, cache invalidation
        var result = proxy.CreateRoom(room, userName!);
        
        if (result)
        {
            TempData["Success"] = "Room created successfully";
        }
        
        return RedirectToAction("Index");
    }
}
```

## 🎨 Ưu điểm của Proxy Pattern

### 1. Single Responsibility
- Proxy lo access control
- Real service lo business logic
- Logger lo logging

### 2. Open/Closed Principle
- Thêm proxy mới không cần sửa real service
- Có thể stack nhiều proxies

### 3. Security
```csharp
// Without Proxy - must check in every method
public IEnumerable<Room> GetAllRooms()
{
    if (!User.IsInRole("Admin"))
        return Enumerable.Empty<Room>();
    
    // ... logic
}

// With Proxy - centralized access control
public IEnumerable<Room> GetAllRooms()
{
    // Access control handled by proxy
    return _realService.GetAllRooms();
}
```

### 4. Performance
- Caching giảm database calls
- Lazy loading khi cần
- Track cache statistics

### 5. Logging & Auditing
- Tự động log mọi operations
- Track user actions
- Complete audit trail

## 📊 Performance Benefits

### Before Proxy (Direct Service Calls)
```
Request 1: GetAllRooms() → Database query (100ms)
Request 2: GetAllRooms() → Database query (100ms)
Request 3: GetAllRooms() → Database query (100ms)
Total: 300ms, 3 DB calls
```

### After Proxy (With Caching)
```
Request 1: GetAllRooms() → Database query (100ms) → Cache
Request 2: GetAllRooms() → Cache hit (1ms)
Request 3: GetAllRooms() → Cache hit (1ms)
Total: 102ms, 1 DB call
Improvement: 66% faster, 66% fewer DB calls
```

## 🔒 Security Benefits

### Access Control Matrix

| Operation | Guest | Customer | Admin |
|-----------|-------|----------|-------|
| GetAllRooms | ✅ | ✅ | ✅ |
| GetRoomById | ✅ | ✅ | ✅ |
| SearchRooms | ❌ | ✅ | ✅ |
| CreateRoom | ❌ | ❌ | ✅ |
| UpdateRoom | ❌ | ❌ | ✅ |
| DeleteRoom | ❌ | ❌ | ✅ |

### Booking Access Control

| Operation | Own Booking | Other's Booking (Customer) | Other's Booking (Admin) |
|-----------|-------------|----------------------------|-------------------------|
| View | ✅ | ❌ | ✅ |
| Create | ✅ | ❌ | ✅ |
| Cancel | ✅ | ❌ | ✅ |
| Update Status | ❌ | ❌ | ✅ |

## 🔧 Advanced Features

### 1. Proxy Chaining
```csharp
// Chain multiple proxies
var realService = new RoomService(repo);

// Add caching proxy
var cachingProxy = new RoomServiceProxy(
    realService, 
    AccessLevel.Admin, 
    "admin", 
    "Admin"
);

// Could add logging proxy, validation proxy, etc.
// Each proxy adds its own functionality
```

### 2. Conditional Proxy
```csharp
public IRoomService GetRoomService(User user)
{
    var realService = new RoomService(_roomRepository);
    
    // Return proxy only for non-admin users
    if (!user.IsInRole("Admin"))
    {
        return new RoomServiceProxy(
            realService,
            AccessLevel.Customer,
            user.Id,
            user.Name
        );
    }
    
    // Admin gets direct access (or different proxy)
    return realService;
}
```

### 3. Cache Preloading
```csharp
var proxy = new RoomServiceProxy(realService, AccessLevel.Admin, "admin", "Admin");

// Preload cache on app startup
proxy.RefreshCache();

// All subsequent reads use cache
var rooms = proxy.GetAllRooms(); // Instant - from cache
```

## 📝 Best Practices

1. **Use Proxy for Cross-Cutting Concerns**
   - Access control
   - Logging
   - Caching
   - Performance monitoring

2. **Keep Proxy Transparent**
   - Same interface as real subject
   - Client code doesn't know about proxy

3. **Lazy Initialization**
   - Don't create real object until needed
   - Virtual Proxy pattern

4. **Cache Invalidation**
   - Clear cache after write operations
   - Time-based expiration

5. **Statistics & Monitoring**
   - Track cache hit/miss rates
   - Log access patterns
   - Performance metrics

## 🔗 Related Patterns

- **Decorator Pattern**: Similar structure, different intent
  - Decorator adds functionality
  - Proxy controls access

- **Facade Pattern**: Simplifies interface
  - Proxy maintains same interface

- **Adapter Pattern**: Changes interface
  - Proxy keeps same interface

## 🚀 Integration vào Hệ thống

### Register trong Program.cs (with DI)
```csharp
builder.Services.AddScoped<IRoomService, RoomService>();

builder.Services.AddScoped<IRoomServiceProxy>((provider) =>
{
    var httpContext = provider.GetRequiredService<IHttpContextAccessor>();
    var user = httpContext.HttpContext?.User;
    
    var userId = user?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "Anonymous";
    var userName = user?.Identity?.Name ?? "Anonymous";
    var accessLevel = user?.IsInRole("Admin") == true ? AccessLevel.Admin :
                      user?.Identity?.IsAuthenticated == true ? AccessLevel.Customer :
                      AccessLevel.Guest;

    var realService = provider.GetRequiredService<IRoomService>();
    
    return new RoomServiceProxy(realService, accessLevel, userId, userName);
});
```

### Sử dụng trong Controller
```csharp
public class RoomController : Controller
{
    private readonly IRoomServiceProxy _roomProxy;

    public RoomController(IRoomServiceProxy roomProxy)
    {
        _roomProxy = roomProxy;
    }

    public IActionResult Index()
    {
        // Proxy automatically handles access, caching, logging
        var rooms = _roomProxy.GetAllRooms();
        return View(rooms);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create(Room room)
    {
        var userName = User.Identity?.Name ?? "Unknown";
        var result = _roomProxy.CreateRoom(room, userName);
        
        // Cache automatically invalidated
        // Action automatically logged
        
        return RedirectToAction("Index");
    }

    public IActionResult CacheStats()
    {
        var stats = _roomProxy.GetCacheStatistics();
        ViewBag.Stats = stats;
        return View();
    }
}
```

## 📖 Tài liệu tham khảo

- [Proxy Pattern - Refactoring Guru](https://refactoring.guru/design-patterns/proxy)
- [Proxy Pattern - Microsoft Docs](https://docs.microsoft.com/en-us/dotnet/standard/design-guidelines/proxy)
- [Design Patterns: Elements of Reusable Object-Oriented Software](https://en.wikipedia.org/wiki/Design_Patterns)

---

## 📌 Kết luận

Proxy Pattern giúp hệ thống:
- ✅ Tăng cường bảo mật (Access Control)
- ✅ Cải thiện hiệu suất (Caching)
- ✅ Logging tự động (Audit Trail)
- ✅ Code sạch hơn (Separation of Concerns)
- ✅ Dễ maintain và test
- ✅ Tuân thủ SOLID principles

---

**Version**: 1.0  
**Last Updated**: 2025-10-10  
**Pattern Type**: Structural  
**Status**: ✅ Complete
