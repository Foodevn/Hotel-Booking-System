using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Hotel_Booking_System.Services;
using Models;
using System.Security.Claims;

namespace Hotel_Booking_System.Controllers
{
    [Authorize(Roles = "Customer")]
    public class CustomerController : Controller
    {
        private readonly IBookingService _bookingService;
        private readonly IRoomService _roomService;

        public CustomerController(IBookingService bookingService, IRoomService roomService)
        {
            _bookingService = bookingService;
            _roomService = roomService;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            return userIdClaim != null ? int.Parse(userIdClaim.Value) : 0;
        }

        public IActionResult Index()
        {
            ViewData["Username"] = User.Identity?.Name;
            return View();
        }

        // GET: Hiển thị form tìm kiếm phòng
        [HttpGet]
        public IActionResult BookRoom()
        {
            var model = new BookingViewModel
            {
                CheckInDate = DateTime.Today.AddDays(1),
                CheckOutDate = DateTime.Today.AddDays(2)
            };
            return View(model);
        }

        // POST: Tìm kiếm phòng trống
        [HttpPost]
        public IActionResult SearchRooms(BookingViewModel model)
        {
            if (model.CheckInDate >= model.CheckOutDate)
            {
                ModelState.AddModelError("", "Ngày trả phòng phải sau ngày nhận phòng!");
                return View("BookRoom", model);
            }

            if (model.CheckInDate < DateTime.Today)
            {
                ModelState.AddModelError("", "Ngày nhận phòng không thể là ngày trong quá khứ!");
                return View("BookRoom", model);
            }

            model.AvailableRooms = _bookingService.GetAvailableRooms(model.CheckInDate, model.CheckOutDate);

            if (!model.AvailableRooms.Any())
            {
                ViewBag.Message = "Không có phòng trống trong khoảng thời gian này!";
            }

            return View("BookRoom", model);
        }

        // GET: Xác nhận đặt phòng
        [HttpGet]
        public IActionResult ConfirmBooking(int roomId, DateTime checkIn, DateTime checkOut)
        {
            var room = _roomService.GetRoomById(roomId);
            if (room == null)
            {
                TempData["Error"] = "Không tìm thấy phòng!";
                return RedirectToAction("BookRoom");
            }

            var numberOfNights = (checkOut - checkIn).Days;
            var totalPrice = _bookingService.CalculateTotalPrice(roomId, checkIn, checkOut);

            var model = new BookingViewModel
            {
                RoomId = roomId,
                RoomNumber = room.RoomNumber,
                RoomType = room.Type,
                PricePerNight = room.Price,
                CheckInDate = checkIn,
                CheckOutDate = checkOut,
                NumberOfNights = numberOfNights,
                TotalPrice = totalPrice
            };

            return View(model);
        }

        // POST: Xác nhận đặt phòng
        [HttpPost]
        public IActionResult ConfirmBooking(BookingViewModel model)
        {
            var userId = GetCurrentUserId();

            var booking = new Booking
            {
                UserId = userId,
                RoomId = model.RoomId,
                CheckInDate = model.CheckInDate,
                CheckOutDate = model.CheckOutDate
            };

            if (_bookingService.CreateBooking(booking, out string errorMessage))
            {
                TempData["Success"] = "Đặt phòng thành công! Vui lòng thanh toán để hoàn tất.";
                return RedirectToAction("PaymentInfo", new { bookingId = booking.Id });
            }
            else
            {
                TempData["Error"] = errorMessage;
                return RedirectToAction("BookRoom");
            }
        }

        // GET: Thông tin thanh toán
        [HttpGet]
        public IActionResult PaymentInfo(int bookingId)
        {
            var userId = GetCurrentUserId();
            var booking = _bookingService.GetBookingById(bookingId, userId);

            if (booking == null)
            {
                TempData["Error"] = "Không tìm thấy booking!";
                return RedirectToAction("MyBookings");
            }

            var room = _roomService.GetRoomById(booking.RoomId);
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
                Status = booking.Status
            };

            return View(model);
        }

        // GET: Danh sách booking của customer
        public IActionResult MyBookings()
        {
            var userId = GetCurrentUserId();
            var bookings = _bookingService.GetCustomerBookings(userId);

            var model = new CustomerBookingsViewModel
            {
                Bookings = bookings.Select(b =>
                {
                    var room = _roomService.GetRoomById(b.RoomId);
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
                        PaymentId = b.Payment?.Id,
                        PaymentMethod = b.Payment?.Method,
                        PaymentStatus = b.Payment?.PaymentStatus
                    };
                }).ToList()
            };

            return View(model);
        }

        // POST: Hủy booking
        [HttpPost]
        public IActionResult CancelBooking(int bookingId)
        {
            var userId = GetCurrentUserId();

            if (_bookingService.CancelBooking(bookingId, userId, out string errorMessage))
            {
                TempData["Success"] = "Hủy booking thành công!";
            }
            else
            {
                TempData["Error"] = errorMessage;
            }

            return RedirectToAction("MyBookings");
        }

        public IActionResult Profile()
        {
            return View();
        }
    }
}
