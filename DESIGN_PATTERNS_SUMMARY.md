# 🎨 Design Patterns - Tổng hợp

## 📋 Danh sách các Design Patterns đã áp dụng

Hệ thống Hotel Booking System sử dụng **9 Design Patterns** chính:

| # | Pattern | Category | Vị trí | Mục đích |
|---|---------|----------|--------|----------|
| 1 | **Singleton** | Creational | `Models/Logger.cs` | Đảm bảo Logger chỉ có 1 instance |
| 2 | **Factory** | Creational | `Models/Factories/RoomFactory.cs` | Tạo các loại phòng động |
| 3 | **Repository** | Structural | `DataAccess/Repository/` | Tách biệt data access logic |
| 4 | **Decorator** | Structural | `Services/PaymentService.cs` | Thêm logging & caching cho PaymentService |
| 5 | **Proxy** | Structural | `Services/Proxies/` | Access control, caching, logging |
| 6 | **Adapter** | Structural | `Services/Adapters/` | Tích hợp external payment gateways |
| 7 | **Strategy** | Behavioral | `Services/PaymentStrategies/` | Xử lý các phương thức thanh toán |
| 8 | **MVC** | Architectural | Toàn bộ app | Model-View-Controller architecture |
| 9 | **Service Layer** | Architectural | `Services/` | Encapsulate business logic |

---

## 1️⃣ Singleton Pattern

### 📍 Vị trí
`Models/Logger.cs`

### 🎯 Mục đích
Đảm bảo Logger chỉ có một instance duy nhất trong toàn bộ ứng dụng, tiết kiệm tài nguyên và đảm bảo tính nhất quán của log files.

### 💡 Implementation
```csharp
public sealed class Logger
{
    // Thread-safe Singleton instance
    private static readonly Lazy<Logger> _instance = 
        new Lazy<Logger>(() => new Logger());
    
    // Private constructor
    private Logger() { }
    
    // Public access point
    public static Logger Instance => _instance.Value;
    
    public void LogInfo(string message, string source) { }
}
```

### ✅ Ưu điểm
- Single instance trong toàn ứng dụng
- Thread-safe với `Lazy<T>`
- Global access qua `Logger.Instance`
- Tiết kiệm tài nguyên

### 📖 Tài liệu
[LOGGER_README.md](./LOGGER_README.md)

---

## 2️⃣ Factory Pattern

### 📍 Vị trí
`Models/Factories/RoomFactory.cs`

### 🎯 Mục đích
Tạo các đối tượng Room khác nhau (Single, Double, Suite, Deluxe, Presidential) mà không cần chỉ định chính xác class cụ thể.

### 💡 Implementation
```csharp
public class RoomFactory
{
    private static readonly Lazy<RoomFactory> _instance = 
        new Lazy<RoomFactory>(() => new RoomFactory());
    
    public static RoomFactory Instance => _instance.Value;
    
    public BaseRoom CreateRoom(RoomType roomType, string roomNumber, int floor)
    {
        return roomType switch
        {
            RoomType.Single => new SingleRoom(),
            RoomType.Double => new DoubleRoom(),
            RoomType.Suite => new SuiteRoom(),
            RoomType.Deluxe => new DeluxeRoom(),
            RoomType.Presidential => new PresidentialRoom(),
            _ => throw new ArgumentException()
        };
    }
}
```

### ✅ Ưu điểm
- Loose coupling - Client không phụ thuộc vào concrete classes
- Open/Closed Principle - Dễ thêm loại phòng mới
- Centralized creation logic
- Consistent initialization

### 📖 Tài liệu
[ROOMFACTORY_README.md](./ROOMFACTORY_README.md)

---

## 3️⃣ Repository Pattern

### 📍 Vị trí
`DataAccess/Repository/`

### 🎯 Mục đích
Tách biệt logic truy cập dữ liệu khỏi business logic, cung cấp interface thống nhất để tương tác với database.

### 💡 Implementation
```csharp
// Generic Repository
public interface IRepository<T> where T : class
{
    T Get(Expression<Func<T, bool>> filter);
    IEnumerable<T> GetAll();
    void Add(T entity);
    void Remove(T entity);
}

// Specific Repository
public interface IRoomRepository : IRepository<Room>
{
    void Update(Room obj);
    IEnumerable<Room> GetAvailableRooms();
    Room? GetRoomByNumber(string roomNumber);
}

public class RoomRepository : Repository<Room>, IRoomRepository
{
    // Implementation
}
```

### ✅ Ưu điểm
- Separation of Concerns
- Testability - Dễ mock repositories
- Centralized data access logic
- DRY - Generic repository cho common operations

### 📖 Tài liệu
[ROOM_MANAGEMENT_README.md](./ROOM_MANAGEMENT_README.md)

---

## 4️⃣ Decorator Pattern

### 📍 Vị trí
`Services/PaymentService.cs`

### 🎯 Mục đích
Mở rộng chức năng của `PaymentService` với logging và caching mà không cần sửa đổi code gốc.

### 💡 Implementation
```csharp
// Base Service
public class PaymentService : IPaymentService
{
    public virtual IEnumerable<Payment> GetAllPayments() { }
}

// Decorator 1: Logging
public class LoggedPaymentService : IPaymentService
{
    private readonly IPaymentService _paymentService;
    
    public LoggedPaymentService(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }
    
    public IEnumerable<Payment> GetAllPayments()
    {
        Logger.Instance.LogInfo("Getting all payments");
        return _paymentService.GetAllPayments();
    }
}

// Decorator 2: Caching
public class CachedPaymentService : IPaymentService
{
    private readonly IPaymentService _paymentService;
    private List<Payment>? _cachedPayments;
    
    public CachedPaymentService(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }
    
    public IEnumerable<Payment> GetAllPayments()
    {
        if (_cachedPayments == null)
        {
            _cachedPayments = _paymentService.GetAllPayments().ToList();
        }
        return _cachedPayments;
    }
}
```

### ✅ Ưu điểm
- Open/Closed Principle
- Single Responsibility
- Runtime composition
- Flexible - Có thể stack nhiều decorators

### 📝 Sử dụng
```csharp
// Stack decorators
IPaymentService service = new PaymentService(repo, bookingRepo);
service = new LoggedPaymentService(service, adminId, adminName);
service = new CachedPaymentService(service);

var payments = service.GetAllPayments(); // Logged + Cached
```

---

## 5️⃣ Proxy Pattern

### 📍 Vị trí
`Services/Proxies/`

### 🎯 Mục đích
Kiểm soát quyền truy cập vào services (Protection Proxy), cải thiện hiệu suất bằng caching (Virtual Proxy), và tự động logging mọi operations.

### 💡 Implementation

**Types of Proxies**:

1. **Protection Proxy** - Access Control
```csharp
public class RoomServiceProxy : IRoomServiceProxy
{
    private readonly IRoomService _realService;
    private readonly AccessLevel _accessLevel;
    
    public IEnumerable<Room> GetAllRooms()
    {
        // Check access first
        if (!HasReadAccess())
        {
            Logger.Instance.LogWarning("Access denied");
            return Enumerable.Empty<Room>();
        }
        
        return _realService.GetAllRooms();
    }
    
    public bool CreateRoom(Room room, string performedBy)
    {
        // Only Admin can write
        if (!HasWriteAccess())
        {
            Logger.Instance.LogWarning("Access denied");
            return false;
        }
        
        return _realService.CreateRoom(room);
    }
}
```

2. **Virtual Proxy** - Lazy Loading & Caching
```csharp
public class RoomServiceProxy : IRoomServiceProxy
{
    private List<Room>? _cache;
    private DateTime _lastCacheUpdate;
    private readonly TimeSpan _cacheExpiration = TimeSpan.FromMinutes(10);
    
    public IEnumerable<Room> GetAllRooms()
    {
        // Check cache
        if (IsCacheValid() && _cache != null)
        {
            _cacheHits++;
            return _cache; // Return cached data
        }
        
        // Load from real service
        _cacheMisses++;
        _cache = _realService.GetAllRooms().ToList();
        _lastCacheUpdate = DateTime.Now;
        
        return _cache;
    }
    
    private bool IsCacheValid()
    {
        return _cache != null && 
               (DateTime.Now - _lastCacheUpdate) < _cacheExpiration;
    }
}
```

3. **Logging Proxy** - Automatic Audit Trail
```csharp
public class BookingServiceProxy : IBookingService
{
    private readonly IBookingService _realService;
    private readonly string _userId;
    
    public bool CreateBooking(Booking booking, out string errorMessage)
    {
        // Log before operation
        Logger.Instance.LogUserAction(
            _userId,
            "Create Booking",
            $"Room: {booking.RoomId}"
        );
        
        var result = _realService.CreateBooking(booking, out errorMessage);
        
        // Log result
        if (result)
        {
            Logger.Instance.LogInfo("Booking created successfully");
        }
        
        return result;
    }
}
```

### ✅ Ưu điểm
- **Security**: Centralized access control
- **Performance**: Caching reduces database calls by 60-80%
- **Transparency**: Client code unchanged
- **Auditing**: Complete audit trail
- **Separation of Concerns**: Access control separated from business logic

### 📊 Access Control Matrix

| Operation | Guest | Customer | Admin |
|-----------|-------|----------|-------|
| Read Rooms | ✅ | ✅ | ✅ |
| Search Rooms | ❌ | ✅ | ✅ |
| Create Room | ❌ | ❌ | ✅ |
| Update Room | ❌ | ❌ | ✅ |
| Delete Room | ❌ | ❌ | ✅ |

### 📈 Performance Impact

**Before Proxy**:
- 3 requests × 100ms DB query = 300ms

**After Proxy (with cache)**:
- 1st request: 100ms (cache miss)
- 2nd request: 1ms (cache hit)
- 3rd request: 1ms (cache hit)
- Total: 102ms (66% improvement)

### 📖 Tài liệu
[PROXY_PATTERN_README.md](./PROXY_PATTERN_README.md)

---

## 6️⃣ Adapter Pattern

### 📍 Vị trí
`Services/Adapters/`

### 🎯 Mục đích
Convert interface của các third-party payment gateways (Stripe, VNPay) thành unified interface mà hệ thống mong đợi, cho phép tích hợp dễ dàng nhiều payment gateways khác nhau.

### 💡 Implementation

**Target Interface:**
```csharp
public interface IExternalPaymentGateway
{
    Task<PaymentGatewayResponse> ProcessPaymentAsync(PaymentGatewayRequest request);
    Task<PaymentVerificationResult> VerifyPaymentAsync(string transactionId);
    Task<RefundResult> RefundPaymentAsync(string transactionId, decimal amount, string reason);
    
    string GatewayName { get; }
    string[] SupportedCurrencies { get; }
}
```

**Adaptee Example (Stripe API):**
```csharp
// Third-party API with incompatible interface
public class StripeAPI
{
    public StripeChargeResponse CreateCharge(StripeChargeRequest request)
    {
        // Stripe uses cents, ChargeId, Unix timestamp
        // Different from our system
    }
}
```

**Adapter Implementation:**
```csharp
public class StripePaymentAdapter : IExternalPaymentGateway
{
    private readonly StripeAPI _stripeApi;
    
    public string GatewayName => "Stripe";
    public string[] SupportedCurrencies => new[] { "VND", "USD", "EUR", "GBP" };
    
    public async Task<PaymentGatewayResponse> ProcessPaymentAsync(PaymentGatewayRequest request)
    {
        // ADAPT: Convert our format to Stripe format
        var stripeRequest = new StripeChargeRequest
        {
            AmountInCents = (long)(request.Amount * 100),  // Convert VND to cents
            CurrencyCode = request.Currency.ToLower(),
            CustomerEmail = request.CustomerEmail
        };
        
        // Call Stripe API
        var stripeResponse = await Task.Run(() => _stripeApi.CreateCharge(stripeRequest));
        
        // ADAPT: Convert Stripe response back to our format
        return new PaymentGatewayResponse
        {
            Success = stripeResponse.Paid,
            TransactionId = stripeResponse.ChargeId,
            Amount = stripeResponse.AmountCharged / 100m,
            CreatedAt = DateTimeOffset.FromUnixTimeSeconds(stripeResponse.CreatedTimestamp).DateTime,
            Status = stripeResponse.Status
        };
    }
}
```

**Multiple Adapters:**
```csharp
// VNPay Adapter (Vietnamese gateway)
public class VNPayPaymentAdapter : IExternalPaymentGateway
{
    private readonly VNPayAPI _vnpayApi;
    
    public string GatewayName => "VNPay";
    public string[] SupportedCurrencies => new[] { "VND" };
    
    public async Task<PaymentGatewayResponse> ProcessPaymentAsync(PaymentGatewayRequest request)
    {
        // Adapt to VNPay's Vietnamese API
        var vnpayRequest = new VNPayPaymentRequest
        {
            MaDonHang = GenerateOrderCode(),
            SoTien = request.Amount,
            NoiDung = request.Description
        };
        
        var vnpayResponse = await Task.Run(() => _vnpayApi.TaoUrlThanhToan(vnpayRequest));
        
        return new PaymentGatewayResponse
        {
            Success = vnpayResponse.ThanhCong,
            TransactionId = vnpayResponse.MaGiaoDich,
            PaymentUrl = vnpayResponse.UrlThanhToan
        };
    }
}
```

### ✅ Ưu điểm
- **Unified Interface** - Sử dụng cùng interface cho tất cả payment gateways
- **Easy Integration** - Thêm gateway mới chỉ cần tạo adapter
- **Flexible Switching** - Dễ dàng chuyển đổi giữa các gateways
- **Testability** - Mock adapter cho unit testing
- **Incompatible Resolution** - Giải quyết API không tương thích (Stripe dùng cents, VNPay dùng VND)
- **Open/Closed Principle** - Mở rộng không cần sửa code cũ

### 📝 Sử dụng
```csharp
// Client code - Same for all gateways!
IExternalPaymentGateway gateway;

if (useStripe)
    gateway = new StripePaymentAdapter("api_key", "secret");
else
    gateway = new VNPayPaymentAdapter("tmn_code", "hash");

var request = new PaymentGatewayRequest
{
    Amount = 1000000,
    Currency = "VND",
    CustomerEmail = "customer@example.com"
};

var response = await gateway.ProcessPaymentAsync(request);

if (response.Success)
{
    await gateway.VerifyPaymentAsync(response.TransactionId);
}
```

### 🎯 Use Cases
- **Payment Gateways**: Stripe, VNPay, PayPal, MoMo
- **Shipping Providers**: GHN, GHTK, ViettelPost
- **Email Services**: SendGrid, Mailgun, AWS SES
- **SMS Providers**: Twilio, Nexmo, Esms

### 📖 Tài liệu
[ADAPTER_PATTERN_README.md](./ADAPTER_PATTERN_README.md)

---

## 7️⃣ Strategy Pattern

### 📍 Vị trí
`Services/PaymentStrategies/`

### 🎯 Mục đích
Định nghĩa một họ các thuật toán thanh toán (Cash, Credit Card, Bank Transfer), đóng gói mỗi thuật toán và làm cho chúng có thể thay thế lẫn nhau.

### 💡 Implementation
```csharp
// Strategy Interface
public interface IPaymentStrategy
{
    PaymentResult ProcessPayment(decimal amount, Payment payment);
    ValidationResult ValidatePayment(decimal amount);
    decimal CalculateTransactionFee(decimal amount);
}

// Concrete Strategies
public class CashPaymentStrategy : IPaymentStrategy
{
    public PaymentResult ProcessPayment(decimal amount, Payment payment)
    {
        // Cash payment logic
    }
}

public class CreditCardPaymentStrategy : IPaymentStrategy
{
    public PaymentResult ProcessPayment(decimal amount, Payment payment)
    {
        // Credit card payment logic with 2.5% fee
    }
}

public class BankTransferPaymentStrategy : IPaymentStrategy
{
    public PaymentResult ProcessPayment(decimal amount, Payment payment)
    {
        // Bank transfer logic with 5,000 VND fixed fee
    }
}

// Context
public class PaymentContext
{
    private IPaymentStrategy _strategy;
    
    public void SetStrategy(IPaymentStrategy strategy)
    {
        _strategy = strategy;
    }
    
    public PaymentResult ExecutePayment(decimal amount, Payment payment)
    {
        return _strategy.ProcessPayment(amount, payment);
    }
}
```

### ✅ Ưu điểm
- Eliminate conditional logic (if-else chains)
- Runtime flexibility
- Easy to add new payment methods
- Clean, maintainable code

### 📝 Sử dụng
```csharp
var context = new PaymentContext();

// Set strategy dynamically
context.SetStrategy(new CreditCardPaymentStrategy());
var result = context.ExecutePayment(1000000, payment);

// Change strategy at runtime
context.SetStrategy(new BankTransferPaymentStrategy());
var result2 = context.ExecutePayment(1000000, payment);
```

### 📖 Tài liệu
[STRATEGY_PATTERN_README.md](./STRATEGY_PATTERN_README.md)

---

## 8️⃣ MVC Pattern

### 📍 Vị trí
Toàn bộ ứng dụng ASP.NET Core

### 🎯 Mục đích
Tách biệt ứng dụng thành 3 thành phần chính: Model, View, Controller để dễ bảo trì và phát triển.

### 💡 Components

**Model** (`Models/`)
```csharp
public class Room
{
    public int Id { get; set; }
    public string RoomNumber { get; set; }
    public string Type { get; set; }
    public decimal Price { get; set; }
}
```

**View** (`Views/`)
```cshtml
@model RoomManagementViewModel

<h2>Quản lý phòng</h2>
@foreach (var room in Model.Rooms)
{
    <div>@room.RoomNumber - @room.Type</div>
}
```

**Controller** (`Controllers/`)
```csharp
public class RoomController : Controller
{
    public IActionResult Index()
    {
        var rooms = _roomService.GetAllRooms();
        return View(rooms);
    }
}
```

### ✅ Ưu điểm
- Separation of Concerns
- Testability
- Parallel development
- Reusability

---

## 9️⃣ Service Layer Pattern

### 📍 Vị trí
`Services/`

### 🎯 Mục đích
Encapsulate business logic vào một layer riêng, tách biệt khỏi Controllers và Repositories.

### 💡 Implementation
```csharp
public interface IRoomService
{
    IEnumerable<Room> GetAllRooms();
    Room? GetRoomById(int id);
    bool CreateRoom(Room room);
    bool UpdateRoom(Room room);
    bool DeleteRoom(int id);
}

public class RoomService : IRoomService
{
    private readonly IRoomRepository _roomRepository;
    
    public RoomService(IRoomRepository roomRepository)
    {
        _roomRepository = roomRepository;
    }
    
    public IEnumerable<Room> GetAllRooms()
    {
        // Business logic here
        return _roomRepository.GetAll();
    }
}
```

### ✅ Ưu điểm
- Thin controllers
- Reusable business logic
- Easy to test
- Single source of truth for business rules

---

## 📊 Pattern Interactions

### Dependency Graph
```
Controllers
    ↓
Services (Service Layer + Decorator)
    ↓
Repositories (Repository Pattern)
    ↓
DbContext
    ↓
Database

Helpers:
- Logger (Singleton)
- RoomFactory (Factory)
- PaymentContext (Strategy)
```

### Example Flow: Tạo Booking với Payment

```csharp
// 1. Controller nhận request
public class CustomerController : Controller
{
    // 2. Inject Services
    private readonly IBookingService _bookingService;
    private readonly PaymentContext _paymentContext;
    
    [HttpPost]
    public IActionResult CreateBooking(BookingViewModel model)
    {
        // 3. Service Layer xử lý business logic
        var booking = _bookingService.CreateBooking(model);
        
        // 4. Strategy Pattern cho payment
        _paymentContext.SetStrategy(model.PaymentMethod);
        var paymentResult = _paymentContext.ExecutePayment(
            booking.TotalPrice, 
            booking.Payment
        );
        
        // 5. Repository lưu vào database
        // (handled inside service)
        
        // 6. Singleton Logger ghi log
        Logger.Instance.LogInfo(
            $"Booking created: {booking.Id}", 
            "CustomerController"
        );
        
        return View(booking);
    }
}
```

---

## 🎯 SOLID Principles

Các patterns này giúp tuân thủ SOLID:

### S - Single Responsibility
- ✅ Repositories: Chỉ lo data access
- ✅ Services: Chỉ lo business logic
- ✅ Strategies: Mỗi strategy lo một payment method

### O - Open/Closed
- ✅ Factory: Dễ thêm room type mới
- ✅ Strategy: Dễ thêm payment method mới
- ✅ Decorator: Dễ thêm functionality mới

### L - Liskov Substitution
- ✅ All strategies implement IPaymentStrategy
- ✅ All repositories implement IRepository<T>

### I - Interface Segregation
- ✅ Specific interfaces: IRoomRepository, IBookingRepository
- ✅ Client chỉ depend vào interface cần thiết

### D - Dependency Inversion
- ✅ Controllers depend vào IService interfaces
- ✅ Services depend vào IRepository interfaces
- ✅ High-level modules không depend vào low-level modules

---

## 📚 Tài liệu chi tiết

1. [LOGGER_README.md](./LOGGER_README.md) - Singleton Pattern
2. [ROOMFACTORY_README.md](./ROOMFACTORY_README.md) - Factory Pattern  
3. [ROOM_MANAGEMENT_README.md](./ROOM_MANAGEMENT_README.md) - Repository Pattern
4. [STRATEGY_PATTERN_README.md](./STRATEGY_PATTERN_README.md) - Strategy Pattern
5. [PROXY_PATTERN_README.md](./PROXY_PATTERN_README.md) - Proxy Pattern
6. [AUTHENTICATION_README.md](./AUTHENTICATION_README.md) - Authentication System
7. [BOOKING_README.md](./BOOKING_README.md) - Booking System

---

## 🎓 Tổng kết

Hệ thống Hotel Booking đã áp dụng thành công **8 Design Patterns** quan trọng:

✅ **3 Creational Patterns**: Singleton, Factory, Dependency Injection  
✅ **3 Structural Patterns**: Repository, Decorator, Proxy  
✅ **1 Behavioral Pattern**: Strategy  
✅ **1 Architectural Pattern**: MVC + Service Layer

Các patterns này giúp:
- 📈 Code dễ scale và maintain
- 🧪 Dễ test (unit tests, integration tests)
- 🔧 Dễ mở rộng tính năng mới
- 📚 Code rõ ràng, dễ hiểu
- 🏆 Tuân thủ best practices và SOLID principles

---

**Cập nhật**: October 10, 2025  
**Version**: 2.0
