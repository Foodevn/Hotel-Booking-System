using Microsoft.AspNetCore.Mvc;
using Models;
using Hotel_Booking_System.Services.Pricing;

namespace Hotel_Booking_System.Controllers
{
    /// <summary>
    /// Controller demo Decorator Pattern cho tính giá phòng
    /// </summary>
    public class PricingDemoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Demo Decorator Pattern với nhiều services
        /// </summary>
        public IActionResult CalculatePrice()
        {
            // Tạo phòng mẫu
            var room = new Room
            {
                Id = 101,
                RoomNumber = "A101",
                Type = "Deluxe",
                Price = 1000000, // 1 triệu/đêm
                Status = "Available"
            };

            int numberOfNights = 3;

            // 1. Giá cơ bản
            IRoomPricing pricing = new BaseRoomPricing(room, numberOfNights);
            ViewBag.BasicPrice = pricing.CalculatePrice();
            ViewBag.BasicDescription = pricing.GetDescription();

            // 2. Thêm ăn sáng cho 2 người
            pricing = new BreakfastDecorator(pricing, numberOfGuests: 2);
            ViewBag.WithBreakfastPrice = pricing.CalculatePrice();
            ViewBag.WithBreakfastDescription = pricing.GetDescription();

            // 3. Thêm giường phụ
            pricing = new ExtraBedDecorator(pricing, numberOfExtraBeds: 1);
            ViewBag.WithExtraBedPrice = pricing.CalculatePrice();
            ViewBag.WithExtraBedDescription = pricing.GetDescription();

            // 4. Thêm checkout muộn
            pricing = new LateCheckoutDecorator(pricing);
            ViewBag.WithLateCheckoutPrice = pricing.CalculatePrice();
            ViewBag.WithLateCheckoutDescription = pricing.GetDescription();

            // 5. Thêm đón sân bay
            pricing = new AirportPickupDecorator(pricing);
            ViewBag.WithAirportPickupPrice = pricing.CalculatePrice();
            ViewBag.WithAirportPickupDescription = pricing.GetDescription();

            // 6. Thêm spa
            pricing = new SpaServiceDecorator(pricing, numberOfSessions: 2);
            ViewBag.FinalPrice = pricing.CalculatePrice();
            ViewBag.FinalDescription = pricing.GetDescription();

            // Ví dụ 2: Combo khác
            IRoomPricing pricing2 = new BaseRoomPricing(room, numberOfNights);
            pricing2 = new BreakfastDecorator(pricing2, 2);
            pricing2 = new LateCheckoutDecorator(pricing2);

            ViewBag.Combo2Price = pricing2.CalculatePrice();
            ViewBag.Combo2Description = pricing2.GetDescription();

            return View();
        }

        /// <summary>
        /// API endpoint để tính giá động
        /// </summary>
        [HttpPost]
        public JsonResult CalculateDynamicPrice(
            decimal basePrice,
            int numberOfNights,
            bool includeBreakfast = false,
            int numberOfGuests = 0,
            bool includeExtraBed = false,
            int numberOfExtraBeds = 0,
            bool includeLateCheckout = false,
            bool includeAirportPickup = false,
            bool includeSpa = false,
            int numberOfSpaSessions = 0)
        {
            var room = new Room
            {
                RoomNumber = "Demo",
                Type = "Standard",
                Price = basePrice
            };

            IRoomPricing pricing = new BaseRoomPricing(room, numberOfNights);

            if (includeBreakfast && numberOfGuests > 0)
            {
                pricing = new BreakfastDecorator(pricing, numberOfGuests);
            }

            if (includeExtraBed && numberOfExtraBeds > 0)
            {
                pricing = new ExtraBedDecorator(pricing, numberOfExtraBeds);
            }

            if (includeLateCheckout)
            {
                pricing = new LateCheckoutDecorator(pricing);
            }

            if (includeAirportPickup)
            {
                pricing = new AirportPickupDecorator(pricing);
            }

            if (includeSpa && numberOfSpaSessions > 0)
            {
                pricing = new SpaServiceDecorator(pricing, numberOfSpaSessions);
            }

            return Json(new
            {
                success = true,
                totalPrice = pricing.CalculatePrice(),
                description = pricing.GetDescription(),
                formattedPrice = $"{pricing.CalculatePrice():N0} VNĐ"
            });
        }
    }
}
