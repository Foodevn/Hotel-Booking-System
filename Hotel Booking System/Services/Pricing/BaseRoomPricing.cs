using Models;

namespace Hotel_Booking_System.Services.Pricing
{
    /// <summary>
    /// Decorator Pattern: Component cơ bản - Giá phòng ban đầu
    /// </summary>
    public class BaseRoomPricing : IRoomPricing
    {
        private readonly Room _room;
        private readonly int _numberOfNights;

        public BaseRoomPricing(Room room, int numberOfNights)
        {
            _room = room;
            _numberOfNights = numberOfNights;
        }

        public decimal CalculatePrice()
        {
            return _room.Price * _numberOfNights;
        }

        public string GetDescription()
        {
            return $"{_room.RoomNumber} - {_room.Type} ({_numberOfNights} đêm)";
        }
    }
}
