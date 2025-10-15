using System;

namespace Hotel_Booking_System.Services.PaymentStrategy
{
    /// <summary>
    /// Concrete Strategy: Thanh toán qua MoMo
    /// </summary>
    public class MoMoPaymentStrategy : IPaymentStrategy
    {
        private string _phoneNumber;
        private string? _transactionId;

        public string PaymentMethod => "MoMo E-Wallet";

        public MoMoPaymentStrategy(string phoneNumber)
        {
            _phoneNumber = phoneNumber;
        }

        public bool ProcessPayment(decimal amount, string customerInfo)
        {
            Console.WriteLine($"[MoMo] Processing payment of {amount:N0} VNĐ");
            Console.WriteLine($"Phone: {_phoneNumber}");
            Console.WriteLine($"Customer: {customerInfo}");

            // Validate phone number
            if (!ValidatePhoneNumber())
            {
                Console.WriteLine("[MoMo] Invalid phone number!");
                return false;
            }

            // Generate transaction ID
            _transactionId = $"MOMO-{DateTime.Now:yyyyMMddHHmmss}-{new Random().Next(10000, 99999)}";

            Console.WriteLine("[MoMo] Sending payment request to MoMo app...");

            // Simulate MoMo API call
            System.Threading.Thread.Sleep(1200);

            Console.WriteLine($"[MoMo] Payment successful! Transaction ID: {_transactionId}");
            return true;
        }

        public string GetTransactionId()
        {
            return _transactionId ?? "N/A";
        }

        public string GetPaymentDetails()
        {
            return $"MoMo E-Wallet ({_phoneNumber}) - Transaction: {_transactionId}";
        }

        public decimal GetProcessingFee(decimal amount)
        {
            // MoMo fee: 1%
            return amount * 0.01m;
        }

        private bool ValidatePhoneNumber()
        {
            if (string.IsNullOrEmpty(_phoneNumber))
                return false;

            // Vietnamese phone number validation
            return _phoneNumber.Length == 10 && _phoneNumber.StartsWith("0");
        }
    }
}
