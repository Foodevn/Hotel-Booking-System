using System;
using System.ComponentModel.DataAnnotations;

namespace Models
{
    /// <summary>
    /// ViewModel cho form đặt phòng
    /// </summary>
    public class BookingViewModel
    {
        [Required(ErrorMessage = "Vui lòng chọn phòng")]
        public int RoomId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ngày nhận phòng")]
        [Display(Name = "Ngày nhận phòng")]
        [DataType(DataType.Date)]
        public DateTime CheckInDate { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ngày trả phòng")]
        [Display(Name = "Ngày trả phòng")]
        [DataType(DataType.Date)]
        public DateTime CheckOutDate { get; set; }

        // Thông tin phòng (để hiển thị)
        public string? RoomNumber { get; set; }
        public string? RoomType { get; set; }
        public decimal? PricePerNight { get; set; }
        public int? NumberOfNights { get; set; }
        public decimal? TotalPrice { get; set; }

        // Danh sách phòng có sẵn
        public IEnumerable<Room>? AvailableRooms { get; set; }
    }

    /// <summary>
    /// ViewModel cho danh sách bookings của customer
    /// </summary>
    public class CustomerBookingsViewModel
    {
        public IEnumerable<BookingDetailViewModel>? Bookings { get; set; }
    }

    /// <summary>
    /// ViewModel cho chi tiết booking
    /// </summary>
    public class BookingDetailViewModel
    {
        public int BookingId { get; set; }
        public string? RoomNumber { get; set; }
        public string? RoomType { get; set; }
        public decimal PricePerNight { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int NumberOfNights { get; set; }
        public decimal TotalPrice { get; set; }
        public string? Status { get; set; }

        // Customer info (for admin)
        public string? CustomerName { get; set; }
        public string? CustomerEmail { get; set; }

        // Cho payment
        public int? PaymentId { get; set; }
        public string? PaymentMethod { get; set; }
        public string? PaymentStatus { get; set; }
    }

    /// <summary>
    /// ViewModel cho Admin quản lý bookings
    /// </summary>
    public class AdminBookingManagementViewModel
    {
        public IEnumerable<BookingDetailViewModel>? Bookings { get; set; }
        public string? SelectedStatus { get; set; }
        public string? SearchTerm { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        // Statistics
        public int TotalBookings => Bookings?.Count() ?? 0;
        public int PendingCount => Bookings?.Count(b => b.Status == "Pending") ?? 0;
        public int ConfirmedCount => Bookings?.Count(b => b.Status == "Confirmed") ?? 0;
        public int CancelledCount => Bookings?.Count(b => b.Status == "Cancelled") ?? 0;
        public int CompletedCount => Bookings?.Count(b => b.Status == "Completed") ?? 0;
    }

    /// <summary>
    /// ViewModel cho Admin Dashboard
    /// </summary>
    public class AdminDashboardViewModel
    {
        public int TotalRooms { get; set; }
        public int AvailableRooms { get; set; }
        public int OccupiedRooms => TotalRooms - AvailableRooms;
        public int TotalBookings { get; set; }
        public int PendingBookings { get; set; }
        public int ConfirmedBookings { get; set; }
        public int TotalUsers { get; set; }

        // Tính tỷ lệ lấp đầy phòng
        public decimal OccupancyRate => TotalRooms > 0 ? ((decimal)OccupiedRooms / TotalRooms) * 100 : 0;

        public IEnumerable<BookingDetailViewModel>? RecentBookings { get; set; }
    }

    /// <summary>
    /// ViewModel cho quản lý users
    /// </summary>
    public class UserManagementViewModel
    {
        public IEnumerable<UserDetailViewModel>? Users { get; set; }
        public string? SearchTerm { get; set; }
        public string? RoleFilter { get; set; }

        public int TotalUsers => Users?.Count() ?? 0;
        public int AdminCount => Users?.Count(u => u.Role == "Admin") ?? 0;
        public int CustomerCount => Users?.Count(u => u.Role == "Customer") ?? 0;
    }

    /// <summary>
    /// ViewModel cho chi tiết user
    /// </summary>
    public class UserDetailViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int BookingCount { get; set; }
        public DateTime? LastBookingDate { get; set; }
    }
}
