using Models;

namespace Hotel_Booking_System.Services.Adapters.ThirdPartyAPIs
{
    /// <summary>
    /// ADAPTEE: Stripe API (Third-party library simulation)
    /// Đây là API của bên thứ 3 với interface khác hoàn toàn
    /// </summary>
    public class StripeAPI
    {
        private readonly string _apiKey;
        private readonly string _secretKey;

        public StripeAPI(string apiKey, string secretKey)
        {
            _apiKey = apiKey;
            _secretKey = secretKey;
            Logger.Instance.LogInfo("Stripe API initialized", "StripeAPI");
        }

        /// <summary>
        /// Stripe's own method - khác với IExternalPaymentGateway
        /// </summary>
        public StripeChargeResponse CreateCharge(StripeChargeRequest request)
        {
            // Simulate Stripe API call
            Logger.Instance.LogInfo(
                $"Stripe CreateCharge called: Amount={request.AmountInCents / 100m} {request.CurrencyCode}",
                "StripeAPI"
            );

            // Simulate success (90% success rate)
            bool success = new Random().Next(100) < 90;

            return new StripeChargeResponse
            {
                ChargeId = $"ch_stripe_{Guid.NewGuid().ToString("N")[..16]}",
                Status = success ? "succeeded" : "failed",
                AmountCharged = request.AmountInCents,
                Currency = request.CurrencyCode,
                CreatedTimestamp = DateTimeOffset.Now.ToUnixTimeSeconds(),
                FailureMessage = success ? null : "Insufficient funds",
                Paid = success
            };
        }

        /// <summary>
        /// Retrieve charge information
        /// </summary>
        public StripeChargeResponse RetrieveCharge(string chargeId)
        {
            Logger.Instance.LogInfo($"Stripe RetrieveCharge: {chargeId}", "StripeAPI");

            return new StripeChargeResponse
            {
                ChargeId = chargeId,
                Status = "succeeded",
                AmountCharged = 100000,
                Currency = "vnd",
                CreatedTimestamp = DateTimeOffset.Now.ToUnixTimeSeconds(),
                Paid = true
            };
        }

        /// <summary>
        /// Create refund
        /// </summary>
        public StripeRefundResponse CreateRefund(string chargeId, long amountInCents, string reason)
        {
            Logger.Instance.LogInfo($"Stripe CreateRefund: {chargeId}, Amount={amountInCents}", "StripeAPI");

            return new StripeRefundResponse
            {
                RefundId = $"re_stripe_{Guid.NewGuid().ToString("N")[..16]}",
                ChargeId = chargeId,
                AmountRefunded = amountInCents,
                Status = "succeeded",
                Reason = reason,
                CreatedTimestamp = DateTimeOffset.Now.ToUnixTimeSeconds()
            };
        }
    }

    #region Stripe DTOs (Third-party format)

    public class StripeChargeRequest
    {
        public long AmountInCents { get; set; }
        public string CurrencyCode { get; set; } = "vnd";
        public string CustomerEmail { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Dictionary<string, string> Metadata { get; set; } = new();
    }

    public class StripeChargeResponse
    {
        public string ChargeId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public long AmountCharged { get; set; }
        public string Currency { get; set; } = string.Empty;
        public long CreatedTimestamp { get; set; }
        public bool Paid { get; set; }
        public string? FailureMessage { get; set; }
    }

    public class StripeRefundResponse
    {
        public string RefundId { get; set; } = string.Empty;
        public string ChargeId { get; set; } = string.Empty;
        public long AmountRefunded { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public long CreatedTimestamp { get; set; }
    }

    #endregion
}
