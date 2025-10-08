using DataAccess.Repository.IRepository;
using Models;
using Models.Factories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Hotel_Booking_System.Services
{
    /// <summary>
    /// Room Service - Service Layer Pattern
    /// Encapsulates business logic cho room management
    /// </summary>
    public interface IRoomService
    {
        IEnumerable<Room> GetAllRooms();
        IEnumerable<Room> GetAvailableRooms();
        IEnumerable<Room> SearchRooms(string? searchTerm, string? type, string? status, decimal? minPrice, decimal? maxPrice);
        Room? GetRoomById(int id);
        Room? GetRoomByNumber(string roomNumber);
        bool CreateRoom(Room room);
        bool UpdateRoom(Room room);
        bool DeleteRoom(int id);
        bool ChangeRoomStatus(int roomId, string newStatus);
        RoomManagementViewModel GetRoomManagementData(string? searchTerm, string? type, string? status, decimal? minPrice, decimal? maxPrice);
        Dictionary<string, int> GetStatistics();
        bool ValidateRoomNumber(string roomNumber, int? excludeRoomId = null);
    }

    public class RoomService : IRoomService
    {
        private readonly IRoomRepository _roomRepository;

        public RoomService(IRoomRepository roomRepository)
        {
            _roomRepository = roomRepository;
        }

        public IEnumerable<Room> GetAllRooms()
        {
            Logger.Instance.LogInfo("Fetching all rooms", "RoomService");
            return _roomRepository.GetAll();
        }

        public IEnumerable<Room> GetAvailableRooms()
        {
            Logger.Instance.LogInfo("Fetching available rooms", "RoomService");
            return _roomRepository.GetAvailableRooms();
        }

        public IEnumerable<Room> SearchRooms(string? searchTerm, string? type, string? status, decimal? minPrice, decimal? maxPrice)
        {
            var rooms = _roomRepository.GetAll().AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                rooms = rooms.Where(r => r.RoomNumber.Contains(searchTerm) || r.Type.Contains(searchTerm));
            }

            if (!string.IsNullOrWhiteSpace(type))
            {
                rooms = rooms.Where(r => r.Type == type);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                rooms = rooms.Where(r => r.Status == status);
            }

            if (minPrice.HasValue)
            {
                rooms = rooms.Where(r => r.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                rooms = rooms.Where(r => r.Price <= maxPrice.Value);
            }

            Logger.Instance.LogInfo($"Search completed with {rooms.Count()} results", "RoomService");
            return rooms.ToList();
        }

        public Room? GetRoomById(int id)
        {
            return _roomRepository.Get(r => r.Id == id);
        }

        public Room? GetRoomByNumber(string roomNumber)
        {
            return _roomRepository.GetRoomByNumber(roomNumber);
        }

        public bool CreateRoom(Room room)
        {
            try
            {
                // Validate room number uniqueness
                if (!ValidateRoomNumber(room.RoomNumber))
                {
                    Logger.Instance.LogWarning($"Room number {room.RoomNumber} already exists", "RoomService");
                    return false;
                }

                _roomRepository.Add(room);
                _roomRepository.Save();

                Logger.Instance.LogDatabase("INSERT", "Rooms", $"Room {room.RoomNumber} created");
                Logger.Instance.LogInfo($"Room {room.RoomNumber} created successfully", "RoomService");

                return true;
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError($"Failed to create room {room.RoomNumber}", "RoomService", ex);
                return false;
            }
        }

        public bool UpdateRoom(Room room)
        {
            try
            {
                // Validate room number uniqueness (excluding current room)
                if (!ValidateRoomNumber(room.RoomNumber, room.Id))
                {
                    Logger.Instance.LogWarning($"Room number {room.RoomNumber} already exists", "RoomService");
                    return false;
                }

                _roomRepository.Update(room);
                _roomRepository.Save();

                Logger.Instance.LogDatabase("UPDATE", "Rooms", $"Room {room.RoomNumber} updated");
                Logger.Instance.LogInfo($"Room {room.RoomNumber} updated successfully", "RoomService");

                return true;
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError($"Failed to update room {room.RoomNumber}", "RoomService", ex);
                return false;
            }
        }

        public bool DeleteRoom(int id)
        {
            try
            {
                var room = GetRoomById(id);
                if (room == null)
                {
                    Logger.Instance.LogWarning($"Room with ID {id} not found", "RoomService");
                    return false;
                }

                _roomRepository.Remove(room);
                _roomRepository.Save();

                Logger.Instance.LogDatabase("DELETE", "Rooms", $"Room {room.RoomNumber} deleted");
                Logger.Instance.LogInfo($"Room {room.RoomNumber} deleted successfully", "RoomService");

                return true;
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError($"Failed to delete room with ID {id}", "RoomService", ex);
                return false;
            }
        }

        public bool ChangeRoomStatus(int roomId, string newStatus)
        {
            try
            {
                var room = GetRoomById(roomId);
                if (room == null)
                {
                    Logger.Instance.LogWarning($"Room with ID {roomId} not found", "RoomService");
                    return false;
                }

                var oldStatus = room.Status;
                room.Status = newStatus;
                _roomRepository.Update(room);
                _roomRepository.Save();

                Logger.Instance.LogInfo($"Room {room.RoomNumber} status changed from {oldStatus} to {newStatus}", "RoomService");

                return true;
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError($"Failed to change room status", "RoomService", ex);
                return false;
            }
        }

        public RoomManagementViewModel GetRoomManagementData(string? searchTerm, string? type, string? status, decimal? minPrice, decimal? maxPrice)
        {
            var viewModel = new RoomManagementViewModel
            {
                SearchTerm = searchTerm,
                FilterType = type,
                FilterStatus = status,
                MinPrice = minPrice,
                MaxPrice = maxPrice
            };

            // Get filtered rooms
            viewModel.Rooms = SearchRooms(searchTerm, type, status, minPrice, maxPrice).ToList();

            // Get statistics
            var allRooms = _roomRepository.GetAll().ToList();
            viewModel.TotalRooms = allRooms.Count;
            viewModel.AvailableRooms = allRooms.Count(r => r.Status == "Available");
            viewModel.OccupiedRooms = allRooms.Count(r => r.Status == "Occupied");
            viewModel.MaintenanceRooms = allRooms.Count(r => r.Status == "Maintenance");

            // Type statistics
            viewModel.TypeStatistics = allRooms
                .GroupBy(r => r.Type)
                .ToDictionary(g => g.Key, g => g.Count());

            // Status statistics
            viewModel.StatusStatistics = allRooms
                .GroupBy(r => r.Status)
                .ToDictionary(g => g.Key, g => g.Count());

            return viewModel;
        }

        public Dictionary<string, int> GetStatistics()
        {
            return _roomRepository.GetRoomStatistics();
        }

        public bool ValidateRoomNumber(string roomNumber, int? excludeRoomId = null)
        {
            var existingRoom = _roomRepository.GetRoomByNumber(roomNumber);

            if (existingRoom == null)
                return true;

            if (excludeRoomId.HasValue && existingRoom.Id == excludeRoomId.Value)
                return true;

            return false;
        }
    }
}
