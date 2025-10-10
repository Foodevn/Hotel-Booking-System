# 🎨 Design Patterns - Tổng hợp

## 📋 Danh sách các Design Patterns đã áp dụng

Hệ thống Hotel Booking System sử dụng **7 Design Patterns** chính:

| # | Pattern | Category | Vị trí | Mục đích |
|---|---------|----------|--------|----------|
| 1 | **Singleton** | Creational | `Models/Logger.cs` | Đảm bảo Logger chỉ có 1 instance |
| 2 | **Factory** | Creational | `Models/Factories/RoomFactory.cs` | Tạo các loại phòng động |
| 3 | **Repository** | Structural | `DataAccess/Repository/` | Tách biệt data access logic |
| 4 | **Decorator** | Structural | `Services/PaymentService.cs` | Thêm logging & caching cho PaymentService |
| 5 | **Strategy** | Behavioral | `Services/PaymentStrategies/` | Xử lý các phương thức thanh toán |
| 6 | **MVC** | Architectural | Toàn bộ app | Model-View-Controller architecture |
| 7 | **Service Layer** | Architectural | `Services/` | Encapsulate business logic |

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

## 5️⃣ Strategy Pattern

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

## 6️⃣ MVC Pattern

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

## 7️⃣ Service Layer Pattern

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
5. [AUTHENTICATION_README.md](./AUTHENTICATION_README.md) - Authentication System
6. [BOOKING_README.md](./BOOKING_README.md) - Booking System

---

## 🎓 Tổng kết

Hệ thống Hotel Booking đã áp dụng thành công **7 Design Patterns** quan trọng:

✅ **3 Creational Patterns**: Singleton, Factory, Dependency Injection  
✅ **2 Structural Patterns**: Repository, Decorator  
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
