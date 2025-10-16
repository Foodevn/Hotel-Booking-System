using System;

namespace Hotel_Booking_System.Services.Adapters
{
    /// <summary>
    /// Adaptee: External MoMo API (Third-party library)
    /// Giả lập API của MoMo
    /// </summary>
    public class MoMoExternalSDK
    {
        public MoMoPaymentResult CreatePayment(MoMoPaymentRequest request)
        {
            // Simulate MoMo SDK call
            Console.WriteLine($"[MoMo External] Creating payment...");
            Console.WriteLine($"- OrderId: {request.OrderId}");
            Console.WriteLine($"- Amount: {request.Amount}");
            Console.WriteLine($"- OrderDesc: {request.OrderDescription}");

            return new MoMoPaymentResult
            {
                ResultCode = 0, // 0 = Success
                Message = "Success",
                OrderId = request.OrderId,
                PayUrl = $"https://test-payment.momo.vn/pay?orderId={request.OrderId}",
                RequestId = Guid.NewGuid().ToString()
            };
        }

        public MoMoQueryResult QueryPayment(string requestId)
        {
            Console.WriteLine($"[MoMo External] Querying payment: {requestId}");

            return new MoMoQueryResult
            {
                ResultCode = 0,
                Message = "Success",
                TransactionStatus = 1 // 1 = Success
            };
        }

        public MoMoRefundResult RefundPayment(string requestId, decimal amount)
        {
            Console.WriteLine($"[MoMo External] Refunding payment: {requestId}, Amount: {amount}");

            return new MoMoRefundResult
            {
                ResultCode = 0,
                Message = "Refund successful"
            };
        }
    }

    public class MoMoPaymentRequest
    {
        public string OrderId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string OrderDescription { get; set; } = string.Empty;
        public string ReturnUrl { get; set; } = string.Empty;
    }

    public class MoMoPaymentResult
    {
        public int ResultCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public string OrderId { get; set; } = string.Empty;
        public string PayUrl { get; set; } = string.Empty;
        public string RequestId { get; set; } = string.Empty;
    }

    public class MoMoQueryResult
    {
        public int ResultCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public int TransactionStatus { get; set; }
    }

    public class MoMoRefundResult
    {
        public int ResultCode { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
