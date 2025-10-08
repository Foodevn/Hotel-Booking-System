using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models;
using Hotel_Booking_System.Services;
using DataAccess.Repository.IRepository;

namespace Hotel_Booking_System.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IBookingService _bookingService;
        private readonly IRoomService _roomService;
        private readonly IUserRepository _userRepository;

        public AdminController(IBookingService bookingService, IRoomService roomService, IUserRepository userRepository)
        {
            _bookingService = bookingService;
            _roomService = roomService;
            _userRepository = userRepository;
        }

        private string GetUserId() => User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "Unknown";
        private string GetUserName() => User.Identity?.Name ?? "Unknown";

        public IActionResult Index()
        {
            Logger.Instance.LogUserAction(GetUserId(), GetUserName(), "Access Admin Dashboard", "Viewed admin homepage");

            // Lấy thống kê
            var stats = new AdminDashboardViewModel
            {
                TotalRooms = _roomService.GetAllRooms().Count(),
                AvailableRooms = _roomService.GetAvailableRooms().Count(),
                TotalBookings = _bookingService.GetAllBookings().Count(),
                PendingBookings = _bookingService.GetAllBookings().Count(b => b.Status == "Pending"),
                ConfirmedBookings = _bookingService.GetAllBookings().Count(b => b.Status == "Confirmed"),
                TotalUsers = _userRepository.GetAll().Count(),
                RecentBookings = _bookingService.GetAllBookings().Take(5).Select(b =>
                {
                    var room = _roomService.GetRoomById(b.RoomId);
                    var user = _userRepository.Get(u => u.Id == b.UserId);
                    return new BookingDetailViewModel
                    {
                        BookingId = b.Id,
                        RoomNumber = room?.RoomNumber,
                        RoomType = room?.Type,
                        CheckInDate = b.CheckInDate,
                        CheckOutDate = b.CheckOutDate,
                        Status = b.Status,
                        CustomerName = user?.Name
                    };
                }).ToList()
            };

            ViewData["Username"] = GetUserName();
            return View(stats);
        }

        public IActionResult ManageRooms()
        {
            Logger.Instance.LogUserAction(GetUserId(), GetUserName(), "Access Manage Rooms", "Redirected to Room controller");
            return RedirectToAction("Index", "Room");
        }

        // GET: Quản lý bookings
        public IActionResult ManageBookings(string? status, string? searchTerm, DateTime? fromDate, DateTime? toDate)
        {
            Logger.Instance.LogUserAction(GetUserId(), GetUserName(), "Access Manage Bookings", "Viewed bookings management page");

            var bookings = _bookingService.GetAllBookings();

            // Filter by status
            if (!string.IsNullOrEmpty(status))
            {
                bookings = bookings.Where(b => b.Status == status);
            }

            // Filter by date range
            if (fromDate.HasValue)
            {
                bookings = bookings.Where(b => b.CheckInDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                bookings = bookings.Where(b => b.CheckOutDate <= toDate.Value);
            }

            // Map to ViewModel
            var model = new AdminBookingManagementViewModel
            {
                Bookings = bookings.Select(b =>
                {
                    var room = _roomService.GetRoomById(b.RoomId);
                    var user = _userRepository.Get(u => u.Id == b.UserId);
                    var numberOfNights = (b.CheckOutDate - b.CheckInDate).Days;
                    var totalPrice = _bookingService.CalculateTotalPrice(b.RoomId, b.CheckInDate, b.CheckOutDate);

                    return new BookingDetailViewModel
                    {
                        BookingId = b.Id,
                        RoomNumber = room?.RoomNumber,
                        RoomType = room?.Type,
                        PricePerNight = room?.Price ?? 0,
                        CheckInDate = b.CheckInDate,
                        CheckOutDate = b.CheckOutDate,
                        NumberOfNights = numberOfNights,
                        TotalPrice = totalPrice,
                        Status = b.Status,
                        CustomerName = user?.Name,
                        PaymentId = b.Payment?.Id,
                        PaymentMethod = b.Payment?.Method,
                        PaymentStatus = b.Payment?.PaymentStatus
                    };
                }).ToList(),
                SelectedStatus = status,
                SearchTerm = searchTerm,
                FromDate = fromDate,
                ToDate = toDate
            };

            // Search by room number or customer name
            if (!string.IsNullOrEmpty(searchTerm))
            {
                model.Bookings = model.Bookings.Where(b =>
                    (b.RoomNumber?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (b.CustomerName?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ?? false))
                    .ToList();
            }

            return View(model);
        }

        // POST: Cập nhật status booking
        [HttpPost]
        public IActionResult UpdateBookingStatus(int bookingId, string newStatus)
        {
            Logger.Instance.LogUserAction(GetUserId(), GetUserName(), $"Update Booking Status", $"Booking ID: {bookingId}, New Status: {newStatus}");

            if (_bookingService.UpdateBookingStatus(bookingId, newStatus))
            {
                TempData["Success"] = $"Cập nhật trạng thái booking #{bookingId} thành công!";
            }
            else
            {
                TempData["Error"] = "Cập nhật trạng thái thất bại!";
            }

            return RedirectToAction("ManageBookings");
        }

        // GET: Chi tiết booking
        public IActionResult BookingDetails(int id)
        {
            var booking = _bookingService.GetAllBookings().FirstOrDefault(b => b.Id == id);
            if (booking == null)
            {
                TempData["Error"] = "Không tìm thấy booking!";
                return RedirectToAction("ManageBookings");
            }

            var room = _roomService.GetRoomById(booking.RoomId);
            var user = _userRepository.Get(u => u.Id == booking.UserId);
            var numberOfNights = (booking.CheckOutDate - booking.CheckInDate).Days;
            var totalPrice = _bookingService.CalculateTotalPrice(booking.RoomId, booking.CheckInDate, booking.CheckOutDate);

            var model = new BookingDetailViewModel
            {
                BookingId = booking.Id,
                RoomNumber = room?.RoomNumber,
                RoomType = room?.Type,
                PricePerNight = room?.Price ?? 0,
                CheckInDate = booking.CheckInDate,
                CheckOutDate = booking.CheckOutDate,
                NumberOfNights = numberOfNights,
                TotalPrice = totalPrice,
                Status = booking.Status,
                CustomerName = user?.Name,
                CustomerEmail = user?.Email,
                PaymentId = booking.Payment?.Id,
                PaymentMethod = booking.Payment?.Method,
                PaymentStatus = booking.Payment?.PaymentStatus
            };

            Logger.Instance.LogUserAction(GetUserId(), GetUserName(), "View Booking Details", $"Booking ID: {id}");

            return View(model);
        }

        public IActionResult ManageUsers()
        {
            Logger.Instance.LogUserAction(GetUserId(), GetUserName(), "Access Manage Users", "Viewed users management page");
            return View();
        }

        public IActionResult ManagePayments()
        {
            Logger.Instance.LogUserAction(GetUserId(), GetUserName(), "Access Manage Payments", "Viewed payments management page");
            return View();
        }
    }
}
