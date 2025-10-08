using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models;

namespace Hotel_Booking_System.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "Unknown";
            var userName = User.Identity?.Name ?? "Unknown";

            Logger.Instance.LogUserAction(userId, userName, "Access Admin Dashboard", "Viewed admin homepage");

            ViewData["Username"] = User.Identity?.Name;
            return View();
        }

        public IActionResult ManageRooms()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "Unknown";
            var userName = User.Identity?.Name ?? "Unknown";

            Logger.Instance.LogUserAction(userId, userName, "Access Manage Rooms", "Redirected to Room controller");

            return RedirectToAction("Index", "Room");
        }

        public IActionResult ManageBookings()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "Unknown";
            var userName = User.Identity?.Name ?? "Unknown";

            Logger.Instance.LogUserAction(userId, userName, "Access Manage Bookings", "Viewed bookings management page");

            return View();
        }

        public IActionResult ManageUsers()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "Unknown";
            var userName = User.Identity?.Name ?? "Unknown";

            Logger.Instance.LogUserAction(userId, userName, "Access Manage Users", "Viewed users management page");

            return View();
        }

        public IActionResult ManagePayments()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "Unknown";
            var userName = User.Identity?.Name ?? "Unknown";

            Logger.Instance.LogUserAction(userId, userName, "Access Manage Payments", "Viewed payments management page");

            return View();
        }
    }
}
