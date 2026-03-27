using System;
using System.Collections.Generic;
using System.Text;

namespace HotelApp.Entities
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }

        public UserRole Role { get; set; }

    }

    public enum UserRole
    {
        ReservationAdmin,
        KitchenAdmin
    }
}
