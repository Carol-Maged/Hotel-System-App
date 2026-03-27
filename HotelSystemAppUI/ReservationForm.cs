using HotelApp.Contexts;
using HotelApp.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Dapper;
using Microsoft.Data.SqlClient;

namespace HotelSystemAppUI
{
    public partial class ReservationForm : Form
    {

        private string connectionString = "Server=.;Database=HotelNewDB;Trusted_Connection=True;Encrypt=False;";
        private HotelContext context = new HotelContext();
        private int? editingReservationId = null;

        public ReservationForm()
        {
            InitializeComponent();
        }

        public ReservationForm(int reservationId) : this()
        {
            editingReservationId = reservationId;
            LoadReservation(reservationId);
        }

        private void LoadReservation(int reservationId)
        {
            var reservation = context.Reservations
                                .Include(r => r.Guest)
                                .Include(r => r.Room)
                                .FirstOrDefault(r => r.ReservationId == reservationId);

            if (reservation != null)
            {
                // Guest info
                txtID.Text = reservation.GuestId;
                txtFName.Text = reservation.Guest.FirstName;
                txtLName.Text = reservation.Guest.LastName;
                txtEmail.Text = reservation.Guest.Email;
                txtPhone.Text = reservation.Guest.Phone;

                // Room info
                cmbRoomType.SelectedItem = reservation.Room.RoomType;
                cmbRoomNumber.SelectedValue = reservation.RoomId;

                // Dates
                dtpCheckIn.Value = reservation.CheckInDate;
                dtpCheckOut.Value = reservation.CheckOutDate;

                // Food service
                chkHasFoodService.Checked = reservation.HasFoodService;
                if (reservation.FoodService != null)
                {
                    chkBreakfast.Checked = reservation.FoodService.Breakfast;
                    chkLaunch.Checked = reservation.FoodService.Lunch;
                    chkDinner.Checked = reservation.FoodService.Dinner;
                }

                btnSave.Text = "Update Reservation"; // Change button text to update
            }
        }

        private void LoadRoomTypes()
        {
            /*
            var types = context.Rooms.Select(r => r.RoomType).Distinct().ToList();
            cmbRoomType.DataSource = types;
            */
            using (var db = new SqlConnection(connectionString))
            {
                var types = db.Query<string>("SELECT DISTINCT RoomType FROM Rooms").ToList();
                cmbRoomType.DataSource = types;
            }
        }

        private void ReservationForm_Load(object sender, EventArgs e)
        {
            LoadRoomTypes();
        }


        //this function save reservation 
        //steps:
        //get guest info and check if his data exists before yes==> continue reservation , no==>create guest + continue reservation
        //create reservation with room availability check



        // validate room availabilty 
        private void btnSave_Click(object sender, EventArgs e)
        {
            using (var context = new HotelContext())
            {
                Reservation reservation;

                if (editingReservationId.HasValue)
                {
                    // Update existing reservation
                    reservation = context.Reservations
                                         .Include(r => r.Guest)
                                         .Include(r => r.Room)
                                         .Include(r => r.FoodService)
                                         .FirstOrDefault(r => r.ReservationId == editingReservationId.Value);

                    if (reservation == null)
                    {
                        MessageBox.Show("Reservation not found!");
                        return;
                    }
                }
                else
                {
                    // Create new reservation
                    reservation = new Reservation();
                    context.Reservations.Add(reservation);
                }

                // Guest info
                var guest = context.Guests.FirstOrDefault(u => u.GuestId == txtID.Text.Trim());
                if (guest == null)
                {
                    guest = new Guest
                    {
                        GuestId = txtID.Text.Trim(),
                        FirstName = txtFName.Text,
                        LastName = txtLName.Text,
                        Email = txtEmail.Text,
                        Phone = txtPhone.Text
                    };
                    context.Guests.Add(guest);
                }
                else
                {
                    guest.FirstName = txtFName.Text;
                    guest.LastName = txtLName.Text;
                    guest.Email = txtEmail.Text;
                    guest.Phone = txtPhone.Text;
                }

                reservation.GuestId = guest.GuestId;
                reservation.HasFoodService = chkHasFoodService.Checked;
                int selectedRoomId = (int)cmbRoomNumber.SelectedValue;
                DateTime checkIn = dtpCheckIn.Value.Date;
                DateTime checkOut = dtpCheckOut.Value.Date;

                // check availability of rooms
                bool isRoomBooked = context.Reservations
                    .Any(r => r.RoomId == selectedRoomId
                           && r.ReservationId != (editingReservationId ?? 0) // ignore current if editing
                           && checkIn < r.CheckOutDate
                           && checkOut > r.CheckInDate);

                if (isRoomBooked)
                {
                    MessageBox.Show("This room is already booked for the selected dates!");
                    return;
                }


                if (chkHasFoodService.Checked)
                {
                    if (reservation.FoodService != null)
                    {
                        // Update existing
                        reservation.FoodService.Breakfast = chkBreakfast.Checked;
                        reservation.FoodService.Lunch = chkLaunch.Checked;
                        reservation.FoodService.Dinner = chkDinner.Checked;
                    }
                    else
                    {
                        // Create new only if none exists
                        reservation.FoodService = new FoodService
                        {
                            Breakfast = chkBreakfast.Checked,
                            Lunch = chkLaunch.Checked,
                            Dinner = chkDinner.Checked
                        };
                    }
                }
                else
                { 
                    // Remove food service if checkbox unchecked
                    if (reservation.FoodService != null)
                    {
                        context.FoodServices.Remove(reservation.FoodService);
                        reservation.FoodService = null;
                    }
                }

                context.SaveChanges();

                MessageBox.Show(editingReservationId.HasValue ? "Reservation updated!" : "Reservation saved!");
                this.Close();
            }
        }

        private void cmbRoomType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedType = cmbRoomType.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedType)) return;


            /*var rooms = context.Rooms.Where(r => r.RoomType == selectedType).ToList();

            cmbRoomNumber.DataSource = rooms;  
            cmbRoomNumber.DisplayMember = "RoomNumber";
            cmbRoomNumber.ValueMember = "RoomId";
            */

            using (var db = new SqlConnection(connectionString))
            {
                var rooms = db.Query<Room>(
                                 "SELECT * FROM Rooms WHERE RoomType = @Type",
                                 new { Type = selectedType }
                                 ).ToList();

                cmbRoomNumber.DataSource = rooms;
                cmbRoomNumber.DisplayMember = "RoomNumber";
                cmbRoomNumber.ValueMember = "RoomId";
            }
        }


    }
}
