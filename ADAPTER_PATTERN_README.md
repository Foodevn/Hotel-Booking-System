# Adapter Pattern - Payment Gateway Integration

## 📋 Tổng quan

**Adapter Pattern** là một Structural Design Pattern cho phép các interface không tương thích có thể làm việc cùng nhau. Pattern này đặc biệt hữu ích khi tích hợp third-party APIs vào hệ thống.

### 🎯 Problem Statement

Khi tích hợp các payment gateways khác nhau (Stripe, VNPay, PayPal), mỗi gateway có:
- **Interface riêng biệt** (methods, parameters khác nhau)
- **Data formats khác nhau** (Stripe dùng cents, VNPay dùng VND)
- **Naming conventions khác nhau** (English vs Vietnamese)
- **Response structures khác nhau**

Không thể thay đổi code của third-party libraries, và không muốn duplicate code cho mỗi gateway.

### 💡 Solution: Adapter Pattern

Tạo một **unified interface** (`IExternalPaymentGateway`) và các **Adapter classes** để convert từ unified interface sang specific API của từng gateway.

---

## 🏗️ Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                    CLIENT CODE                              │
│              (AdapterDemoController)                        │
└─────────────────────┬───────────────────────────────────────┘
                      │
                      │ Uses unified interface
                      ▼
┌─────────────────────────────────────────────────────────────┐
│          TARGET INTERFACE                                   │
│      IExternalPaymentGateway                                │
│  + ProcessPaymentAsync()                                    │
│  + VerifyPaymentAsync()                                     │
│  + RefundPaymentAsync()                                     │
│  + GatewayName, SupportedCurrencies                         │
└──────────────┬──────────────────────┬───────────────────────┘
               │                      │
         ┌─────┴─────┐          ┌─────┴─────┐
         │           │          │           │
         ▼           ▼          ▼           ▼
┌──────────────┐ ┌──────────────┐ ┌──────────────┐
│   ADAPTERS   │ │   ADAPTERS   │ │   ADAPTERS   │
│    Stripe    │ │    VNPay     │ │   (Future)   │
│   Adapter    │ │   Adapter    │ │    PayPal    │
└──────┬───────┘ └──────┬───────┘ └──────┬───────┘
       │                │                │
       │ Adapts         │ Adapts         │ Adapts
       ▼                ▼                ▼
┌──────────────┐ ┌──────────────┐ ┌──────────────┐
│  ADAPTEES    │ │  ADAPTEES    │ │  ADAPTEES    │
│  StripeAPI   │ │  VNPayAPI    │ │  PayPalAPI   │
│ (3rd party)  │ │ (3rd party)  │ │ (3rd party)  │
└──────────────┘ └──────────────┘ └──────────────┘
```

---

## 📁 File Structure

```
Services/
└── Adapters/
    ├── IExternalPaymentGateway.cs      # Target Interface
    ├── StripePaymentAdapter.cs         # Stripe Adapter
    ├── VNPayPaymentAdapter.cs          # VNPay Adapter
    └── ThirdPartyAPIs/
        ├── StripeAPI.cs                # Stripe Adaptee (simulated)
        └── VNPayAPI.cs                 # VNPay Adaptee (simulated)

Controllers/
└── AdapterDemoController.cs            # Demo & Testing

Views/
└── AdapterDemo/
    ├── Index.cshtml                    # Main demo page
    ├── GatewayTest.cshtml              # Individual test result
    ├── CompareGateways.cshtml          # Comparison view
    └── AdapterBenefits.cshtml          # Benefits explanation
```

---

## 💻 Implementation Details

### 1️⃣ Target Interface

```csharp
/// <summary>
/// Unified interface for all payment gateways
/// </summary>
public interface IExternalPaymentGateway
{
    Task<PaymentGatewayResponse> ProcessPaymentAsync(PaymentGatewayRequest request);
    Task<PaymentVerificationResult> VerifyPaymentAsync(string transactionId);
    Task<RefundResult> RefundPaymentAsync(string transactionId, decimal amount, string reason);
    
    string GatewayName { get; }
    string[] SupportedCurrencies { get; }
}
```

### 2️⃣ Adaptee: Stripe API

```csharp
/// <summary>
/// Third-party Stripe API (simulated)
/// Has its own interface, completely different from ours
/// </summary>
public class StripeAPI
{
    public StripeChargeResponse CreateCharge(StripeChargeRequest request)
    {
        // Stripe uses cents, not VND
        // Stripe uses ChargeId, not TransactionId
        // Stripe uses Unix timestamp, not DateTime
        // ...
    }
    
    public StripeChargeResponse RetrieveCharge(string chargeId) { }
    public StripeRefundResponse CreateRefund(string chargeId, long amountInCents, string reason) { }
}
```

### 3️⃣ Adapter: Stripe Adapter

```csharp
/// <summary>
/// ADAPTER: Converts IExternalPaymentGateway to Stripe API
/// </summary>
public class StripePaymentAdapter : IExternalPaymentGateway
{
    private readonly StripeAPI _stripeApi;
    
    public string GatewayName => "Stripe";
    public string[] SupportedCurrencies => new[] { "VND", "USD", "EUR", "GBP" };
    
    public async Task<PaymentGatewayResponse> ProcessPaymentAsync(PaymentGatewayRequest request)
    {
        // ADAPT: Convert our format to Stripe format
        var stripeRequest = new StripeChargeRequest
        {
            AmountInCents = (long)(request.Amount * 100),  // VND → cents
            CurrencyCode = request.Currency.ToLower(),
            CustomerEmail = request.CustomerEmail,
            Description = request.Description
        };
        
        // Call Stripe API
        var stripeResponse = await Task.Run(() => _stripeApi.CreateCharge(stripeRequest));
        
        // ADAPT: Convert Stripe response back to our format
        return new PaymentGatewayResponse
        {
            Success = stripeResponse.Paid,
            TransactionId = stripeResponse.ChargeId,        // ChargeId → TransactionId
            Amount = stripeResponse.AmountCharged / 100m,   // cents → VND
            CreatedAt = DateTimeOffset.FromUnixTimeSeconds(stripeResponse.CreatedTimestamp).DateTime,
            Status = stripeResponse.Status,
            Message = stripeResponse.Paid ? "Payment successful" : stripeResponse.FailureMessage
        };
    }
    
    // Similar adaptations for VerifyPaymentAsync and RefundPaymentAsync
}
```

### 4️⃣ Adaptee: VNPay API (Vietnamese Gateway)

```csharp
/// <summary>
/// Third-party VNPay API (simulated)
/// Uses Vietnamese method names and data structures
/// </summary>
public class VNPayAPI
{
    public VNPayPaymentUrlResponse TaoUrlThanhToan(VNPayPaymentRequest request)
    {
        // VNPay creates payment URL (redirect model)
        // Uses Vietnamese properties: MaDonHang, SoTien, NoiDung
        // ...
    }
    
    public VNPayQueryResponse KiemTraGiaoDich(string maGiaoDich) { }
    public VNPayRefundResponse HoanTien(string maGiaoDich, decimal soTien, string lyDo) { }
}
```

### 5️⃣ Adapter: VNPay Adapter

```csharp
/// <summary>
/// ADAPTER: Converts IExternalPaymentGateway to VNPay API
/// </summary>
public class VNPayPaymentAdapter : IExternalPaymentGateway
{
    private readonly VNPayAPI _vnpayApi;
    
    public string GatewayName => "VNPay";
    public string[] SupportedCurrencies => new[] { "VND" };
    
    public async Task<PaymentGatewayResponse> ProcessPaymentAsync(PaymentGatewayRequest request)
    {
        // ADAPT: Convert our format to VNPay format (Vietnamese)
        var vnpayRequest = new VNPayPaymentRequest
        {
            MaDonHang = $"ORDER{DateTime.Now:yyyyMMddHHmmss}",
            SoTien = request.Amount,
            NoiDung = request.Description,
            EmailKhachHang = request.CustomerEmail
        };
        
        // Call VNPay API
        var vnpayResponse = await Task.Run(() => _vnpayApi.TaoUrlThanhToan(vnpayRequest));
        
        // ADAPT: Convert VNPay response back to our format
        return new PaymentGatewayResponse
        {
            Success = vnpayResponse.ThanhCong,
            TransactionId = vnpayResponse.MaGiaoDich,
            PaymentUrl = vnpayResponse.UrlThanhToan,      // VNPay uses redirect URL
            CreatedAt = vnpayResponse.ThoiGianTao,
            Status = vnpayResponse.ThanhCong ? "pending" : "failed"
        };
    }
    
    // Similar adaptations for VerifyPaymentAsync and RefundPaymentAsync
}
```

---

## 🎯 Usage Example

### Client Code (Unified Interface)

```csharp
// Client code doesn't need to know about Stripe or VNPay specifics
public class AdapterDemoController : Controller
{
    public async Task<IActionResult> ProcessPayment(string gateway)
    {
        // Create adapter based on user choice
        IExternalPaymentGateway paymentGateway;
        
        if (gateway == "Stripe")
            paymentGateway = new StripePaymentAdapter("api_key", "secret");
        else if (gateway == "VNPay")
            paymentGateway = new VNPayPaymentAdapter("tmn_code", "hash");
        else
            throw new ArgumentException("Unknown gateway");
        
        // SAME CODE for all gateways!
        var request = new PaymentGatewayRequest
        {
            Amount = 1000000,
            Currency = "VND",
            CustomerEmail = "customer@example.com",
            Description = "Hotel booking payment"
        };
        
        var response = await paymentGateway.ProcessPaymentAsync(request);
        
        if (response.Success)
        {
            // Verify
            var verification = await paymentGateway.VerifyPaymentAsync(response.TransactionId);
            
            // Refund if needed
            if (needRefund)
            {
                var refund = await paymentGateway.RefundPaymentAsync(
                    response.TransactionId, 
                    500000, 
                    "Customer request"
                );
            }
        }
        
        return View(response);
    }
}
```

---

## ✅ Benefits

### 1. **Unified Interface**
- Client code works with single interface `IExternalPaymentGateway`
- Không cần học API của từng gateway (Stripe, VNPay, PayPal, ...)
- Dễ maintain và understand

### 2. **Easy Integration**
- Thêm payment gateway mới chỉ cần:
  1. Tạo adapter class
  2. Implement `IExternalPaymentGateway`
  3. Convert requests/responses
- Không cần sửa existing code

### 3. **Flexible Switching**
- Dễ dàng switch giữa các gateways
- Configuration-based selection
- A/B testing different gateways

### 4. **Testability**
- Mock `IExternalPaymentGateway` cho unit tests
- Test without calling real APIs
- Consistent testing approach

### 5. **Incompatible API Resolution**
- Stripe: uses cents, ChargeId, Unix timestamp
- VNPay: uses VND, MaGiaoDich, DateTime, Vietnamese names
- Adapter handles all conversions automatically

### 6. **Open/Closed Principle**
- Open for extension (add new adapters)
- Closed for modification (existing code unchanged)

---

## 🎨 Comparison: Before vs After Adapter

### ❌ Before Adapter (Tightly Coupled)

```csharp
// Different code for each gateway
if (gateway == "Stripe")
{
    var stripeApi = new StripeAPI("key", "secret");
    var stripeRequest = new StripeChargeRequest
    {
        AmountInCents = (long)(amount * 100),
        CurrencyCode = "vnd"
    };
    var stripeResponse = stripeApi.CreateCharge(stripeRequest);
    transactionId = stripeResponse.ChargeId;
}
else if (gateway == "VNPay")
{
    var vnpayApi = new VNPayAPI("tmn", "hash");
    var vnpayRequest = new VNPayPaymentRequest
    {
        SoTien = amount,
        MaDonHang = GenerateOrderCode()
    };
    var vnpayResponse = vnpayApi.TaoUrlThanhToan(vnpayRequest);
    transactionId = vnpayResponse.MaGiaoDich;
}
// Add PayPal? Duplicate code again!
```

### ✅ After Adapter (Loosely Coupled)

```csharp
// Same code for all gateways
IExternalPaymentGateway gateway = CreateAdapter(gatewayType);

var request = new PaymentGatewayRequest
{
    Amount = amount,
    Currency = "VND"
};

var response = await gateway.ProcessPaymentAsync(request);
transactionId = response.TransactionId;

// Add PayPal? Just create PayPalAdapter!
```

---

## 📊 Demo & Testing

### Access Demo
1. **Main Demo Page:** `/AdapterDemo/Index`
2. **Stripe Test:** `/AdapterDemo/StripeDemo`
3. **VNPay Test:** `/AdapterDemo/VNPayDemo`
4. **Compare Gateways:** `/AdapterDemo/CompareGateways`
5. **Benefits Explanation:** `/AdapterDemo/AdapterBenefits`

### Test Scenarios
- ✅ Process payment through different gateways
- ✅ Verify payment status
- ✅ Refund transactions
- ✅ Compare gateway performance
- ✅ Test currency support

---

## 🔧 Adding New Gateway (Example: PayPal)

### Step 1: Add PayPal API (Adaptee)

```csharp
// ThirdPartyAPIs/PayPalAPI.cs
public class PayPalAPI
{
    public PayPalOrderResponse CreateOrder(PayPalOrderRequest request) { }
    public PayPalOrderResponse CaptureOrder(string orderId) { }
    public PayPalRefundResponse RefundOrder(string orderId, decimal amount) { }
}
```

### Step 2: Create PayPal Adapter

```csharp
// Adapters/PayPalPaymentAdapter.cs
public class PayPalPaymentAdapter : IExternalPaymentGateway
{
    private readonly PayPalAPI _paypalApi;
    
    public string GatewayName => "PayPal";
    public string[] SupportedCurrencies => new[] { "USD", "EUR", "GBP" };
    
    public async Task<PaymentGatewayResponse> ProcessPaymentAsync(PaymentGatewayRequest request)
    {
        // Convert to PayPal format
        var paypalRequest = new PayPalOrderRequest { ... };
        var paypalResponse = await _paypalApi.CreateOrder(paypalRequest);
        
        // Convert back to our format
        return new PaymentGatewayResponse { ... };
    }
    
    // Implement other methods...
}
```

### Step 3: Use It!

```csharp
// Client code unchanged!
IExternalPaymentGateway gateway = new PayPalPaymentAdapter("client_id", "secret");
var response = await gateway.ProcessPaymentAsync(request);
```

---

## 🎓 Design Principles Applied

### Single Responsibility Principle (SRP)
- Each adapter has ONE job: convert between interfaces
- StripeAdapter only knows about Stripe
- VNPayAdapter only knows about VNPay

### Open/Closed Principle (OCP)
- Open for extension (add new adapters)
- Closed for modification (existing adapters unchanged)

### Dependency Inversion Principle (DIP)
- Client depends on abstraction (`IExternalPaymentGateway`)
- Not on concrete implementations (StripeAPI, VNPayAPI)

### Interface Segregation Principle (ISP)
- `IExternalPaymentGateway` contains only payment-related methods
- Clean, focused interface

---

## 📈 Real-World Use Cases

### 1. Payment Gateways
- Stripe, PayPal, VNPay, MoMo, ZaloPay
- Each has different API, but same business logic

### 2. Shipping Providers
- Giao Hàng Nhanh, Giao Hàng Tiết Kiệm, ViettelPost
- Unified shipping interface

### 3. Email Services
- SendGrid, Mailgun, AWS SES
- Same email-sending interface

### 4. Cloud Storage
- AWS S3, Azure Blob, Google Cloud Storage
- Unified file storage interface

### 5. SMS Providers
- Twilio, Nexmo, Esms
- Unified SMS sending interface

---

## 🔗 Related Patterns

### Adapter vs Facade
- **Adapter:** Converts one interface to another (1-to-1)
- **Facade:** Simplifies complex subsystem (many-to-1)

### Adapter vs Decorator
- **Adapter:** Changes interface
- **Decorator:** Adds behavior, same interface

### Adapter vs Bridge
- **Adapter:** Fix incompatible interfaces (after design)
- **Bridge:** Separate abstraction from implementation (during design)

---

## 📚 References

- [Adapter Pattern - Refactoring Guru](https://refactoring.guru/design-patterns/adapter)
- [Adapter Pattern - Microsoft Docs](https://docs.microsoft.com/en-us/azure/architecture/patterns/adapter)
- Design Patterns: Elements of Reusable Object-Oriented Software (Gang of Four)

---

## 📝 Summary

### Pattern Type
**Structural Pattern**

### Intent
Convert the interface of a class into another interface clients expect. Adapter lets classes work together that couldn't otherwise because of incompatible interfaces.

### Key Components
1. **Target Interface:** `IExternalPaymentGateway` - What client expects
2. **Adapter:** `StripePaymentAdapter`, `VNPayPaymentAdapter` - Converts interface
3. **Adaptee:** `StripeAPI`, `VNPayAPI` - Existing incompatible class
4. **Client:** `AdapterDemoController` - Uses Target Interface

### When to Use
✅ Want to use existing class with incompatible interface  
✅ Integrate third-party libraries  
✅ Need to work with multiple implementations  
✅ Want to switch between implementations easily  

### When NOT to Use
❌ Interfaces are already compatible  
❌ Simple one-time conversion  
❌ Over-engineering simple integration  

---

**Version:** 1.0  
**Last Updated:** October 10, 2025  
**Status:** ✅ Production Ready  
**Demo:** `/AdapterDemo/Index` (Admin only)
