using System;
using System.Collections.Generic;
using System.Text;

namespace HotelApp.Entities
{
    public class Guest
    {
        public string GuestId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? Phone { get; set; }
        public string Email { get; set; }

        public List<Reservation> Reservations { get; set; }
    }
}
