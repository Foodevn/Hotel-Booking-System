using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Hotel_Booking_System.Services;
using Hotel_Booking_System.Services.Proxies;
using Models;

namespace Hotel_Booking_System.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ProxyDemoController : Controller
    {
        private readonly IRoomService _roomService;

        public ProxyDemoController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        // GET: ProxyDemo/Index
        public IActionResult Index()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "Unknown";
            var userName = User.Identity?.Name ?? "Unknown";

            Logger.Instance.LogUserAction(userId, userName, "Access Proxy Demo", "Viewed proxy pattern demo page");

            return View();
        }

        // GET: ProxyDemo/GuestAccess
        public IActionResult GuestAccess()
        {
            // Create proxy với Guest access level
            var guestProxy = new RoomServiceProxy(
                _roomService,
                AccessLevel.Guest,
                "guest123",
                "Guest User"
            );

            ViewBag.AccessLevel = "Guest";

            // Test operations
            var results = new Dictionary<string, object>
            {
                ["CanRead"] = TestReadAccess(guestProxy),
                ["CanSearch"] = TestSearchAccess(guestProxy),
                ["CanWrite"] = TestWriteAccess(guestProxy)
            };

            ViewBag.Results = results;

            Logger.Instance.LogInfo("Demo: Tested Guest access level", "ProxyDemoController");

            return View("AccessTest");
        }

        // GET: ProxyDemo/CustomerAccess
        public IActionResult CustomerAccess()
        {
            // Create proxy với Customer access level
            var customerProxy = new RoomServiceProxy(
                _roomService,
                AccessLevel.Customer,
                "customer123",
                "Customer User"
            );

            ViewBag.AccessLevel = "Customer";

            var results = new Dictionary<string, object>
            {
                ["CanRead"] = TestReadAccess(customerProxy),
                ["CanSearch"] = TestSearchAccess(customerProxy),
                ["CanWrite"] = TestWriteAccess(customerProxy)
            };

            ViewBag.Results = results;

            Logger.Instance.LogInfo("Demo: Tested Customer access level", "ProxyDemoController");

            return View("AccessTest");
        }

        // GET: ProxyDemo/AdminAccess
        public IActionResult AdminAccess()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "admin";
            var userName = User.Identity?.Name ?? "Admin";

            // Create proxy với Admin access level
            var adminProxy = new RoomServiceProxy(
                _roomService,
                AccessLevel.Admin,
                userId,
                userName
            );

            ViewBag.AccessLevel = "Admin";

            var results = new Dictionary<string, object>
            {
                ["CanRead"] = TestReadAccess(adminProxy),
                ["CanSearch"] = TestSearchAccess(adminProxy),
                ["CanWrite"] = TestWriteAccess(adminProxy)
            };

            ViewBag.Results = results;

            Logger.Instance.LogInfo("Demo: Tested Admin access level", "ProxyDemoController");

            return View("AccessTest");
        }

        // GET: ProxyDemo/CachingDemo
        public IActionResult CachingDemo()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "admin";
            var userName = User.Identity?.Name ?? "Admin";

            var proxy = new RoomServiceProxy(
                _roomService,
                AccessLevel.Admin,
                userId,
                userName
            );

            var benchmarks = new List<BenchmarkResult>();

            // Test 1: First call (Cache miss)
            var sw = System.Diagnostics.Stopwatch.StartNew();
            var rooms1 = proxy.GetAllRooms().ToList();
            sw.Stop();
            benchmarks.Add(new BenchmarkResult
            {
                CallNumber = 1,
                Description = "First call (Cache MISS)",
                ElapsedMilliseconds = sw.ElapsedMilliseconds,
                RoomCount = rooms1.Count
            });

            // Test 2: Second call (Cache hit)
            sw.Restart();
            var rooms2 = proxy.GetAllRooms().ToList();
            sw.Stop();
            benchmarks.Add(new BenchmarkResult
            {
                CallNumber = 2,
                Description = "Second call (Cache HIT)",
                ElapsedMilliseconds = sw.ElapsedMilliseconds,
                RoomCount = rooms2.Count
            });

            // Test 3: Third call (Cache hit)
            sw.Restart();
            var rooms3 = proxy.GetAllRooms().ToList();
            sw.Stop();
            benchmarks.Add(new BenchmarkResult
            {
                CallNumber = 3,
                Description = "Third call (Cache HIT)",
                ElapsedMilliseconds = sw.ElapsedMilliseconds,
                RoomCount = rooms3.Count
            });

            // Get cache statistics
            ViewBag.CacheStats = proxy.GetCacheStatistics();
            ViewBag.Benchmarks = benchmarks;

            Logger.Instance.LogInfo("Demo: Tested caching performance", "ProxyDemoController");

            return View();
        }

        // GET: ProxyDemo/ComparePerformance
        public IActionResult ComparePerformance()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "admin";
            var userName = User.Identity?.Name ?? "Admin";

            var results = new PerformanceComparison();

            // Without Proxy (Direct service)
            var directSw = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < 10; i++)
            {
                var rooms = _roomService.GetAllRooms().ToList();
            }
            directSw.Stop();
            results.DirectServiceTime = directSw.ElapsedMilliseconds;

            // With Proxy (Cached)
            var proxy = new RoomServiceProxy(_roomService, AccessLevel.Admin, userId, userName);
            var proxySw = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < 10; i++)
            {
                var rooms = proxy.GetAllRooms().ToList();
            }
            proxySw.Stop();
            results.ProxyServiceTime = proxySw.ElapsedMilliseconds;

            results.Improvement = ((results.DirectServiceTime - results.ProxyServiceTime) / (decimal)results.DirectServiceTime) * 100;

            ViewBag.Results = results;
            ViewBag.CacheStats = proxy.GetCacheStatistics();

            Logger.Instance.LogInfo($"Demo: Performance comparison - Direct: {results.DirectServiceTime}ms, Proxy: {results.ProxyServiceTime}ms", "ProxyDemoController");

            return View();
        }

        #region Helper Methods

        private bool TestReadAccess(RoomServiceProxy proxy)
        {
            try
            {
                var rooms = proxy.GetAllRooms();
                return rooms.Any();
            }
            catch
            {
                return false;
            }
        }

        private bool TestSearchAccess(RoomServiceProxy proxy)
        {
            try
            {
                var rooms = proxy.SearchRooms("test", null, null, null, null);
                return true; // If no exception, access granted
            }
            catch
            {
                return false;
            }
        }

        private bool TestWriteAccess(RoomServiceProxy proxy)
        {
            try
            {
                // Try to create a test room
                var testRoom = new Room
                {
                    RoomNumber = "TEST-999",
                    Type = "Single",
                    Price = 500000,
                    Status = "Available"
                };

                var userName = User.Identity?.Name ?? "Test";

                // This will return false if no access, but won't throw exception
                return proxy.CreateRoom(testRoom, userName);
            }
            catch
            {
                return false;
            }
        }

        #endregion
    }

    public class BenchmarkResult
    {
        public int CallNumber { get; set; }
        public string Description { get; set; } = string.Empty;
        public long ElapsedMilliseconds { get; set; }
        public int RoomCount { get; set; }
    }

    public class PerformanceComparison
    {
        public long DirectServiceTime { get; set; }
        public long ProxyServiceTime { get; set; }
        public decimal Improvement { get; set; }
    }
}
