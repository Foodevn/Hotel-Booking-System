namespace Hotel_Booking_System.Services.Pricing
{
    /// <summary>
    /// Concrete Decorator: Thêm phí dịch vụ spa
    /// </summary>
    public class SpaServiceDecorator : RoomPricingDecorator
    {
        private readonly int _numberOfSessions;
        private readonly decimal _spaSessionPrice;

        public SpaServiceDecorator(IRoomPricing roomPricing, int numberOfSessions, decimal spaSessionPrice = 500000)
            : base(roomPricing)
        {
            _numberOfSessions = numberOfSessions;
            _spaSessionPrice = spaSessionPrice;
        }

        public override decimal CalculatePrice()
        {
            decimal basePrice = base.CalculatePrice();
            decimal spaCost = _numberOfSessions * _spaSessionPrice;
            return basePrice + spaCost;
        }

        public override string GetDescription()
        {
            return base.GetDescription() + $" + Spa ({_numberOfSessions} buổi x {_spaSessionPrice:N0}đ)";
        }
    }
}
