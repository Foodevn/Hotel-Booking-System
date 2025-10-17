# 📚 Tính Năng Đặt Phòng - Customer Module

## 🎯 Tổng Quan

Module đặt phòng cho phép khách hàng tìm kiếm, đặt và quản lý các booking của mình một cách dễ dàng.

## ✨ Các Tính Năng Chính

### 1. 🔍 Tìm Kiếm Phòng Trống
- **Endpoint**: `/Customer/BookRoom`
- **Chức năng**:
  - Tìm kiếm phòng theo ngày nhận và ngày trả
  - Hiển thị danh sách phòng có sẵn
  - Tính toán tự động tổng tiền dựa trên số đêm
  - Kiểm tra tính khả dụng của phòng real-time

### 2. ✅ Xác Nhận Đặt Phòng
- **Endpoint**: `/Customer/ConfirmBooking`
- **Chức năng**:
  - Hiển thị chi tiết thông tin phòng
  - Xem bảng tính giá chi tiết
  - Xác nhận booking với một click

### 3. 📋 Quản Lý Booking
- **Endpoint**: `/Customer/MyBookings`
- **Chức năng**:
  - Xem danh sách tất cả booking
  - Phân loại theo trạng thái (Pending, Confirmed, Cancelled, Completed)
  - Hủy booking
  - Xem thông tin thanh toán

### 4. 💳 Thông Tin Thanh Toán
- **Endpoint**: `/Customer/PaymentInfo`
- **Chức năng**:
  - Hiển thị chi tiết đặt phòng
  - Hướng dẫn thanh toán
  - Thông tin chuyển khoản

## 🏗️ Kiến Trúc

### Service Layer
```
BookingService (IBookingService)
├── GetAvailableRooms(checkIn, checkOut)
├── CreateBooking(booking, out errorMessage)
├── GetCustomerBookings(userId)
├── GetBookingById(bookingId, userId)
├── CancelBooking(bookingId, userId, out errorMessage)
├── CalculateTotalPrice(roomId, checkIn, checkOut)
├── IsRoomAvailable(roomId, checkIn, checkOut)
├── GetAllBookings()
└── UpdateBookingStatus(bookingId, newStatus)
```

### ViewModels
- **BookingViewModel**: Form đặt phòng và tìm kiếm
- **CustomerBookingsViewModel**: Danh sách booking
- **BookingDetailViewModel**: Chi tiết booking

### Views
- **BookRoom.cshtml**: Tìm kiếm và đặt phòng
- **ConfirmBooking.cshtml**: Xác nhận đặt phòng
- **MyBookings.cshtml**: Danh sách booking
- **PaymentInfo.cshtml**: Thông tin thanh toán

## 📝 Quy Trình Đặt Phòng

```mermaid
graph TD
    A[Customer Login] --> B[Chọn Đặt Phòng]
    B --> C[Nhập Ngày Check-in/Check-out]
    C --> D[Tìm Kiếm Phòng Trống]
    D --> E{Có phòng?}
    E -->|Không| C
    E -->|Có| F[Chọn Phòng]
    F --> G[Xem Chi Tiết & Giá]
    G --> H[Xác Nhận Đặt]
    H --> I[Tạo Booking]
    I --> J[Hiển thị Thông Tin Thanh Toán]
    J --> K[Hoàn Tất]
```

## 🔐 Validation & Business Rules

### 1. Kiểm Tra Ngày
```csharp
// Ngày check-out phải sau check-in
if (checkInDate >= checkOutDate)
    return "Ngày trả phòng phải sau ngày nhận phòng!";

// Không được đặt trong quá khứ
if (checkInDate < DateTime.Today)
    return "Ngày nhận phòng không thể là ngày trong quá khứ!";
```

### 2. Kiểm Tra Phòng Trống
```csharp
public bool IsRoomAvailable(int roomId, DateTime checkIn, DateTime checkOut)
{
    // 1. Kiểm tra phòng tồn tại và status = "Available"
    // 2. Kiểm tra không có booking trùng thời gian
    // 3. Return true nếu phòng còn trống
}
```

### 3. Tính Toán Giá
```csharp
TotalPrice = Room.Price × NumberOfNights
NumberOfNights = (CheckOutDate - CheckInDate).Days
```

## 🎨 UI/UX Features

### 1. Card-Based Layout
- Hiển thị phòng dưới dạng card đẹp mắt
- Hover effects cho trải nghiệm tốt hơn
- Responsive design

### 2. Status Badges
- **Pending** (⏳): Chờ thanh toán
- **Confirmed** (✅): Đã xác nhận
- **Cancelled** (❌): Đã hủy
- **Completed** (✔️): Hoàn thành

### 3. Icons & Colors
- Font Awesome icons cho các trạng thái
- Bootstrap color scheme
- Semantic colors cho status

## 📊 Database Schema

### Booking Table
```sql
Booking
├── Id (PK)
├── UserId (FK -> User)
├── RoomId (FK -> Room)
├── CheckInDate
├── CheckOutDate
├── Status (Pending/Confirmed/Cancelled/Completed)
└── Payment (1-1 relationship)
```

## 🔧 Configuration

### 1. Đăng Ký Services (Program.cs)
```csharp
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
```

### 2. Authorization
```csharp
[Authorize(Roles = "Customer")]
public class CustomerController : Controller
```

## 🧪 Testing Checklist

- [ ] Tìm kiếm phòng với ngày hợp lệ
- [ ] Validation ngày check-in/check-out
- [ ] Kiểm tra phòng trống chính xác
- [ ] Tính toán giá đúng
- [ ] Tạo booking thành công
- [ ] Hủy booking
- [ ] Hiển thị danh sách booking
- [ ] Phân quyền Customer only
- [ ] Responsive trên mobile
- [ ] Error handling

## 🚀 Cách Sử Dụng

### Khách Hàng

1. **Đăng nhập** với tài khoản Customer
2. Vào **Dashboard** → Click **"Đặt phòng ngay"**
3. Chọn **ngày check-in** và **check-out**
4. Click **"Tìm kiếm"**
5. Chọn phòng từ danh sách → Click **"Đặt Phòng"**
6. Xem lại thông tin → Click **"Xác Nhận Đặt Phòng"**
7. Xem **thông tin thanh toán** và hoàn tất

### Xem Lịch Sử

1. Vào **Dashboard** → Click **"Xem đặt phòng"**
2. Xem danh sách tất cả booking
3. Click **"Hủy Đặt Phòng"** nếu cần

## 📈 Mở Rộng Trong Tương Lai

### Tính năng có thể thêm:
- [ ] Payment Gateway integration (VNPay, Momo, etc.)
- [ ] Email notification khi đặt phòng
- [ ] SMS confirmation
- [ ] Review & Rating system
- [ ] Promotion/Discount codes
- [ ] Room upgrade options
- [ ] Guest information management
- [ ] PDF invoice generation
- [ ] Cancellation policy với refund
- [ ] Multi-room booking

## 🐛 Troubleshooting

### Lỗi thường gặp:

**1. Không tìm thấy phòng trống**
- Kiểm tra ngày có hợp lệ không
- Đảm bảo có phòng với status = "Available"
- Xem có booking trùng lịch không

**2. Không tạo được booking**
- Kiểm tra user đã login chưa
- Verify phòng còn available
- Check database connection

**3. Lỗi hiển thị**
- Clear browser cache
- Kiểm tra bootstrap CSS/JS đã load chưa
- Xem console log để debug

## 📞 Support

Nếu có vấn đề, vui lòng:
1. Kiểm tra logs tại `Logs/log_YYYYMMDD.txt`
2. Xem console output
3. Contact admin

---

**Phiên bản**: 1.0  
**Ngày cập nhật**: 2025-10-08  
**Developer**: Hotel Booking System Team
