namespace Hotel_Booking_System.Services.Pricing
{
    /// <summary>
    /// Concrete Decorator: Thêm phí ăn sáng
    /// </summary>
    public class BreakfastDecorator : RoomPricingDecorator
    {
        private readonly decimal _breakfastPricePerDay;
        private readonly int _numberOfGuests;

        public BreakfastDecorator(IRoomPricing roomPricing, int numberOfGuests, decimal breakfastPricePerDay = 100000)
            : base(roomPricing)
        {
            _numberOfGuests = numberOfGuests;
            _breakfastPricePerDay = breakfastPricePerDay;
        }

        public override decimal CalculatePrice()
        {
            decimal basePrice = base.CalculatePrice();
            decimal breakfastCost = _breakfastPricePerDay * _numberOfGuests;
            return basePrice + breakfastCost;
        }

        public override string GetDescription()
        {
            return base.GetDescription() + $" + Ăn sáng ({_numberOfGuests} người x {_breakfastPricePerDay:N0}đ)";
        }
    }
}
