using DataAccess.Repository.IRepository;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Hotel_Booking_System.Services
{
    /// <summary>
    /// Booking Service - Service Layer Pattern
    /// Encapsulates business logic cho booking management
    /// </summary>
    public interface IBookingService
    {
        IEnumerable<Room> GetAvailableRooms(DateTime checkIn, DateTime checkOut);
        bool CreateBooking(Booking booking, out string errorMessage);
        IEnumerable<Booking> GetCustomerBookings(int userId);
        Booking? GetBookingById(int bookingId, int userId);
        bool CancelBooking(int bookingId, int userId, out string errorMessage);
        decimal CalculateTotalPrice(int roomId, DateTime checkIn, DateTime checkOut);
        bool IsRoomAvailable(int roomId, DateTime checkIn, DateTime checkOut, int? excludeBookingId = null);
        IEnumerable<Booking> GetAllBookings();
        bool UpdateBookingStatus(int bookingId, string newStatus);
    }

    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IRoomRepository _roomRepository;

        public BookingService(IBookingRepository bookingRepository, IRoomRepository roomRepository)
        {
            _bookingRepository = bookingRepository;
            _roomRepository = roomRepository;
        }

        /// <summary>
        /// Lấy danh sách phòng còn trống trong khoảng thời gian
        /// </summary>
        public IEnumerable<Room> GetAvailableRooms(DateTime checkIn, DateTime checkOut)
        {
            Logger.Instance.LogInfo($"Searching available rooms from {checkIn:yyyy-MM-dd} to {checkOut:yyyy-MM-dd}", "BookingService");

            // Lấy tất cả các phòng có status = "Available"
            var availableRooms = _roomRepository.GetAvailableRooms().ToList();

            // Lấy danh sách RoomId đã được đặt trong khoảng thời gian
            var bookedRoomIds = _bookingRepository.GetAll()
                .Where(b => b.Status != "Cancelled" &&
                           ((b.CheckInDate <= checkOut && b.CheckOutDate >= checkIn)))
                .Select(b => b.RoomId)
                .Distinct()
                .ToList();

            // Lọc ra các phòng chưa được đặt
            var result = availableRooms.Where(r => !bookedRoomIds.Contains(r.Id)).ToList();

            Logger.Instance.LogInfo($"Found {result.Count} available rooms", "BookingService");
            return result;
        }

        /// <summary>
        /// Kiểm tra phòng có còn trống không
        /// </summary>
        public bool IsRoomAvailable(int roomId, DateTime checkIn, DateTime checkOut, int? excludeBookingId = null)
        {
            // Kiểm tra phòng có tồn tại và status = "Available"
            var room = _roomRepository.Get(r => r.Id == roomId);
            if (room == null || room.Status != "Available")
            {
                return false;
            }

            // Kiểm tra có booking nào trùng thời gian không
            var conflictBookings = _bookingRepository.GetAll()
                .Where(b => b.RoomId == roomId &&
                           b.Status != "Cancelled" &&
                           (excludeBookingId == null || b.Id != excludeBookingId) &&
                           ((b.CheckInDate <= checkOut && b.CheckOutDate >= checkIn)))
                .ToList();

            return !conflictBookings.Any();
        }

        /// <summary>
        /// Tính tổng tiền đặt phòng
        /// </summary>
        public decimal CalculateTotalPrice(int roomId, DateTime checkIn, DateTime checkOut)
        {
            var room = _roomRepository.Get(r => r.Id == roomId);
            if (room == null)
            {
                return 0;
            }

            var numberOfNights = (checkOut - checkIn).Days;
            if (numberOfNights <= 0)
            {
                return 0;
            }

            return room.Price * numberOfNights;
        }

        /// <summary>
        /// Tạo booking mới
        /// </summary>
        public bool CreateBooking(Booking booking, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                // Validate dates
                if (booking.CheckInDate >= booking.CheckOutDate)
                {
                    errorMessage = "Ngày trả phòng phải sau ngày nhận phòng!";
                    Logger.Instance.LogWarning(errorMessage, "BookingService");
                    return false;
                }

                if (booking.CheckInDate < DateTime.Today)
                {
                    errorMessage = "Ngày nhận phòng không thể là ngày trong quá khứ!";
                    Logger.Instance.LogWarning(errorMessage, "BookingService");
                    return false;
                }

                // Kiểm tra phòng còn trống
                if (!IsRoomAvailable(booking.RoomId, booking.CheckInDate, booking.CheckOutDate))
                {
                    errorMessage = "Phòng đã được đặt trong khoảng thời gian này!";
                    Logger.Instance.LogWarning(errorMessage, "BookingService");
                    return false;
                }

                // Set default values
                booking.Status = "Pending";

                // Thêm booking vào database
                _bookingRepository.Add(booking);
                _bookingRepository.Save();

                Logger.Instance.LogInfo($"Booking created successfully - ID: {booking.Id}, Room: {booking.RoomId}, User: {booking.UserId}", "BookingService");
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Có lỗi xảy ra khi tạo booking!";
                Logger.Instance.LogError($"Error creating booking: {ex.Message}", "BookingService");
                return false;
            }
        }

        /// <summary>
        /// Lấy danh sách booking của customer
        /// </summary>
        public IEnumerable<Booking> GetCustomerBookings(int userId)
        {
            Logger.Instance.LogInfo($"Fetching bookings for user: {userId}", "BookingService");
            return _bookingRepository.GetAll()
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.CheckInDate)
                .ToList();
        }

        /// <summary>
        /// Lấy thông tin booking theo ID (chỉ của customer đó)
        /// </summary>
        public Booking? GetBookingById(int bookingId, int userId)
        {
            return _bookingRepository.Get(b => b.Id == bookingId && b.UserId == userId);
        }

        /// <summary>
        /// Hủy booking
        /// </summary>
        public bool CancelBooking(int bookingId, int userId, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                var booking = _bookingRepository.Get(b => b.Id == bookingId && b.UserId == userId);

                if (booking == null)
                {
                    errorMessage = "Không tìm thấy booking!";
                    Logger.Instance.LogWarning($"Booking not found - ID: {bookingId}, User: {userId}", "BookingService");
                    return false;
                }

                if (booking.Status == "Cancelled")
                {
                    errorMessage = "Booking này đã bị hủy trước đó!";
                    Logger.Instance.LogWarning($"Booking already cancelled - ID: {bookingId}", "BookingService");
                    return false;
                }

                if (booking.Status == "Completed")
                {
                    errorMessage = "Không thể hủy booking đã hoàn thành!";
                    Logger.Instance.LogWarning($"Cannot cancel completed booking - ID: {bookingId}", "BookingService");
                    return false;
                }

                // Cập nhật status
                booking.Status = "Cancelled";
                _bookingRepository.Update(booking);
                _bookingRepository.Save();

                Logger.Instance.LogInfo($"Booking cancelled successfully - ID: {bookingId}", "BookingService");
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Có lỗi xảy ra khi hủy booking!";
                Logger.Instance.LogError($"Error cancelling booking: {ex.Message}", "BookingService");
                return false;
            }
        }

        /// <summary>
        /// Lấy tất cả bookings (cho admin)
        /// </summary>
        public IEnumerable<Booking> GetAllBookings()
        {
            Logger.Instance.LogInfo("Fetching all bookings", "BookingService");
            return _bookingRepository.GetAll().OrderByDescending(b => b.CheckInDate);
        }

        /// <summary>
        /// Cập nhật status booking (cho admin)
        /// </summary>
        public bool UpdateBookingStatus(int bookingId, string newStatus)
        {
            try
            {
                var booking = _bookingRepository.Get(b => b.Id == bookingId);
                if (booking == null)
                {
                    return false;
                }

                booking.Status = newStatus;
                _bookingRepository.Update(booking);
                _bookingRepository.Save();

                Logger.Instance.LogInfo($"Booking status updated - ID: {bookingId}, New Status: {newStatus}", "BookingService");
                return true;
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError($"Error updating booking status: {ex.Message}", "BookingService");
                return false;
            }
        }
    }
}
