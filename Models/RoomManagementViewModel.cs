using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class RoomManagementViewModel
    {
        public List<Room> Rooms { get; set; } = new List<Room>();
        public string? SearchTerm { get; set; }
        public string? FilterType { get; set; }
        public string? FilterStatus { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        // Statistics
        public int TotalRooms { get; set; }
        public int AvailableRooms { get; set; }
        public int OccupiedRooms { get; set; }
        public int MaintenanceRooms { get; set; }

        public Dictionary<string, int> TypeStatistics { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, int> StatusStatistics { get; set; } = new Dictionary<string, int>();
    }

    public class CreateRoomViewModel
    {
        [Required(ErrorMessage = "Số phòng là bắt buộc")]
        [StringLength(10)]
        public string RoomNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Loại phòng là bắt buộc")]
        public string Type { get; set; } = string.Empty;

        [Required(ErrorMessage = "Giá phòng là bắt buộc")]
        [Range(100000, 10000000, ErrorMessage = "Giá phòng phải từ 100,000 đến 10,000,000 VNĐ")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Trạng thái là bắt buộc")]
        public string Status { get; set; } = "Available";
    }

    public class EditRoomViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Số phòng là bắt buộc")]
        [StringLength(10)]
        public string RoomNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Loại phòng là bắt buộc")]
        public string Type { get; set; } = string.Empty;

        [Required(ErrorMessage = "Giá phòng là bắt buộc")]
        [Range(100000, 10000000, ErrorMessage = "Giá phòng phải từ 100,000 đến 10,000,000 VNĐ")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Trạng thái là bắt buộc")]
        public string Status { get; set; } = string.Empty;
    }
}
