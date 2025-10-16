using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Hotel_Booking_System.Services.Adapters;
using Models;

namespace Hotel_Booking_System.Controllers
{
    /// <summary>
    /// Demo controller cho Adapter Pattern
    /// Demonstrates how to use different payment gateways through unified interface
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class AdapterDemoController : Controller
    {
        // GET: AdapterDemo/Index
        public IActionResult Index()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "Unknown";
            var userName = User.Identity?.Name ?? "Unknown";

            Logger.Instance.LogUserAction(userId, userName, "Access Adapter Demo", "Viewed adapter pattern demo page");

            return View();
        }

        // GET: AdapterDemo/StripeDemo
        public async Task<IActionResult> StripeDemo()
        {
            Logger.Instance.LogInfo("Testing Stripe Adapter", "AdapterDemoController");

            // Create Stripe adapter
            IExternalPaymentGateway stripeGateway = new StripePaymentAdapter(
                apiKey: "sk_test_demo_key",
                secretKey: "demo_secret"
            );

            var result = await TestGateway(stripeGateway, "Stripe");

            ViewBag.GatewayName = "Stripe";
            ViewBag.Result = result;

            return View("GatewayTest");
        }

        // GET: AdapterDemo/VNPayDemo
        public async Task<IActionResult> VNPayDemo()
        {
            Logger.Instance.LogInfo("Testing VNPay Adapter", "AdapterDemoController");

            // Create VNPay adapter
            IExternalPaymentGateway vnpayGateway = new VNPayPaymentAdapter(
                tmnCode: "DEMO_TMN",
                hashSecret: "DEMO_HASH_SECRET"
            );

            var result = await TestGateway(vnpayGateway, "VNPay");

            ViewBag.GatewayName = "VNPay";
            ViewBag.Result = result;

            return View("GatewayTest");
        }

        // GET: AdapterDemo/CompareGateways
        public async Task<IActionResult> CompareGateways()
        {
            Logger.Instance.LogInfo("Comparing all payment gateways", "AdapterDemoController");

            var gateways = new List<IExternalPaymentGateway>
            {
                new StripePaymentAdapter("sk_test_demo", "secret"),
                new VNPayPaymentAdapter("TMN_CODE", "HASH_SECRET")
            };

            var results = new List<GatewayComparisonResult>();

            foreach (var gateway in gateways)
            {
                var startTime = DateTime.Now;
                var result = await TestGateway(gateway, gateway.GatewayName);
                var duration = (DateTime.Now - startTime).TotalMilliseconds;

                results.Add(new GatewayComparisonResult
                {
                    GatewayName = gateway.GatewayName,
                    Success = result["PaymentSuccess"],
                    VerificationSuccess = result["VerificationSuccess"],
                    RefundSuccess = result["RefundSuccess"],
                    ResponseTime = duration,
                    SupportedCurrencies = string.Join(", ", gateway.SupportedCurrencies),
                    TransactionId = result["TransactionId"]
                });
            }

            ViewBag.Results = results;

            return View();
        }

        // GET: AdapterDemo/AdapterBenefits
        public IActionResult AdapterBenefits()
        {
            var benefits = new List<AdapterBenefit>
            {
                new AdapterBenefit
                {
                    Title = "Unified Interface",
                    Description = "Sử dụng cùng một interface (IExternalPaymentGateway) cho tất cả payment gateways",
                    Example = "Không cần học API của từng gateway (Stripe, VNPay, PayPal,...)"
                },
                new AdapterBenefit
                {
                    Title = "Easy Integration",
                    Description = "Thêm payment gateway mới chỉ cần tạo một Adapter class",
                    Example = "Thêm PayPal: tạo PayPalPaymentAdapter implements IExternalPaymentGateway"
                },
                new AdapterBenefit
                {
                    Title = "Flexible Switching",
                    Description = "Dễ dàng chuyển đổi giữa các gateway mà không thay đổi business logic",
                    Example = "Switch từ Stripe sang VNPay chỉ bằng cách thay adapter instance"
                },
                new AdapterBenefit
                {
                    Title = "Testability",
                    Description = "Dễ dàng tạo mock adapter cho unit testing",
                    Example = "MockPaymentAdapter cho testing mà không cần gọi API thật"
                },
                new AdapterBenefit
                {
                    Title = "Incompatible API Resolution",
                    Description = "Giải quyết vấn đề API không tương thích",
                    Example = "Stripe dùng 'cents', VNPay dùng 'VND' - Adapter convert tự động"
                }
            };

            ViewBag.Benefits = benefits;

            return View();
        }

        // GET: AdapterDemo/DemoNew - New Adapter Pattern Demo
        public IActionResult DemoNew()
        {
            decimal amount = 2500000; // 2.5 triệu VNĐ
            string currency = "VND";
            string customerInfo = "Booking #12345 - Nguyễn Văn A - Room 101";

            var results = new List<GatewayDemoResult>();

            // 1. VNPay Adapter
            Console.WriteLine("\n=== Testing VNPay Adapter ===");
            var vnpayGateway = new VNPayAdapter();
            var vnpayResult = TestGatewayNew(vnpayGateway, amount, currency, customerInfo);
            results.Add(vnpayResult);

            // 2. MoMo Adapter
            Console.WriteLine("\n=== Testing MoMo Adapter ===");
            var momoGateway = new MoMoAdapter();
            var momoResult = TestGatewayNew(momoGateway, amount, currency, customerInfo);
            results.Add(momoResult);

            // 3. Stripe Adapter
            Console.WriteLine("\n=== Testing Stripe Adapter ===");
            var stripeGateway = new StripeAdapter();
            var stripeResult = TestGatewayNew(stripeGateway, amount, currency, customerInfo);
            results.Add(stripeResult);

            ViewBag.Results = results;
            ViewBag.Amount = amount;
            ViewBag.Currency = currency;

            return View();
        }

        /// <summary>
        /// Test một payment gateway thông qua adapter
        /// </summary>
        private GatewayDemoResult TestGatewayNew(IPaymentGateway gateway, decimal amount, string currency, string customerInfo)
        {
            var result = new GatewayDemoResult
            {
                GatewayName = gateway.GatewayName
            };

            // 1. Process Payment
            bool paymentSuccess = gateway.ProcessPayment(amount, currency, customerInfo);
            result.PaymentSuccess = paymentSuccess;

            if (paymentSuccess)
            {
                // 2. Get Transaction ID
                string transactionId = gateway.GetTransactionId();
                result.TransactionId = transactionId;

                // 3. Check Payment Status
                var status = gateway.CheckPaymentStatus(transactionId);
                result.PaymentStatus = status.ToString();

                // 4. Get Payment URL
                string paymentUrl = gateway.GetPaymentUrl(amount, "https://yourdomain.com/return");
                result.PaymentUrl = paymentUrl;

                // 5. Test Refund (optional)
                decimal refundAmount = amount / 2; // Refund 50%
                bool refundSuccess = gateway.RefundPayment(transactionId, refundAmount);
                result.RefundSuccess = refundSuccess;
                result.RefundAmount = refundAmount;
            }

            return result;
        }

        /// <summary>
        /// So sánh các payment gateways mới
        /// </summary>
        public IActionResult CompareGatewaysNew()
        {
            var gateways = new List<IPaymentGateway>
            {
                new VNPayAdapter(),
                new MoMoAdapter(),
                new StripeAdapter()
            };

            var comparison = new List<GatewayComparison>();

            foreach (var gateway in gateways)
            {
                comparison.Add(new GatewayComparison
                {
                    Name = gateway.GatewayName,
                    SupportsRefund = true, // All adapters support refund
                    SupportsStatusCheck = true,
                    SupportsPaymentUrl = true,
                    Description = GetGatewayDescription(gateway.GatewayName)
                });
            }

            ViewBag.Comparison = comparison;
            return View();
        }

        private string GetGatewayDescription(string gatewayName)
        {
            return gatewayName switch
            {
                "VNPay Gateway" => "Cổng thanh toán phổ biến tại Việt Nam, hỗ trợ thanh toán qua QR code",
                "MoMo E-Wallet" => "Ví điện tử hàng đầu Việt Nam với nhiều ưu đãi",
                "Stripe Payment" => "Cổng thanh toán quốc tế, hỗ trợ nhiều loại tiền tệ",
                _ => "Payment gateway"
            };
        }

        #region Helper Methods

        /// <summary>
        /// Test a payment gateway through unified interface
        /// </summary>
        private async Task<Dictionary<string, dynamic>> TestGateway(IExternalPaymentGateway gateway, string gatewayName)
        {
            var result = new Dictionary<string, dynamic>();

            try
            {
                // Test 1: Process Payment
                var paymentRequest = new PaymentGatewayRequest
                {
                    Amount = 1000000,
                    Currency = "VND",
                    CustomerName = "Test Customer",
                    CustomerEmail = "test@example.com",
                    Description = $"Test payment via {gatewayName}",
                    ReturnUrl = "https://localhost/return"
                };

                var paymentResponse = await gateway.ProcessPaymentAsync(paymentRequest);
                result["PaymentSuccess"] = paymentResponse.Success;
                result["TransactionId"] = paymentResponse.TransactionId;
                result["PaymentMessage"] = paymentResponse.Message;
                result["PaymentUrl"] = paymentResponse.PaymentUrl;

                if (paymentResponse.Success || !string.IsNullOrEmpty(paymentResponse.TransactionId))
                {
                    // Test 2: Verify Payment
                    var verificationResult = await gateway.VerifyPaymentAsync(paymentResponse.TransactionId);
                    result["VerificationSuccess"] = verificationResult.IsValid;
                    result["VerificationMessage"] = verificationResult.Message;

                    // Test 3: Refund (only if payment succeeded)
                    if (verificationResult.IsValid)
                    {
                        var refundResult = await gateway.RefundPaymentAsync(
                            paymentResponse.TransactionId,
                            500000,
                            "Test refund"
                        );
                        result["RefundSuccess"] = refundResult.Success;
                        result["RefundId"] = refundResult.RefundId;
                        result["RefundMessage"] = refundResult.Message;
                    }
                    else
                    {
                        result["RefundSuccess"] = false;
                        result["RefundMessage"] = "Skipped - payment not verified";
                    }
                }
                else
                {
                    result["VerificationSuccess"] = false;
                    result["RefundSuccess"] = false;
                }

                // Gateway info
                result["GatewayName"] = gateway.GatewayName;
                result["SupportedCurrencies"] = string.Join(", ", gateway.SupportedCurrencies);
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError($"Gateway test failed: {gatewayName}", "AdapterDemoController", ex);
                result["Error"] = ex.Message;
            }

            return result;
        }

        #endregion
    }

    #region View Models

    public class GatewayComparisonResult
    {
        public string GatewayName { get; set; } = string.Empty;
        public bool Success { get; set; }
        public bool VerificationSuccess { get; set; }
        public bool RefundSuccess { get; set; }
        public double ResponseTime { get; set; }
        public string SupportedCurrencies { get; set; } = string.Empty;
        public string TransactionId { get; set; } = string.Empty;
    }

    public class AdapterBenefit
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Example { get; set; } = string.Empty;
    }

    /// <summary>
    /// Kết quả test gateway
    /// </summary>
    public class GatewayDemoResult
    {
        public string GatewayName { get; set; } = string.Empty;
        public bool PaymentSuccess { get; set; }
        public string TransactionId { get; set; } = string.Empty;
        public string PaymentStatus { get; set; } = string.Empty;
        public string PaymentUrl { get; set; } = string.Empty;
        public bool RefundSuccess { get; set; }
        public decimal RefundAmount { get; set; }
    }

    /// <summary>
    /// So sánh gateways
    /// </summary>
    public class GatewayComparison
    {
        public string Name { get; set; } = string.Empty;
        public bool SupportsRefund { get; set; }
        public bool SupportsStatusCheck { get; set; }
        public bool SupportsPaymentUrl { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    #endregion
}
