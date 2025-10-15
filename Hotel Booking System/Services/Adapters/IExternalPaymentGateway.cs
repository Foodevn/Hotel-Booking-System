namespace Hotel_Booking_System.Services.Adapters
{
    /// <summary>
    /// Interface cho External Payment Gateway (Third-party APIs)
    /// Adapter Pattern: Target Interface
    /// </summary>
    public interface IExternalPaymentGateway
    {
        /// <summary>
        /// Process payment qua external gateway
        /// </summary>
        Task<PaymentGatewayResponse> ProcessPaymentAsync(PaymentGatewayRequest request);

        /// <summary>
        /// Verify payment status
        /// </summary>
        Task<PaymentVerificationResult> VerifyPaymentAsync(string transactionId);

        /// <summary>
        /// Refund payment
        /// </summary>
        Task<RefundResult> RefundPaymentAsync(string transactionId, decimal amount, string reason);

        /// <summary>
        /// Get gateway name
        /// </summary>
        string GatewayName { get; }

        /// <summary>
        /// Get supported currencies
        /// </summary>
        string[] SupportedCurrencies { get; }
    }

    #region DTOs

    /// <summary>
    /// Payment request cho external gateway
    /// </summary>
    public class PaymentGatewayRequest
    {
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "VND";
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ReturnUrl { get; set; } = string.Empty;
        public Dictionary<string, string> Metadata { get; set; } = new();
    }

    /// <summary>
    /// Response từ external gateway
    /// </summary>
    public class PaymentGatewayResponse
    {
        public bool Success { get; set; }
        public string TransactionId { get; set; } = string.Empty;
        public string PaymentUrl { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public decimal Amount { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    /// <summary>
    /// Kết quả verify payment
    /// </summary>
    public class PaymentVerificationResult
    {
        public bool IsValid { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime? PaidAt { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    /// <summary>
    /// Kết quả refund
    /// </summary>
    public class RefundResult
    {
        public bool Success { get; set; }
        public string RefundId { get; set; } = string.Empty;
        public decimal RefundedAmount { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime RefundedAt { get; set; } = DateTime.Now;
    }

    #endregion
}
