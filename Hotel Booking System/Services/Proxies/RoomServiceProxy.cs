using Models;

namespace Hotel_Booking_System.Services.Proxies
{
    /// <summary>
    /// Proxy Pattern: Virtual Proxy với Access Control, Caching, và Logging
    /// </summary>
    public class RoomServiceProxy : IRoomServiceProxy
    {
        private readonly IRoomService _realService;
        private readonly AccessLevel _accessLevel;
        private readonly string _userId;
        private readonly string _userName;

        // Cache storage
        private Dictionary<int, Room>? _roomCache;
        private List<Room>? _allRoomsCache;
        private DateTime _lastCacheUpdate;
        private readonly TimeSpan _cacheExpiration = TimeSpan.FromMinutes(10);

        // Statistics
        private int _cacheHits = 0;
        private int _cacheMisses = 0;

        public RoomServiceProxy(
            IRoomService realService,
            AccessLevel accessLevel,
            string userId = "Anonymous",
            string userName = "Anonymous")
        {
            _realService = realService;
            _accessLevel = accessLevel;
            _userId = userId;
            _userName = userName;
            _lastCacheUpdate = DateTime.MinValue;

            Logger.Instance.LogInfo(
                $"RoomServiceProxy created for user {userName} with access level: {accessLevel}",
                "RoomServiceProxy"
            );
        }

        #region Read Operations (Cached)

        public IEnumerable<Room> GetAllRooms()
        {
            LogAccess("GetAllRooms");

            // Check access
            if (!HasReadAccess())
            {
                Logger.Instance.LogWarning($"Access denied: {_userName} attempted GetAllRooms", "RoomServiceProxy");
                return Enumerable.Empty<Room>();
            }

            // Check cache
            if (IsCacheValid() && _allRoomsCache != null)
            {
                _cacheHits++;
                Logger.Instance.LogInfo($"Cache HIT: GetAllRooms (Total hits: {_cacheHits})", "RoomServiceProxy");
                return _allRoomsCache;
            }

            // Cache miss - load from real service
            _cacheMisses++;
            Logger.Instance.LogInfo($"Cache MISS: GetAllRooms (Total misses: {_cacheMisses})", "RoomServiceProxy");

            var rooms = _realService.GetAllRooms().ToList();
            _allRoomsCache = rooms;
            _lastCacheUpdate = DateTime.Now;

            return rooms;
        }

        public Room? GetRoomById(int id)
        {
            LogAccess($"GetRoomById({id})");

            if (!HasReadAccess())
            {
                Logger.Instance.LogWarning($"Access denied: {_userName} attempted GetRoomById({id})", "RoomServiceProxy");
                return null;
            }

            // Try cache first
            if (IsCacheValid() && _roomCache != null && _roomCache.ContainsKey(id))
            {
                _cacheHits++;
                Logger.Instance.LogInfo($"Cache HIT: GetRoomById({id})", "RoomServiceProxy");
                return _roomCache[id];
            }

            // Load from real service
            _cacheMisses++;
            var room = _realService.GetRoomById(id);

            if (room != null)
            {
                // Initialize cache if needed
                if (_roomCache == null)
                    _roomCache = new Dictionary<int, Room>();

                _roomCache[id] = room;
            }

            return room;
        }

        public Room? GetRoomByNumber(string roomNumber)
        {
            LogAccess($"GetRoomByNumber({roomNumber})");

            if (!HasReadAccess())
            {
                Logger.Instance.LogWarning($"Access denied: {_userName} attempted GetRoomByNumber({roomNumber})", "RoomServiceProxy");
                return null;
            }

            // Delegate to real service (no caching for this specific query)
            return _realService.GetRoomByNumber(roomNumber);
        }

        public IEnumerable<Room> GetAvailableRooms()
        {
            LogAccess("GetAvailableRooms");

            if (!HasReadAccess())
            {
                Logger.Instance.LogWarning($"Access denied: {_userName} attempted GetAvailableRooms", "RoomServiceProxy");
                return Enumerable.Empty<Room>();
            }

            // Use cached data if available
            if (IsCacheValid() && _allRoomsCache != null)
            {
                _cacheHits++;
                return _allRoomsCache.Where(r => r.Status == "Available");
            }

            return _realService.GetAvailableRooms();
        }

        public IEnumerable<Room> SearchRooms(string? searchTerm, string? type, string? status, decimal? minPrice, decimal? maxPrice)
        {
            LogAccess($"SearchRooms(term:{searchTerm}, type:{type}, status:{status})");

            if (!HasSearchAccess())
            {
                Logger.Instance.LogWarning($"Access denied: {_userName} attempted SearchRooms", "RoomServiceProxy");
                return Enumerable.Empty<Room>();
            }

            return _realService.SearchRooms(searchTerm, type, status, minPrice, maxPrice);
        }

        public RoomManagementViewModel GetRoomManagementData(string? searchTerm, string? type, string? status, decimal? minPrice, decimal? maxPrice)
        {
            LogAccess("GetRoomManagementData");

            if (!HasReadAccess())
            {
                Logger.Instance.LogWarning($"Access denied: {_userName} attempted GetRoomManagementData", "RoomServiceProxy");
                return new RoomManagementViewModel();
            }

            return _realService.GetRoomManagementData(searchTerm, type, status, minPrice, maxPrice);
        }

        public Dictionary<string, int> GetStatistics()
        {
            LogAccess("GetStatistics");

            if (!HasReadAccess())
            {
                Logger.Instance.LogWarning($"Access denied: {_userName} attempted GetStatistics", "RoomServiceProxy");
                return new Dictionary<string, int>();
            }

            return _realService.GetStatistics();
        }

        #endregion

        #region Write Operations (Require Admin Access)

        public bool CreateRoom(Room room, string performedBy)
        {
            LogAccess($"CreateRoom({room.RoomNumber})");

            if (!HasWriteAccess())
            {
                Logger.Instance.LogWarning(
                    $"Access DENIED: {_userName} attempted CreateRoom({room.RoomNumber})",
                    "RoomServiceProxy"
                );
                return false;
            }

            Logger.Instance.LogUserAction(
                _userId,
                _userName,
                "Create Room",
                $"Room Number: {room.RoomNumber}, Type: {room.Type}"
            );

            var result = _realService.CreateRoom(room);

            if (result)
            {
                InvalidateCache();
                Logger.Instance.LogInfo($"Room created successfully: {room.RoomNumber}", "RoomServiceProxy");
            }

            return result;
        }

        public bool UpdateRoom(Room room, string performedBy)
        {
            LogAccess($"UpdateRoom({room.Id})");

            if (!HasWriteAccess())
            {
                Logger.Instance.LogWarning(
                    $"Access DENIED: {_userName} attempted UpdateRoom({room.Id})",
                    "RoomServiceProxy"
                );
                return false;
            }

            Logger.Instance.LogUserAction(
                _userId,
                _userName,
                "Update Room",
                $"Room ID: {room.Id}, Room Number: {room.RoomNumber}"
            );

            var result = _realService.UpdateRoom(room);

            if (result)
            {
                InvalidateCache();
                Logger.Instance.LogInfo($"Room updated successfully: {room.RoomNumber}", "RoomServiceProxy");
            }

            return result;
        }

        public bool DeleteRoom(int id, string performedBy)
        {
            LogAccess($"DeleteRoom({id})");

            if (!HasWriteAccess())
            {
                Logger.Instance.LogWarning(
                    $"Access DENIED: {_userName} attempted DeleteRoom({id})",
                    "RoomServiceProxy"
                );
                return false;
            }

            Logger.Instance.LogUserAction(
                _userId,
                _userName,
                "Delete Room",
                $"Room ID: {id}"
            );

            var result = _realService.DeleteRoom(id);

            if (result)
            {
                InvalidateCache();
                Logger.Instance.LogInfo($"Room deleted successfully: {id}", "RoomServiceProxy");
            }

            return result;
        }

        public bool ChangeRoomStatus(int roomId, string newStatus, string performedBy)
        {
            LogAccess($"ChangeRoomStatus({roomId}, {newStatus})");

            if (!HasWriteAccess())
            {
                Logger.Instance.LogWarning(
                    $"Access DENIED: {_userName} attempted ChangeRoomStatus({roomId})",
                    "RoomServiceProxy"
                );
                return false;
            }

            Logger.Instance.LogUserAction(
                _userId,
                _userName,
                "Change Room Status",
                $"Room ID: {roomId}, New Status: {newStatus}"
            );

            var result = _realService.ChangeRoomStatus(roomId, newStatus);

            if (result)
            {
                InvalidateCache();
                Logger.Instance.LogInfo($"Room status changed: {roomId} -> {newStatus}", "RoomServiceProxy");
            }

            return result;
        }

        public bool ValidateRoomNumber(string roomNumber, int? excludeRoomId = null)
        {
            LogAccess($"ValidateRoomNumber({roomNumber})");

            if (!HasReadAccess())
            {
                return false;
            }

            return _realService.ValidateRoomNumber(roomNumber, excludeRoomId);
        }

        #endregion

        #region Cache Management

        public void ClearCache()
        {
            _roomCache = null;
            _allRoomsCache = null;
            _lastCacheUpdate = DateTime.MinValue;

            Logger.Instance.LogInfo(
                $"Cache cleared. Stats - Hits: {_cacheHits}, Misses: {_cacheMisses}",
                "RoomServiceProxy"
            );

            // Reset statistics
            _cacheHits = 0;
            _cacheMisses = 0;
        }

        public void RefreshCache()
        {
            Logger.Instance.LogInfo("Refreshing cache...", "RoomServiceProxy");

            _allRoomsCache = _realService.GetAllRooms().ToList();
            _roomCache = _allRoomsCache.ToDictionary(r => r.Id, r => r);
            _lastCacheUpdate = DateTime.Now;

            Logger.Instance.LogInfo($"Cache refreshed with {_allRoomsCache.Count} rooms", "RoomServiceProxy");
        }

        private void InvalidateCache()
        {
            Logger.Instance.LogInfo("Cache invalidated due to write operation", "RoomServiceProxy");
            ClearCache();
        }

        private bool IsCacheValid()
        {
            return _allRoomsCache != null &&
                   (DateTime.Now - _lastCacheUpdate) < _cacheExpiration;
        }

        #endregion

        #region Access Control

        private bool HasReadAccess()
        {
            // All access levels can read
            return true;
        }

        private bool HasSearchAccess()
        {
            // Customer and Admin can search
            return _accessLevel >= AccessLevel.Customer;
        }

        private bool HasWriteAccess()
        {
            // Only Admin can write
            return _accessLevel == AccessLevel.Admin;
        }

        private void LogAccess(string operation)
        {
            Logger.Instance.LogInfo(
                $"User: {_userName} ({_accessLevel}) - Operation: {operation}",
                "RoomServiceProxy"
            );
        }

        #endregion

        #region Statistics

        public string GetCacheStatistics()
        {
            decimal hitRate = (_cacheHits + _cacheMisses) > 0
                ? (decimal)_cacheHits / (_cacheHits + _cacheMisses) * 100
                : 0;

            return $"Cache Statistics:\n" +
                   $"- Hits: {_cacheHits}\n" +
                   $"- Misses: {_cacheMisses}\n" +
                   $"- Hit Rate: {hitRate:F2}%\n" +
                   $"- Last Update: {_lastCacheUpdate:yyyy-MM-dd HH:mm:ss}\n" +
                   $"- Cached Items: {_allRoomsCache?.Count ?? 0}";
        }

        #endregion
    }
}
