using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class Payment
    {
        [Key]
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string Method { get; set; }
        public string PaymentStatus { get; set; }

        // Khóa ngoại 1-1 với Booking
        public int BookingId { get; set; }
        public Booking Booking { get; set; }
    }
}
