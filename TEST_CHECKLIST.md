# ✅ Checklist Test - Tính năng Quản lý Phòng

## 🎯 Hướng dẫn Test từng bước

### Bước 0: Khởi động hệ thống
- [ ] Chạy lệnh: `dotnet run` trong thư mục `Hotel Booking System`
- [ ] Mở browser: http://localhost:5032
- [ ] Hệ thống hiển thị trang chủ

---

## 1️⃣ Test Authentication

### Đăng nhập Admin
- [ ] Truy cập: http://localhost:5032/Account/Login
- [ ] Nhập username: `admin`
- [ ] Nhập password: `admin123` (hoặc theo seed data)
- [ ] Click "Đăng nhập"
- [ ] Kiểm tra redirect đến Admin Dashboard
- [ ] Xác nhận có menu "Quản lý phòng"

---

## 2️⃣ Test Room Management - Danh sách & Statistics

### Index Page
- [ ] Click vào "Quản lý phòng" từ Admin Dashboard
- [ ] URL: http://localhost:5032/Room/Index
- [ ] Kiểm tra hiển thị 4 cards thống kê:
  - [ ] Tổng số phòng
  - [ ] Phòng trống (màu xanh)
  - [ ] Đang sử dụng (màu đỏ)
  - [ ] Bảo trì (màu vàng)
- [ ] Kiểm tra hiển thị bảng danh sách phòng
- [ ] Kiểm tra các cột: Số phòng, Loại, Giá, Trạng thái, Hành động

### Filter & Search
- [ ] Test search theo số phòng (nhập "101")
- [ ] Test filter theo loại phòng (chọn "Single")
- [ ] Test filter theo trạng thái (chọn "Available")
- [ ] Test filter theo khoảng giá (Min: 100000, Max: 1000000)
- [ ] Click "Tìm kiếm" và kiểm tra kết quả
- [ ] Click "Xóa bộ lọc" để reset

---

## 3️⃣ Test CREATE - Tạo phòng

### 3.1. Tạo phòng thủ công (Manual Create)
- [ ] Click nút "Tạo phòng mới" từ Index
- [ ] URL: http://localhost:5032/Room/Create
- [ ] Kiểm tra form hiển thị đầy đủ:
  - [ ] Số phòng (required)
  - [ ] Loại phòng (dropdown: Single, Double, Suite, Deluxe)
  - [ ] Giá phòng (100,000 - 10,000,000)
  - [ ] Trạng thái (dropdown)
- [ ] Nhập thông tin phòng test:
  - Số phòng: `101`
  - Loại: `Single`
  - Giá: `500000`
  - Trạng thái: `Available`
- [ ] Click "Tạo phòng"
- [ ] Kiểm tra thông báo thành công
- [ ] Redirect về Index và thấy phòng mới

### 3.2. Tạo phòng từ Factory Pattern
- [ ] Click "Tạo từ Factory Pattern" từ Create page
- [ ] URL: http://localhost:5032/Room/CreateFromFactory
- [ ] Chọn loại phòng: `Double`
- [ ] Nhập số phòng: `201`
- [ ] Nhập tầng: `2`
- [ ] Kiểm tra preview hiển thị giá tham khảo (~800,000 VNĐ)
- [ ] Click "Tạo phòng từ Factory"
- [ ] Kiểm tra thông báo thành công
- [ ] Verify phòng được tạo với giá tự động

### 3.3. Tạo hàng loạt (Bulk Create)
- [ ] Click "Tạo hàng loạt" từ Create page
- [ ] URL: http://localhost:5032/Room/BulkCreate
- [ ] Chọn loại phòng: `Suite`
- [ ] Nhập số lượng: `5`
- [ ] Nhập tầng bắt đầu: `3`
- [ ] Kiểm tra preview hiển thị: 301, 302, 303, 304, 305
- [ ] Click "Tạo 5 phòng"
- [ ] Confirm dialog → OK
- [ ] Kiểm tra thông báo: "Đã tạo thành công X/5 phòng"
- [ ] Quay về Index và verify 5 phòng mới

---

## 4️⃣ Test READ - Xem phòng

### 4.1. Details Page
- [ ] Từ Index, click nút "Chi tiết" (icon mắt) của bất kỳ phòng nào
- [ ] URL: http://localhost:5032/Room/Details/{id}
- [ ] Kiểm tra hiển thị đầy đủ:
  - [ ] Icon loại phòng lớn
  - [ ] Mã phòng (#ID)
  - [ ] Số phòng
  - [ ] Loại phòng (badge màu)
  - [ ] Giá phòng (định dạng VNĐ)
  - [ ] Trạng thái (badge với màu tương ứng)
  - [ ] Mô tả loại phòng
  - [ ] Tiện ích phòng (WiFi, TV, etc.)
  - [ ] Thông tin thêm (Check-in/out)
- [ ] Nếu có booking: Kiểm tra hiển thị lịch sử
- [ ] Kiểm tra các nút: "Quay lại", "Chỉnh sửa", "Xóa phòng"

---

## 5️⃣ Test UPDATE - Sửa phòng

### 5.1. Edit Form
- [ ] Từ Index hoặc Details, click "Chỉnh sửa" (icon bút)
- [ ] URL: http://localhost:5032/Room/Edit/{id}
- [ ] Kiểm tra form hiển thị thông tin hiện tại
- [ ] Thay đổi thông tin:
  - [ ] Số phòng: `101A`
  - [ ] Loại: Chuyển sang `Double`
  - [ ] Giá: `750000`
  - [ ] Trạng thái: Chuyển sang `Maintenance`
- [ ] Click "Cập nhật"
- [ ] Kiểm tra thông báo thành công
- [ ] Verify thông tin đã được cập nhật trong Index

### 5.2. Quick Status Change
- [ ] Từ Edit page, click "Đặt trống" (Available)
- [ ] Confirm dialog → OK
- [ ] Kiểm tra thông báo và reload page
- [ ] Verify trạng thái đã đổi
- [ ] Thử các nút khác:
  - [ ] "Đặt bảo trì" (Maintenance)

### 5.3. Change Status từ Index (AJAX)
- [ ] Từ Index, click icon trạng thái của phòng
- [ ] Chọn trạng thái mới từ dropdown (nếu có)
- [ ] Hoặc click nút quick action
- [ ] Kiểm tra trạng thái update không reload page

---

## 6️⃣ Test DELETE - Xóa phòng

### 6.1. Delete Confirmation Page
- [ ] Từ Edit page, click "Xóa phòng" (nút đỏ)
- [ ] URL: http://localhost:5032/Room/Delete/{id}
- [ ] Kiểm tra hiển thị:
  - [ ] Cảnh báo màu đỏ: "Hành động không thể hoàn tác"
  - [ ] Thông tin phòng cần xóa đầy đủ
  - [ ] Các warning nếu phòng đang Occupied/Reserved
  - [ ] Số lượng booking (nếu có)
  - [ ] Checkbox xác nhận
  - [ ] Nút "Xóa phòng" ban đầu disabled
- [ ] Check vào checkbox xác nhận
- [ ] Kiểm tra nút "Xóa phòng" enabled
- [ ] Click "Xóa phòng"
- [ ] Kiểm tra thông báo thành công
- [ ] Redirect về Index
- [ ] Verify phòng đã biến mất khỏi danh sách

### 6.2. Quick Delete từ Index
- [ ] Từ Index, click nút "Xóa" (icon thùng rác) của phòng
- [ ] Confirm dialog xuất hiện
- [ ] Click OK
- [ ] Kiểm tra thông báo và phòng bị xóa

### 6.3. Test Gợi ý thay thế
- [ ] Vào Delete page của phòng
- [ ] Thay vì xóa, click các nút gợi ý:
  - [ ] "Chỉnh sửa thông tin" → Redirect đến Edit
  - [ ] "Đặt trạng thái bảo trì" → AJAX update status
  - [ ] "Đặt trạng thái trống" → AJAX update status

---

## 7️⃣ Test Validation & Error Handling

### Client-side Validation
- [ ] Vào Create page
- [ ] Để trống "Số phòng" → Click Submit
- [ ] Kiểm tra message lỗi hiển thị
- [ ] Nhập giá < 100,000 hoặc > 10,000,000
- [ ] Kiểm tra message lỗi range

### Server-side Validation
- [ ] Tạo phòng với số phòng đã tồn tại
- [ ] Kiểm tra message: "Số phòng đã tồn tại"
- [ ] Thử update phòng với số phòng trùng
- [ ] Kiểm tra error handling

### Edge Cases
- [ ] Xóa phòng không tồn tại (ID không có)
- [ ] Edit phòng không tồn tại
- [ ] Details phòng không tồn tại
- [ ] Kiểm tra redirect về Index với error message

---

## 8️⃣ Test Logging

### Check Log Files
- [ ] Sau mỗi thao tác, kiểm tra file log
- [ ] Path: `Hotel Booking System/Logs/log_YYYYMMDD.txt`
- [ ] Verify log ghi đúng:
  - [ ] Timestamp
  - [ ] Level (INFO/WARNING/ERROR)
  - [ ] Source (RoomController)
  - [ ] UserId & Username
  - [ ] Action
  - [ ] Message chi tiết

### Các action cần log:
- [ ] View Rooms Management (Index)
- [ ] Create Room
- [ ] Create Room via Factory
- [ ] Bulk Create Rooms
- [ ] Update Room
- [ ] Delete Room
- [ ] Change Room Status
- [ ] View Room Details
- [ ] View Room Statistics

---

## 9️⃣ Test UI/UX

### Responsive Design
- [ ] Resize browser window → Kiểm tra responsive
- [ ] Test trên mobile view (F12 → Toggle device toolbar)
- [ ] Kiểm tra các cards stack đúng
- [ ] Kiểm tra table scroll horizontal trên mobile

### Bootstrap Components
- [ ] Cards hiển thị đẹp
- [ ] Badges màu sắc đúng (Available=green, Occupied=red, etc.)
- [ ] Icons hiển thị (Bootstrap Icons)
- [ ] Buttons có hover effect
- [ ] Forms layout đẹp
- [ ] Alerts dismissible (có nút X để đóng)

### User Experience
- [ ] Loading/transition mượt
- [ ] Alert messages rõ ràng
- [ ] Confirm dialogs trước khi xóa
- [ ] Breadcrumb/navigation dễ hiểu
- [ ] Button labels rõ ràng (Icon + Text)

---

## 🔟 Test Statistics

### Statistics Page (nếu có)
- [ ] Click "Thống kê" hoặc "Statistics"
- [ ] URL: http://localhost:5032/Room/Statistics
- [ ] Kiểm tra hiển thị:
  - [ ] Charts/Graphs (nếu có)
  - [ ] Room count by type
  - [ ] Room count by status
  - [ ] Other metrics

### Dashboard Statistics
- [ ] Quay lại Index
- [ ] Verify 4 cards thống kê chính xác:
  - [ ] Đếm lại số phòng manually
  - [ ] So sánh với số hiển thị
  - [ ] Kiểm tra tỷ lệ Available/Occupied/Maintenance

---

## 🎯 Final Checklist

### Tính năng CRUD đầy đủ
- [ ] ✅ CREATE: 3 cách (Manual, Factory, Bulk)
- [ ] ✅ READ: List, Details, Filter, Search
- [ ] ✅ UPDATE: Edit form, Quick status change
- [ ] ✅ DELETE: Confirmation page, Quick delete

### Design Patterns hoạt động
- [ ] ✅ Repository Pattern (data access)
- [ ] ✅ Service Layer (business logic)
- [ ] ✅ Factory Pattern (dynamic room creation)
- [ ] ✅ Singleton Logger (logging)

### Security & Validation
- [ ] ✅ [Authorize] cho Admin only
- [ ] ✅ Anti-forgery token
- [ ] ✅ Client & Server validation
- [ ] ✅ Error handling

### UI/UX Quality
- [ ] ✅ Responsive design
- [ ] ✅ Bootstrap 5 components
- [ ] ✅ Clear messages & alerts
- [ ] ✅ Confirmation dialogs
- [ ] ✅ Intuitive navigation

### Logging
- [ ] ✅ All actions logged
- [ ] ✅ Correct format
- [ ] ✅ File created daily
- [ ] ✅ User tracking

---

## 📊 Test Report Template

### Test Summary
```
Ngày test: __________
Tester: __________
Build version: __________

Tổng số test cases: 100+
Passed: ____
Failed: ____
Skipped: ____

Pass rate: ____%
```

### Issues Found (nếu có)
```
1. Issue description
   - Severity: High/Medium/Low
   - Steps to reproduce:
   - Expected result:
   - Actual result:
   - Screenshot/Log:

2. ...
```

---

## ✅ HOÀN THÀNH

Khi tất cả các checkbox trên đã được check ✅:
- [ ] Hệ thống hoạt động 100% đúng yêu cầu
- [ ] CRUD operations đầy đủ
- [ ] UI/UX tốt
- [ ] Logging đầy đủ
- [ ] Security đảm bảo
- [ ] Ready for production! 🚀

---

**Happy Testing!** 🎉
