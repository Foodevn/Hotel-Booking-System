using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models;
using Models.Factories;
using Models.RoomTypes;
using System.Collections.Generic;
using System.Linq;

namespace Hotel_Booking_System.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoomFactoryController : Controller
    {
        // GET: RoomFactory/Index
        public IActionResult Index()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "Unknown";
            var userName = User.Identity?.Name ?? "Unknown";

            Logger.Instance.LogUserAction(userId, userName, "Access Room Factory", "Viewed room factory demo page");

            return View();
        }

        // GET: RoomFactory/CreateSingle
        public IActionResult CreateSingle()
        {
            var room = RoomFactory.Instance.CreateRoom(RoomType.Single, "101", 1);
            ViewBag.RoomDetails = room.GetRoomDetails();
            ViewBag.RoomType = "Single Room";

            Logger.Instance.LogInfo($"Demo: Created Single Room 101", "RoomFactoryController");

            return View("RoomDetails", room);
        }

        // GET: RoomFactory/CreateDouble
        public IActionResult CreateDouble()
        {
            var room = RoomFactory.Instance.CreateRoom(RoomType.Double, "201", 2);
            ViewBag.RoomDetails = room.GetRoomDetails();
            ViewBag.RoomType = "Double Room";

            Logger.Instance.LogInfo($"Demo: Created Double Room 201", "RoomFactoryController");

            return View("RoomDetails", room);
        }

        // GET: RoomFactory/CreateSuite
        public IActionResult CreateSuite()
        {
            var room = RoomFactory.Instance.CreateRoom(RoomType.Suite, "501", 5);
            ViewBag.RoomDetails = room.GetRoomDetails();
            ViewBag.RoomType = "Suite Room";

            Logger.Instance.LogInfo($"Demo: Created Suite Room 501", "RoomFactoryController");

            return View("RoomDetails", room);
        }

        // GET: RoomFactory/CreateDeluxe
        public IActionResult CreateDeluxe()
        {
            var room = RoomFactory.Instance.CreateRoom(RoomType.Deluxe, "401", 4);
            ViewBag.RoomDetails = room.GetRoomDetails();
            ViewBag.RoomType = "Deluxe Room";

            Logger.Instance.LogInfo($"Demo: Created Deluxe Room 401", "RoomFactoryController");

            return View("RoomDetails", room);
        }

        // GET: RoomFactory/CreatePresidential
        public IActionResult CreatePresidential()
        {
            var room = RoomFactory.Instance.CreateRoom(RoomType.Presidential, "1001", 10);
            ViewBag.RoomDetails = room.GetRoomDetails();
            ViewBag.RoomType = "Presidential Room";

            Logger.Instance.LogInfo($"Demo: Created Presidential Room 1001", "RoomFactoryController");

            return View("RoomDetails", room);
        }

        // GET: RoomFactory/CreateFloor
        public IActionResult CreateFloor(int floorNumber = 3)
        {
            var distribution = new Dictionary<RoomType, int>
            {
                { RoomType.Single, 3 },
                { RoomType.Double, 4 },
                { RoomType.Suite, 2 }
            };

            var rooms = RoomFactory.Instance.CreateFloor(floorNumber, distribution);

            ViewBag.FloorNumber = floorNumber;
            ViewBag.TotalRooms = rooms.Count;

            Logger.Instance.LogInfo($"Demo: Created floor {floorNumber} with {rooms.Count} rooms", "RoomFactoryController");

            return View("FloorView", rooms);
        }

        // GET: RoomFactory/CreateHotel
        public IActionResult CreateHotel(int floors = 5)
        {
            var rooms = RoomFactory.Instance.CreateHotel(floors);

            ViewBag.NumberOfFloors = floors;
            ViewBag.TotalRooms = rooms.Count;

            // Group by room type for statistics
            var statistics = rooms.GroupBy(r => r.Type)
                                  .Select(g => new { Type = g.Key, Count = g.Count() })
                                  .ToList();

            ViewBag.Statistics = statistics;

            Logger.Instance.LogInfo($"Demo: Created hotel with {floors} floors and {rooms.Count} total rooms", "RoomFactoryController");

            return View("HotelView", rooms);
        }

        // GET: RoomFactory/CompareRooms
        public IActionResult CompareRooms()
        {
            var rooms = new List<BaseRoom>
            {
                RoomFactory.Instance.CreateRoom(RoomType.Single, "101", 1),
                RoomFactory.Instance.CreateRoom(RoomType.Double, "201", 2),
                RoomFactory.Instance.CreateRoom(RoomType.Suite, "501", 5),
                RoomFactory.Instance.CreateRoom(RoomType.Deluxe, "401", 4),
                RoomFactory.Instance.CreateRoom(RoomType.Presidential, "1001", 10)
            };

            Logger.Instance.LogInfo($"Demo: Comparing all room types", "RoomFactoryController");

            return View(rooms);
        }

        // GET: RoomFactory/PriceCalculator
        public IActionResult PriceCalculator(string roomType = "Double", int nights = 3, decimal discount = 0)
        {
            if (System.Enum.TryParse<RoomType>(roomType, true, out RoomType type))
            {
                var room = RoomFactory.Instance.CreateRoom(type, "DEMO", 1);
                var totalPrice = room.CalculatePrice(nights, discount);

                ViewBag.RoomType = roomType;
                ViewBag.Nights = nights;
                ViewBag.Discount = discount;
                ViewBag.BasePrice = room.Price;
                ViewBag.TotalPrice = totalPrice;
                ViewBag.Room = room;

                Logger.Instance.LogInfo($"Demo: Calculated price for {roomType} - {nights} nights - {discount}% discount = {totalPrice:N0} VNĐ", "RoomFactoryController");
            }

            return View();
        }

        // GET: RoomFactory/RoomTypeInfo
        public IActionResult RoomTypeInfo()
        {
            var roomTypes = RoomFactory.GetAllRoomTypes();
            var roomInfoList = new List<dynamic>();

            foreach (var roomType in roomTypes)
            {
                roomInfoList.Add(new
                {
                    Type = roomType.ToString(),
                    Description = RoomFactory.GetRoomTypeDescription(roomType),
                    BasePrice = RoomFactory.GetBasePrice(roomType)
                });
            }

            ViewBag.RoomTypes = roomInfoList;

            return View();
        }
    }
}
