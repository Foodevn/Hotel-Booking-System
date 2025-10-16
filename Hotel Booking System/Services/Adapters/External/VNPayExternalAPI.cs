using System;

namespace Hotel_Booking_System.Services.Adapters
{
    /// <summary>
    /// Adaptee: External VNPay API (Third-party library)
    /// Giả lập API của VNPay
    /// </summary>
    public class VNPayExternalAPI
    {
        public string CreatePaymentUrl(string vnp_TxnRef, decimal vnp_Amount, string vnp_OrderInfo, string vnp_ReturnUrl)
        {
            // Simulate VNPay API call
            Console.WriteLine($"[VNPay External] Creating payment URL...");
            Console.WriteLine($"- TxnRef: {vnp_TxnRef}");
            Console.WriteLine($"- Amount: {vnp_Amount}");
            Console.WriteLine($"- OrderInfo: {vnp_OrderInfo}");

            return $"https://vnpay.vn/payment?txnRef={vnp_TxnRef}&amount={vnp_Amount}";
        }

        public VNPayResponse QueryTransaction(string vnp_TxnRef)
        {
            // Simulate query transaction
            Console.WriteLine($"[VNPay External] Querying transaction: {vnp_TxnRef}");

            return new VNPayResponse
            {
                vnp_ResponseCode = "00", // 00 = Success
                vnp_TxnRef = vnp_TxnRef,
                vnp_Amount = 1000000,
                vnp_TransactionStatus = "00"
            };
        }

        public bool RefundTransaction(string vnp_TxnRef, decimal vnp_Amount)
        {
            Console.WriteLine($"[VNPay External] Refunding transaction: {vnp_TxnRef}, Amount: {vnp_Amount}");
            return true;
        }
    }

    /// <summary>
    /// VNPay Response từ external API
    /// </summary>
    public class VNPayResponse
    {
        public string vnp_ResponseCode { get; set; } = string.Empty;
        public string vnp_TxnRef { get; set; } = string.Empty;
        public decimal vnp_Amount { get; set; }
        public string vnp_TransactionStatus { get; set; } = string.Empty;
    }
}
