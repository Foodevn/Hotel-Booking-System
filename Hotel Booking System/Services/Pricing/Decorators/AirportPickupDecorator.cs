namespace Hotel_Booking_System.Services.Pricing
{
    /// <summary>
    /// Concrete Decorator: Thêm phí Airport Pickup
    /// </summary>
    public class AirportPickupDecorator : RoomPricingDecorator
    {
        private readonly decimal _pickupFee;

        public AirportPickupDecorator(IRoomPricing roomPricing, decimal pickupFee = 300000)
            : base(roomPricing)
        {
            _pickupFee = pickupFee;
        }

        public override decimal CalculatePrice()
        {
            return base.CalculatePrice() + _pickupFee;
        }

        public override string GetDescription()
        {
            return base.GetDescription() + $" + Đón sân bay ({_pickupFee:N0}đ)";
        }
    }
}
