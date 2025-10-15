using Models;

namespace Hotel_Booking_System.Services.Adapters.ThirdPartyAPIs
{
    /// <summary>
    /// ADAPTEE: VNPay API (Vietnamese payment gateway simulation)
    /// Interface hoàn toàn khác với IExternalPaymentGateway
    /// </summary>
    public class VNPayAPI
    {
        private readonly string _tmnCode;
        private readonly string _hashSecret;

        public VNPayAPI(string tmnCode, string hashSecret)
        {
            _tmnCode = tmnCode;
            _hashSecret = hashSecret;
            Logger.Instance.LogInfo("VNPay API initialized", "VNPayAPI");
        }

        /// <summary>
        /// VNPay specific method - tạo URL thanh toán
        /// </summary>
        public VNPayPaymentUrlResponse TaoUrlThanhToan(VNPayPaymentRequest request)
        {
            Logger.Instance.LogInfo(
                $"VNPay TaoUrlThanhToan: Amount={request.SoTien} VND",
                "VNPayAPI"
            );

            // Simulate VNPay URL generation
            string paymentUrl = $"https://sandbox.vnpayment.vn/paymentv2/vpcpay.html?" +
                $"vnp_Amount={request.SoTien * 100}&" +
                $"vnp_TxnRef={request.MaDonHang}&" +
                $"vnp_OrderInfo={request.NoiDung}&" +
                $"vnp_ReturnUrl={request.UrlQuayLai}";

            return new VNPayPaymentUrlResponse
            {
                ThanhCong = true,
                UrlThanhToan = paymentUrl,
                MaGiaoDich = request.MaDonHang,
                ThoiGianTao = DateTime.Now
            };
        }

        /// <summary>
        /// Kiểm tra kết quả thanh toán
        /// </summary>
        public VNPayQueryResponse KiemTraGiaoDich(string maGiaoDich)
        {
            Logger.Instance.LogInfo($"VNPay KiemTraGiaoDich: {maGiaoDich}", "VNPayAPI");

            // Simulate query
            bool success = new Random().Next(100) < 85;

            return new VNPayQueryResponse
            {
                MaGiaoDich = maGiaoDich,
                TrangThai = success ? "00" : "02", // 00 = success, 02 = failed
                MoTaTrangThai = success ? "Giao dịch thành công" : "Giao dịch thất bại",
                SoTien = 1000000,
                ThoiGianThanhToan = success ? DateTime.Now : null
            };
        }

        /// <summary>
        /// Hoàn tiền
        /// </summary>
        public VNPayRefundResponse HoanTien(string maGiaoDich, decimal soTien, string lyDo)
        {
            Logger.Instance.LogInfo($"VNPay HoanTien: {maGiaoDich}, Amount={soTien}", "VNPayAPI");

            return new VNPayRefundResponse
            {
                ThanhCong = true,
                MaHoanTien = $"RF{DateTime.Now:yyyyMMddHHmmss}",
                MaGiaoDichGoc = maGiaoDich,
                SoTienHoan = soTien,
                ThoiGianHoan = DateTime.Now
            };
        }
    }

    #region VNPay DTOs (Vietnamese format)

    public class VNPayPaymentRequest
    {
        public string MaDonHang { get; set; } = string.Empty;
        public decimal SoTien { get; set; }
        public string NoiDung { get; set; } = string.Empty;
        public string EmailKhachHang { get; set; } = string.Empty;
        public string UrlQuayLai { get; set; } = string.Empty;
    }

    public class VNPayPaymentUrlResponse
    {
        public bool ThanhCong { get; set; }
        public string UrlThanhToan { get; set; } = string.Empty;
        public string MaGiaoDich { get; set; } = string.Empty;
        public DateTime ThoiGianTao { get; set; }
    }

    public class VNPayQueryResponse
    {
        public string MaGiaoDich { get; set; } = string.Empty;
        public string TrangThai { get; set; } = string.Empty; // 00=success
        public string MoTaTrangThai { get; set; } = string.Empty;
        public decimal SoTien { get; set; }
        public DateTime? ThoiGianThanhToan { get; set; }
    }

    public class VNPayRefundResponse
    {
        public bool ThanhCong { get; set; }
        public string MaHoanTien { get; set; } = string.Empty;
        public string MaGiaoDichGoc { get; set; } = string.Empty;
        public decimal SoTienHoan { get; set; }
        public DateTime ThoiGianHoan { get; set; }
    }

    #endregion
}
