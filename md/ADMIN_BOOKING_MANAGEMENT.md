# 🎯 Tính Năng Quản Lý Đặt Phòng - Admin Module

## 📋 Tổng Quan

Module quản lý đặt phòng cho phép Admin xem, quản lý và cập nhật trạng thái tất cả các booking trong hệ thống.

## ✨ Các Tính Năng Chính

### 1. 📊 Dashboard Admin
- **Endpoint**: `/Admin/Index`
- **Chức năng**:
  - Hiển thị thống kê tổng quan:
    - Tổng số phòng & phòng trống
    - Tổng booking & booking chờ xử lý
    - Số lượng khách hàng
    - Tỷ lệ lấp đầy phòng
  - Hiển thị 5 booking gần nhất
  - Quick links đến các chức năng quản lý

### 2. 📋 Quản Lý Bookings
- **Endpoint**: `/Admin/ManageBookings`
- **Chức năng**:
  - Xem danh sách tất cả bookings
  - Thống kê theo trạng thái:
    - Pending (Chờ xử lý)
    - Confirmed (Đã xác nhận)
    - Completed (Hoàn thành)
    - Cancelled (Đã hủy)
  - Bộ lọc đa điều kiện:
    - Theo trạng thái
    - Theo tên khách hàng hoặc số phòng
    - Theo khoảng thời gian
  - Cập nhật trạng thái nhanh
  - Xem chi tiết booking

### 3. 🔍 Chi Tiết Booking
- **Endpoint**: `/Admin/BookingDetails/{id}`
- **Chức năng**:
  - Xem đầy đủ thông tin booking
  - Thông tin phòng
  - Thông tin khách hàng
  - Thông tin thanh toán (nếu có)
  - Cập nhật trạng thái:
    - Pending → Confirmed hoặc Cancelled
    - Confirmed → Completed
  - Tính toán chi tiết giá

### 4. ⚙️ Cập Nhật Trạng Thái
- **Endpoint**: `/Admin/UpdateBookingStatus` (POST)
- **Chức năng**:
  - Cập nhật trạng thái booking
  - Ghi log hành động
  - Validation business rules

## 🏗️ Kiến Trúc

### Controller Actions
```csharp
AdminController
├── Index() - Dashboard với statistics
├── ManageBookings(filters) - Danh sách bookings với filter
├── BookingDetails(id) - Chi tiết booking
└── UpdateBookingStatus(bookingId, newStatus) - Cập nhật status
```

### ViewModels
```csharp
AdminDashboardViewModel
├── TotalRooms
├── AvailableRooms
├── TotalBookings
├── PendingBookings
├── ConfirmedBookings
├── TotalUsers
├── OccupancyRate
└── RecentBookings

AdminBookingManagementViewModel
├── Bookings (List)
├── SelectedStatus (Filter)
├── SearchTerm (Filter)
├── FromDate (Filter)
├── ToDate (Filter)
└── Statistics (Calculated)
```

### Services Used
- **IBookingService**: Tất cả logic booking
- **IRoomService**: Lấy thông tin phòng
- **IUserRepository**: Lấy thông tin khách hàng

## 📝 Quy Trình Quản Lý

### Flow Chart
```
Admin Login
    ↓
Dashboard
    ↓
View Statistics & Recent Bookings
    ↓
Click "Quản Lý Bookings"
    ↓
ManageBookings (with Filters)
    ↓
[View Details] → BookingDetails → [Update Status]
    ↓
Status Updated → Redirect to ManageBookings
    ↓
View Updated List
```

### Status Flow
```
Pending (Mới tạo)
    ├── → Confirmed (Admin xác nhận)
    │       └── → Completed (Hoàn thành)
    └── → Cancelled (Admin hủy)
```

## 🔐 Business Rules

### 1. Authorization
```csharp
[Authorize(Roles = "Admin")]
```
- Chỉ Admin mới có quyền truy cập
- Mọi action đều được log

### 2. Status Transition Rules
```csharp
Pending → Confirmed ✅
Pending → Cancelled ✅
Confirmed → Completed ✅
Confirmed → Cancelled ❌ (Không cho phép)
Completed → * ❌ (Không thể thay đổi)
Cancelled → * ❌ (Không thể thay đổi)
```

### 3. Filtering Rules
- Status filter: Exact match
- Search term: Contains (case-insensitive)
- Date range: Inclusive
- Combine filters with AND logic

## 🎨 UI Features

### Dashboard
- **Statistics Cards**: 4 màu khác nhau (Info, Success, Warning, Danger)
- **Recent Bookings Table**: Hiển thị 5 bookings mới nhất
- **Quick Actions**: Icons lớn dễ click

### ManageBookings
- **Statistics Row**: Tổng quan nhanh
- **Filter Panel**: Dễ sử dụng với nhiều tiêu chí
- **Data Table**: 
  - Responsive
  - Status badges có màu
  - Quick action buttons
  - Inline status update

### BookingDetails
- **Two-Column Layout**:
  - Left: Booking info, Room info, Payment info
  - Right: Customer info, Actions
- **Color-coded Status Badge**
- **Action Buttons**: Theo trạng thái hiện tại
- **Confirmation Dialogs**: Trước khi update status

## 📊 Statistics & Reports

### Dashboard Statistics
```csharp
TotalRooms = All rooms count
AvailableRooms = Rooms with status "Available"
OccupiedRooms = TotalRooms - AvailableRooms
OccupancyRate = (OccupiedRooms / TotalRooms) × 100

TotalBookings = All bookings count
PendingBookings = Bookings with status "Pending"
ConfirmedBookings = Bookings with status "Confirmed"
```

### Booking Management Statistics
```csharp
TotalBookings = Filtered bookings count
PendingCount = Count where Status = "Pending"
ConfirmedCount = Count where Status = "Confirmed"
CompletedCount = Count where Status = "Completed"
CancelledCount = Count where Status = "Cancelled"
```

## 🔧 Technical Implementation

### Filter Implementation
```csharp
// Base query
var bookings = _bookingService.GetAllBookings();

// Apply filters
if (!string.IsNullOrEmpty(status))
    bookings = bookings.Where(b => b.Status == status);

if (fromDate.HasValue)
    bookings = bookings.Where(b => b.CheckInDate >= fromDate.Value);

if (toDate.HasValue)
    bookings = bookings.Where(b => b.CheckOutDate <= toDate.Value);

// Search in ViewModel (after mapping)
if (!string.IsNullOrEmpty(searchTerm))
    bookings = bookings.Where(b => 
        RoomNumber.Contains(searchTerm) || 
        CustomerName.Contains(searchTerm));
```

### Status Update
```csharp
[HttpPost]
public IActionResult UpdateBookingStatus(int bookingId, string newStatus)
{
    // Log action
    Logger.Instance.LogUserAction(userId, username, "Update Status", details);
    
    // Update
    if (_bookingService.UpdateBookingStatus(bookingId, newStatus))
    {
        TempData["Success"] = "Updated successfully";
    }
    
    return RedirectToAction("ManageBookings");
}
```

## 🧪 Test Cases

### TC01: View Dashboard
- Login as Admin
- Navigate to `/Admin/Index`
- Verify statistics displayed correctly
- Verify recent bookings shown

### TC02: Filter Bookings by Status
- Go to ManageBookings
- Select "Pending" from status dropdown
- Click "Lọc"
- Verify only Pending bookings shown

### TC03: Search by Customer Name
- Go to ManageBookings
- Enter customer name in search
- Click "Lọc"
- Verify matching bookings shown

### TC04: Filter by Date Range
- Go to ManageBookings
- Select From Date and To Date
- Click "Lọc"
- Verify bookings within date range

### TC05: Update Status Pending → Confirmed
- Go to ManageBookings
- Find Pending booking
- Click Confirm button
- Verify status changed to Confirmed
- Verify success message shown

### TC06: Update Status Confirmed → Completed
- Find Confirmed booking
- Click Complete button
- Verify status changed to Completed

### TC07: View Booking Details
- Click "View Details" on any booking
- Verify all information displayed:
  - Booking info
  - Room info
  - Customer info
  - Payment info (if exists)
  - Appropriate action buttons

### TC08: Update Status from Details Page
- View booking details (Pending)
- Click "Xác Nhận Booking"
- Confirm in dialog
- Verify redirect to ManageBookings
- Verify status updated

### TC09: Cannot Update Completed Booking
- View Completed booking details
- Verify no action buttons shown
- Verify info message displayed

### TC10: Cannot Update Cancelled Booking
- Similar to TC09

## 📈 Performance Considerations

### Optimizations
- Eager loading for related entities (Room, User, Payment)
- Indexed database columns (Status, CheckInDate, UserId)
- Pagination (nếu cần cho nhiều bookings)
- Caching statistics data

### Query Efficiency
```csharp
// Good: Single query with includes
var booking = _bookingRepository
    .GetAll()
    .Include(b => b.Room)
    .Include(b => b.Payment)
    .FirstOrDefault(b => b.Id == id);

// Bad: Multiple queries (N+1 problem)
var booking = _bookingRepository.Get(b => b.Id == id);
var room = _roomRepository.Get(r => r.Id == booking.RoomId);
var payment = _paymentRepository.Get(p => p.BookingId == booking.Id);
```

## 🚀 Usage Guide

### For Admin

**1. Xem Tổng Quan**
- Login → Dashboard
- Xem statistics cards
- Check recent bookings
- Click vào card để xem chi tiết

**2. Quản Lý Bookings**
- Click "Quản Lý Bookings"
- Sử dụng bộ lọc:
  - Chọn trạng thái
  - Nhập tên khách hoặc số phòng
  - Chọn khoảng ngày
- Click "Lọc"
- Xem kết quả

**3. Cập Nhật Trạng Thái Nhanh**
- Từ danh sách bookings
- Click icon tương ứng:
  - ✅ Xác nhận (Pending)
  - ❌ Hủy (Pending)
  - ✔️✔️ Hoàn thành (Confirmed)
- Confirm trong dialog

**4. Xem Chi Tiết & Cập Nhật**
- Click icon 👁️ để xem details
- Review thông tin đầy đủ
- Click button action phù hợp
- Confirm → Redirect về list

## 📝 Logging

All admin actions are logged:
```csharp
Logger.Instance.LogUserAction(
    userId: "Admin123",
    userName: "admin@hotel.com",
    action: "Update Booking Status",
    details: "Booking ID: 45, New Status: Confirmed"
);
```

Log locations: `Logs/log_YYYYMMDD.txt`

## 🔄 Integration Points

### With Customer Module
- Customer creates booking → Admin manages it
- Admin updates status → Customer sees updated status
- Shared data models & services

### With Room Module
- Room availability affects booking
- Admin can view room details from booking
- Room status linked to booking status

### With Payment Module
- Payment info displayed in booking details
- Payment status affects booking flow
- Integration for financial reports

## 📚 Related Documentation

- **BOOKING_README.md** - Customer booking features
- **BOOKING_TEST_CASES.md** - Test cases for booking
- **ROOM_MANAGEMENT_README.md** - Room management
- **LOGGER_README.md** - Logging system

---

**Version**: 1.0  
**Last Updated**: 2025-10-08  
**Module**: Admin Booking Management  
**Status**: ✅ Complete
