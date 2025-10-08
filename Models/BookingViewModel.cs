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

        // Cho payment
        public int? PaymentId { get; set; }
        public string? PaymentMethod { get; set; }
        public string? PaymentStatus { get; set; }
    }
}
