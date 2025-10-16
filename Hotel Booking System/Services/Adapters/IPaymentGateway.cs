namespace Hotel_Booking_System.Services.Adapters
{
    /// <summary>
    /// Adapter Pattern: Target Interface cho Payment Gateway
    /// </summary>
    public interface IPaymentGateway
    {
        string GatewayName { get; }
        bool ProcessPayment(decimal amount, string currency, string customerInfo);
        string GetTransactionId();
        PaymentStatus CheckPaymentStatus(string transactionId);
        bool RefundPayment(string transactionId, decimal amount);
        string GetPaymentUrl(decimal amount, string returnUrl);
    }

    /// <summary>
    /// Trạng thái thanh toán
    /// </summary>
    public enum PaymentStatus
    {
        Pending,
        Processing,
        Success,
        Failed,
        Refunded,
        Cancelled
    }
}
