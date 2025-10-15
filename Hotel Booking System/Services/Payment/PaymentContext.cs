using System;

namespace Hotel_Booking_System.Services.PaymentStrategy
{
    /// <summary>
    /// Context: Quản lý và thực thi payment strategy
    /// </summary>
    public class PaymentContext
    {
        private IPaymentStrategy? _paymentStrategy;

        public PaymentContext()
        {
        }

        public PaymentContext(IPaymentStrategy paymentStrategy)
        {
            _paymentStrategy = paymentStrategy;
        }

        /// <summary>
        /// Thiết lập strategy thanh toán
        /// </summary>
        public void SetPaymentStrategy(IPaymentStrategy paymentStrategy)
        {
            _paymentStrategy = paymentStrategy;
            Console.WriteLine($"\n=== Payment method changed to: {_paymentStrategy.PaymentMethod} ===\n");
        }

        /// <summary>
        /// Thực hiện thanh toán
        /// </summary>
        public PaymentResult ExecutePayment(decimal amount, string customerInfo)
        {
            if (_paymentStrategy == null)
            {
                return new PaymentResult
                {
                    Success = false,
                    Message = "No payment strategy selected!",
                    TransactionId = null
                };
            }

            Console.WriteLine($"\n{'=',-50}");
            Console.WriteLine($"Payment Method: {_paymentStrategy.PaymentMethod}");
            Console.WriteLine($"Amount: {amount:N0} VNĐ");

            decimal processingFee = _paymentStrategy.GetProcessingFee(amount);
            decimal totalAmount = amount + processingFee;

            Console.WriteLine($"Processing Fee: {processingFee:N0} VNĐ ({(processingFee / amount * 100):N2}%)");
            Console.WriteLine($"Total Amount: {totalAmount:N0} VNĐ");
            Console.WriteLine($"{'=',-50}\n");

            bool success = _paymentStrategy.ProcessPayment(totalAmount, customerInfo);

            if (success)
            {
                return new PaymentResult
                {
                    Success = true,
                    Message = "Payment processed successfully!",
                    TransactionId = _paymentStrategy.GetTransactionId(),
                    PaymentMethod = _paymentStrategy.PaymentMethod,
                    Amount = amount,
                    ProcessingFee = processingFee,
                    TotalAmount = totalAmount,
                    PaymentDetails = _paymentStrategy.GetPaymentDetails()
                };
            }
            else
            {
                return new PaymentResult
                {
                    Success = false,
                    Message = "Payment failed!",
                    TransactionId = null,
                    PaymentMethod = _paymentStrategy.PaymentMethod
                };
            }
        }

        /// <summary>
        /// Lấy thông tin chi tiết thanh toán
        /// </summary>
        public string GetPaymentDetails()
        {
            return _paymentStrategy?.GetPaymentDetails() ?? "No payment processed";
        }
    }

    /// <summary>
    /// Kết quả thanh toán
    /// </summary>
    public class PaymentResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? TransactionId { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal ProcessingFee { get; set; }
        public decimal TotalAmount { get; set; }
        public string? PaymentDetails { get; set; }
    }
}
