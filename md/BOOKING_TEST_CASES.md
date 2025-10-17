# 🧪 Test Case - Tính Năng Đặt Phòng

## ✅ Pre-requisites
- [ ] Database đã được seed với dữ liệu mẫu
- [ ] Có ít nhất 1 tài khoản Customer
- [ ] Có ít nhất 3-5 phòng với status "Available"
- [ ] Application đang chạy

## 📋 Test Cases

### TC01: Đăng Nhập Customer
**Steps:**
1. Vào trang Login: `/Account/Login`
2. Nhập credentials của Customer
3. Click "Đăng nhập"

**Expected Result:**
- ✅ Redirect đến `/Customer/Index`
- ✅ Hiển thị tên user
- ✅ Hiển thị 3 cards: Đặt phòng, My Bookings, Profile

---

### TC02: Tìm Kiếm Phòng Trống - Happy Path
**Steps:**
1. Click "Đặt phòng ngay" hoặc vào `/Customer/BookRoom`
2. Chọn Check-in date: Ngày mai (Tomorrow)
3. Chọn Check-out date: 2 ngày sau (Tomorrow + 1)
4. Click "Tìm kiếm"

**Expected Result:**
- ✅ Hiển thị danh sách phòng trống
- ✅ Mỗi card phòng hiển thị: RoomNumber, Type, Price, Status
- ✅ Tính toán đúng số đêm và tổng tiền
- ✅ Button "Đặt Phòng" hiển thị trên mỗi card

---

### TC03: Validation - Check-out Trước Check-in
**Steps:**
1. Vào `/Customer/BookRoom`
2. Chọn Check-in: 2025-10-15
3. Chọn Check-out: 2025-10-10 (trước check-in)
4. Click "Tìm kiếm"

**Expected Result:**
- ❌ Hiển thị error: "Ngày trả phòng phải sau ngày nhận phòng!"
- ❌ Không submit form

---

### TC04: Validation - Ngày Trong Quá Khứ
**Steps:**
1. Vào `/Customer/BookRoom`
2. Chọn Check-in: 2025-10-01 (quá khứ)
3. Chọn Check-out: 2025-10-05
4. Click "Tìm kiếm"

**Expected Result:**
- ❌ Hiển thị error: "Ngày nhận phòng không thể là ngày trong quá khứ!"

---

### TC05: Không Có Phòng Trống
**Steps:**
1. Đặt tất cả phòng cho một khoảng thời gian
2. Search phòng trong khoảng thời gian đó

**Expected Result:**
- ℹ️ Hiển thị message: "Không có phòng trống trong khoảng thời gian này!"
- ℹ️ Không hiển thị danh sách phòng

---

### TC06: Xác Nhận Đặt Phòng
**Steps:**
1. Tìm kiếm phòng (TC02)
2. Click "Đặt Phòng" trên một phòng bất kỳ
3. Review thông tin trên trang Confirm

**Expected Result:**
- ✅ Hiển thị đúng: RoomNumber, RoomType, Dates, Price, Total
- ✅ Tính toán số đêm chính xác
- ✅ Button "Xác Nhận Đặt Phòng" hiển thị
- ✅ Button "Quay Lại" hiển thị

---

### TC07: Tạo Booking Thành Công
**Steps:**
1. Từ trang Confirm (TC06)
2. Click "Xác Nhận Đặt Phòng"

**Expected Result:**
- ✅ Booking được tạo trong database
- ✅ Status = "Pending"
- ✅ Redirect đến `/Customer/PaymentInfo`
- ✅ Hiển thị success message với Booking ID
- ✅ Hiển thị hướng dẫn thanh toán

---

### TC08: Xem Payment Info
**Steps:**
1. Sau khi tạo booking (TC07)
2. Xem trang Payment Info

**Expected Result:**
- ✅ Hiển thị Booking ID
- ✅ Hiển thị đầy đủ thông tin booking
- ✅ Hiển thị tổng tiền
- ✅ Hiển thị hướng dẫn thanh toán (quầy + chuyển khoản)
- ✅ Button "Xem Danh Sách Đặt Phòng"
- ✅ Button "Về Trang Chủ"

---

### TC09: Xem Danh Sách Booking
**Steps:**
1. Click "Xem đặt phòng" hoặc vào `/Customer/MyBookings`

**Expected Result:**
- ✅ Hiển thị tất cả bookings của user hiện tại
- ✅ Mỗi booking hiển thị: ID, Room, Dates, Price, Status
- ✅ Status có màu badge tương ứng:
  - Pending: Yellow
  - Confirmed: Green
  - Cancelled: Red
  - Completed: Blue
- ✅ Button "Hủy Đặt Phòng" cho booking chưa Cancelled/Completed

---

### TC10: Hủy Booking - Happy Path
**Steps:**
1. Vào `/Customer/MyBookings`
2. Tìm một booking có status "Pending"
3. Click "Hủy Đặt Phòng"
4. Click "Xác Nhận Hủy" trong modal

**Expected Result:**
- ✅ Hiển thị modal xác nhận
- ✅ Sau khi confirm, booking status -> "Cancelled"
- ✅ Hiển thị success message
- ✅ Page refresh và status updated

---

### TC11: Không Thể Hủy Booking Đã Completed
**Steps:**
1. Tạo booking và set status = "Completed" (via Admin)
2. Customer vào MyBookings
3. Try to cancel booking đó

**Expected Result:**
- ❌ Button "Hủy Đặt Phòng" không hiển thị cho booking Completed

---

### TC12: Conflict Booking - Phòng Đã Được Đặt
**Steps:**
1. User A đặt Room 101 từ 10/10 -> 12/10
2. User B try đặt Room 101 từ 11/10 -> 13/10 (overlap)

**Expected Result:**
- ❌ User B không thấy Room 101 trong search results
- ❌ Nếu somehow submit, hiển thị error: "Phòng đã được đặt trong khoảng thời gian này!"

---

### TC13: Tính Toán Giá Chính Xác
**Test Data:**
- Room Price: 500,000 VNĐ/night
- Check-in: 10/10/2025
- Check-out: 13/10/2025
- Expected: 3 nights × 500,000 = 1,500,000 VNĐ

**Steps:**
1. Search và select room
2. Verify calculation

**Expected Result:**
- ✅ Số đêm = 3
- ✅ Tổng tiền = 1,500,000 VNĐ
- ✅ Display format: "1.500.000 VNĐ"

---

### TC14: Authorization - Guest Cannot Access
**Steps:**
1. Logout
2. Try access `/Customer/BookRoom` directly

**Expected Result:**
- 🔒 Redirect đến `/Account/Login`
- 🔒 Require authentication

---

### TC15: Authorization - Admin Cannot Access Customer Routes
**Steps:**
1. Login as Admin
2. Try access `/Customer/BookRoom`

**Expected Result:**
- 🔒 Access Denied hoặc redirect
- 🔒 Only Customer role có thể access

---

### TC16: Responsive Design - Mobile
**Steps:**
1. Open in mobile view (375px width)
2. Navigate through booking flow

**Expected Result:**
- ✅ Cards stack vertically
- ✅ Buttons full-width
- ✅ Forms easy to use
- ✅ No horizontal scroll

---

### TC17: Date Picker Validation
**Steps:**
1. Vào BookRoom page
2. Change Check-in date
3. Observe Check-out min date

**Expected Result:**
- ✅ Check-out min date auto-update to Check-in + 1 day
- ✅ Cannot select Check-out before Check-in

---

### TC18: Empty Booking List
**Steps:**
1. Login với Customer mới (chưa có booking)
2. Vào MyBookings

**Expected Result:**
- ℹ️ Hiển thị: "Chưa có booking nào"
- ℹ️ Link đến "Đặt phòng ngay"

---

### TC19: Multiple Bookings
**Steps:**
1. Tạo 3-5 bookings với dates và rooms khác nhau
2. Verify MyBookings page

**Expected Result:**
- ✅ Hiển thị tất cả bookings
- ✅ Sorted by CheckInDate descending (mới nhất trước)
- ✅ Mỗi booking hiển thị đầy đủ thông tin

---

### TC20: Performance - Many Available Rooms
**Test Data:**
- 50+ rooms available

**Steps:**
1. Search với date range
2. Measure page load time

**Expected Result:**
- ✅ Results hiển thị trong < 2 seconds
- ✅ No timeout errors
- ✅ Smooth scrolling

---

## 🔍 Edge Cases

### EC01: Same Day Check-in/Check-out
- Check-in: 10/10/2025
- Check-out: 10/10/2025
- Expected: Error or 0 nights warning

### EC02: Very Long Stay (30+ days)
- Check calculation and display
- Should work normally

### EC03: Special Characters in Search
- N/A for current implementation

### EC04: Network Error During Booking
- Should show error message
- Should not create partial booking

---

## 📊 Test Summary Template

```
Date: __________
Tester: __________
Environment: Development/Staging/Production

Total Test Cases: 20
Passed: ___
Failed: ___
Blocked: ___
Not Run: ___

Pass Rate: ____%

Critical Issues:
1. ________________
2. ________________

Notes:
________________
________________
```

---

## 🚨 Critical Bugs to Watch For

1. **Double Booking**: Cùng phòng, cùng thời gian được book 2 lần
2. **Calculation Error**: Sai số đêm hoặc tổng tiền
3. **Authorization Bypass**: Guest/Admin access Customer routes
4. **Status Not Update**: Cancel không update status
5. **XSS/SQL Injection**: Security vulnerabilities

---

## ✅ Acceptance Criteria

Tính năng được coi là **PASS** khi:
- [ ] Tất cả TC01-TC15 PASS (Core functionality)
- [ ] Không có Critical bugs
- [ ] Responsive works TC16
- [ ] Performance acceptable TC20
- [ ] Security/Authorization works TC14-TC15

---

**Good Luck Testing! 🎉**
