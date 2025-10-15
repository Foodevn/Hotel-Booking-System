using System;

namespace Hotel_Booking_System.Services.PaymentStrategy
{
    /// <summary>
    /// Concrete Strategy: Thanh toán bằng thẻ tín dụng
    /// </summary>
    public class CreditCardPaymentStrategy : IPaymentStrategy
    {
        private string _cardNumber;
        private string _cvv;
        private string _expiryDate;
        private string _cardHolderName;
        private string? _transactionId;

        public string PaymentMethod => "Credit Card";

        public CreditCardPaymentStrategy(string cardNumber, string cvv, string expiryDate, string cardHolderName)
        {
            _cardNumber = cardNumber;
            _cvv = cvv;
            _expiryDate = expiryDate;
            _cardHolderName = cardHolderName;
        }

        public bool ProcessPayment(decimal amount, string customerInfo)
        {
            Console.WriteLine($"[Credit Card] Processing payment of {amount:N0} VNĐ");
            Console.WriteLine($"Card: {MaskCardNumber(_cardNumber)}");
            Console.WriteLine($"Holder: {_cardHolderName}");
            Console.WriteLine($"Customer: {customerInfo}");

            // Validate card
            if (!ValidateCard())
            {
                Console.WriteLine("[Credit Card] Validation failed!");
                return false;
            }

            // Generate transaction ID
            _transactionId = $"CC-{DateTime.Now:yyyyMMddHHmmss}-{new Random().Next(1000, 9999)}";

            // Simulate API call to payment gateway
            System.Threading.Thread.Sleep(1000); // Simulate processing time

            Console.WriteLine($"[Credit Card] Payment successful! Transaction ID: {_transactionId}");
            return true;
        }

        public string GetTransactionId()
        {
            return _transactionId ?? "N/A";
        }

        public string GetPaymentDetails()
        {
            return $"Credit Card ({MaskCardNumber(_cardNumber)}) - {_cardHolderName} - Transaction: {_transactionId}";
        }

        public decimal GetProcessingFee(decimal amount)
        {
            // Credit card fee: 2.5%
            return amount * 0.025m;
        }

        private bool ValidateCard()
        {
            // Basic validation
            if (string.IsNullOrEmpty(_cardNumber) || _cardNumber.Length < 13)
                return false;

            if (string.IsNullOrEmpty(_cvv) || _cvv.Length != 3)
                return false;

            // Check expiry date
            if (!DateTime.TryParse(_expiryDate, out DateTime expiryDate))
                return false;

            if (expiryDate < DateTime.Now)
                return false;

            return true;
        }

        private string MaskCardNumber(string cardNumber)
        {
            if (cardNumber.Length < 4)
                return "****";

            return $"**** **** **** {cardNumber.Substring(cardNumber.Length - 4)}";
        }
    }
}
