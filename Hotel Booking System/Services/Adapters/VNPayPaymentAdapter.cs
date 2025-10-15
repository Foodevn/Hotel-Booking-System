using Hotel_Booking_System.Services.Adapters.ThirdPartyAPIs;
using Models;

namespace Hotel_Booking_System.Services.Adapters
{
    /// <summary>
    /// ADAPTER: Chuyển đổi VNPay API sang IExternalPaymentGateway interface
    /// Adapter Pattern Implementation for Vietnamese payment gateway
    /// </summary>
    public class VNPayPaymentAdapter : IExternalPaymentGateway
    {
        private readonly VNPayAPI _vnpayApi;

        public string GatewayName => "VNPay";
        public string[] SupportedCurrencies => new[] { "VND" };

        public VNPayPaymentAdapter(string tmnCode, string hashSecret)
        {
            _vnpayApi = new VNPayAPI(tmnCode, hashSecret);
            Logger.Instance.LogInfo("VNPayPaymentAdapter created", "Adapter");
        }

        /// <summary>
        /// Adapter method: Convert our interface to VNPay's Vietnamese interface
        /// </summary>
        public async Task<PaymentGatewayResponse> ProcessPaymentAsync(PaymentGatewayRequest request)
        {
            Logger.Instance.LogInfo(
                $"[ADAPTER] Converting PaymentGatewayRequest to VNPayPaymentRequest",
                "VNPayPaymentAdapter"
            );

            try
            {
                // Validate currency
                if (request.Currency.ToUpper() != "VND")
                {
                    throw new ArgumentException("VNPay chỉ hỗ trợ VND");
                }

                // ADAPT: Convert our format to VNPay format (Vietnamese)
                var vnpayRequest = new VNPayPaymentRequest
                {
                    MaDonHang = $"ORDER{DateTime.Now:yyyyMMddHHmmss}",
                    SoTien = request.Amount,
                    NoiDung = request.Description,
                    EmailKhachHang = request.CustomerEmail,
                    UrlQuayLai = request.ReturnUrl
                };

                // Call VNPay API (simulate async)
                var vnpayResponse = await Task.Run(() => _vnpayApi.TaoUrlThanhToan(vnpayRequest));

                // ADAPT: Convert VNPay response back to our format
                var response = new PaymentGatewayResponse
                {
                    Success = vnpayResponse.ThanhCong,
                    TransactionId = vnpayResponse.MaGiaoDich,
                    PaymentUrl = vnpayResponse.UrlThanhToan,
                    Message = vnpayResponse.ThanhCong
                        ? "Đã tạo URL thanh toán VNPay thành công"
                        : "Không thể tạo URL thanh toán",
                    CreatedAt = vnpayResponse.ThoiGianTao,
                    Amount = request.Amount,
                    Status = vnpayResponse.ThanhCong ? "pending" : "failed"
                };

                Logger.Instance.LogInfo(
                    $"[ADAPTER] VNPay payment URL created: {response.TransactionId}",
                    "VNPayPaymentAdapter"
                );

                return response;
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("VNPay payment failed", "VNPayPaymentAdapter", ex);
                return new PaymentGatewayResponse
                {
                    Success = false,
                    Message = $"Lỗi VNPay: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Verify payment through VNPay
        /// </summary>
        public async Task<PaymentVerificationResult> VerifyPaymentAsync(string transactionId)
        {
            Logger.Instance.LogInfo($"[ADAPTER] Verifying VNPay payment: {transactionId}", "VNPayPaymentAdapter");

            try
            {
                var vnpayQuery = await Task.Run(() => _vnpayApi.KiemTraGiaoDich(transactionId));

                // VNPay uses "00" for success
                bool isSuccess = vnpayQuery.TrangThai == "00";

                return new PaymentVerificationResult
                {
                    IsValid = isSuccess,
                    Status = vnpayQuery.MoTaTrangThai,
                    Amount = vnpayQuery.SoTien,
                    PaidAt = vnpayQuery.ThoiGianThanhToan,
                    Message = vnpayQuery.MoTaTrangThai
                };
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("VNPay verification failed", "VNPayPaymentAdapter", ex);
                return new PaymentVerificationResult
                {
                    IsValid = false,
                    Message = $"Lỗi kiểm tra: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Refund payment through VNPay
        /// </summary>
        public async Task<RefundResult> RefundPaymentAsync(string transactionId, decimal amount, string reason)
        {
            Logger.Instance.LogInfo(
                $"[ADAPTER] Refunding VNPay payment: {transactionId}, Amount={amount}",
                "VNPayPaymentAdapter"
            );

            try
            {
                var vnpayRefund = await Task.Run(() =>
                    _vnpayApi.HoanTien(transactionId, amount, reason)
                );

                return new RefundResult
                {
                    Success = vnpayRefund.ThanhCong,
                    RefundId = vnpayRefund.MaHoanTien,
                    RefundedAmount = vnpayRefund.SoTienHoan,
                    Message = vnpayRefund.ThanhCong
                        ? "Hoàn tiền thành công qua VNPay"
                        : "Hoàn tiền thất bại",
                    RefundedAt = vnpayRefund.ThoiGianHoan
                };
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError("VNPay refund failed", "VNPayPaymentAdapter", ex);
                return new RefundResult
                {
                    Success = false,
                    Message = $"Lỗi hoàn tiền: {ex.Message}"
                };
            }
        }
    }
}
