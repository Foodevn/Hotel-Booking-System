using Hotel_Booking_System.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models;
using Models.Factories;
using System.Security.Claims;

namespace Hotel_Booking_System.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoomController : Controller
    {
        private readonly IRoomService _roomService;

        public RoomController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        // GET: Room/Index
        public IActionResult Index(string? searchTerm, string? type, string? status, decimal? minPrice, decimal? maxPrice)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "Unknown";
            var userName = User.Identity?.Name ?? "Unknown";

            Logger.Instance.LogUserAction(userId, userName, "View Rooms Management",
                $"Search: {searchTerm}, Type: {type}, Status: {status}");

            var viewModel = _roomService.GetRoomManagementData(searchTerm, type, status, minPrice, maxPrice);
            return View(viewModel);
        }

        // GET: Room/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Room/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateRoomViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var room = new Room
            {
                RoomNumber = model.RoomNumber,
                Type = model.Type,
                Price = model.Price,
                Status = model.Status
            };

            if (_roomService.CreateRoom(room))
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "Unknown";
                var userName = User.Identity?.Name ?? "Unknown";

                Logger.Instance.LogUserAction(userId, userName, "Create Room",
                    $"Created room {room.RoomNumber} - Type: {room.Type}");

                TempData["SuccessMessage"] = $"Phòng {model.RoomNumber} đã được tạo thành công!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Không thể tạo phòng. Số phòng có thể đã tồn tại.");
            return View(model);
        }

        // GET: Room/CreateFromFactory
        [HttpGet]
        public IActionResult CreateFromFactory()
        {
            ViewBag.RoomTypes = RoomFactory.GetAllRoomTypes();
            return View();
        }

        // POST: Room/CreateFromFactory
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateFromFactory(string roomType, string roomNumber, int floor)
        {
            try
            {
                // Use Factory Pattern to create room
                var baseRoom = RoomFactory.Instance.CreateRoom(roomType, roomNumber, floor);
                var room = RoomFactory.Instance.ConvertToEntity(baseRoom);

                if (_roomService.CreateRoom(room))
                {
                    var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "Unknown";
                    var userName = User.Identity?.Name ?? "Unknown";

                    Logger.Instance.LogUserAction(userId, userName, "Create Room via Factory",
                        $"Created {roomType} room {roomNumber} using Factory Pattern");

                    TempData["SuccessMessage"] = $"Phòng {roomType} {roomNumber} đã được tạo thành công từ Factory!";
                    return RedirectToAction(nameof(Index));
                }

                TempData["ErrorMessage"] = "Không thể tạo phòng. Số phòng có thể đã tồn tại.";
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("Error creating room from factory", "RoomController", ex);
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
            }

            ViewBag.RoomTypes = RoomFactory.GetAllRoomTypes();
            return View();
        }

        // GET: Room/Edit/5
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var room = _roomService.GetRoomById(id);
            if (room == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy phòng!";
                return RedirectToAction(nameof(Index));
            }

            var viewModel = new EditRoomViewModel
            {
                Id = room.Id,
                RoomNumber = room.RoomNumber,
                Type = room.Type,
                Price = room.Price,
                Status = room.Status
            };

            return View(viewModel);
        }

        // POST: Room/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(EditRoomViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var room = _roomService.GetRoomById(model.Id);
            if (room == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy phòng!";
                return RedirectToAction(nameof(Index));
            }

            room.RoomNumber = model.RoomNumber;
            room.Type = model.Type;
            room.Price = model.Price;
            room.Status = model.Status;

            if (_roomService.UpdateRoom(room))
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "Unknown";
                var userName = User.Identity?.Name ?? "Unknown";

                Logger.Instance.LogUserAction(userId, userName, "Update Room",
                    $"Updated room {room.RoomNumber}");

                TempData["SuccessMessage"] = $"Phòng {model.RoomNumber} đã được cập nhật thành công!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Không thể cập nhật phòng. Số phòng có thể đã tồn tại.");
            return View(model);
        }

        // GET: Room/Details/5
        public IActionResult Details(int id)
        {
            var room = _roomService.GetRoomById(id);
            if (room == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy phòng!";
                return RedirectToAction(nameof(Index));
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "Unknown";
            var userName = User.Identity?.Name ?? "Unknown";
            Logger.Instance.LogUserAction(userId, userName, "View Room Details", $"Room {room.RoomNumber}");

            return View(room);
        }

        // POST: Room/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var room = _roomService.GetRoomById(id);
            if (room == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy phòng!";
                return RedirectToAction(nameof(Index));
            }

            var roomNumber = room.RoomNumber;

            if (_roomService.DeleteRoom(id))
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "Unknown";
                var userName = User.Identity?.Name ?? "Unknown";

                Logger.Instance.LogUserAction(userId, userName, "Delete Room",
                    $"Deleted room {roomNumber}");

                TempData["SuccessMessage"] = $"Phòng {roomNumber} đã được xóa thành công!";
            }
            else
            {
                TempData["ErrorMessage"] = "Không thể xóa phòng!";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Room/ChangeStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangeStatus(int id, string newStatus)
        {
            var room = _roomService.GetRoomById(id);
            if (room == null)
            {
                return Json(new { success = false, message = "Không tìm thấy phòng!" });
            }

            if (_roomService.ChangeRoomStatus(id, newStatus))
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "Unknown";
                var userName = User.Identity?.Name ?? "Unknown";

                Logger.Instance.LogUserAction(userId, userName, "Change Room Status",
                    $"Room {room.RoomNumber} status changed to {newStatus}");

                return Json(new { success = true, message = $"Trạng thái phòng {room.RoomNumber} đã được cập nhật!" });
            }

            return Json(new { success = false, message = "Không thể cập nhật trạng thái!" });
        }

        // GET: Room/Statistics
        public IActionResult Statistics()
        {
            var stats = _roomService.GetStatistics();

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "Unknown";
            var userName = User.Identity?.Name ?? "Unknown";
            Logger.Instance.LogUserAction(userId, userName, "View Room Statistics", "Viewed statistics dashboard");

            return View(stats);
        }

        // GET: Room/BulkCreate
        [HttpGet]
        public IActionResult BulkCreate()
        {
            ViewBag.RoomTypes = RoomFactory.GetAllRoomTypes();
            return View();
        }

        // POST: Room/BulkCreate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BulkCreate(string roomType, int count, int startFloor)
        {
            try
            {
                var baseRooms = RoomFactory.Instance.CreateRooms(
                    Enum.Parse<RoomType>(roomType), count, startFloor);

                var rooms = RoomFactory.Instance.ConvertToEntities(baseRooms);

                int successCount = 0;
                foreach (var room in rooms)
                {
                    if (_roomService.CreateRoom(room))
                    {
                        successCount++;
                    }
                }

                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "Unknown";
                var userName = User.Identity?.Name ?? "Unknown";

                Logger.Instance.LogUserAction(userId, userName, "Bulk Create Rooms",
                    $"Created {successCount} {roomType} rooms using Factory Pattern");

                TempData["SuccessMessage"] = $"Đã tạo thành công {successCount}/{count} phòng {roomType}!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("Error in bulk create rooms", "RoomController", ex);
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
            }

            ViewBag.RoomTypes = RoomFactory.GetAllRoomTypes();
            return View();
        }
    }
}
