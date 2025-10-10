using Models;

namespace Hotel_Booking_System.Services.PaymentStrategies
{
    /// <summary>
    /// Strategy Pattern: Interface cho các chiến lược thanh toán
    /// </summary>
    public interface IPaymentStrategy
    {
        /// <summary>
        /// Tên phương thức thanh toán
        /// </summary>
        string PaymentMethodName { get; }

        /// <summary>
        /// Xử lý thanh toán
        /// </summary>
        PaymentResult ProcessPayment(decimal amount, Payment payment);

        /// <summary>
        /// Validate trước khi thanh toán
        /// </summary>
        ValidationResult ValidatePayment(decimal amount);

        /// <summary>
        /// Tính phí giao dịch (nếu có)
        /// </summary>
        decimal CalculateTransactionFee(decimal amount);

        /// <summary>
        /// Lấy thông tin hướng dẫn thanh toán
        /// </summary>
        string GetPaymentInstructions();
    }

    /// <summary>
    /// Kết quả thanh toán
    /// </summary>
    public class PaymentResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string TransactionId { get; set; } = string.Empty;
        public DateTime ProcessedAt { get; set; }
        public decimal FinalAmount { get; set; }
    }

    /// <summary>
    /// Kết quả validate
    /// </summary>
    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
    }
}
