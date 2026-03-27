using System;
using System.Collections.Generic;
using System.Text;

namespace HotelApp.Entities
{
    public class FoodService
    {
        public int FoodServiceId { get; set; }

        public int ReservationId { get; set; }
        public Reservation Reservation { get; set; }

        public bool Breakfast { get; set; }
        public bool Lunch { get; set; }
        public bool Dinner { get; set; }

        // Prices for each meal
        public decimal BreakfastPrice { get; set; } = 50;
        public decimal LunchPrice { get; set; } = 100;
        public decimal DinnerPrice { get; set; } = 120;

        //calculate total food cost
        public decimal TotalCost
        {
            get
            {
                decimal total = 0;
                if (Breakfast) total += BreakfastPrice;
                if (Lunch) total += LunchPrice;
                if (Dinner) total += DinnerPrice;
                return total;
            }
        }
    }
}
