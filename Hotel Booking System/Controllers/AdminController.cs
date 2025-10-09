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

        // GET: Quản lý users
        public IActionResult ManageUsers(string? roleFilter, string? searchTerm)
        {
            Logger.Instance.LogUserAction(GetUserId(), GetUserName(), "Access Manage Users", "Viewed users management page");

            var users = _userRepository.GetAll();

            // Filter by role
            if (!string.IsNullOrEmpty(roleFilter))
            {
                users = users.Where(u => u.Role == roleFilter);
            }

            // Map to ViewModel
            var model = new UserManagementViewModel
            {
                Users = users.Select(u =>
                {
                    var userBookings = _bookingService.GetAllBookings().Where(b => b.UserId == u.Id).ToList();
                    return new UserDetailViewModel
                    {
                        Id = u.Id,
                        Name = u.Name,
                        Email = u.Email,
                        Role = u.Role,
                        BookingCount = userBookings.Count,
                        LastBookingDate = userBookings.Any() ? userBookings.Max(b => b.CheckInDate) : (DateTime?)null
                    };
                }).ToList(),
                RoleFilter = roleFilter,
                SearchTerm = searchTerm
            };

            // Search by name or email
            if (!string.IsNullOrEmpty(searchTerm))
            {
                model.Users = model.Users.Where(u =>
                    u.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    u.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return View(model);
        }

        // GET: Chi tiết user
        public IActionResult UserDetails(int id)
        {
            var user = _userRepository.Get(u => u.Id == id);
            if (user == null)
            {
                TempData["Error"] = "Không tìm thấy user!";
                return RedirectToAction("ManageUsers");
            }

            var userBookings = _bookingService.GetAllBookings().Where(b => b.UserId == id).ToList();

            var model = new UserDetailViewModel
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                BookingCount = userBookings.Count,
                LastBookingDate = userBookings.Any() ? userBookings.Max(b => b.CheckInDate) : (DateTime?)null
            };

            // Lấy danh sách bookings của user
            var bookingDetails = userBookings.Select(b =>
            {
                var room = _roomService.GetRoomById(b.RoomId);
                return new BookingDetailViewModel
                {
                    BookingId = b.Id,
                    RoomNumber = room?.RoomNumber,
                    RoomType = room?.Type,
                    CheckInDate = b.CheckInDate,
                    CheckOutDate = b.CheckOutDate,
                    Status = b.Status
                };
            }).ToList();

            ViewBag.Bookings = bookingDetails;
            Logger.Instance.LogUserAction(GetUserId(), GetUserName(), "View User Details", $"User ID: {id}");

            return View(model);
        }

        // GET: Chỉnh sửa user
        public IActionResult EditUser(int id)
        {
            var user = _userRepository.Get(u => u.Id == id);
            if (user == null)
            {
                TempData["Error"] = "Không tìm thấy user!";
                return RedirectToAction("ManageUsers");
            }

            var model = new UserDetailViewModel
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            };

            return View(model);
        }

        // POST: Cập nhật user
        [HttpPost]
        public IActionResult EditUser(UserDetailViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = _userRepository.Get(u => u.Id == model.Id);
            if (user == null)
            {
                TempData["Error"] = "Không tìm thấy user!";
                return RedirectToAction("ManageUsers");
            }

            user.Name = model.Name;
            user.Email = model.Email;
            user.Role = model.Role;

            _userRepository.Update(user);
            _userRepository.Save();

            Logger.Instance.LogUserAction(GetUserId(), GetUserName(), "Edit User", $"Updated User ID: {model.Id}");
            TempData["Success"] = "Cập nhật thông tin user thành công!";

            return RedirectToAction("UserDetails", new { id = model.Id });
        }

        // POST: Thay đổi vai trò user
        [HttpPost]
        public IActionResult ChangeUserRole(int userId, string newRole)
        {
            var user = _userRepository.Get(u => u.Id == userId);
            if (user == null)
            {
                TempData["Error"] = "Không tìm thấy user!";
                return RedirectToAction("ManageUsers");
            }

            var oldRole = user.Role;
            user.Role = newRole;
            _userRepository.Update(user);
            _userRepository.Save();

            Logger.Instance.LogUserAction(GetUserId(), GetUserName(), "Change User Role",
                $"User ID: {userId}, Old Role: {oldRole}, New Role: {newRole}");
            TempData["Success"] = $"Đã thay đổi vai trò user từ {oldRole} thành {newRole}!";

            return RedirectToAction("UserDetails", new { id = userId });
        }

        // POST: Xóa user
        [HttpPost]
        public IActionResult DeleteUser(int id)
        {
            var user = _userRepository.Get(u => u.Id == id);
            if (user == null)
            {
                TempData["Error"] = "Không tìm thấy user!";
                return RedirectToAction("ManageUsers");
            }

            // Kiểm tra không cho xóa chính mình
            var currentUserId = int.Parse(GetUserId());
            if (id == currentUserId)
            {
                TempData["Error"] = "Bạn không thể xóa tài khoản của chính mình!";
                return RedirectToAction("ManageUsers");
            }

            _userRepository.Remove(user);
            _userRepository.Save();

            Logger.Instance.LogUserAction(GetUserId(), GetUserName(), "Delete User", $"Deleted User ID: {id}, Name: {user.Name}");
            TempData["Success"] = $"Đã xóa user {user.Name} thành công!";

            return RedirectToAction("ManageUsers");
        }

        public IActionResult ManagePayments()
        {
            Logger.Instance.LogUserAction(GetUserId(), GetUserName(), "Access Manage Payments", "Viewed payments management page");
            return View();
        }
    }
}
