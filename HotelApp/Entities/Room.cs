using System;
using System.Collections.Generic;
using System.Text;

namespace HotelApp.Entities
{
    public class Room
    {
        public int RoomId { get; set; }
        public string RoomNumber { get; set; }
        public string RoomType { get; set; } // Single, Double, Suite
        public decimal price { get; set; }

        public List<Reservation> Reservations { get; set; }
    }
}
