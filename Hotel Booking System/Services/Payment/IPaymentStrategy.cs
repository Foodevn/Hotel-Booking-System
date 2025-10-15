namespace Hotel_Booking_System.Services.PaymentStrategy
{
    /// <summary>
    /// Strategy Pattern: Interface cho các phương thức thanh toán
    /// </summary>
    public interface IPaymentStrategy
    {
        string PaymentMethod { get; }
        bool ProcessPayment(decimal amount, string customerInfo);
        string GetTransactionId();
        string GetPaymentDetails();
        decimal GetProcessingFee(decimal amount);
    }
}
