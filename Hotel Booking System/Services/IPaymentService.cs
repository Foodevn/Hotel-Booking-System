using Models;

namespace Hotel_Booking_System.Services
{
    /// <summary>
    /// Interface cho Payment Service
    /// </summary>
    public interface IPaymentService
    {
        IEnumerable<Payment> GetAllPayments();
        Payment? GetPaymentById(int id);
        Payment? GetPaymentByBookingId(int bookingId);
        bool UpdatePaymentStatus(int paymentId, string newStatus);
        bool UpdatePaymentMethod(int paymentId, string newMethod);
        decimal GetTotalRevenue();
        decimal GetRevenueByDateRange(DateTime fromDate, DateTime toDate);
        IEnumerable<Payment> GetPaymentsByStatus(string status);
        IEnumerable<Payment> GetPaymentsByMethod(string method);
    }
}
