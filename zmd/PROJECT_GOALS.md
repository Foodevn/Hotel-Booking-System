# CÁC MẪU THIẾT KẾ ÁP DỤNG TRONG DỰ ÁN

## Danh sách Design Patterns được sử dụng

### 1. Singleton Pattern
**File:** `DatabaseConnection.cs`, `LoggerService.cs`

**Mô tả:** Đảm bảo chỉ có một instance duy nhất của một lớp tồn tại trong suốt vòng đời ứng dụng.

**Áp dụng:**
- `DatabaseConnection`: Quản lý kết nối database duy nhất
- `LoggerService`: Quản lý logging tập trung

---

### 2. Repository Pattern
**Files:** `IRepository.cs`, `RoomRepository.cs`, `BookingRepository.cs`, `CustomerRepository.cs`

**Mô tả:** Tạo lớp trừu tượng giữa Business Logic và Data Access Layer.

**Áp dụng:**
- `IRepository<T>`: Generic interface cho CRUD operations
- `RoomRepository`: Quản lý data access cho Room
- `BookingRepository`: Quản lý data access cho Booking
- `CustomerRepository`: Quản lý data access cho Customer

---

### 3. Factory Pattern
**Files:** `NotificationFactory.cs`, `PaymentFactory.cs`

**Mô tả:** Cung cấp interface để tạo đối tượng mà không chỉ định class cụ thể.

**Áp dụng:**
- `NotificationFactory`: Tạo các loại notification (Email, SMS, Push)
- `PaymentFactory`: Tạo payment processors khác nhau

---

### 4. Proxy Pattern
**Files:** `IRoomServiceProxy.cs`, `RoomServiceProxy.cs`

**Mô tả:** Cung cấp đối tượng đại diện để kiểm soát truy cập, caching, logging.

**Áp dụng:**
- `RoomServiceProxy`: 
  - Caching danh sách phòng
  - Access control (Guest, Customer, Admin)
  - Logging operations
  - Lazy loading

**Đặc điểm:**
```csharp
public enum AccessLevel
{
    Guest,      // Chỉ xem
    Customer,   // Xem + Search
    Admin       // Full access
}

public class ProxyOperationResult<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string Message { get; set; }
    public bool AccessDenied { get; set; }
    public bool CachedResult { get; set; }
}
```

---

### 5. MVC Pattern (Model-View-Controller)
**Structure:** Toàn bộ kiến trúc dự án

**Mô tả:** Tách ứng dụng thành 3 thành phần: Model, View, Controller.

**Áp dụng:**
- **Models:** `Room.cs`, `Booking.cs`, `Customer.cs`, `RoomManagementViewModel.cs`
- **Views:** Razor Pages (.cshtml)
- **Controllers:** RoomController, BookingController, AccountController

---

### 6. Service Layer Pattern
**Files:** `RoomService.cs`, `BookingService.cs`, `CustomerService.cs`

**Mô tả:** Tầng trung gian chứa business logic, nằm giữa Controller và Repository.

**Áp dụng:**
- Xử lý business rules
- Validation
- Transaction management
- Orchestration giữa nhiều repositories

---

### 7. ViewModel Pattern
**Files:** `RoomManagementViewModel.cs`

**Mô tả:** Đối tượng chuyên dụng để truyền dữ liệu giữa Controller và View.

**Áp dụng:**
```csharp
public class RoomManagementViewModel
{
    public IEnumerable<Room> Rooms { get; set; }
    public Dictionary<string, int> Statistics { get; set; }
    // Filter properties
    public string? SearchTerm { get; set; }
    public string? SelectedType { get; set; }
    public string? SelectedStatus { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
}
```

---

### 8. Dependency Injection Pattern
**Applied throughout the project**

**Mô tả:** Inject dependencies thông qua constructor thay vì tạo trực tiếp.

**Áp dụng:**
```csharp
public class RoomServiceProxy : IRoomServiceProxy
{
    private readonly IRoomService _realService;
    private readonly ILogger _logger;
    
    public RoomServiceProxy(IRoomService realService, ILogger logger)
    {
        _realService = realService;
        _logger = logger;
    }
}
```

---

## Tổng kết

| STT | Design Pattern | Mục đích | Files chính |
|-----|----------------|----------|-------------|
| 1 | **Singleton** | Quản lý instance duy nhất | DatabaseConnection.cs, LoggerService.cs |
| 2 | **Repository** | Tách Data Access | IRepository.cs, RoomRepository.cs, BookingRepository.cs |
| 3 | **Factory** | Tạo đối tượng linh hoạt | NotificationFactory.cs, PaymentFactory.cs |
| 4 | **Proxy** | Access control, Caching, Logging | IRoomServiceProxy.cs, RoomServiceProxy.cs |
| 5 | **MVC** | Kiến trúc tổng thể | Toàn bộ structure |
| 6 | **Service Layer** | Business Logic | RoomService.cs, BookingService.cs |
| 7 | **ViewModel** | Data transfer | RoomManagementViewModel.cs |
| 8 | **Dependency Injection** | Loose coupling | Throughout project |

---

## Lợi ích tổng thể

✅ **Maintainability:** Code dễ bảo trì nhờ tách biệt concerns  
✅ **Testability:** Dễ dàng unit testing với mock objects  
✅ **Scalability:** Dễ mở rộng thêm tính năng mới  
✅ **Reusability:** Tái sử dụng code hiệu quả  
✅ **Security:** Kiểm soát truy cập chặt chẽ với Proxy  
✅ **Performance:** Caching và optimization với Proxy  
✅ **Clean Code:** Tuân thủ SOLID principles  

---

*Dự án Hotel Booking System áp dụng 8 Design Patterns chính để đảm bảo chất lượng code và khả năng mở rộng trong tương lai.*