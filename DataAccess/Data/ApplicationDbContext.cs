using Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed Users
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Name = "Administrator", Email = "admin@hotel.com", Password = "Admin@123", Role = "Admin" },
                new User { Id = 2, Name = "John Doe", Email = "john@gmail.com", Password = "User@123", Role = "Customer" },
                new User { Id = 3, Name = "Jane Smith", Email = "jane@gmail.com", Password = "User@123", Role = "Customer" },
                new User { Id = 4, Name = "Bob Wilson", Email = "bob@gmail.com", Password = "User@123", Role = "Customer" },
                new User { Id = 5, Name = "Alice Brown", Email = "alice@gmail.com", Password = "User@123", Role = "Customer" }
            );

            // Seed Rooms
            modelBuilder.Entity<Room>().HasData(
                new Room { Id = 1, RoomNumber = "101", Type = "Single", Price = 500000, Status = "Available" },
                new Room { Id = 2, RoomNumber = "102", Type = "Double", Price = 800000, Status = "Available" },
                new Room { Id = 3, RoomNumber = "201", Type = "Suite", Price = 1500000, Status = "Available" },
                new Room { Id = 4, RoomNumber = "202", Type = "Deluxe", Price = 1200000, Status = "Available" },
                new Room { Id = 5, RoomNumber = "301", Type = "Presidential", Price = 3000000, Status = "Available" }
            );

            // Seed Bookings
            modelBuilder.Entity<Booking>().HasData(
                new Booking { Id = 1, UserId = 2, RoomId = 1, CheckInDate = new DateTime(2025, 10, 11), CheckOutDate = new DateTime(2025, 10, 13), Status = "Confirmed" },
                new Booking { Id = 2, UserId = 3, RoomId = 2, CheckInDate = new DateTime(2025, 10, 15), CheckOutDate = new DateTime(2025, 10, 18), Status = "Confirmed" },
                new Booking { Id = 3, UserId = 4, RoomId = 3, CheckInDate = new DateTime(2025, 10, 20), CheckOutDate = new DateTime(2025, 10, 25), Status = "Pending" },
                new Booking { Id = 4, UserId = 5, RoomId = 4, CheckInDate = new DateTime(2025, 11, 01), CheckOutDate = new DateTime(2025, 11, 05), Status = "Pending" },
                new Booking { Id = 5, UserId = 2, RoomId = 5, CheckInDate = new DateTime(2025, 11, 10), CheckOutDate = new DateTime(2025, 11, 12), Status = "Confirmed" }
            );

            // Seed Payments
            modelBuilder.Entity<Payment>().HasData(
                new Payment { Id = 1, BookingId = 1, Amount = 1000000, Method = "Credit Card", PaymentStatus = "Paid" },
                new Payment { Id = 2, BookingId = 2, Amount = 2400000, Method = "Bank Transfer", PaymentStatus = "Paid" },
                new Payment { Id = 3, BookingId = 3, Amount = 7500000, Method = "Cash", PaymentStatus = "Pending" },
                new Payment { Id = 4, BookingId = 4, Amount = 4800000, Method = "Credit Card", PaymentStatus = "Pending" },
                new Payment { Id = 5, BookingId = 5, Amount = 6000000, Method = "Bank Transfer", PaymentStatus = "Paid" }
            );
        }
    }
}
