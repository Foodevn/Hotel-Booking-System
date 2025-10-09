using DataAccess.Repository.IRepository;
using Models;
using Microsoft.EntityFrameworkCore;

namespace Hotel_Booking_System.Services
{
    /// <summary>
    /// Base Payment Service - Core implementation
    /// </summary>
    public class PaymentService : IPaymentService
    {
        protected readonly IPaymentRepository _paymentRepository;
        protected readonly IBookingRepository _bookingRepository;

        public PaymentService(IPaymentRepository paymentRepository, IBookingRepository bookingRepository)
        {
            _paymentRepository = paymentRepository;
            _bookingRepository = bookingRepository;
        }

        public virtual IEnumerable<Payment> GetAllPayments()
        {
            return _paymentRepository.GetAll();
        }

        public virtual Payment? GetPaymentById(int id)
        {
            return _paymentRepository.Get(p => p.Id == id);
        }

        public virtual Payment? GetPaymentByBookingId(int bookingId)
        {
            return _paymentRepository.Get(p => p.BookingId == bookingId);
        }

        public virtual bool UpdatePaymentStatus(int paymentId, string newStatus)
        {
            var payment = _paymentRepository.Get(p => p.Id == paymentId);
            if (payment == null) return false;

            payment.PaymentStatus = newStatus;
            _paymentRepository.Update(payment);
            _paymentRepository.Save();
            return true;
        }

        public virtual bool UpdatePaymentMethod(int paymentId, string newMethod)
        {
            var payment = _paymentRepository.Get(p => p.Id == paymentId);
            if (payment == null) return false;

            payment.Method = newMethod;
            _paymentRepository.Update(payment);
            _paymentRepository.Save();
            return true;
        }

        public virtual decimal GetTotalRevenue()
        {
            return _paymentRepository.GetAll()
                .Where(p => p.PaymentStatus == "Completed" || p.PaymentStatus == "Paid")
                .Sum(p => p.Amount);
        }

        public virtual decimal GetRevenueByDateRange(DateTime fromDate, DateTime toDate)
        {
            var payments = _paymentRepository.GetAll()
                .Where(p => p.PaymentStatus == "Completed" || p.PaymentStatus == "Paid");

            var bookings = _bookingRepository.GetAll();

            return payments
                .Join(bookings,
                    p => p.BookingId,
                    b => b.Id,
                    (p, b) => new { Payment = p, Booking = b })
                .Where(x => x.Booking.CheckInDate >= fromDate && x.Booking.CheckInDate <= toDate)
                .Sum(x => x.Payment.Amount);
        }

        public virtual IEnumerable<Payment> GetPaymentsByStatus(string status)
        {
            return _paymentRepository.GetAll()
                .Where(p => p.PaymentStatus == status);
        }

        public virtual IEnumerable<Payment> GetPaymentsByMethod(string method)
        {
            return _paymentRepository.GetAll()
                .Where(p => p.Method == method);
        }
    }

    /// <summary>
    /// Decorator Pattern: Payment Service with Logging
    /// </summary>
    public class LoggedPaymentService : IPaymentService
    {
        private readonly IPaymentService _paymentService;
        private readonly string _adminId;
        private readonly string _adminName;

        public LoggedPaymentService(IPaymentService paymentService, string adminId, string adminName)
        {
            _paymentService = paymentService;
            _adminId = adminId;
            _adminName = adminName;
        }

        public IEnumerable<Payment> GetAllPayments()
        {
            Logger.Instance.LogUserAction(_adminId, _adminName, "Get All Payments", "Retrieved all payments");
            return _paymentService.GetAllPayments();
        }

        public Payment? GetPaymentById(int id)
        {
            Logger.Instance.LogUserAction(_adminId, _adminName, "Get Payment By ID", $"Payment ID: {id}");
            return _paymentService.GetPaymentById(id);
        }

        public Payment? GetPaymentByBookingId(int bookingId)
        {
            Logger.Instance.LogUserAction(_adminId, _adminName, "Get Payment By Booking ID", $"Booking ID: {bookingId}");
            return _paymentService.GetPaymentByBookingId(bookingId);
        }

        public bool UpdatePaymentStatus(int paymentId, string newStatus)
        {
            Logger.Instance.LogUserAction(_adminId, _adminName, "Update Payment Status",
                $"Payment ID: {paymentId}, New Status: {newStatus}");
            return _paymentService.UpdatePaymentStatus(paymentId, newStatus);
        }

        public bool UpdatePaymentMethod(int paymentId, string newMethod)
        {
            Logger.Instance.LogUserAction(_adminId, _adminName, "Update Payment Method",
                $"Payment ID: {paymentId}, New Method: {newMethod}");
            return _paymentService.UpdatePaymentMethod(paymentId, newMethod);
        }

        public decimal GetTotalRevenue()
        {
            Logger.Instance.LogUserAction(_adminId, _adminName, "Get Total Revenue", "Retrieved total revenue");
            return _paymentService.GetTotalRevenue();
        }

        public decimal GetRevenueByDateRange(DateTime fromDate, DateTime toDate)
        {
            Logger.Instance.LogUserAction(_adminId, _adminName, "Get Revenue By Date Range",
                $"From: {fromDate:dd/MM/yyyy}, To: {toDate:dd/MM/yyyy}");
            return _paymentService.GetRevenueByDateRange(fromDate, toDate);
        }

        public IEnumerable<Payment> GetPaymentsByStatus(string status)
        {
            Logger.Instance.LogUserAction(_adminId, _adminName, "Get Payments By Status", $"Status: {status}");
            return _paymentService.GetPaymentsByStatus(status);
        }

        public IEnumerable<Payment> GetPaymentsByMethod(string method)
        {
            Logger.Instance.LogUserAction(_adminId, _adminName, "Get Payments By Method", $"Method: {method}");
            return _paymentService.GetPaymentsByMethod(method);
        }
    }

    /// <summary>
    /// Decorator Pattern: Payment Service with Caching
    /// </summary>
    public class CachedPaymentService : IPaymentService
    {
        private readonly IPaymentService _paymentService;
        private List<Payment>? _cachedPayments;
        private DateTime _cacheTime;
        private readonly TimeSpan _cacheExpiration = TimeSpan.FromMinutes(5);

        public CachedPaymentService(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        public IEnumerable<Payment> GetAllPayments()
        {
            if (_cachedPayments == null || DateTime.Now - _cacheTime > _cacheExpiration)
            {
                _cachedPayments = _paymentService.GetAllPayments().ToList();
                _cacheTime = DateTime.Now;
            }
            return _cachedPayments;
        }

        public Payment? GetPaymentById(int id)
        {
            return _paymentService.GetPaymentById(id);
        }

        public Payment? GetPaymentByBookingId(int bookingId)
        {
            return _paymentService.GetPaymentByBookingId(bookingId);
        }

        public bool UpdatePaymentStatus(int paymentId, string newStatus)
        {
            _cachedPayments = null; // Invalidate cache
            return _paymentService.UpdatePaymentStatus(paymentId, newStatus);
        }

        public bool UpdatePaymentMethod(int paymentId, string newMethod)
        {
            _cachedPayments = null; // Invalidate cache
            return _paymentService.UpdatePaymentMethod(paymentId, newMethod);
        }

        public decimal GetTotalRevenue()
        {
            return _paymentService.GetTotalRevenue();
        }

        public decimal GetRevenueByDateRange(DateTime fromDate, DateTime toDate)
        {
            return _paymentService.GetRevenueByDateRange(fromDate, toDate);
        }

        public IEnumerable<Payment> GetPaymentsByStatus(string status)
        {
            return _paymentService.GetPaymentsByStatus(status);
        }

        public IEnumerable<Payment> GetPaymentsByMethod(string method)
        {
            return _paymentService.GetPaymentsByMethod(method);
        }
    }
}
