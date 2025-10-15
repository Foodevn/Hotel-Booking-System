namespace Hotel_Booking_System.Services.Pricing
{
    /// <summary>
    /// Decorator Pattern: Interface cho việc tính giá phòng
    /// </summary>
    public interface IRoomPricing
    {
        decimal CalculatePrice();
        string GetDescription();
    }
}
