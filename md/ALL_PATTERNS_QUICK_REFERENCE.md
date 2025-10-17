# 🎨 All Design Patterns - Quick Reference

## 📊 Pattern Overview

| Pattern | Type | Purpose | When to Use | Example in Project |
|---------|------|---------|-------------|-------------------|
| **Singleton** | Creational | Ensure only one instance | Global state, logging | Logger |
| **Factory** | Creational | Create objects dynamically | Multiple object types | RoomFactory |
| **Repository** | Structural | Separate data access | Database operations | RoomRepository |
| **Decorator** | Structural | Add functionality dynamically | Enhance existing class | PaymentService |
| **Proxy** | Structural | Control access to object | Security, caching | RoomServiceProxy |
| **Strategy** | Behavioral | Algorithm selection at runtime | Multiple algorithms | PaymentStrategy |
| **MVC** | Architectural | Separate concerns | Web applications | Entire app |
| **Service Layer** | Architectural | Business logic layer | Complex operations | RoomService |

---

## 1️⃣ Singleton Pattern

**Intent**: Ensure a class has only one instance and provide global access to it.

**Structure**:
```
┌─────────────────┐
│   Singleton     │
├─────────────────┤
│ - instance      │
│ - Singleton()   │──► Private constructor
├─────────────────┤
│ + Instance()    │──► Public static accessor
└─────────────────┘
```

**Code Example**:
```csharp
public sealed class Logger
{
    private static readonly Lazy<Logger> _instance = new Lazy<Logger>(() => new Logger());
    public static Logger Instance => _instance.Value;
    private Logger() { }
}

// Usage
Logger.Instance.LogInfo("Message", "Source");
```

**Pros**: Single instance, global access, lazy initialization  
**Cons**: Hard to test, global state

---

## 2️⃣ Factory Pattern

**Intent**: Define an interface for creating objects, but let subclasses decide which class to instantiate.

**Structure**:
```
┌─────────────┐
│  BaseRoom   │◄──┐
└─────────────┘   │
       △          │
       │          │
┌──────┴───────┐  │
│ SingleRoom   │  │
│ DoubleRoom   │  │
│ SuiteRoom    │  │
└──────────────┘  │
                  │
┌─────────────┐   │
│RoomFactory  │───┘
├─────────────┤
│+CreateRoom()│
└─────────────┘
```

**Code Example**:
```csharp
public BaseRoom CreateRoom(RoomType type, string number, int floor)
{
    return type switch
    {
        RoomType.Single => new SingleRoom(),
        RoomType.Double => new DoubleRoom(),
        _ => throw new ArgumentException()
    };
}

// Usage
var room = RoomFactory.Instance.CreateRoom(RoomType.Single, "101", 1);
```

**Pros**: Loose coupling, easy to extend  
**Cons**: More classes to maintain

---

## 3️⃣ Repository Pattern

**Intent**: Mediate between domain and data mapping layers using a collection-like interface.

**Structure**:
```
┌──────────────────┐
│   IRepository    │
└────────△─────────┘
         │
┌────────┴─────────┐
│  Repository<T>   │
└────────△─────────┘
         │
┌────────┴─────────┐
│ RoomRepository   │
└──────────────────┘
```

**Code Example**:
```csharp
public interface IRepository<T>
{
    T Get(Expression<Func<T, bool>> filter);
    IEnumerable<T> GetAll();
    void Add(T entity);
    void Remove(T entity);
}

// Usage
var room = _roomRepository.Get(r => r.Id == id);
```

**Pros**: Testability, separation of concerns  
**Cons**: Extra layer, potential over-engineering

---

## 4️⃣ Decorator Pattern

**Intent**: Attach additional responsibilities to an object dynamically.

**Structure**:
```
┌──────────────────┐
│  IPaymentService │
└────────△─────────┘
         │
    ┌────┴─────┬──────────────┬───────────────┐
    │          │              │               │
┌───┴────┐ ┌──┴──────┐  ┌───┴────────┐ ┌───┴─────────┐
│Payment │ │ Logged  │  │  Cached    │ │   Your      │
│Service │ │ Payment │  │  Payment   │ │  Decorator  │
└────────┘ │ Service │  │  Service   │ └─────────────┘
           └─────────┘  └────────────┘
```

**Code Example**:
```csharp
public class LoggedPaymentService : IPaymentService
{
    private readonly IPaymentService _service;
    
    public IEnumerable<Payment> GetAllPayments()
    {
        Logger.Instance.LogInfo("GetAllPayments called");
        return _service.GetAllPayments();
    }
}

// Usage - Stack decorators
IPaymentService service = new PaymentService(repo);
service = new LoggedPaymentService(service);
service = new CachedPaymentService(service);
```

**Pros**: Flexible, runtime composition  
**Cons**: Many small objects, complexity

---

## 5️⃣ Proxy Pattern

**Intent**: Provide a surrogate or placeholder to control access to an object.

**Structure**:
```
┌──────────────┐
│ IRoomService │
└──────△───────┘
       │
   ┌───┴─────┬──────────────┐
   │         │              │
┌──┴───┐ ┌──┴─────────┐ ┌─┴──────┐
│Room  │ │RoomService │ │  Your  │
│Service│ │   Proxy    │ │ Proxy  │
└──────┘ └────────────┘ └────────┘
```

**Types**:
- **Protection Proxy**: Access control
- **Virtual Proxy**: Lazy loading, caching
- **Logging Proxy**: Audit trail

**Code Example**:
```csharp
public class RoomServiceProxy : IRoomServiceProxy
{
    private readonly IRoomService _realService;
    private readonly AccessLevel _accessLevel;
    private List<Room>? _cache;
    
    public IEnumerable<Room> GetAllRooms()
    {
        // Access control
        if (!HasReadAccess()) return Enumerable.Empty<Room>();
        
        // Caching
        if (_cache != null) return _cache;
        
        // Load and cache
        _cache = _realService.GetAllRooms().ToList();
        
        // Log
        Logger.Instance.LogInfo("GetAllRooms called");
        
        return _cache;
    }
}
```

**Pros**: Security, performance, logging  
**Cons**: Additional layer, latency

---

## 6️⃣ Strategy Pattern

**Intent**: Define a family of algorithms, encapsulate each one, and make them interchangeable.

**Structure**:
```
┌────────────────┐
│ PaymentContext │──►┌──────────────────┐
└────────────────┘   │IPaymentStrategy  │
                     └────────△─────────┘
                              │
           ┌──────────────────┼──────────────────┐
           │                  │                  │
    ┌──────┴──────┐   ┌──────┴──────┐   ┌──────┴──────┐
    │    Cash     │   │CreditCard   │   │BankTransfer │
    │  Strategy   │   │  Strategy   │   │  Strategy   │
    └─────────────┘   └─────────────┘   └─────────────┘
```

**Code Example**:
```csharp
public interface IPaymentStrategy
{
    PaymentResult ProcessPayment(decimal amount, Payment payment);
}

public class PaymentContext
{
    private IPaymentStrategy _strategy;
    
    public void SetStrategy(IPaymentStrategy strategy)
    {
        _strategy = strategy;
    }
    
    public PaymentResult Execute(decimal amount, Payment payment)
    {
        return _strategy.ProcessPayment(amount, payment);
    }
}

// Usage
var context = new PaymentContext();
context.SetStrategy(new CreditCardPaymentStrategy());
var result = context.Execute(1000000, payment);
```

**Pros**: Flexible algorithms, eliminates conditionals  
**Cons**: More objects, client must know strategies

---

## 7️⃣ MVC Pattern

**Intent**: Separate application into Model, View, and Controller.

**Structure**:
```
┌────────┐    ┌────────────┐    ┌──────┐
│ Model  │◄───│ Controller │───►│ View │
└────────┘    └────────────┘    └──────┘
     │              │                │
     └──────────────┴────────────────┘
            Updates
```

**Components**:
- **Model**: Data and business logic
- **View**: UI representation
- **Controller**: Handles input, updates model, returns view

**Code Example**:
```csharp
// Model
public class Room { ... }

// Controller
public class RoomController : Controller
{
    public IActionResult Index()
    {
        var rooms = _roomService.GetAllRooms();
        return View(rooms);
    }
}

// View (Razor)
@model List<Room>
@foreach (var room in Model)
{
    <div>@room.RoomNumber</div>
}
```

**Pros**: Separation of concerns, testability  
**Cons**: Complexity for simple apps

---

## 8️⃣ Service Layer Pattern

**Intent**: Define an application's boundary with a layer of services.

**Structure**:
```
┌────────────┐
│ Controller │
└─────┬──────┘
      │
      ▼
┌─────────────┐
│   Service   │──► Business Logic
└─────┬───────┘
      │
      ▼
┌─────────────┐
│ Repository  │──► Data Access
└─────────────┘
```

**Code Example**:
```csharp
public interface IRoomService
{
    IEnumerable<Room> GetAllRooms();
    bool CreateRoom(Room room);
}

public class RoomService : IRoomService
{
    private readonly IRoomRepository _repo;
    
    public bool CreateRoom(Room room)
    {
        // Business logic
        if (!ValidateRoom(room)) return false;
        
        // Data access
        _repo.Add(room);
        _repo.Save();
        
        return true;
    }
}
```

**Pros**: Thin controllers, reusable logic  
**Cons**: Additional layer

---

## 🔄 Pattern Interactions

### Complete Flow Example: Create a Booking

```
User Request
    ↓
┌─────────────────────┐
│   Controller (MVC)  │
└──────────┬──────────┘
           ↓
┌─────────────────────┐
│ BookingServiceProxy │──► Proxy Pattern (Access Control)
└──────────┬──────────┘
           ↓
┌─────────────────────┐
│  BookingService     │──► Service Layer
└──────────┬──────────┘
           ↓
┌─────────────────────┐
│ PaymentContext      │──► Strategy Pattern
└──────────┬──────────┘
           ↓
┌─────────────────────┐
│ PaymentStrategy     │──► Strategy Implementation
└──────────┬──────────┘
           ↓
┌─────────────────────┐
│  PaymentService     │──► Service Layer
└──────────┬──────────┘
           ↓
┌─────────────────────┐
│LoggedPaymentService │──► Decorator Pattern
└──────────┬──────────┘
           ↓
┌─────────────────────┐
│ PaymentRepository   │──► Repository Pattern
└──────────┬──────────┘
           ↓
┌─────────────────────┐
│   DbContext (EF)    │
└──────────┬──────────┘
           ↓
       Database

Logger.Instance (Singleton) logs throughout
```

---

## 📚 When to Use Each Pattern

| Pattern | Use When You Need |
|---------|-------------------|
| **Singleton** | One instance, global access |
| **Factory** | Create objects without specifying exact class |
| **Repository** | Abstract data access layer |
| **Decorator** | Add responsibilities dynamically |
| **Proxy** | Control access, add caching/logging |
| **Strategy** | Switch algorithms at runtime |
| **MVC** | Web application with UI |
| **Service Layer** | Complex business logic |

---

## ✅ Best Practices

### DO
- ✅ Use patterns when they solve a problem
- ✅ Keep patterns simple
- ✅ Document pattern usage
- ✅ Combine patterns when needed
- ✅ Follow SOLID principles

### DON'T
- ❌ Use patterns just because
- ❌ Over-engineer simple solutions
- ❌ Force patterns where they don't fit
- ❌ Forget about readability
- ❌ Ignore performance implications

---

## 🎯 Pattern Selection Guide

```
Need global access? ──► Singleton
Need to create objects? ──► Factory
Need data abstraction? ──► Repository
Need to add features? ──► Decorator
Need access control? ──► Proxy
Need algorithm selection? ──► Strategy
Building web app? ──► MVC
Need business logic layer? ──► Service Layer
```

---

## 📖 Further Reading

- **Books**:
  - Design Patterns: Elements of Reusable Object-Oriented Software (Gang of Four)
  - Head First Design Patterns
  - Patterns of Enterprise Application Architecture (Martin Fowler)

- **Online**:
  - [Refactoring Guru](https://refactoring.guru/design-patterns)
  - [Microsoft Docs - Design Patterns](https://docs.microsoft.com/en-us/azure/architecture/patterns/)
  - [Source Making](https://sourcemaking.com/design_patterns)

---

**Version**: 2.0  
**Last Updated**: October 10, 2025  
**Total Patterns**: 8  
**Status**: ✅ Complete

**Note**: This is a living document. Patterns may be added or updated as the project evolves.
