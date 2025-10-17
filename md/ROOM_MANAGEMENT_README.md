# Hướng dẫn sử dụng tính năng Quản lý Phòng (Room CRUD)

## 📋 Tổng quan

Hệ thống Hotel Booking System đã được hoàn thiện với đầy đủ tính năng **CRUD** (Create, Read, Update, Delete) cho quản lý phòng khách sạn. Tính năng này áp dụng các mẫu thiết kế:
- **Repository Pattern**: Tách biệt logic truy cập dữ liệu
- **Service Layer Pattern**: Xử lý business logic
- **Factory Pattern**: Tạo phòng động với các thuộc tính tự động
- **Singleton Pattern**: Logger để ghi lại mọi thao tác

## 🚀 Truy cập hệ thống

1. **URL**: http://localhost:5032
2. **Đăng nhập với tài khoản Admin** để truy cập tính năng quản lý phòng
3. Chọn **"Quản lý phòng"** từ trang Admin Dashboard

## 📁 Các tính năng chính

### 1. 📊 Danh sách phòng (Index)
**File**: `Views/Room/Index.cshtml`

**Chức năng**:
- Hiển thị danh sách tất cả phòng với thông tin: Số phòng, Loại, Giá, Trạng thái
- Thống kê tổng quan: Tổng phòng, Phòng trống, Đang sử dụng, Bảo trì
- **Bộ lọc** tìm kiếm theo:
  - Từ khóa (số phòng)
  - Loại phòng (Single, Double, Suite, Deluxe)
  - Trạng thái (Available, Occupied, Maintenance, Reserved)
  - Khoảng giá (Min-Max)

**Hành động**:
- Xem chi tiết phòng
- Chỉnh sửa phòng
- Xóa phòng
- Đổi trạng thái nhanh

---

### 2. ➕ Tạo phòng mới (Create)
**File**: `Views/Room/Create.cshtml`

**Chức năng**:
- Form nhập thông tin phòng:
  - Số phòng (bắt buộc, tối đa 10 ký tự)
  - Loại phòng (Single/Double/Suite/Deluxe)
  - Giá phòng (100,000 - 10,000,000 VNĐ)
  - Trạng thái (Available/Occupied/Maintenance/Reserved)

**Validation**:
- Kiểm tra số phòng không trùng
- Kiểm tra khoảng giá hợp lệ
- Hiển thị thông báo lỗi/thành công

**Gợi ý**:
- Liên kết đến 2 phương thức tạo phòng khác:
  - Tạo từ Factory Pattern
  - Tạo hàng loạt

---

### 3. 🏭 Tạo phòng từ Factory Pattern (CreateFromFactory)
**File**: `Views/Room/CreateFromFactory.cshtml`

**Chức năng**:
- Sử dụng **Factory Pattern** để tạo phòng với giá trị mặc định
- Chỉ cần nhập:
  - Loại phòng
  - Số phòng
  - Tầng

**Ưu điểm**:
- Tự động thiết lập giá theo loại phòng:
  - Single: ~500,000 VNĐ
  - Double: ~800,000 VNĐ
  - Suite: ~1,500,000 VNĐ
  - Deluxe: ~2,500,000 VNĐ
- Áp dụng các thuộc tính mặc định cho từng loại

---

### 4. 📦 Tạo phòng hàng loạt (BulkCreate)
**File**: `Views/Room/BulkCreate.cshtml`

**Chức năng**:
- Tạo nhiều phòng cùng lúc (tối đa 100 phòng)
- Tự động sinh số phòng theo format: `[Tầng][Số thứ tự]`
  - Ví dụ: Tầng 2, 5 phòng → 201, 202, 203, 204, 205

**Tham số**:
- Loại phòng (Single/Double/Suite/Deluxe)
- Số lượng (1-100)
- Tầng bắt đầu (1-50)

**Xem trước**:
- Hiển thị danh sách số phòng sẽ được tạo
- Thống kê số lượng và loại phòng

**Lưu ý**:
- Nếu số phòng đã tồn tại sẽ tự động bỏ qua
- Thông báo số phòng tạo thành công/thất bại

---

### 5. ✏️ Chỉnh sửa phòng (Edit)
**File**: `Views/Room/Edit.cshtml`

**Chức năng**:
- Form chỉnh sửa thông tin phòng
- Hiển thị thông tin hiện tại
- Cho phép cập nhật:
  - Số phòng
  - Loại phòng
  - Giá
  - Trạng thái

**Hành động nhanh**:
- Đặt trống (Available)
- Đặt bảo trì (Maintenance)
- Xóa phòng

**Cảnh báo**:
- Thay đổi số phòng có thể ảnh hưởng đến booking
- Cẩn thận khi đổi trạng thái phòng đang sử dụng
- Giá mới áp dụng cho booking tiếp theo

---

### 6. 👁️ Xem chi tiết phòng (Details)
**File**: `Views/Room/Details.cshtml`

**Chức năng**:
- Hiển thị đầy đủ thông tin phòng:
  - Mã phòng, Số phòng
  - Loại phòng, Giá
  - Trạng thái (với màu sắc tương ứng)
- Mô tả chi tiết loại phòng
- Lịch sử đặt phòng (5 booking gần nhất)
- Tiện ích phòng (WiFi, TV, điều hòa...)
- Thông tin check-in/check-out

**Hành động** (dành cho Admin):
- Chỉnh sửa
- Xóa phòng

---

### 7. 🗑️ Xóa phòng (Delete)
**File**: `Views/Room/Delete.cshtml`

**Chức năng**:
- Trang xác nhận xóa phòng
- Hiển thị đầy đủ thông tin phòng cần xóa
- **Cảnh báo** về hành động không thể hoàn tác

**Cảnh báo đặc biệt**:
- Phòng đang sử dụng (Occupied) → Cảnh báo đỏ
- Phòng đã đặt (Reserved) → Cảnh báo vàng
- Hiển thị số lượng booking liên quan

**Xác nhận**:
- Checkbox xác nhận: "Tôi hiểu hành động này không thể hoàn tác"
- Nút xóa chỉ kích hoạt khi đã check

**Gợi ý thay thế**:
- Chỉnh sửa thông tin
- Đặt trạng thái bảo trì
- Đặt trạng thái trống

---

## 🔧 Kiến trúc kỹ thuật

### Controllers
**File**: `Hotel Booking System/Controllers/RoomController.cs`

**Actions**:
```csharp
- Index()                    // Danh sách + thống kê + filter
- Create() [GET/POST]        // Tạo phòng thủ công
- CreateFromFactory() [GET/POST]  // Tạo từ Factory
- BulkCreate() [GET/POST]    // Tạo hàng loạt
- Edit(id) [GET/POST]        // Chỉnh sửa
- Details(id)                // Xem chi tiết
- Delete(id) [POST]          // Xóa phòng
- ChangeStatus(id, status)   // Đổi trạng thái (AJAX)
- Statistics()               // Thống kê chi tiết
```

### Services
**File**: `Hotel Booking System/Services/RoomService.cs`

**Interface**: `IRoomService`

**Methods**:
```csharp
- GetAllRooms()
- GetRoomById(int id)
- CreateRoom(Room room)
- UpdateRoom(Room room)
- DeleteRoom(int id)
- ChangeRoomStatus(int id, string status)
- GetRoomsByType(string type)
- GetRoomsByStatus(string status)
- GetAvailableRooms()
- GetRoomManagementData(...) // Với filter
- GetStatistics()
```

### Repository
**File**: `DataAccess/Repository/RoomRepository.cs`

**Interface**: `IRoomRepository`

**Methods**: Tương tự Service + các phương thức CRUD cơ bản

### Models & ViewModels
**Files**: 
- `Models/Room.cs` - Entity
- `Models/RoomManagementViewModel.cs` - Chứa:
  - `RoomManagementViewModel` - Danh sách + filter + statistics
  - `CreateRoomViewModel` - Form tạo phòng
  - `EditRoomViewModel` - Form chỉnh sửa

### Factory Pattern
**File**: `Models/Factories/RoomFactory.cs`

**Methods**:
```csharp
- CreateRoom(type, roomNumber, floor) // Tạo 1 phòng
- CreateRooms(type, count, startFloor) // Tạo nhiều phòng
- ConvertToEntity(BaseRoom) // Chuyển BaseRoom → Room
```

---

## 📝 Logging

Mọi thao tác đều được ghi log bằng **Singleton Logger**:
- Tạo phòng
- Cập nhật phòng
- Xóa phòng
- Đổi trạng thái
- Xem danh sách/chi tiết

**File log**: `Hotel Booking System/Logs/log_YYYYMMDD.txt`

**Format**:
```
========================================
Timestamp: 2025-10-08 16:28:23.891
Level: INFO
Source: RoomController
UserId: 1 | Username: admin
Action: Create Room
Message: Created room 101 - Type: Single
========================================
```

---

## 🎨 Giao diện (UI/UX)

### Màu sắc trạng thái
- **Available (Trống)**: Xanh lá (success)
- **Occupied (Đang sử dụng)**: Đỏ (danger)
- **Maintenance (Bảo trì)**: Vàng (warning)
- **Reserved (Đã đặt)**: Xanh dương (info)

### Icons Bootstrap
- 🏠 Building: `bi-building`
- 🚪 Door: `bi-door-closed`, `bi-door-open`
- ⭐ Star: `bi-star-fill`
- 💎 Gem: `bi-gem`
- ✅ Check: `bi-check-circle`
- ⚠️ Warning: `bi-exclamation-triangle`
- ⚙️ Settings: `bi-gear-fill`

### Responsive Design
- Bootstrap 5 Grid System
- Mobile-friendly tables
- Adaptive forms

---

## 🧪 Testing

### Để test tính năng:

1. **Đăng nhập Admin**
   ```
   URL: http://localhost:5032/Account/Login
   Username: admin
   Password: admin123 (hoặc theo dữ liệu seed)
   ```

2. **Truy cập quản lý phòng**
   ```
   URL: http://localhost:5032/Room/Index
   ```

3. **Test các tính năng**:
   - ✅ Tạo phòng thủ công
   - ✅ Tạo phòng từ Factory
   - ✅ Tạo hàng loạt (5-10 phòng)
   - ✅ Xem danh sách + filter
   - ✅ Chỉnh sửa phòng
   - ✅ Xem chi tiết
   - ✅ Đổi trạng thái
   - ✅ Xóa phòng

4. **Kiểm tra Log**
   ```
   File: Hotel Booking System/Logs/log_YYYYMMDD.txt
   ```

---

## 📊 Database

### Bảng Rooms
```sql
CREATE TABLE Rooms (
    Id INT PRIMARY KEY IDENTITY,
    RoomNumber NVARCHAR(10) UNIQUE NOT NULL,
    Type NVARCHAR(50) NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    Status NVARCHAR(50) NOT NULL
)
```

### Relationships
- `Room` → `Bookings` (1-nhiều)

---

## ✨ Điểm nổi bật

1. **Design Patterns**:
   - ✅ Repository Pattern
   - ✅ Service Layer
   - ✅ Factory Pattern
   - ✅ Singleton Logger

2. **CRUD đầy đủ**:
   - ✅ Create (3 cách: Manual, Factory, Bulk)
   - ✅ Read (List, Details, Filter, Search)
   - ✅ Update (Edit, Change Status)
   - ✅ Delete (Với xác nhận)

3. **UX tốt**:
   - ✅ Validation client-side & server-side
   - ✅ Thông báo success/error
   - ✅ Xác nhận trước khi xóa
   - ✅ Gợi ý và mô tả chi tiết

4. **Logging đầy đủ**:
   - ✅ Ghi lại user, action, timestamp
   - ✅ Singleton pattern
   - ✅ File log theo ngày

5. **Security**:
   - ✅ [Authorize(Roles = "Admin")]
   - ✅ Anti-forgery token
   - ✅ Input validation

---

## 🚀 Hướng dẫn chạy

1. **Build project**:
   ```powershell
   cd "c:\Users\Administrator\source\repos\Hotel Booking System\Hotel Booking System"
   dotnet build
   ```

2. **Chạy ứng dụng**:
   ```powershell
   dotnet run
   ```

3. **Truy cập**:
   ```
   http://localhost:5032
   ```

4. **Đăng nhập Admin** và thử nghiệm tính năng quản lý phòng!

---

## 📞 Hỗ trợ

Nếu gặp lỗi, kiểm tra:
1. File log: `Hotel Booking System/Logs/log_YYYYMMDD.txt`
2. Console output khi chạy `dotnet run`
3. Browser Developer Tools (F12) → Console

---

**Chúc bạn sử dụng hệ thống thành công! 🎉**
