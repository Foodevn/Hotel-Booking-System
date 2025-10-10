using Models;

namespace Hotel_Booking_System.Services.Proxies
{
    /// <summary>
    /// Proxy Pattern: Interface cho Room Service
    /// </summary>
    public interface IRoomServiceProxy
    {
        // Basic operations
        IEnumerable<Room> GetAllRooms();
        Room? GetRoomById(int id);
        Room? GetRoomByNumber(string roomNumber);
        IEnumerable<Room> GetAvailableRooms();

        // CRUD operations
        bool CreateRoom(Room room, string performedBy);
        bool UpdateRoom(Room room, string performedBy);
        bool DeleteRoom(int id, string performedBy);
        bool ChangeRoomStatus(int roomId, string newStatus, string performedBy);

        // Advanced queries
        IEnumerable<Room> SearchRooms(string? searchTerm, string? type, string? status, decimal? minPrice, decimal? maxPrice);
        RoomManagementViewModel GetRoomManagementData(string? searchTerm, string? type, string? status, decimal? minPrice, decimal? maxPrice);
        Dictionary<string, int> GetStatistics();

        // Validation
        bool ValidateRoomNumber(string roomNumber, int? excludeRoomId = null);

        // Cache management
        void ClearCache();
        void RefreshCache();
    }

    /// <summary>
    /// Access level cho proxy pattern
    /// </summary>
    public enum AccessLevel
    {
        Guest,      // Chỉ xem
        Customer,   // Xem + Search
        Admin       // Full access
    }

    /// <summary>
    /// Kết quả của proxy operation
    /// </summary>
    public class ProxyOperationResult<T>
    {
        public bool Success { get; set; }
        public T? Data { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool AccessDenied { get; set; }
        public bool CachedResult { get; set; }
    }
}
