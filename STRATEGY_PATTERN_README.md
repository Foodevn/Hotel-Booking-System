# Strategy Pattern - Payment Processing

## 📋 Tổng quan

**Strategy Pattern** được áp dụng cho hệ thống xử lý thanh toán (Payment Processing) trong Hotel Booking System. Pattern này cho phép định nghĩa một họ các thuật toán thanh toán, đóng gói mỗi thuật toán và làm cho chúng có thể thay thế lẫn nhau.

## 🎯 Strategy Design Pattern

### Định nghĩa
Strategy Pattern là một Behavioral Design Pattern cho phép định nghĩa một tập hợp các thuật toán, đóng gói từng thuật toán và làm cho chúng có thể hoán đổi cho nhau. Strategy cho phép thuật toán thay đổi độc lập với client sử dụng nó.

### Đặc điểm
- **Encapsulation**: Mỗi thuật toán được đóng gói trong một class riêng
- **Interchangeable**: Có thể thay đổi strategy runtime
- **Open/Closed**: Dễ dàng thêm strategy mới mà không sửa code cũ
- **Single Responsibility**: Mỗi strategy chỉ lo một thuật toán cụ thể

## 🏗️ Cấu trúc

### Class Diagram
```
IPaymentStrategy (Interface)
    ├── CashPaymentStrategy
    ├── CreditCardPaymentStrategy
    └── BankTransferPaymentStrategy

PaymentContext
    └── Uses IPaymentStrategy
```

### Components

#### 1. IPaymentStrategy (Strategy Interface)
```csharp
public interface IPaymentStrategy
{
    string PaymentMethodName { get; }
    PaymentResult ProcessPayment(decimal amount, Payment payment);
    ValidationResult ValidatePayment(decimal amount);
    decimal CalculateTransactionFee(decimal amount);
    string GetPaymentInstructions();
}
```

#### 2. Concrete Strategies

**CashPaymentStrategy**
- Thanh toán tiền mặt tại quầy
- Không có phí giao dịch
- Giới hạn: 50,000,000 VND

**CreditCardPaymentStrategy**
- Thanh toán qua thẻ tín dụng (Visa, Mastercard, JCB)
- Phí giao dịch: 2.5%
- Min: 100,000 VND, Max: 100,000,000 VND

**BankTransferPaymentStrategy**
- Chuyển khoản ngân hàng
- Phí cố định: 5,000 VND
- Min: 50,000 VND, Không giới hạn max

#### 3. PaymentContext (Context Class)
```csharp
public class PaymentContext
{
    private IPaymentStrategy _paymentStrategy;
    
    public void SetStrategy(IPaymentStrategy strategy);
    public PaymentResult ExecutePayment(decimal amount, Payment payment);
    public decimal GetTransactionFee(decimal amount);
    public string GetInstructions();
}
```

## 💡 Cách sử dụng

### 1. Sử dụng cơ bản
```csharp
// Tạo context
var paymentContext = new PaymentContext();

// Set strategy (Cash)
paymentContext.SetStrategy(new CashPaymentStrategy());

// Hoặc set bằng tên
paymentContext.SetStrategy("Cash");

// Execute payment
var result = paymentContext.ExecutePayment(1000000, payment);

if (result.Success)
{
    Console.WriteLine($"Payment successful: {result.Message}");
    Console.WriteLine($"Transaction ID: {result.TransactionId}");
}
```

### 2. Trong Controller
```csharp
[HttpPost]
public IActionResult ProcessPayment(int bookingId, string paymentMethod)
{
    var booking = _bookingRepository.Get(b => b.Id == bookingId);
    var payment = new Payment 
    { 
        BookingId = bookingId,
        Amount = booking.TotalPrice,
        Method = paymentMethod
    };

    // Sử dụng Strategy Pattern
    var paymentContext = new PaymentContext();
    paymentContext.SetStrategy(paymentMethod);

    // Get transaction fee
    decimal fee = paymentContext.GetTransactionFee(payment.Amount);
    decimal finalAmount = payment.Amount + fee;

    // Execute payment
    var result = paymentContext.ExecutePayment(finalAmount, payment);

    if (result.Success)
    {
        payment.PaymentStatus = "Completed";
        payment.TransactionId = result.TransactionId;
        _paymentRepository.Add(payment);
        _paymentRepository.Save();

        TempData["Success"] = result.Message;
        return RedirectToAction("PaymentSuccess", new { id = payment.Id });
    }
    else
    {
        TempData["Error"] = result.Message;
        return RedirectToAction("PaymentFailed");
    }
}
```

### 3. Lấy danh sách payment methods
```csharp
var availableMethods = PaymentContext.GetAvailablePaymentMethods();

foreach (var method in availableMethods)
{
    Console.WriteLine($"{method.DisplayName} - {method.Description}");
    Console.WriteLine($"Fee: {method.TransactionFeeType}");
    Console.WriteLine($"Range: {method.MinAmount:N0} - {method.MaxAmount:N0}");
}
```

### 4. Tính phí trước khi thanh toán
```csharp
var paymentContext = new PaymentContext();
paymentContext.SetStrategy("Credit Card");

decimal amount = 5000000;
decimal fee = paymentContext.GetTransactionFee(amount);
decimal total = amount + fee;

Console.WriteLine($"Amount: {amount:N0}");
Console.WriteLine($"Fee: {fee:N0}");
Console.WriteLine($"Total: {total:N0}");

// Output:
// Amount: 5,000,000
// Fee: 125,000 (2.5%)
// Total: 5,125,000
```

### 5. Lấy hướng dẫn thanh toán
```csharp
var paymentContext = new PaymentContext();
paymentContext.SetStrategy("Bank Transfer");

string instructions = paymentContext.GetInstructions();
Console.WriteLine(instructions);

// Output: Hướng dẫn chi tiết về chuyển khoản ngân hàng
```

## 🎨 Ưu điểm của Strategy Pattern

### 1. Open/Closed Principle
- Dễ dàng thêm payment method mới mà không sửa code cũ
- Chỉ cần tạo class mới implement IPaymentStrategy

### 2. Single Responsibility
- Mỗi strategy lo xử lý một phương thức thanh toán cụ thể
- Code rõ ràng, dễ maintain

### 3. Runtime Flexibility
```csharp
// Có thể thay đổi strategy runtime
paymentContext.SetStrategy("Cash");
var result1 = paymentContext.ExecutePayment(amount, payment);

paymentContext.SetStrategy("Credit Card");
var result2 = paymentContext.ExecutePayment(amount, payment);
```

### 4. Eliminate Conditional Logic
```csharp
// BEFORE (Without Strategy):
if (paymentMethod == "Cash")
{
    // Cash logic
}
else if (paymentMethod == "Credit Card")
{
    // Credit card logic
}
else if (paymentMethod == "Bank Transfer")
{
    // Bank transfer logic
}

// AFTER (With Strategy):
paymentContext.SetStrategy(paymentMethod);
var result = paymentContext.ExecutePayment(amount, payment);
```

## 🔧 Mở rộng

### Thêm payment method mới

#### Bước 1: Tạo Strategy Class
```csharp
public class EWalletPaymentStrategy : IPaymentStrategy
{
    public string PaymentMethodName => "E-Wallet";

    public PaymentResult ProcessPayment(decimal amount, Payment payment)
    {
        // Implement e-wallet logic (MoMo, ZaloPay, etc.)
        return new PaymentResult
        {
            Success = true,
            Message = "Thanh toán ví điện tử thành công",
            TransactionId = $"EWALLET-{DateTime.Now:yyyyMMddHHmmss}",
            ProcessedAt = DateTime.Now,
            FinalAmount = amount
        };
    }

    public ValidationResult ValidatePayment(decimal amount)
    {
        if (amount < 10000)
        {
            return new ValidationResult
            {
                IsValid = false,
                ErrorMessage = "Số tiền tối thiểu là 10,000 VND"
            };
        }
        return new ValidationResult { IsValid = true };
    }

    public decimal CalculateTransactionFee(decimal amount)
    {
        return 0; // Miễn phí
    }

    public string GetPaymentInstructions()
    {
        return "Quét mã QR để thanh toán qua ví điện tử MoMo, ZaloPay...";
    }
}
```

#### Bước 2: Cập nhật PaymentContext
```csharp
public void SetStrategy(string paymentMethod)
{
    _paymentStrategy = paymentMethod switch
    {
        "Cash" => new CashPaymentStrategy(),
        "Credit Card" => new CreditCardPaymentStrategy(),
        "Bank Transfer" => new BankTransferPaymentStrategy(),
        "E-Wallet" => new EWalletPaymentStrategy(), // New!
        _ => throw new ArgumentException($"Unknown payment method: {paymentMethod}")
    };
}
```

#### Bước 3: Cập nhật danh sách available methods
```csharp
public static List<PaymentMethodInfo> GetAvailablePaymentMethods()
{
    return new List<PaymentMethodInfo>
    {
        // ... existing methods
        new PaymentMethodInfo
        {
            MethodName = "E-Wallet",
            DisplayName = "Ví điện tử",
            Description = "Thanh toán qua MoMo, ZaloPay",
            Icon = "bi-wallet2",
            MinAmount = 10000,
            MaxAmount = 20000000,
            TransactionFeeType = "Miễn phí"
        }
    };
}
```

## 📊 So sánh các Payment Strategies

| Strategy | Phí giao dịch | Min Amount | Max Amount | Xác nhận |
|----------|---------------|------------|------------|----------|
| **Cash** | Miễn phí | 0 | 50M | Tức thì |
| **Credit Card** | 2.5% | 100K | 100M | Tức thì |
| **Bank Transfer** | 5,000 VND | 50K | Không giới hạn | 1-60 phút |

## 📝 Best Practices

1. **Luôn validate trước khi process**: Sử dụng `ValidatePayment()` trước `ProcessPayment()`
2. **Log mọi transaction**: Sử dụng Logger để theo dõi
3. **Handle exceptions**: Wrap process payment trong try-catch
4. **Transaction ID unique**: Đảm bảo mỗi giao dịch có ID duy nhất
5. **Idempotency**: Xử lý trường hợp retry payment

## 🔗 Related Patterns

- **Factory Pattern**: Có thể dùng Factory để tạo strategies
- **Decorator Pattern**: Có thể decorate strategies với logging, caching
- **Command Pattern**: Có thể combine để implement payment queue

## 🚀 Tích hợp vào hệ thống

### 1. Cập nhật Program.cs
```csharp
// Register Payment Strategies
builder.Services.AddScoped<IPaymentStrategy, CashPaymentStrategy>();
builder.Services.AddScoped<IPaymentStrategy, CreditCardPaymentStrategy>();
builder.Services.AddScoped<IPaymentStrategy, BankTransferPaymentStrategy>();
builder.Services.AddScoped<PaymentContext>();
```

### 2. Sử dụng trong Controller
```csharp
private readonly PaymentContext _paymentContext;

public CustomerController(PaymentContext paymentContext)
{
    _paymentContext = paymentContext;
}

[HttpPost]
public IActionResult ProcessPayment(PaymentViewModel model)
{
    _paymentContext.SetStrategy(model.PaymentMethod);
    var result = _paymentContext.ExecutePayment(model.Amount, model.Payment);
    // ... handle result
}
```

## 📖 Tài liệu tham khảo

- [Strategy Pattern - Refactoring Guru](https://refactoring.guru/design-patterns/strategy)
- [Strategy Pattern - Microsoft Docs](https://docs.microsoft.com/en-us/dotnet/standard/design-guidelines/strategy)
- [Design Patterns: Elements of Reusable Object-Oriented Software](https://en.wikipedia.org/wiki/Design_Patterns)

---

## 📌 Kết luận

Strategy Pattern giúp hệ thống thanh toán:
- ✅ Dễ dàng thêm/bớt payment methods
- ✅ Code sạch, dễ maintain
- ✅ Linh hoạt trong runtime
- ✅ Tuân thủ SOLID principles
- ✅ Tách biệt business logic rõ ràng
