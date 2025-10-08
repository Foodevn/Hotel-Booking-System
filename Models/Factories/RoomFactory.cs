using System;
using System.Collections.Generic;
using Models.RoomTypes;

namespace Models.Factories
{
    /// <summary>
    /// Enum định nghĩa các loại phòng
    /// </summary>
    public enum RoomType
    {
        Single,
        Double,
        Suite,
        Deluxe,
        Presidential
    }

    /// <summary>
    /// RoomFactory - Factory Design Pattern
    /// Chịu trách nhiệm tạo các đối tượng Room theo loại
    /// </summary>
    public class RoomFactory
    {
        // Singleton instance (optional - có thể dùng static methods)
        private static readonly Lazy<RoomFactory> _instance = new Lazy<RoomFactory>(() => new RoomFactory());
        public static RoomFactory Instance => _instance.Value;

        // Private constructor để enforce Singleton nếu muốn
        private RoomFactory()
        {
            Logger.Instance.LogInfo("RoomFactory initialized", "RoomFactory");
        }

        /// <summary>
        /// Tạo phòng theo loại (Factory Method)
        /// </summary>
        /// <param name="roomType">Loại phòng cần tạo</param>
        /// <param name="roomNumber">Số phòng</param>
        /// <param name="floor">Tầng</param>
        /// <returns>BaseRoom object</returns>
        public BaseRoom CreateRoom(RoomType roomType, string roomNumber, int floor = 1)
        {
            BaseRoom room;

            switch (roomType)
            {
                case RoomType.Single:
                    room = new SingleRoom();
                    Logger.Instance.LogInfo($"Created Single Room: {roomNumber}", "RoomFactory");
                    break;

                case RoomType.Double:
                    room = new DoubleRoom();
                    Logger.Instance.LogInfo($"Created Double Room: {roomNumber}", "RoomFactory");
                    break;

                case RoomType.Suite:
                    room = new SuiteRoom();
                    Logger.Instance.LogInfo($"Created Suite Room: {roomNumber}", "RoomFactory");
                    break;

                case RoomType.Deluxe:
                    room = new DeluxeRoom();
                    Logger.Instance.LogInfo($"Created Deluxe Room: {roomNumber}", "RoomFactory");
                    break;

                case RoomType.Presidential:
                    room = new PresidentialRoom();
                    Logger.Instance.LogInfo($"Created Presidential Room: {roomNumber}", "RoomFactory");
                    break;

                default:
                    Logger.Instance.LogWarning($"Unknown room type, creating Single Room by default", "RoomFactory");
                    room = new SingleRoom();
                    break;
            }

            // Set common properties
            room.RoomNumber = roomNumber;
            room.Floor = floor;

            // Set sea view for higher floors
            if (floor >= 5)
            {
                room.HasSeaView = true;
            }

            return room;
        }

        /// <summary>
        /// Tạo phòng từ string (overload)
        /// </summary>
        public BaseRoom CreateRoom(string roomTypeString, string roomNumber, int floor = 1)
        {
            if (Enum.TryParse<RoomType>(roomTypeString, true, out RoomType roomType))
            {
                return CreateRoom(roomType, roomNumber, floor);
            }

            Logger.Instance.LogWarning($"Invalid room type string: {roomTypeString}, creating Single Room", "RoomFactory");
            return CreateRoom(RoomType.Single, roomNumber, floor);
        }

        /// <summary>
        /// Tạo nhiều phòng cùng loại
        /// </summary>
        public List<BaseRoom> CreateRooms(RoomType roomType, int count, int startingFloor = 1)
        {
            var rooms = new List<BaseRoom>();
            int roomCounter = 1;

            for (int floor = startingFloor; floor < startingFloor + (count / 10) + 1; floor++)
            {
                for (int roomNum = 1; roomNum <= 10 && rooms.Count < count; roomNum++)
                {
                    string roomNumber = $"{floor}{roomNum:D2}";
                    var room = CreateRoom(roomType, roomNumber, floor);
                    rooms.Add(room);
                    roomCounter++;
                }
            }

            Logger.Instance.LogInfo($"Created {count} {roomType} rooms", "RoomFactory");
            return rooms;
        }

        /// <summary>
        /// Tạo một tầng đầy đủ các phòng
        /// </summary>
        public List<BaseRoom> CreateFloor(int floorNumber, Dictionary<RoomType, int> roomDistribution)
        {
            var rooms = new List<BaseRoom>();
            int roomCounter = 1;

            foreach (var kvp in roomDistribution)
            {
                RoomType roomType = kvp.Key;
                int count = kvp.Value;

                for (int i = 0; i < count; i++)
                {
                    string roomNumber = $"{floorNumber}{roomCounter:D2}";
                    var room = CreateRoom(roomType, roomNumber, floorNumber);
                    rooms.Add(room);
                    roomCounter++;
                }
            }

            Logger.Instance.LogInfo($"Created floor {floorNumber} with {rooms.Count} rooms", "RoomFactory");
            return rooms;
        }

        /// <summary>
        /// Tạo toàn bộ khách sạn (nhiều tầng)
        /// </summary>
        public List<BaseRoom> CreateHotel(int numberOfFloors)
        {
            var allRooms = new List<BaseRoom>();

            for (int floor = 1; floor <= numberOfFloors; floor++)
            {
                // Phân bổ phòng theo tầng
                Dictionary<RoomType, int> distribution;

                if (floor == numberOfFloors) // Tầng cao nhất - Presidential
                {
                    distribution = new Dictionary<RoomType, int>
                    {
                        { RoomType.Presidential, 2 },
                        { RoomType.Suite, 3 }
                    };
                }
                else if (floor >= numberOfFloors - 2) // Các tầng cao - Suite và Deluxe
                {
                    distribution = new Dictionary<RoomType, int>
                    {
                        { RoomType.Suite, 3 },
                        { RoomType.Deluxe, 4 },
                        { RoomType.Double, 3 }
                    };
                }
                else // Các tầng thấp - Standard rooms
                {
                    distribution = new Dictionary<RoomType, int>
                    {
                        { RoomType.Single, 4 },
                        { RoomType.Double, 6 }
                    };
                }

                var floorRooms = CreateFloor(floor, distribution);
                allRooms.AddRange(floorRooms);
            }

            Logger.Instance.LogInfo($"Created hotel with {numberOfFloors} floors and {allRooms.Count} total rooms", "RoomFactory");
            return allRooms;
        }

        /// <summary>
        /// Lấy thông tin về loại phòng
        /// </summary>
        public static string GetRoomTypeDescription(RoomType roomType)
        {
            return roomType switch
            {
                RoomType.Single => "Phòng đơn - Tiết kiệm, phù hợp cho 1 người",
                RoomType.Double => "Phòng đôi - Sang trọng, phù hợp cho 2 người",
                RoomType.Suite => "Phòng Suite - Cao cấp với phòng khách riêng",
                RoomType.Deluxe => "Phòng Deluxe - Hạng sang với view đẹp",
                RoomType.Presidential => "Phòng Presidential - Đỉnh cao của sự sang trọng",
                _ => "Unknown room type"
            };
        }

        /// <summary>
        /// Lấy giá cơ bản của từng loại phòng
        /// </summary>
        public static decimal GetBasePrice(RoomType roomType)
        {
            return roomType switch
            {
                RoomType.Single => 500000,
                RoomType.Double => 800000,
                RoomType.Suite => 1500000,
                RoomType.Deluxe => 1200000,
                RoomType.Presidential => 3000000,
                _ => 0
            };
        }

        /// <summary>
        /// Lấy danh sách tất cả loại phòng có sẵn
        /// </summary>
        public static List<RoomType> GetAllRoomTypes()
        {
            return new List<RoomType>
            {
                RoomType.Single,
                RoomType.Double,
                RoomType.Suite,
                RoomType.Deluxe,
                RoomType.Presidential
            };
        }

        /// <summary>
        /// Convert BaseRoom sang Room entity để lưu database
        /// </summary>
        public Room ConvertToEntity(BaseRoom baseRoom)
        {
            var room = baseRoom.ToRoomEntity();
            Logger.Instance.LogInfo($"Converted {baseRoom.Type} room {baseRoom.RoomNumber} to entity", "RoomFactory");
            return room;
        }

        /// <summary>
        /// Convert nhiều BaseRoom sang Room entities
        /// </summary>
        public List<Room> ConvertToEntities(List<BaseRoom> baseRooms)
        {
            var rooms = new List<Room>();
            foreach (var baseRoom in baseRooms)
            {
                rooms.Add(ConvertToEntity(baseRoom));
            }
            return rooms;
        }
    }
}
