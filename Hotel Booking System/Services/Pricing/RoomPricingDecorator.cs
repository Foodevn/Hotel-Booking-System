namespace Hotel_Booking_System.Services.Pricing
{
    /// <summary>
    /// Decorator Pattern: Abstract Decorator - Base class cho tất cả decorators
    /// </summary>
    public abstract class RoomPricingDecorator : IRoomPricing
    {
        protected IRoomPricing _roomPricing;

        protected RoomPricingDecorator(IRoomPricing roomPricing)
        {
            _roomPricing = roomPricing;
        }

        public virtual decimal CalculatePrice()
        {
            return _roomPricing.CalculatePrice();
        }

        public virtual string GetDescription()
        {
            return _roomPricing.GetDescription();
        }
    }
}
