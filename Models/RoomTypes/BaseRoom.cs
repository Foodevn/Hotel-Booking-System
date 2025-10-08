using System;
using System.Collections.Generic;

namespace Models.RoomTypes
{
    /// <summary>
    /// Abstract base class cho tất cả các loại phòng
    /// </summary>
    public abstract class BaseRoom
    {
        public string RoomNumber { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Status { get; set; } = "Available";
        public int MaxOccupancy { get; set; }
        public double AreaInSquareMeters { get; set; }
        public List<string> Amenities { get; set; } = new List<string>();
        public string Description { get; set; } = string.Empty;
        public string BedType { get; set; } = string.Empty;
        public bool HasBalcony { get; set; }
        public bool HasSeaView { get; set; }
        public int Floor { get; set; }

        /// <summary>
        /// Abstract method để khởi tạo các thuộc tính đặc trưng của từng loại phòng
        /// </summary>
        public abstract void Initialize();

        /// <summary>
        /// Lấy thông tin chi tiết của phòng
        /// </summary>
        public virtual string GetRoomDetails()
        {
            return $"Phòng {RoomNumber} - {Type}\n" +
                   $"Giá: {Price:N0} VNĐ/đêm\n" +
                   $"Sức chứa: {MaxOccupancy} người\n" +
                   $"Diện tích: {AreaInSquareMeters}m²\n" +
                   $"Loại giường: {BedType}\n" +
                   $"Tầng: {Floor}\n" +
                   $"Ban công: {(HasBalcony ? "Có" : "Không")}\n" +
                   $"View biển: {(HasSeaView ? "Có" : "Không")}\n" +
                   $"Tiện nghi: {string.Join(", ", Amenities)}\n" +
                   $"Trạng thái: {Status}";
        }

        /// <summary>
        /// Tính giá với discount
        /// </summary>
        public virtual decimal CalculatePrice(int numberOfNights, decimal discountPercent = 0)
        {
            decimal totalPrice = Price * numberOfNights;
            if (discountPercent > 0)
            {
                totalPrice -= totalPrice * (discountPercent / 100);
            }
            return totalPrice;
        }

        /// <summary>
        /// Chuyển đổi sang Room entity
        /// </summary>
        public Room ToRoomEntity()
        {
            return new Room
            {
                RoomNumber = this.RoomNumber,
                Type = this.Type,
                Price = this.Price,
                Status = this.Status
            };
        }
    }

    /// <summary>
    /// Phòng đơn - Giá rẻ, phù hợp cho 1 người
    /// </summary>
    public class SingleRoom : BaseRoom
    {
        public SingleRoom()
        {
            Type = "Single";
            Initialize();
        }

        public override void Initialize()
        {
            Price = 500000;
            MaxOccupancy = 1;
            AreaInSquareMeters = 20;
            BedType = "Giường đơn";
            HasBalcony = false;
            HasSeaView = false;

            Amenities = new List<string>
            {
                "WiFi miễn phí",
                "TV LCD 32 inch",
                "Điều hòa",
                "Tủ lạnh mini",
                "Bàn làm việc",
                "Phòng tắm riêng"
            };

            Description = "Phòng đơn tiện nghi, phù hợp cho khách đi công tác hoặc du lịch một mình";
        }
    }

    /// <summary>
    /// Phòng đôi - Phù hợp cho 2 người
    /// </summary>
    public class DoubleRoom : BaseRoom
    {
        public DoubleRoom()
        {
            Type = "Double";
            Initialize();
        }

        public override void Initialize()
        {
            Price = 800000;
            MaxOccupancy = 2;
            AreaInSquareMeters = 30;
            BedType = "Giường đôi King Size";
            HasBalcony = true;
            HasSeaView = false;

            Amenities = new List<string>
            {
                "WiFi miễn phí",
                "TV LCD 42 inch",
                "Điều hòa",
                "Tủ lạnh",
                "Minibar",
                "Bàn làm việc",
                "Phòng tắm riêng với bồn tắm",
                "Máy sấy tóc",
                "Két an toàn"
            };

            Description = "Phòng đôi sang trọng với ban công, phù hợp cho cặp đôi hoặc vợ chồng";
        }
    }

    /// <summary>
    /// Phòng Suite - Cao cấp, rộng rãi
    /// </summary>
    public class SuiteRoom : BaseRoom
    {
        public SuiteRoom()
        {
            Type = "Suite";
            Initialize();
        }

        public override void Initialize()
        {
            Price = 1500000;
            MaxOccupancy = 4;
            AreaInSquareMeters = 50;
            BedType = "1 giường King + 1 giường đơn";
            HasBalcony = true;
            HasSeaView = true;

            Amenities = new List<string>
            {
                "WiFi miễn phí tốc độ cao",
                "TV LCD 55 inch Smart TV",
                "Điều hòa thông minh",
                "Tủ lạnh lớn",
                "Minibar cao cấp",
                "Bàn làm việc rộng",
                "Phòng khách riêng",
                "Phòng tắm với bồn tắm Jacuzzi",
                "Máy sấy tóc cao cấp",
                "Két an toàn điện tử",
                "Máy pha cà phê Nespresso",
                "Bộ đồ ngủ cao cấp"
            };

            Description = "Phòng Suite cao cấp với view biển tuyệt đẹp, phòng khách riêng biệt";
        }
    }

    /// <summary>
    /// Phòng Deluxe - Hạng sang
    /// </summary>
    public class DeluxeRoom : BaseRoom
    {
        public DeluxeRoom()
        {
            Type = "Deluxe";
            Initialize();
        }

        public override void Initialize()
        {
            Price = 1200000;
            MaxOccupancy = 3;
            AreaInSquareMeters = 40;
            BedType = "Giường King Size + Sofa bed";
            HasBalcony = true;
            HasSeaView = true;

            Amenities = new List<string>
            {
                "WiFi miễn phí tốc độ cao",
                "TV LCD 50 inch Smart TV",
                "Điều hòa 2 chiều",
                "Tủ lạnh",
                "Minibar",
                "Bàn làm việc",
                "Khu vực tiếp khách",
                "Phòng tắm với vòi sen rain shower",
                "Máy sấy tóc",
                "Két an toàn",
                "Máy pha cà phê",
                "Áo choàng t목욕"
            };

            Description = "Phòng Deluxe sang trọng với view đẹp, khu vực tiếp khách riêng";
        }
    }

    /// <summary>
    /// Phòng Presidential - Hạng sang nhất
    /// </summary>
    public class PresidentialRoom : BaseRoom
    {
        public PresidentialRoom()
        {
            Type = "Presidential";
            Initialize();
        }

        public override void Initialize()
        {
            Price = 3000000;
            MaxOccupancy = 6;
            AreaInSquareMeters = 100;
            BedType = "2 giường King Size";
            HasBalcony = true;
            HasSeaView = true;

            Amenities = new List<string>
            {
                "WiFi miễn phí tốc độ siêu cao",
                "2 TV LCD 65 inch Smart TV",
                "Điều hòa trung tâm",
                "Tủ lạnh lớn + Tủ rượu",
                "Minibar VIP",
                "Bàn làm việc + Bàn ăn 6 người",
                "Phòng khách rộng rãi",
                "2 Phòng ngủ riêng",
                "2 Phòng tắm với bồn tắm Jacuzzi",
                "Phòng thay đồ riêng",
                "Máy sấy tóc cao cấp",
                "Két an toàn lớn",
                "Máy pha cà phê cao cấp",
                "Bộ đồ ngủ luxury",
                "Hệ thống âm thanh Bose",
                "Ban công rộng với view 180°",
                "Butler service 24/7"
            };

            Description = "Phòng Presidential Suite - đỉnh cao của sự sang trọng và đẳng cấp, phù hợp cho gia đình lớn hoặc nhóm VIP";
        }

        public override decimal CalculatePrice(int numberOfNights, decimal discountPercent = 0)
        {
            // Presidential có thêm phí dịch vụ butler
            decimal basePrice = base.CalculatePrice(numberOfNights, discountPercent);
            decimal butlerServiceFee = 500000 * numberOfNights;
            return basePrice + butlerServiceFee;
        }
    }
}
