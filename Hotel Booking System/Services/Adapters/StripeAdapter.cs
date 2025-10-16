using System;

namespace Hotel_Booking_System.Services.Adapters
{
    /// <summary>
    /// Adapter: Chuyển đổi Stripe External Client sang IPaymentGateway interface
    /// </summary>
    public class StripeAdapter : IPaymentGateway
    {
        private readonly StripeExternalClient _stripeClient;
        private string _lastChargeId = string.Empty;

        public string GatewayName => "Stripe Payment";

        public StripeAdapter()
        {
            _stripeClient = new StripeExternalClient();
        }

        public bool ProcessPayment(decimal amount, string currency, string customerInfo)
        {
            try
            {
                // Stripe uses smallest currency unit (cents for USD, etc.)
                // VND doesn't have decimal, so multiply by 1
                decimal stripeAmount = currency.ToLower() == "vnd" ? amount : amount * 100;

                // Call Stripe API
                var charge = _stripeClient.CreateCharge(
                    amount: stripeAmount,
                    currency: currency.ToLower(),
                    description: customerInfo
                );

                if (charge.Paid && charge.Status == "succeeded")
                {
                    _lastChargeId = charge.Id;
                    Console.WriteLine($"[StripeAdapter] Payment successful");
                    Console.WriteLine($"[StripeAdapter] Charge ID: {_lastChargeId}");
                    Console.WriteLine($"[StripeAdapter] Amount: {charge.Amount} {charge.Currency}");
                    return true;
                }
                else
                {
                    Console.WriteLine($"[StripeAdapter] Payment failed: {charge.Status}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[StripeAdapter] Error: {ex.Message}");
                return false;
            }
        }

        public string GetTransactionId()
        {
            return _lastChargeId;
        }

        public PaymentStatus CheckPaymentStatus(string transactionId)
        {
            try
            {
                var charge = _stripeClient.RetrieveCharge(transactionId);

                // Convert Stripe status to PaymentStatus
                return charge.Status switch
                {
                    "succeeded" => PaymentStatus.Success,
                    "pending" => PaymentStatus.Pending,
                    "failed" => PaymentStatus.Failed,
                    "canceled" => PaymentStatus.Cancelled,
                    _ => PaymentStatus.Pending
                };
            }
            catch
            {
                return PaymentStatus.Failed;
            }
        }

        public bool RefundPayment(string transactionId, decimal amount)
        {
            try
            {
                // Stripe uses smallest currency unit
                decimal stripeAmount = amount; // Assuming VND

                var refund = _stripeClient.CreateRefund(transactionId, stripeAmount);

                bool success = refund.Status == "succeeded";
                Console.WriteLine($"[StripeAdapter] Refund {(success ? "successful" : "failed")}");
                Console.WriteLine($"[StripeAdapter] Refund ID: {refund.Id}");
                return success;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[StripeAdapter] Refund error: {ex.Message}");
                return false;
            }
        }

        public string GetPaymentUrl(decimal amount, string returnUrl)
        {
            // Stripe typically uses hosted checkout page
            // This is a simplified version
            string sessionId = Guid.NewGuid().ToString();
            return $"https://checkout.stripe.com/pay/{sessionId}?amount={amount}&return_url={returnUrl}";
        }
    }
}
