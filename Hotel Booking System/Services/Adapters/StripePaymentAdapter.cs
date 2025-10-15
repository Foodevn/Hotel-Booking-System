using Hotel_Booking_System.Services.Adapters.ThirdPartyAPIs;
using Models;

namespace Hotel_Booking_System.Services.Adapters
{
    /// <summary>
    /// ADAPTER: Chuyển đổi Stripe API sang IExternalPaymentGateway interface
    /// Adapter Pattern Implementation
    /// </summary>
    public class StripePaymentAdapter : IExternalPaymentGateway
    {
        private readonly StripeAPI _stripeApi;

        public string GatewayName => "Stripe";
        public string[] SupportedCurrencies => new[] { "VND", "USD", "EUR", "GBP" };

        public StripePaymentAdapter(string apiKey, string secretKey)
        {
            _stripeApi = new StripeAPI(apiKey, secretKey);
            Logger.Instance.LogInfo("StripePaymentAdapter created", "Adapter");
        }

        /// <summary>
        /// Adapter method: Convert our interface to Stripe's interface
        /// </summary>
        public async Task<PaymentGatewayResponse> ProcessPaymentAsync(PaymentGatewayRequest request)
        {
            Logger.Instance.LogInfo(
                $"[ADAPTER] Converting PaymentGatewayRequest to StripeChargeRequest",
                "StripePaymentAdapter"
            );

            try
            {
                // ADAPT: Convert our format to Stripe format
                var stripeRequest = new StripeChargeRequest
                {
                    AmountInCents = (long)(request.Amount * 100), // Convert VND to cents
                    CurrencyCode = request.Currency.ToLower(),
                    CustomerEmail = request.CustomerEmail,
                    Description = request.Description,
                    Metadata = request.Metadata
                };

                // Call Stripe API (simulate async)
                var stripeResponse = await Task.Run(() => _stripeApi.CreateCharge(stripeRequest));

                // ADAPT: Convert Stripe response back to our format
                var response = new PaymentGatewayResponse
                {
                    Success = stripeResponse.Paid,
                    TransactionId = stripeResponse.ChargeId,
                    PaymentUrl = string.Empty, // Stripe uses direct charge
                    Message = stripeResponse.Paid
                        ? "Payment successful via Stripe"
                        : stripeResponse.FailureMessage ?? "Payment failed",
                    CreatedAt = DateTimeOffset.FromUnixTimeSeconds(stripeResponse.CreatedTimestamp).DateTime,
                    Amount = stripeResponse.AmountCharged / 100m,
                    Status = stripeResponse.Status
                };

                Logger.Instance.LogInfo(
                    $"[ADAPTER] Stripe payment {(response.Success ? "succeeded" : "failed")}: {response.TransactionId}",
                    "StripePaymentAdapter"
                );

                return response;
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("Stripe payment failed", "StripePaymentAdapter", ex);
                return new PaymentGatewayResponse
                {
                    Success = false,
                    Message = $"Stripe error: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Verify payment through Stripe
        /// </summary>
        public async Task<PaymentVerificationResult> VerifyPaymentAsync(string transactionId)
        {
            Logger.Instance.LogInfo($"[ADAPTER] Verifying Stripe payment: {transactionId}", "StripePaymentAdapter");

            try
            {
                var stripeCharge = await Task.Run(() => _stripeApi.RetrieveCharge(transactionId));

                return new PaymentVerificationResult
                {
                    IsValid = stripeCharge.Paid,
                    Status = stripeCharge.Status,
                    Amount = stripeCharge.AmountCharged / 100m,
                    PaidAt = stripeCharge.Paid
                        ? DateTimeOffset.FromUnixTimeSeconds(stripeCharge.CreatedTimestamp).DateTime
                        : null,
                    Message = stripeCharge.Paid ? "Payment verified" : "Payment not completed"
                };
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("Stripe verification failed", "StripePaymentAdapter", ex);
                return new PaymentVerificationResult
                {
                    IsValid = false,
                    Message = $"Verification error: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Refund payment through Stripe
        /// </summary>
        public async Task<RefundResult> RefundPaymentAsync(string transactionId, decimal amount, string reason)
        {
            Logger.Instance.LogInfo(
                $"[ADAPTER] Refunding Stripe payment: {transactionId}, Amount={amount}",
                "StripePaymentAdapter"
            );

            try
            {
                var stripeRefund = await Task.Run(() =>
                    _stripeApi.CreateRefund(transactionId, (long)(amount * 100), reason)
                );

                return new RefundResult
                {
                    Success = stripeRefund.Status == "succeeded",
                    RefundId = stripeRefund.RefundId,
                    RefundedAmount = stripeRefund.AmountRefunded / 100m,
                    Message = stripeRefund.Status == "succeeded"
                        ? "Refund successful"
                        : "Refund failed",
                    RefundedAt = DateTimeOffset.FromUnixTimeSeconds(stripeRefund.CreatedTimestamp).DateTime
                };
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("Stripe refund failed", "StripePaymentAdapter", ex);
                return new RefundResult
                {
                    Success = false,
                    Message = $"Refund error: {ex.Message}"
                };
            }
        }
    }
}
