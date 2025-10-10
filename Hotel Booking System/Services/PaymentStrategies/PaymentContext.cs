using Models;

namespace Hotel_Booking_System.Services.PaymentStrategies
{
    /// <summary>
    /// Payment Context - Sử dụng Strategy Pattern
    /// Context class quản lý các payment strategies
    /// </summary>
    public class PaymentContext
    {
        private IPaymentStrategy? _paymentStrategy;

        /// <summary>
        /// Set strategy cho payment
        /// </summary>
        public void SetStrategy(IPaymentStrategy strategy)
        {
            _paymentStrategy = strategy;
            Logger.Instance.LogInfo($"Payment strategy set to: {strategy.PaymentMethodName}", "PaymentContext");
        }

        /// <summary>
        /// Set strategy theo tên phương thức
        /// </summary>
        public void SetStrategy(string paymentMethod)
        {
            _paymentStrategy = paymentMethod switch
            {
                "Cash" => new CashPaymentStrategy(),
                "Credit Card" => new CreditCardPaymentStrategy(),
                "Bank Transfer" => new BankTransferPaymentStrategy(),
                _ => throw new ArgumentException($"Unknown payment method: {paymentMethod}")
            };

            Logger.Instance.LogInfo($"Payment strategy set to: {paymentMethod}", "PaymentContext");
        }

        /// <summary>
        /// Execute payment sử dụng strategy hiện tại
        /// </summary>
        public PaymentResult ExecutePayment(decimal amount, Payment payment)
        {
            if (_paymentStrategy == null)
            {
                throw new InvalidOperationException("Payment strategy chưa được set. Vui lòng gọi SetStrategy() trước.");
            }

            // Validate trước khi thanh toán
            var validation = _paymentStrategy.ValidatePayment(amount);
            if (!validation.IsValid)
            {
                Logger.Instance.LogWarning($"Payment validation failed: {validation.ErrorMessage}", "PaymentContext");
                return new PaymentResult
                {
                    Success = false,
                    Message = validation.ErrorMessage,
                    ProcessedAt = DateTime.Now
                };
            }

            // Thực hiện thanh toán
            return _paymentStrategy.ProcessPayment(amount, payment);
        }

        /// <summary>
        /// Lấy phí giao dịch
        /// </summary>
        public decimal GetTransactionFee(decimal amount)
        {
            if (_paymentStrategy == null)
            {
                return 0;
            }

            return _paymentStrategy.CalculateTransactionFee(amount);
        }

        /// <summary>
        /// Lấy hướng dẫn thanh toán
        /// </summary>
        public string GetInstructions()
        {
            if (_paymentStrategy == null)
            {
                return "Vui lòng chọn phương thức thanh toán";
            }

            return _paymentStrategy.GetPaymentInstructions();
        }

        /// <summary>
        /// Lấy danh sách tất cả payment strategies có sẵn
        /// </summary>
        public static List<PaymentMethodInfo> GetAvailablePaymentMethods()
        {
            return new List<PaymentMethodInfo>
            {
                new PaymentMethodInfo
                {
                    MethodName = "Cash",
                    DisplayName = "Tiền mặt",
                    Description = "Thanh toán trực tiếp tại quầy lễ tân",
                    Icon = "bi-cash",
                    MinAmount = 0,
                    MaxAmount = 50000000,
                    TransactionFeeType = "Miễn phí"
                },
                new PaymentMethodInfo
                {
                    MethodName = "Credit Card",
                    DisplayName = "Thẻ tín dụng",
                    Description = "Thanh toán online bằng Visa, Mastercard, JCB",
                    Icon = "bi-credit-card",
                    MinAmount = 100000,
                    MaxAmount = 100000000,
                    TransactionFeeType = "2.5%"
                },
                new PaymentMethodInfo
                {
                    MethodName = "Bank Transfer",
                    DisplayName = "Chuyển khoản ngân hàng",
                    Description = "Chuyển khoản qua ngân hàng",
                    Icon = "bi-bank",
                    MinAmount = 50000,
                    MaxAmount = decimal.MaxValue,
                    TransactionFeeType = "5,000 VND"
                }
            };
        }
    }

    /// <summary>
    /// Thông tin về payment method
    /// </summary>
    public class PaymentMethodInfo
    {
        public string MethodName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public decimal MinAmount { get; set; }
        public decimal MaxAmount { get; set; }
        public string TransactionFeeType { get; set; } = string.Empty;
    }
}
