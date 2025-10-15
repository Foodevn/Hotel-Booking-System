namespace Hotel_Booking_System.Services.Pricing
{
    /// <summary>
    /// Concrete Decorator: Thêm phí checkout muộn
    /// </summary>
    public class LateCheckoutDecorator : RoomPricingDecorator
    {
        private readonly decimal _lateCheckoutFee;

        public LateCheckoutDecorator(IRoomPricing roomPricing, decimal lateCheckoutFee = 200000)
            : base(roomPricing)
        {
            _lateCheckoutFee = lateCheckoutFee;
        }

        public override decimal CalculatePrice()
        {
            return base.CalculatePrice() + _lateCheckoutFee;
        }

        public override string GetDescription()
        {
            return base.GetDescription() + $" + Checkout muộn ({_lateCheckoutFee:N0}đ)";
        }
    }
}
