using Models;

namespace Hotel_Booking_System.Services.PaymentStrategies
{
    /// <summary>
    /// Strategy: Thanh toán bằng thẻ tín dụng
    /// </summary>
    public class CreditCardPaymentStrategy : IPaymentStrategy
    {
        private const decimal TRANSACTION_FEE_PERCENTAGE = 0.025m; // 2.5% phí giao dịch

        public string PaymentMethodName => "Credit Card";

        public PaymentResult ProcessPayment(decimal amount, Payment payment)
        {
            Logger.Instance.LogInfo($"Processing credit card payment of {amount:N0} VND", "CreditCardPaymentStrategy");

            // Tính phí giao dịch
            decimal transactionFee = CalculateTransactionFee(amount);
            decimal finalAmount = amount + transactionFee;

            // Simulate credit card payment gateway integration
            // Trong thực tế, đây sẽ gọi API của payment gateway (Stripe, PayPal, VNPay, etc.)
            bool paymentSuccess = SimulateCreditCardGateway(finalAmount);

            if (!paymentSuccess)
            {
                Logger.Instance.LogWarning($"Credit card payment failed for amount {finalAmount:N0}", "CreditCardPaymentStrategy");
                return new PaymentResult
                {
                    Success = false,
                    Message = "Thanh toán thất bại. Vui lòng kiểm tra thông tin thẻ và thử lại.",
                    ProcessedAt = DateTime.Now,
                    FinalAmount = finalAmount
                };
            }

            var result = new PaymentResult
            {
                Success = true,
                Message = $"Thanh toán thẻ tín dụng thành công. Phí giao dịch: {transactionFee:N0} VND",
                TransactionId = $"CC-{DateTime.Now:yyyyMMddHHmmss}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}",
                ProcessedAt = DateTime.Now,
                FinalAmount = finalAmount
            };

            Logger.Instance.LogInfo($"Credit card payment successful. Transaction ID: {result.TransactionId}, Final amount: {finalAmount:N0}", "CreditCardPaymentStrategy");

            return result;
        }

        public ValidationResult ValidatePayment(decimal amount)
        {
            if (amount <= 0)
            {
                return new ValidationResult
                {
                    IsValid = false,
                    ErrorMessage = "Số tiền thanh toán phải lớn hơn 0"
                };
            }

            // Giới hạn giao dịch thẻ tín dụng
            if (amount > 100000000) // 100 triệu
            {
                return new ValidationResult
                {
                    IsValid = false,
                    ErrorMessage = "Giao dịch thẻ tín dụng không được vượt quá 100,000,000 VND"
                };
            }

            // Giới hạn tối thiểu
            if (amount < 100000) // 100k
            {
                return new ValidationResult
                {
                    IsValid = false,
                    ErrorMessage = "Số tiền giao dịch tối thiểu là 100,000 VND"
                };
            }

            return new ValidationResult { IsValid = true };
        }

        public decimal CalculateTransactionFee(decimal amount)
        {
            // 2.5% phí giao dịch thẻ tín dụng
            decimal fee = amount * TRANSACTION_FEE_PERCENTAGE;
            return Math.Round(fee, 0); // Làm tròn
        }

        public string GetPaymentInstructions()
        {
            return @"
HƯỚNG DẪN THANH TOÁN THẺ TÍN DỤNG:
1. Chọn phương thức thanh toán thẻ tín dụng
2. Nhập thông tin thẻ:
   - Số thẻ (16 chữ số)
   - Tên chủ thẻ
   - Ngày hết hạn (MM/YY)
   - Mã CVV (3 số sau thẻ)
3. Xác nhận thanh toán

Thẻ được chấp nhận:
- Visa
- Mastercard  
- JCB
- American Express

Lưu ý:
- Phí giao dịch: 2.5% trên tổng số tiền
- Giao dịch tối thiểu: 100,000 VND
- Giao dịch tối đa: 100,000,000 VND
- Bảo mật: PCI DSS Compliant
            ".Trim();
        }

        /// <summary>
        /// Mô phỏng payment gateway
        /// Trong thực tế, đây sẽ gọi API thực của payment gateway
        /// </summary>
        private bool SimulateCreditCardGateway(decimal amount)
        {
            // Giả lập 95% giao dịch thành công
            Random random = new Random();
            return random.Next(100) < 95;
        }
    }
}
