using DataAccess.Data;
using DataAccess.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class RoomRepository : Repository<Room>, IRoomRepository
    {
        private readonly ApplicationDbContext _db;

        public RoomRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(Room obj)
        {
            _db.Rooms.Update(obj);
        }

        public void Save()
        {
            _db.SaveChanges();
        }

        public IEnumerable<Room> GetAvailableRooms()
        {
            return _db.Rooms.Where(r => r.Status == "Available").ToList();
        }

        public IEnumerable<Room> GetRoomsByType(string type)
        {
            return _db.Rooms.Where(r => r.Type == type).ToList();
        }

        public IEnumerable<Room> GetRoomsByStatus(string status)
        {
            return _db.Rooms.Where(r => r.Status == status).ToList();
        }

        public IEnumerable<Room> GetRoomsByPriceRange(decimal minPrice, decimal maxPrice)
        {
            return _db.Rooms.Where(r => r.Price >= minPrice && r.Price <= maxPrice).ToList();
        }

        public Room? GetRoomByNumber(string roomNumber)
        {
            return _db.Rooms.FirstOrDefault(r => r.RoomNumber == roomNumber);
        }

        public bool IsRoomAvailable(int roomId)
        {
            var room = _db.Rooms.Find(roomId);
            return room != null && room.Status == "Available";
        }

        public void UpdateRoomStatus(int roomId, string status)
        {
            var room = _db.Rooms.Find(roomId);
            if (room != null)
            {
                room.Status = status;
                _db.SaveChanges();
            }
        }

        public int GetTotalRoomsCount()
        {
            return _db.Rooms.Count();
        }

        public int GetAvailableRoomsCount()
        {
            return _db.Rooms.Count(r => r.Status == "Available");
        }

        public Dictionary<string, int> GetRoomStatistics()
        {
            var stats = new Dictionary<string, int>();

            // Thống kê theo loại phòng
            var typeStats = _db.Rooms.GroupBy(r => r.Type)
                                     .Select(g => new { Type = g.Key, Count = g.Count() })
                                     .ToList();

            foreach (var stat in typeStats)
            {
                stats[$"Type_{stat.Type}"] = stat.Count;
            }

            // Thống kê theo trạng thái
            var statusStats = _db.Rooms.GroupBy(r => r.Status)
                                       .Select(g => new { Status = g.Key, Count = g.Count() })
                                       .ToList();

            foreach (var stat in statusStats)
            {
                stats[$"Status_{stat.Status}"] = stat.Count;
            }

            stats["Total"] = _db.Rooms.Count();

            return stats;
        }
    }
}
