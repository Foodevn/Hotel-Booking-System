using System;

namespace Hotel_Booking_System.Services.PaymentStrategy
{
    /// <summary>
    /// Concrete Strategy: Thanh toán bằng tiền mặt
    /// </summary>
    public class CashPaymentStrategy : IPaymentStrategy
    {
        private string? _transactionId;
        private string? _receiptNumber;

        public string PaymentMethod => "Cash";

        public CashPaymentStrategy()
        {
        }

        public bool ProcessPayment(decimal amount, string customerInfo)
        {
            Console.WriteLine($"[Cash] Processing cash payment of {amount:N0} VNĐ");
            Console.WriteLine($"Customer: {customerInfo}");

            // Generate receipt number
            _receiptNumber = $"RECEIPT-{DateTime.Now:yyyyMMdd}-{new Random().Next(1000, 9999)}";

            // Generate transaction ID
            _transactionId = $"CASH-{DateTime.Now:yyyyMMddHHmmss}-{new Random().Next(1000, 9999)}";

            Console.WriteLine($"[Cash] Receipt Number: {_receiptNumber}");
            Console.WriteLine("[Cash] Payment will be collected at check-in");

            // Simulate receipt generation
            System.Threading.Thread.Sleep(500);

            Console.WriteLine($"[Cash] Transaction recorded! ID: {_transactionId}");
            return true;
        }

        public string GetTransactionId()
        {
            return _transactionId ?? "N/A";
        }

        public string GetPaymentDetails()
        {
            return $"Cash Payment - Receipt: {_receiptNumber} - Transaction: {_transactionId}";
        }

        public decimal GetProcessingFee(decimal amount)
        {
            // No processing fee for cash
            return 0;
        }
    }
}
