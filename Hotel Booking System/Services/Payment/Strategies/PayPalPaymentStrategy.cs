using System;

namespace Hotel_Booking_System.Services.PaymentStrategy
{
    /// <summary>
    /// Concrete Strategy: Thanh toán qua PayPal
    /// </summary>
    public class PayPalPaymentStrategy : IPaymentStrategy
    {
        private string _email;
        private string? _transactionId;

        public string PaymentMethod => "PayPal";

        public PayPalPaymentStrategy(string email)
        {
            _email = email;
        }

        public bool ProcessPayment(decimal amount, string customerInfo)
        {
            Console.WriteLine($"[PayPal] Processing payment of {amount:N0} VNĐ");
            Console.WriteLine($"PayPal Email: {_email}");
            Console.WriteLine($"Customer: {customerInfo}");

            // Validate email
            if (!ValidateEmail())
            {
                Console.WriteLine("[PayPal] Invalid email address!");
                return false;
            }

            // Generate transaction ID
            _transactionId = $"PAYPAL-{DateTime.Now:yyyyMMddHHmmss}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";

            Console.WriteLine("[PayPal] Redirecting to PayPal checkout...");

            // Simulate PayPal API call
            System.Threading.Thread.Sleep(2000);

            Console.WriteLine($"[PayPal] Payment successful! Transaction ID: {_transactionId}");
            return true;
        }

        public string GetTransactionId()
        {
            return _transactionId ?? "N/A";
        }

        public string GetPaymentDetails()
        {
            return $"PayPal ({_email}) - Transaction: {_transactionId}";
        }

        public decimal GetProcessingFee(decimal amount)
        {
            // PayPal fee: 3.4% + 10,000 VNĐ
            return (amount * 0.034m) + 10000;
        }

        private bool ValidateEmail()
        {
            if (string.IsNullOrEmpty(_email))
                return false;

            // Basic email validation
            return _email.Contains("@") && _email.Contains(".");
        }
    }
}
