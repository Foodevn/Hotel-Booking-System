using Models;

namespace Hotel_Booking_System.Services.Proxies
{
    /// <summary>
    /// Proxy Pattern: Protection Proxy cho Booking Service
    /// Kiểm soát quyền truy cập vào booking operations
    /// </summary>
    public class BookingServiceProxy : IBookingService
    {
        private readonly IBookingService _realService;
        private readonly string _userId;
        private readonly string _userRole;
        private readonly string _userName;

        public BookingServiceProxy(
            IBookingService realService,
            string userId,
            string userRole,
            string userName)
        {
            _realService = realService;
            _userId = userId;
            _userRole = userRole;
            _userName = userName;

            Logger.Instance.LogInfo(
                $"BookingServiceProxy created for user {userName} with role: {userRole}",
                "BookingServiceProxy"
            );
        }

        public IEnumerable<Room> GetAvailableRooms(DateTime checkIn, DateTime checkOut)
        {
            LogOperation("GetAvailableRooms");

            // All users can view available rooms
            return _realService.GetAvailableRooms(checkIn, checkOut);
        }

        public bool CreateBooking(Booking booking, out string errorMessage)
        {
            LogOperation($"CreateBooking for room {booking.RoomId}");

            // Only authenticated users can create bookings
            if (string.IsNullOrEmpty(_userId) || _userId == "Anonymous")
            {
                errorMessage = "Bạn cần đăng nhập để đặt phòng";
                Logger.Instance.LogWarning(
                    $"Anonymous user attempted to create booking",
                    "BookingServiceProxy"
                );
                return false;
            }

            // Ensure booking belongs to current user (unless Admin)
            if (_userRole != "Admin" && booking.UserId.ToString() != _userId)
            {
                errorMessage = "Bạn chỉ có thể tạo booking cho chính mình";
                Logger.Instance.LogWarning(
                    $"User {_userName} attempted to create booking for another user",
                    "BookingServiceProxy"
                );
                return false;
            }

            Logger.Instance.LogUserAction(
                _userId,
                _userName,
                "Create Booking",
                $"Room ID: {booking.RoomId}, Check-in: {booking.CheckInDate:yyyy-MM-dd}"
            );

            var result = _realService.CreateBooking(booking, out errorMessage);

            if (result)
            {
                Logger.Instance.LogInfo(
                    $"Booking created successfully by {_userName}",
                    "BookingServiceProxy"
                );
            }

            return result;
        }

        public IEnumerable<Booking> GetCustomerBookings(int userId)
        {
            LogOperation($"GetCustomerBookings for user {userId}");

            // Users can only view their own bookings (unless Admin)
            if (_userRole != "Admin" && userId.ToString() != _userId)
            {
                Logger.Instance.LogWarning(
                    $"User {_userName} attempted to view bookings of another user",
                    "BookingServiceProxy"
                );
                return Enumerable.Empty<Booking>();
            }

            return _realService.GetCustomerBookings(userId);
        }

        public Booking? GetBookingById(int bookingId, int userId)
        {
            LogOperation($"GetBookingById({bookingId})");

            var booking = _realService.GetBookingById(bookingId, userId);

            // Verify ownership (unless Admin)
            if (booking != null && _userRole != "Admin" && booking.UserId.ToString() != _userId)
            {
                Logger.Instance.LogWarning(
                    $"User {_userName} attempted to access booking {bookingId} of another user",
                    "BookingServiceProxy"
                );
                return null;
            }

            return booking;
        }

        public bool CancelBooking(int bookingId, int userId, out string errorMessage)
        {
            LogOperation($"CancelBooking({bookingId})");

            // Get booking to verify ownership
            var booking = _realService.GetBookingById(bookingId, userId);

            if (booking == null)
            {
                errorMessage = "Không tìm thấy booking";
                return false;
            }

            // Only booking owner or Admin can cancel
            if (_userRole != "Admin" && booking.UserId.ToString() != _userId)
            {
                errorMessage = "Bạn không có quyền hủy booking này";
                Logger.Instance.LogWarning(
                    $"User {_userName} attempted to cancel booking {bookingId} of another user",
                    "BookingServiceProxy"
                );
                return false;
            }

            Logger.Instance.LogUserAction(
                _userId,
                _userName,
                "Cancel Booking",
                $"Booking ID: {bookingId}"
            );

            var result = _realService.CancelBooking(bookingId, userId, out errorMessage);

            if (result)
            {
                Logger.Instance.LogInfo(
                    $"Booking {bookingId} cancelled by {_userName}",
                    "BookingServiceProxy"
                );
            }

            return result;
        }

        public decimal CalculateTotalPrice(int roomId, DateTime checkIn, DateTime checkOut)
        {
            LogOperation($"CalculateTotalPrice for room {roomId}");

            // All users can calculate price
            return _realService.CalculateTotalPrice(roomId, checkIn, checkOut);
        }

        public bool IsRoomAvailable(int roomId, DateTime checkIn, DateTime checkOut, int? excludeBookingId = null)
        {
            LogOperation($"IsRoomAvailable({roomId})");

            // All users can check availability
            return _realService.IsRoomAvailable(roomId, checkIn, checkOut, excludeBookingId);
        }

        public IEnumerable<Booking> GetAllBookings()
        {
            LogOperation("GetAllBookings");

            // Only Admin can view all bookings
            if (_userRole != "Admin")
            {
                Logger.Instance.LogWarning(
                    $"Non-admin user {_userName} attempted to view all bookings",
                    "BookingServiceProxy"
                );
                return Enumerable.Empty<Booking>();
            }

            return _realService.GetAllBookings();
        }

        public bool UpdateBookingStatus(int bookingId, string newStatus)
        {
            LogOperation($"UpdateBookingStatus({bookingId}, {newStatus})");

            // Only Admin can update booking status
            if (_userRole != "Admin")
            {
                Logger.Instance.LogWarning(
                    $"Non-admin user {_userName} attempted to update booking status",
                    "BookingServiceProxy"
                );
                return false;
            }

            Logger.Instance.LogUserAction(
                _userId,
                _userName,
                "Update Booking Status",
                $"Booking ID: {bookingId}, New Status: {newStatus}"
            );

            var result = _realService.UpdateBookingStatus(bookingId, newStatus);

            if (result)
            {
                Logger.Instance.LogInfo(
                    $"Booking {bookingId} status updated to {newStatus} by {_userName}",
                    "BookingServiceProxy"
                );
            }

            return result;
        }

        private void LogOperation(string operation)
        {
            Logger.Instance.LogInfo(
                $"User: {_userName} ({_userRole}) - Operation: {operation}",
                "BookingServiceProxy"
            );
        }
    }
}
