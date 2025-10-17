# 🚀 Quick Start Guide - Hotel Booking System

## ⚡ Chạy nhanh trong 3 bước

### 1️⃣ Build & Run
```powershell
cd "c:\Users\Administrator\source\repos\Hotel Booking System\Hotel Booking System"
dotnet run
```

### 2️⃣ Mở trình duyệt
```
http://localhost:5032
```

### 3️⃣ Đăng nhập Admin
```
Username: admin
Password: admin123
```

---

## 📍 Quick Links

| Tính năng | URL |
|-----------|-----|
| 🏠 Trang chủ | http://localhost:5032 |
| 🔐 Đăng nhập | http://localhost:5032/Account/Login |
| 👤 Dashboard Admin | http://localhost:5032/Admin |
| 🏨 Quản lý phòng | http://localhost:5032/Room |
| ➕ Tạo phòng | http://localhost:5032/Room/Create |
| 🏭 Tạo từ Factory | http://localhost:5032/Room/CreateFromFactory |
| 📦 Tạo hàng loạt | http://localhost:5032/Room/BulkCreate |
| 📊 Thống kê | http://localhost:5032/Room/Statistics |
| 📝 Xem log | Logs/log_YYYYMMDD.txt |

---

## 🎯 Test nhanh CRUD

### ➕ Tạo phòng
1. Vào http://localhost:5032/Room/Create
2. Nhập: Số phòng `101`, Loại `Single`, Giá `500000`
3. Click "Tạo phòng"

### 👁️ Xem phòng
1. Vào http://localhost:5032/Room
2. Click "Chi tiết" ở phòng bất kỳ

### ✏️ Sửa phòng
1. Vào http://localhost:5032/Room
2. Click "Chỉnh sửa" ở phòng bất kỳ
3. Thay đổi thông tin → "Cập nhật"

### 🗑️ Xóa phòng
1. Vào Edit page
2. Click "Xóa phòng"
3. Check xác nhận → "Xóa phòng"

---

## 🏭 Test Factory Pattern

### Tạo 1 phòng từ Factory
```
URL: /Room/CreateFromFactory
Loại: Double
Số phòng: 201
Tầng: 2
→ Giá tự động: ~800,000 VNĐ
```

### Tạo nhiều phòng (Bulk)
```
URL: /Room/BulkCreate
Loại: Suite
Số lượng: 5
Tầng: 3
→ Tạo: 301, 302, 303, 304, 305
```

---

## 📝 Kiểm tra Log

```powershell
# Mở file log
notepad "Hotel Booking System\Logs\log_20251008.txt"

# Hoặc xem trong terminal
Get-Content "Hotel Booking System\Logs\log_20251008.txt" -Tail 50
```

---

## 🎨 Loại phòng & Giá

| Loại | Icon | Giá mặc định (Factory) |
|------|------|------------------------|
| Single | 🚪 | ~500,000 VNĐ |
| Double | 🚪🚪 | ~800,000 VNĐ |
| Suite | ⭐ | ~1,500,000 VNĐ |
| Deluxe | 💎 | ~2,500,000 VNĐ |

---

## 🎯 Trạng thái phòng

| Trạng thái | Màu | Icon |
|------------|-----|------|
| Available | 🟢 Green | ✅ |
| Occupied | 🔴 Red | 👤 |
| Maintenance | 🟡 Yellow | 🔧 |
| Reserved | 🔵 Blue | 📅 |

---

## 🔧 Troubleshooting

### Lỗi kết nối Database
```powershell
cd DataAccess
dotnet ef database update
```

### Lỗi Build
```powershell
dotnet clean
dotnet restore
dotnet build
```

### Port đang sử dụng
Thay đổi port trong `launchSettings.json` hoặc:
```powershell
dotnet run --urls="http://localhost:5033"
```

---

## 📚 Tài liệu đầy đủ

- [README.md](./README.md) - Tổng quan hệ thống
- [ROOM_MANAGEMENT_README.md](./ROOM_MANAGEMENT_README.md) - Chi tiết quản lý phòng
- [TEST_CHECKLIST.md](./TEST_CHECKLIST.md) - Checklist test đầy đủ
- [SUMMARY.md](./SUMMARY.md) - Tóm tắt hoàn thành

---

## 🎉 Enjoy!

**Hệ thống sẵn sàng sử dụng!** 🚀

Có vấn đề? Xem log file hoặc check console output.
