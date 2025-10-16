using System;

namespace Hotel_Booking_System.Services.Adapters
{
    /// <summary>
    /// Adapter: Chuyển đổi VNPay External API sang IPaymentGateway interface
    /// </summary>
    public class VNPayAdapter : IPaymentGateway
    {
        private readonly VNPayExternalAPI _vnpayAPI;
        private string _lastTransactionId = string.Empty;

        public string GatewayName => "VNPay Gateway";

        public VNPayAdapter()
        {
            _vnpayAPI = new VNPayExternalAPI();
        }

        public bool ProcessPayment(decimal amount, string currency, string customerInfo)
        {
            try
            {
                // Generate transaction reference
                _lastTransactionId = $"VNP{DateTime.Now:yyyyMMddHHmmss}{new Random().Next(1000, 9999)}";

                // Convert to VNPay format (VND, no decimal)
                decimal vnpAmount = Math.Round(amount * 100); // VNPay uses smallest unit

                // Call VNPay API
                string paymentUrl = _vnpayAPI.CreatePaymentUrl(
                    vnp_TxnRef: _lastTransactionId,
                    vnp_Amount: vnpAmount,
                    vnp_OrderInfo: customerInfo,
                    vnp_ReturnUrl: "https://yourdomain.com/payment/callback"
                );

                Console.WriteLine($"[VNPayAdapter] Payment URL created: {paymentUrl}");
                Console.WriteLine($"[VNPayAdapter] Transaction ID: {_lastTransactionId}");

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[VNPayAdapter] Error: {ex.Message}");
                return false;
            }
        }

        public string GetTransactionId()
        {
            return _lastTransactionId;
        }

        public PaymentStatus CheckPaymentStatus(string transactionId)
        {
            try
            {
                var response = _vnpayAPI.QueryTransaction(transactionId);

                // Convert VNPay response code to PaymentStatus
                return response.vnp_ResponseCode switch
                {
                    "00" => PaymentStatus.Success,
                    "01" => PaymentStatus.Processing,
                    "02" => PaymentStatus.Failed,
                    "04" => PaymentStatus.Cancelled,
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
                decimal vnpAmount = Math.Round(amount * 100);
                bool result = _vnpayAPI.RefundTransaction(transactionId, vnpAmount);

                Console.WriteLine($"[VNPayAdapter] Refund {(result ? "successful" : "failed")}");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[VNPayAdapter] Refund error: {ex.Message}");
                return false;
            }
        }

        public string GetPaymentUrl(decimal amount, string returnUrl)
        {
            string txnRef = $"VNP{DateTime.Now:yyyyMMddHHmmss}{new Random().Next(1000, 9999)}";
            decimal vnpAmount = Math.Round(amount * 100);

            return _vnpayAPI.CreatePaymentUrl(txnRef, vnpAmount, "Hotel Booking Payment", returnUrl);
        }
    }
}
