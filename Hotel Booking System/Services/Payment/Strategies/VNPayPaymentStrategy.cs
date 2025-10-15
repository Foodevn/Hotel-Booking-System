using System;

namespace Hotel_Booking_System.Services.PaymentStrategy
{
    /// <summary>
    /// Concrete Strategy: Thanh toán qua VNPay
    /// </summary>
    public class VNPayPaymentStrategy : IPaymentStrategy
    {
        private string _phoneNumber;
        private string? _transactionId;

        public string PaymentMethod => "VNPay E-Wallet";

        public VNPayPaymentStrategy(string phoneNumber)
        {
            _phoneNumber = phoneNumber;
        }

        public bool ProcessPayment(decimal amount, string customerInfo)
        {
            Console.WriteLine($"[VNPay] Processing payment of {amount:N0} VNĐ");
            Console.WriteLine($"Phone: {_phoneNumber}");
            Console.WriteLine($"Customer: {customerInfo}");

            // Validate phone number
            if (!ValidatePhoneNumber())
            {
                Console.WriteLine("[VNPay] Invalid phone number!");
                return false;
            }

            // Generate QR code (simulated)
            string qrCode = GenerateQRCode(amount);
            Console.WriteLine($"[VNPay] QR Code: {qrCode}");
            Console.WriteLine("[VNPay] Please scan QR code to complete payment...");

            // Generate transaction ID
            _transactionId = $"VNPAY-{DateTime.Now:yyyyMMddHHmmss}-{new Random().Next(10000, 99999)}";

            // Simulate VNPay API call
            System.Threading.Thread.Sleep(1500);

            Console.WriteLine($"[VNPay] Payment successful! Transaction ID: {_transactionId}");
            return true;
        }

        public string GetTransactionId()
        {
            return _transactionId ?? "N/A";
        }

        public string GetPaymentDetails()
        {
            return $"VNPay E-Wallet ({_phoneNumber}) - Transaction: {_transactionId}";
        }

        public decimal GetProcessingFee(decimal amount)
        {
            // VNPay fee: 1.5%
            return amount * 0.015m;
        }

        private bool ValidatePhoneNumber()
        {
            if (string.IsNullOrEmpty(_phoneNumber))
                return false;

            // Vietnamese phone number validation (10 digits, starts with 0)
            return _phoneNumber.Length == 10 && _phoneNumber.StartsWith("0");
        }

        private string GenerateQRCode(decimal amount)
        {
            // Simulate QR code generation
            return $"VNPAY-QR-{amount}-{DateTime.Now.Ticks}";
        }
    }
}
