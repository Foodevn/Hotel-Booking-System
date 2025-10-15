namespace Hotel_Booking_System.Services.Pricing
{
    /// <summary>
    /// Concrete Decorator: Thêm phí giường phụ
    /// </summary>
    public class ExtraBedDecorator : RoomPricingDecorator
    {
        private readonly int _numberOfExtraBeds;
        private readonly decimal _extraBedPricePerNight;

        public ExtraBedDecorator(IRoomPricing roomPricing, int numberOfExtraBeds, decimal extraBedPricePerNight = 150000)
            : base(roomPricing)
        {
            _numberOfExtraBeds = numberOfExtraBeds;
            _extraBedPricePerNight = extraBedPricePerNight;
        }

        public override decimal CalculatePrice()
        {
            decimal basePrice = base.CalculatePrice();
            decimal extraBedCost = _numberOfExtraBeds * _extraBedPricePerNight;
            return basePrice + extraBedCost;
        }

        public override string GetDescription()
        {
            return base.GetDescription() + $" + Giường phụ ({_numberOfExtraBeds} giường x {_extraBedPricePerNight:N0}đ)";
        }
    }
}
