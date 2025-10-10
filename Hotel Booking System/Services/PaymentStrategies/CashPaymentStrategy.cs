using Models;

namespace Hotel_Booking_System.Services.PaymentStrategies
{
    /// <summary>
    /// Strategy: Thanh toán bằng tiền mặt
    /// </summary>
    public class CashPaymentStrategy : IPaymentStrategy
    {
        public string PaymentMethodName => "Cash";

        public PaymentResult ProcessPayment(decimal amount, Payment payment)
        {
            // Log payment attempt
            Logger.Instance.LogInfo($"Processing cash payment of {amount:N0} VND", "CashPaymentStrategy");

            // Simulate cash payment processing
            // Trong thực tế, đây có thể là việc in hóa đơn, cập nhật quầy thu ngân, v.v.

            var result = new PaymentResult
            {
                Success = true,
                Message = "Thanh toán tiền mặt thành công. Vui lòng đến quầy lễ tân để hoàn tất.",
                TransactionId = $"CASH-{DateTime.Now:yyyyMMddHHmmss}-{payment.Id}",
                ProcessedAt = DateTime.Now,
                FinalAmount = amount // Không có phí với tiền mặt
            };

            Logger.Instance.LogInfo($"Cash payment successful. Transaction ID: {result.TransactionId}", "CashPaymentStrategy");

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

            // Giới hạn thanh toán tiền mặt tối đa
            if (amount > 50000000) // 50 triệu
            {
                return new ValidationResult
                {
                    IsValid = false,
                    ErrorMessage = "Thanh toán tiền mặt không được vượt quá 50,000,000 VND. Vui lòng chọn phương thức khác."
                };
            }

            return new ValidationResult { IsValid = true };
        }

        public decimal CalculateTransactionFee(decimal amount)
        {
            // Không có phí giao dịch cho tiền mặt
            return 0;
        }

        public string GetPaymentInstructions()
        {
            return @"
HƯỚNG DẪN THANH TOÁN TIỀN MẶT:
1. Đến quầy lễ tân của khách sạn
2. Xuất trình mã đặt phòng
3. Thanh toán bằng tiền mặt
4. Nhận hóa đơn và chìa khóa phòng

Lưu ý: 
- Chấp nhận cả VND
- Không có phí giao dịch
- Giới hạn: 50,000,000 VND
            ".Trim();
        }
    }
}
