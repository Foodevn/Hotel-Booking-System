# Room Factory - Factory Design Pattern

## 📋 Tổng quan

**RoomFactory** là implementation của **Factory Design Pattern** trong hệ thống Hotel Booking. Pattern này giúp tạo các đối tượng phòng khác nhau một cách linh hoạt và dễ bảo trì.

## 🎯 Factory Design Pattern

### Định nghĩa
Factory Pattern là một Creational Design Pattern cung cấp interface để tạo đối tượng trong superclass, nhưng cho phép subclass quyết định loại đối tượng nào sẽ được tạo.

### Đặc điểm
- **Encapsulation**: Ẩn logic tạo đối tượng phức tạp
- **Abstraction**: Client không cần biết concrete class
- **Loose Coupling**: Giảm sự phụ thuộc giữa các class
- **Single Responsibility**: Factory chỉ chịu trách nhiệm tạo đối tượng

## 🏗️ Cấu trúc

### Class Diagram
```
BaseRoom (Abstract)
    ├── SingleRoom
    ├── DoubleRoom
    ├── SuiteRoom
    ├── DeluxeRoom
    └── PresidentialRoom

RoomFactory
    └── CreateRoom() methods
```

### Components

#### 1. BaseRoom (Abstract Base Class)
```csharp
public abstract class BaseRoom
{
    public string RoomNumber { get; set; }
    public string Type { get; set; }
    public decimal Price { get; set; }
    public int MaxOccupancy { get; set; }
    public List<string> Amenities { get; set; }
    
    public abstract void Initialize();
    public virtual decimal CalculatePrice(int nights, decimal discount);
    public virtual string GetRoomDetails();
}
```

#### 2. Concrete Room Classes
- **SingleRoom**: Phòng đơn (500k/đêm)
- **DoubleRoom**: Phòng đôi (800k/đêm)
- **SuiteRoom**: Phòng Suite (1.5M/đêm)
- **DeluxeRoom**: Phòng Deluxe (1.2M/đêm)
- **PresidentialRoom**: Phòng Presidential (3M/đêm)

#### 3. RoomFactory (Singleton)
```csharp
public class RoomFactory
{
    private static readonly Lazy<RoomFactory> _instance;
    public static RoomFactory Instance => _instance.Value;
    
    public BaseRoom CreateRoom(RoomType type, string number, int floor);
    public List<BaseRoom> CreateRooms(RoomType type, int count, int floor);
    public List<BaseRoom> CreateFloor(int floor, Dictionary<RoomType, int> distribution);
    public List<BaseRoom> CreateHotel(int numberOfFloors);
}
```

## 💡 Cách sử dụng

### 1. Tạo một phòng đơn lẻ
```csharp
// Sử dụng enum RoomType
var singleRoom = RoomFactory.Instance.CreateRoom(RoomType.Single, "101", 1);

// Sử dụng string
var doubleRoom = RoomFactory.Instance.CreateRoom("Double", "201", 2);

// Xem thông tin phòng
string details = singleRoom.GetRoomDetails();
```

### 2. Tạo nhiều phòng cùng loại
```csharp
// Tạo 5 phòng Suite từ tầng 3
var suiteRooms = RoomFactory.Instance.CreateRooms(RoomType.Suite, 5, 3);

// Result: 5 rooms - 301, 302, 303, 304, 305
```

### 3. Tạo một tầng với mix rooms
```csharp
// Định nghĩa phân bổ phòng
var distribution = new Dictionary<RoomType, int>
{
    { RoomType.Single, 3 },    // 3 phòng đơn
    { RoomType.Double, 4 },    // 4 phòng đôi
    { RoomType.Suite, 2 }      // 2 phòng suite
};

// Tạo tầng 3
var floorRooms = RoomFactory.Instance.CreateFloor(3, distribution);

// Result: 9 rooms total - 301-309 với các loại khác nhau
```

### 4. Tạo toàn bộ khách sạn
```csharp
// Tạo khách sạn 10 tầng với phân bổ tự động
var allRooms = RoomFactory.Instance.CreateHotel(10);

// Tự động phân bổ:
// - Tầng thấp: Single & Double
// - Tầng cao: Suite & Deluxe
// - Tầng cao nhất: Presidential & Suite
```

### 5. Tính giá phòng
```csharp
var room = RoomFactory.Instance.CreateRoom(RoomType.Double, "201", 2);

// Tính giá 3 đêm không giảm
decimal price1 = room.CalculatePrice(3, 0);  // 2,400,000 VNĐ

// Tính giá 3 đêm giảm 10%
decimal price2 = room.CalculatePrice(3, 10); // 2,160,000 VNĐ
```

### 6. Convert sang Entity để lưu database
```csharp
var baseRoom = RoomFactory.Instance.CreateRoom(RoomType.Suite, "501", 5);

// Convert sang Room entity
Room roomEntity = RoomFactory.Instance.ConvertToEntity(baseRoom);

// Hoặc convert nhiều rooms
List<Room> entities = RoomFactory.Instance.ConvertToEntities(baseRoomList);
```

## 🏨 Chi tiết các loại phòng

### Single Room (Phòng đơn)
- **Giá**: 500,000 VNĐ/đêm
- **Sức chứa**: 1 người
- **Diện tích**: 20m²
- **Giường**: Giường đơn
- **Tiện nghi**: 6 items (WiFi, TV, AC, Mini fridge, Desk, Private bathroom)

### Double Room (Phòng đôi)
- **Giá**: 800,000 VNĐ/đêm
- **Sức chứa**: 2 người
- **Diện tích**: 30m²
- **Giường**: King Size
- **Ban công**: Có
- **Tiện nghi**: 9 items (WiFi, TV 42", AC, Fridge, Minibar, Desk, Bathtub, Hair dryer, Safe)

### Suite Room (Phòng Suite)
- **Giá**: 1,500,000 VNĐ/đêm
- **Sức chứa**: 4 người
- **Diện tích**: 50m²
- **Giường**: 1 King + 1 Single
- **View**: Sea view
- **Đặc biệt**: Phòng khách riêng, Jacuzzi
- **Tiện nghi**: 12 items cao cấp

### Deluxe Room (Phòng Deluxe)
- **Giá**: 1,200,000 VNĐ/đêm
- **Sức chứa**: 3 người
- **Diện tích**: 40m²
- **Giường**: King + Sofa bed
- **View**: Sea view
- **Đặc biệt**: Khu tiếp khách riêng
- **Tiện nghi**: 12 items

### Presidential Room (Phòng Presidential)
- **Giá**: 3,000,000 VNĐ/đêm (+ 500k butler service)
- **Sức chứa**: 6 người
- **Diện tích**: 100m²
- **Giường**: 2 King Size
- **Đặc biệt**: 
  - 2 phòng ngủ riêng
  - 2 phòng tắm với Jacuzzi
  - Phòng khách rộng
  - Butler service 24/7
  - Ban công 180° view
- **Tiện nghi**: 17+ items luxury

## 🎨 Ưu điểm của Factory Pattern

### 1. Open/Closed Principle
- Mở cho mở rộng (thêm loại phòng mới)
- Đóng cho sửa đổi (không cần sửa code cũ)

### 2. Single Responsibility
- Factory chỉ lo việc tạo đối tượng
- Room classes chỉ lo business logic của từng loại

### 3. Loose Coupling
```csharp
// Client code không phụ thuộc vào concrete class
BaseRoom room = RoomFactory.Instance.CreateRoom(type, number, floor);
// Thay vì:
// SingleRoom room = new SingleRoom(); // Tight coupling!
```

### 4. Dễ bảo trì
- Thêm loại phòng mới: chỉ cần tạo class mới
- Không cần sửa client code
- Centralized creation logic

### 5. Consistent Initialization
- Tất cả rooms được init đúng cách
- Không bỏ sót amenities
- Tự động set properties dựa vào floor

## 🔧 Mở rộng

### Thêm loại phòng mới

#### Bước 1: Tạo Concrete Class
```csharp
public class FamilyRoom : BaseRoom
{
    public FamilyRoom()
    {
        Type = "Family";
        Initialize();
    }

    public override void Initialize()
    {
        Price = 2000000;
        MaxOccupancy = 5;
        AreaInSquareMeters = 60;
        // ... set amenities
    }
}
```

#### Bước 2: Thêm vào Enum
```csharp
public enum RoomType
{
    Single,
    Double,
    Suite,
    Deluxe,
    Presidential,
    Family  // New!
}
```

#### Bước 3: Cập nhật Factory
```csharp
public BaseRoom CreateRoom(RoomType roomType, string roomNumber, int floor = 1)
{
    switch (roomType)
    {
        // ... existing cases
        case RoomType.Family:
            room = new FamilyRoom();
            break;
    }
}
```

## 📊 Demo & Testing

### Web Interface
- URL: `/RoomFactory/Index` (Admin only)
- Tính năng:
  - Tạo từng loại phòng
  - So sánh tất cả loại
  - Tính giá với discount
  - Tạo tầng/khách sạn
  - View code examples

### Unit Test Example
```csharp
[Fact]
public void CreateRoom_ShouldReturnCorrectType()
{
    // Arrange
    var factory = RoomFactory.Instance;
    
    // Act
    var room = factory.CreateRoom(RoomType.Double, "201", 2);
    
    // Assert
    Assert.Equal("Double", room.Type);
    Assert.Equal("201", room.RoomNumber);
    Assert.Equal(800000, room.Price);
}
```

## 📝 Best Practices

1. **Luôn sử dụng Factory**: Không tạo room trực tiếp bằng `new`
2. **Validate input**: Factory nên validate roomNumber, floor
3. **Logging**: Log mọi room creation để audit
4. **Immutability**: Sau khi tạo, không nên thay đổi Type
5. **Caching**: Có thể cache created rooms nếu cần

## 🔗 Related Patterns

- **Singleton**: RoomFactory sử dụng Singleton
- **Builder**: Có thể combine với Builder cho complex initialization
- **Abstract Factory**: Có thể mở rộng thành Abstract Factory cho nhiều hotel brands

## 📚 Tài liệu tham khảo

- [Factory Method Pattern - Refactoring Guru](https://refactoring.guru/design-patterns/factory-method)
- [Factory Pattern - Microsoft Docs](https://docs.microsoft.com/en-us/dotnet/standard/design-guidelines/factory)
- [Design Patterns: Elements of Reusable Object-Oriented Software](https://en.wikipedia.org/wiki/Design_Patterns)
