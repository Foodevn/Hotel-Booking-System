using Models;

namespace Hotel_Booking_System.Services.PaymentStrategies
{
    /// <summary>
    /// Strategy: Thanh toán bằng chuyển khoản ngân hàng
    /// </summary>
    public class BankTransferPaymentStrategy : IPaymentStrategy
    {
        private const decimal FIXED_FEE = 5000m; // 5,000 VND phí cố định

        public string PaymentMethodName => "Bank Transfer";

        public PaymentResult ProcessPayment(decimal amount, Payment payment)
        {
            Logger.Instance.LogInfo($"Processing bank transfer payment of {amount:N0} VND", "BankTransferPaymentStrategy");

            // Tính phí giao dịch
            decimal transactionFee = CalculateTransactionFee(amount);
            decimal finalAmount = amount + transactionFee;

            // Generate unique transfer code
            string transferCode = GenerateTransferCode(payment.BookingId);

            // Bank transfer thường cần xác nhận thủ công
            var result = new PaymentResult
            {
                Success = true, // Tạm thời success, nhưng cần admin confirm
                Message = $"Vui lòng chuyển khoản {finalAmount:N0} VND với nội dung: {transferCode}. Booking sẽ được xác nhận sau khi nhận được tiền.",
                TransactionId = transferCode,
                ProcessedAt = DateTime.Now,
                FinalAmount = finalAmount
            };

            Logger.Instance.LogInfo($"Bank transfer initiated. Transfer code: {transferCode}, Amount: {finalAmount:N0}", "BankTransferPaymentStrategy");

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

            // Không giới hạn trên cho chuyển khoản
            // Nhưng có giới hạn dưới
            if (amount < 50000) // 50k
            {
                return new ValidationResult
                {
                    IsValid = false,
                    ErrorMessage = "Số tiền chuyển khoản tối thiểu là 50,000 VND"
                };
            }

            return new ValidationResult { IsValid = true };
        }

        public decimal CalculateTransactionFee(decimal amount)
        {
            // Phí cố định 5,000 VND
            return FIXED_FEE;
        }

        public string GetPaymentInstructions()
        {
            return @"
HƯỚNG DẪN CHUYỂN KHOẢN NGÂN HÀNG:
1. Thông tin tài khoản nhận:
   - Ngân hàng: Vietcombank
   - Chi nhánh: TP. Hồ Chí Minh
   - Số tài khoản: 0123456789
   - Chủ tài khoản: HOTEL BOOKING SYSTEM

2. Nội dung chuyển khoản:
   - Sử dụng mã giao dịch được cung cấp
   - VD: BOOKING-12345

3. Sau khi chuyển khoản:
   - Hệ thống tự động xác nhận (1-5 phút)
   - Hoặc admin xác nhận thủ công (trong giờ hành chính)

Lưu ý:
- Phí giao dịch: 5,000 VND (cố định)
- Số tiền tối thiểu: 50,000 VND
- Không giới hạn số tiền tối đa
- Thời gian xử lý: 1-60 phút

Ngân hàng hỗ trợ:
- Vietcombank
- BIDV
- Techcombank
- Agribank
- Và hầu hết các ngân hàng khác
            ".Trim();
        }

        /// <summary>
        /// Generate mã chuyển khoản duy nhất
        /// </summary>
        private string GenerateTransferCode(int bookingId)
        {
            return $"BOOKING{bookingId:D6}";
        }
    }
}
