using System;

namespace Hotel_Booking_System.Services.Adapters
{
    /// <summary>
    /// Adapter: Chuyển đổi MoMo External SDK sang IPaymentGateway interface
    /// </summary>
    public class MoMoAdapter : IPaymentGateway
    {
        private readonly MoMoExternalSDK _momoSDK;
        private string _lastRequestId = string.Empty;
        private string _lastOrderId = string.Empty;

        public string GatewayName => "MoMo E-Wallet";

        public MoMoAdapter()
        {
            _momoSDK = new MoMoExternalSDK();
        }

        public bool ProcessPayment(decimal amount, string currency, string customerInfo)
        {
            try
            {
                // Generate order ID
                _lastOrderId = $"MOMO{DateTime.Now:yyyyMMddHHmmss}";

                // Create MoMo payment request
                var request = new MoMoPaymentRequest
                {
                    OrderId = _lastOrderId,
                    Amount = amount,
                    OrderDescription = customerInfo,
                    ReturnUrl = "https://yourdomain.com/payment/momo-callback"
                };

                // Call MoMo SDK
                var result = _momoSDK.CreatePayment(request);

                if (result.ResultCode == 0)
                {
                    _lastRequestId = result.RequestId;
                    Console.WriteLine($"[MoMoAdapter] Payment created successfully");
                    Console.WriteLine($"[MoMoAdapter] Order ID: {_lastOrderId}");
                    Console.WriteLine($"[MoMoAdapter] Request ID: {_lastRequestId}");
                    Console.WriteLine($"[MoMoAdapter] Pay URL: {result.PayUrl}");
                    return true;
                }
                else
                {
                    Console.WriteLine($"[MoMoAdapter] Payment failed: {result.Message}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[MoMoAdapter] Error: {ex.Message}");
                return false;
            }
        }

        public string GetTransactionId()
        {
            return _lastRequestId;
        }

        public PaymentStatus CheckPaymentStatus(string transactionId)
        {
            try
            {
                var result = _momoSDK.QueryPayment(transactionId);

                // Convert MoMo transaction status to PaymentStatus
                if (result.ResultCode == 0)
                {
                    return result.TransactionStatus switch
                    {
                        0 => PaymentStatus.Pending,
                        1 => PaymentStatus.Success,
                        2 => PaymentStatus.Failed,
                        3 => PaymentStatus.Cancelled,
                        _ => PaymentStatus.Pending
                    };
                }

                return PaymentStatus.Failed;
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
                var result = _momoSDK.RefundPayment(transactionId, amount);

                bool success = result.ResultCode == 0;
                Console.WriteLine($"[MoMoAdapter] Refund {(success ? "successful" : "failed")}: {result.Message}");
                return success;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[MoMoAdapter] Refund error: {ex.Message}");
                return false;
            }
        }

        public string GetPaymentUrl(decimal amount, string returnUrl)
        {
            string orderId = $"MOMO{DateTime.Now:yyyyMMddHHmmss}";

            var request = new MoMoPaymentRequest
            {
                OrderId = orderId,
                Amount = amount,
                OrderDescription = "Hotel Booking Payment",
                ReturnUrl = returnUrl
            };

            var result = _momoSDK.CreatePayment(request);
            return result.PayUrl;
        }
    }
}
