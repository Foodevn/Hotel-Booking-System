using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository.IRepository
{
    public interface IRoomRepository : IRepository<Room>
    {
        void Update(Room obj);
        void Save();

        // Advanced room management methods
        IEnumerable<Room> GetAvailableRooms();
        IEnumerable<Room> GetRoomsByType(string type);
        IEnumerable<Room> GetRoomsByStatus(string status);
        IEnumerable<Room> GetRoomsByPriceRange(decimal minPrice, decimal maxPrice);
        Room? GetRoomByNumber(string roomNumber);
        bool IsRoomAvailable(int roomId);
        void UpdateRoomStatus(int roomId, string status);
        int GetTotalRoomsCount();
        int GetAvailableRoomsCount();
        Dictionary<string, int> GetRoomStatistics();
    }
}
