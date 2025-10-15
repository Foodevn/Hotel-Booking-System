# DECORATOR PATTERN - TÍNH GIÁ PHÒNG

## Tổng quan

Decorator Pattern được áp dụng để tính giá phòng khách sạn với các dịch vụ bổ sung một cách linh hoạt.

## Cấu trúc

```
IRoomPricing (Interface)
    ├── BaseRoomPricing (Concrete Component)
    └── RoomPricingDecorator (Abstract Decorator)
            ├── BreakfastDecorator
            ├── ExtraBedDecorator
            ├── LateCheckoutDecorator
            ├── AirportPickupDecorator
            └── SpaServiceDecorator
```

## Các thành phần

### 1. Interface: IRoomPricing
- `CalculatePrice()`: Tính tổng giá
- `GetDescription()`: Mô tả chi tiết

### 2. Concrete Component: BaseRoomPricing
- Tính giá phòng cơ bản: `Price × NumberOfNights`

### 3. Abstract Decorator: RoomPricingDecorator
- Base class cho tất cả decorators
- Wrap IRoomPricing object

### 4. Concrete Decorators

#### BreakfastDecorator
- **Phí:** 100,000 VNĐ/người/ngày (mặc định)
- **Tính toán:** `basePrice + (breakfastPrice × numberOfGuests)`

#### ExtraBedDecorator
- **Phí:** 150,000 VNĐ/giường/đêm (mặc định)
- **Tính toán:** `basePrice + (extraBedPrice × numberOfBeds)`

#### LateCheckoutDecorator
- **Phí:** 200,000 VNĐ (mặc định)
- **Tính toán:** `basePrice + lateCheckoutFee`

#### AirportPickupDecorator
- **Phí:** 300,000 VNĐ (mặc định)
- **Tính toán:** `basePrice + pickupFee`

#### SpaServiceDecorator
- **Phí:** 500,000 VNĐ/buổi (mặc định)
- **Tính toán:** `basePrice + (spaPrice × numberOfSessions)`

## Cách sử dụng

### Ví dụ 1: Tất cả dịch vụ

```csharp
// Phòng Deluxe, 3 đêm, giá 1,000,000/đêm
var room = new Room { Price = 1000000, Type = "Deluxe" };
IRoomPricing pricing = new BaseRoomPricing(room, 3);

// Thêm từng dịch vụ
pricing = new BreakfastDecorator(pricing, numberOfGuests: 2);
pricing = new ExtraBedDecorator(pricing, numberOfExtraBeds: 1);
pricing = new LateCheckoutDecorator(pricing);
pricing = new AirportPickupDecorator(pricing);
pricing = new SpaServiceDecorator(pricing, numberOfSessions: 2);

// Kết quả
decimal total = pricing.CalculatePrice(); // 5,050,000 VNĐ
string desc = pricing.GetDescription();
```

**Tính toán chi tiết:**
- Giá phòng cơ bản: 1,000,000 × 3 = 3,000,000 VNĐ
- Ăn sáng: 100,000 × 2 = 200,000 VNĐ
- Giường phụ: 150,000 × 1 = 150,000 VNĐ
- Checkout muộn: 200,000 VNĐ
- Đón sân bay: 300,000 VNĐ
- Spa: 500,000 × 2 = 1,000,000 VNĐ
- **TỔNG: 4,850,000 VNĐ**

### Ví dụ 2: Combo đơn giản

```csharp
IRoomPricing pricing = new BaseRoomPricing(room, 3);
pricing = new BreakfastDecorator(pricing, 2);
pricing = new LateCheckoutDecorator(pricing);

decimal total = pricing.CalculatePrice(); // 3,400,000 VNĐ
```

## Demo

Truy cập: `/PricingDemo/CalculatePrice`

Trang demo hiển thị:
- Giá từng bước khi thêm dịch vụ
- Mô tả chi tiết
- So sánh các combo khác nhau

## API Endpoint

```http
POST /PricingDemo/CalculateDynamicPrice
Content-Type: application/json

{
    "basePrice": 1000000,
    "numberOfNights": 3,
    "includeBreakfast": true,
    "numberOfGuests": 2,
    "includeExtraBed": true,
    "numberOfExtraBeds": 1,
    "includeLateCheckout": true,
    "includeAirportPickup": false,
    "includeSpa": false
}
```

**Response:**
```json
{
    "success": true,
    "totalPrice": 3550000,
    "description": "Demo - Standard (3 đêm) + Ăn sáng (2 người x 100,000đ) + Giường phụ (1 giường x 150,000đ) + Checkout muộn (200,000đ)",
    "formattedPrice": "3,550,000 VNĐ"
}
```

## Lợi ích

✅ **Linh hoạt:** Dễ dàng thêm/bỏ services  
✅ **Mở rộng:** Thêm decorator mới không ảnh hưởng code cũ  
✅ **Rõ ràng:** Mỗi decorator có trách nhiệm riêng  
✅ **Tái sử dụng:** Kết hợp decorators theo nhiều cách  
✅ **SOLID:** Tuân thủ Open/Closed Principle  

## Mở rộng

Có thể thêm các decorators mới:
- `MinibarDecorator`: Phí minibar
- `LaundryDecorator`: Phí giặt là
- `PetServiceDecorator`: Phí thú cưng
- `RoomServiceDecorator`: Phí room service
- `GymAccessDecorator`: Phí phòng gym VIP

## Files

```
Services/
├── Pricing/
│   ├── IRoomPricing.cs
│   ├── BaseRoomPricing.cs
│   ├── RoomPricingDecorator.cs
│   └── Decorators/
│       ├── BreakfastDecorator.cs
│       ├── ExtraBedDecorator.cs
│       ├── LateCheckoutDecorator.cs
│       ├── AirportPickupDecorator.cs
│       └── SpaServiceDecorator.cs
Controllers/
└── PricingDemoController.cs
Views/
└── PricingDemo/
    └── CalculatePrice.cshtml
```

---

**Decorator Pattern:** Thêm tính năng động mà không thay đổi cấu trúc gốc! 🎨
