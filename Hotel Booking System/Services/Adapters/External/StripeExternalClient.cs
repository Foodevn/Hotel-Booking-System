using System;

namespace Hotel_Booking_System.Services.Adapters
{
    /// <summary>
    /// Adaptee: External Stripe API (Third-party library)
    /// Giả lập API của Stripe
    /// </summary>
    public class StripeExternalClient
    {
        public StripeCharge CreateCharge(decimal amount, string currency, string description)
        {
            // Simulate Stripe API call
            Console.WriteLine($"[Stripe External] Creating charge...");
            Console.WriteLine($"- Amount: {amount / 100} {currency}"); // Stripe uses cents
            Console.WriteLine($"- Description: {description}");

            return new StripeCharge
            {
                Id = $"ch_{Guid.NewGuid().ToString().Replace("-", "").Substring(0, 24)}",
                Status = "succeeded",
                Amount = amount,
                Currency = currency,
                Paid = true
            };
        }

        public StripeCharge RetrieveCharge(string chargeId)
        {
            Console.WriteLine($"[Stripe External] Retrieving charge: {chargeId}");

            return new StripeCharge
            {
                Id = chargeId,
                Status = "succeeded",
                Amount = 1000000,
                Currency = "vnd",
                Paid = true
            };
        }

        public StripeRefund CreateRefund(string chargeId, decimal amount)
        {
            Console.WriteLine($"[Stripe External] Creating refund for charge: {chargeId}, Amount: {amount}");

            return new StripeRefund
            {
                Id = $"re_{Guid.NewGuid().ToString().Replace("-", "").Substring(0, 24)}",
                Status = "succeeded",
                Amount = amount,
                ChargeId = chargeId
            };
        }
    }

    public class StripeCharge
    {
        public string Id { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Currency { get; set; } = string.Empty;
        public bool Paid { get; set; }
    }

    public class StripeRefund
    {
        public string Id { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string ChargeId { get; set; } = string.Empty;
    }
}
