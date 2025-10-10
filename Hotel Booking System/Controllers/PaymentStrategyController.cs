using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Hotel_Booking_System.Services.PaymentStrategies;
using Models;

namespace Hotel_Booking_System.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PaymentStrategyController : Controller
    {
        private readonly PaymentContext _paymentContext;

        public PaymentStrategyController()
        {
            _paymentContext = new PaymentContext();
        }

        // GET: PaymentStrategy/Index
        public IActionResult Index()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "Unknown";
            var userName = User.Identity?.Name ?? "Unknown";

            Logger.Instance.LogUserAction(userId, userName, "Access Payment Strategy Demo", "Viewed strategy pattern demo page");

            // Get available payment methods
            var availableMethods = PaymentContext.GetAvailablePaymentMethods();
            ViewBag.PaymentMethods = availableMethods;

            return View();
        }

        // GET: PaymentStrategy/Demo
        public IActionResult Demo(string paymentMethod, decimal amount)
        {
            if (string.IsNullOrEmpty(paymentMethod))
            {
                paymentMethod = "Cash";
            }

            if (amount <= 0)
            {
                amount = 1000000; // Default 1 triệu
            }

            // Set strategy
            _paymentContext.SetStrategy(paymentMethod);

            // Get transaction fee
            decimal transactionFee = _paymentContext.GetTransactionFee(amount);
            decimal finalAmount = amount + transactionFee;

            // Get instructions
            string instructions = _paymentContext.GetInstructions();

            // Create demo payment
            var demoPayment = new Payment
            {
                Id = 999,
                BookingId = 123,
                Amount = amount,
                Method = paymentMethod,
                PaymentStatus = "Pending"
            };

            // Execute payment (demo)
            var result = _paymentContext.ExecutePayment(finalAmount, demoPayment);

            ViewBag.PaymentMethod = paymentMethod;
            ViewBag.OriginalAmount = amount;
            ViewBag.TransactionFee = transactionFee;
            ViewBag.FinalAmount = finalAmount;
            ViewBag.Instructions = instructions;
            ViewBag.Result = result;

            Logger.Instance.LogInfo($"Demo: Tested {paymentMethod} strategy with amount {amount:N0}", "PaymentStrategyController");

            return View();
        }

        // GET: PaymentStrategy/Compare
        public IActionResult Compare(decimal amount = 5000000)
        {
            var comparisons = new List<PaymentComparison>();

            foreach (var method in new[] { "Cash", "Credit Card", "Bank Transfer" })
            {
                _paymentContext.SetStrategy(method);

                var fee = _paymentContext.GetTransactionFee(amount);
                var total = amount + fee;

                comparisons.Add(new PaymentComparison
                {
                    MethodName = method,
                    OriginalAmount = amount,
                    TransactionFee = fee,
                    FinalAmount = total,
                    FeePercentage = amount > 0 ? (fee / amount * 100) : 0
                });
            }

            ViewBag.Amount = amount;
            ViewBag.Comparisons = comparisons;

            Logger.Instance.LogInfo($"Demo: Compared all payment strategies with amount {amount:N0}", "PaymentStrategyController");

            return View();
        }

        // GET: PaymentStrategy/Validate
        public IActionResult Validate(string paymentMethod, decimal amount)
        {
            if (string.IsNullOrEmpty(paymentMethod))
            {
                return BadRequest("Payment method is required");
            }

            _paymentContext.SetStrategy(paymentMethod);

            // Create demo payment for validation
            var demoPayment = new Payment
            {
                Id = 999,
                BookingId = 123,
                Amount = amount,
                Method = paymentMethod
            };

            // Validate using the selected strategy
            var strategy = paymentMethod switch
            {
                "Cash" => (IPaymentStrategy)new CashPaymentStrategy(),
                "Credit Card" => new CreditCardPaymentStrategy(),
                "Bank Transfer" => new BankTransferPaymentStrategy(),
                _ => throw new ArgumentException("Unknown payment method")
            };

            var validationResult = strategy.ValidatePayment(amount);

            return Json(new
            {
                paymentMethod,
                amount,
                isValid = validationResult.IsValid,
                errorMessage = validationResult.ErrorMessage
            });
        }
    }

    public class PaymentComparison
    {
        public string MethodName { get; set; } = string.Empty;
        public decimal OriginalAmount { get; set; }
        public decimal TransactionFee { get; set; }
        public decimal FinalAmount { get; set; }
        public decimal FeePercentage { get; set; }
    }
}
