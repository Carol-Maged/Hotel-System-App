using HotelApp.Contexts;
using HotelApp.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows.Forms;

namespace HotelAppUI
{
    public partial class ReservationForm : Form
    {
        public ReservationForm()
        {
            InitializeComponent();

            tabReservation.SelectedIndexChanged += tabReservation_SelectedIndexChanged;

            cbRoomType.SelectedIndexChanged += cbRoomType_SelectedIndexChanged; 

            txtGuestId.Leave += txtGuestId_Leave; //autofill for more than one reservation 

            HideMealControls();
        }

        // ===================== DASHBOARD =====================
        private void LoadReservations()
        {
            using var context = new HotelContext();

            var data = context.Reservations
                .Include(r => r.Guest)
                .Include(r => r.Room)
                .Select(r => new
                {
                    r.ReservationId,
                    GuestName = r.Guest!.FirstName + " " + r.Guest!.LastName,
                    GuestId = r.Guest!.GuestId,
                    RoomNumber = r.Room!.RoomNumber,
                    r.CheckInDate,
                    r.CheckOutDate,
                    r.HasFoodService
                })
                .ToList();

            dgvReservations.DataSource = data;
        }

        // ===================== LOAD ROOM TYPES =====================
        private void LoadRoomTypes()
        {
            using var context = new HotelContext();

            var types = context.Rooms
                .Select(r => r.RoomType)
                .Distinct()
                .ToList();

            cbRoomType.DataSource = types;
        }

        // ===================== LOAD ROOMS =====================
        private void LoadAvailableRooms()
        {
            using var context = new HotelContext();

            string selectedType = cbRoomType.SelectedItem?.ToString();
            /*
            var rooms = context.Rooms
                .Where(r => r.IsAvailable && r.RoomType == selectedType)
                .ToList();

            cbRoom.DataSource = rooms;
            cbRoom.DisplayMember = "RoomNumber";
            cbRoom.ValueMember = "RoomId";
            */
        }

        // ===================== TAB SWITCH =====================
        private void tabReservation_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (tabReservation.SelectedTab == tabDashboard)
            {
                LoadReservations();
            }
            else if (tabReservation.SelectedTab == tabReserve)
            {
                LoadRoomTypes();
                LoadAvailableRooms();
            }
        }

        // ===================== ROOM TYPE CHANGE =====================
        private void cbRoomType_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAvailableRooms();
        }

        // ===================== FOOD =====================
        private void chkFoodService_CheckedChanged(object sender, EventArgs e)
        {
            bool show = chkFoodService.Checked;

            chkBreakfast.Visible = show;
            chkLunch.Visible = show;
            chkDinner.Visible = show;
        }

        private void HideMealControls()
        {
            chkBreakfast.Visible = false;
            chkLunch.Visible = false;
            chkDinner.Visible = false;
        }

        // ===================== AUTO-FILL GUEST =====================
        private void txtGuestId_Leave(object sender, EventArgs e)
        {
            using var context = new HotelContext();

            var guest = context.Guests.Find(txtGuestId.Text);

            if (guest != null)
            {
                txtFirstName.Text = guest.FirstName;
                txtLastName.Text = guest.LastName;
                txtEmail.Text = guest.Email;
                txtPhone.Text = guest.Phone;
            }
        }

        // ===================== RESERVE =====================
        private void btnReserve_Click(object sender, EventArgs e)
        {
            using var context = new HotelContext();

            // Validate National ID
            if (string.IsNullOrWhiteSpace(txtGuestId.Text))
            {
                MessageBox.Show("Enter National ID!");
                return;
            }

            // Validate Guest Info
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Enter guest data!");
                return;
            }

            // Validate Dates
            if (dtCheckOut.Value <= dtCheckIn.Value)
            {
                MessageBox.Show("Invalid dates!");
                return;
            }

            int roomId = (int)cbRoom.SelectedValue;

            /*
            var room = context.Rooms.Find(roomId);
            if (room == null || !room.IsAvailable)
            {
                MessageBox.Show("Room not available!");
                return;
            }
            */

            string guestId = txtGuestId.Text;

            // Check if guest exists
            var guest = context.Guests.Find(guestId);

            if (guest == null)
            {
                // Create new guest
                guest = new Guest
                {
                    GuestId = guestId, // National ID as PK
                    FirstName = txtFirstName.Text,
                    LastName = txtLastName.Text,
                    Email = txtEmail.Text,
                    Phone = txtPhone.Text
                };

                context.Guests.Add(guest);
            }
            else
            {
                // Optional update
                guest.FirstName = txtFirstName.Text;
                guest.LastName = txtLastName.Text;
                guest.Email = txtEmail.Text;
                guest.Phone = txtPhone.Text;
            }

            // Create Reservation
            var reservation = new Reservation
            {
                GuestId = guestId,
                RoomId = roomId,
                CheckInDate = dtCheckIn.Value,
                CheckOutDate = dtCheckOut.Value,
                HasFoodService = chkFoodService.Checked
            };

            // Food Service
            if (chkFoodService.Checked)
            {
                reservation.FoodService = new FoodService
                {
                    Breakfast = chkBreakfast.Checked,
                    Lunch = chkLunch.Checked,
                    Dinner = chkDinner.Checked
                };
            }

            context.Reservations.Add(reservation);

            // Update room availability
            //room.IsAvailable = false;

            context.SaveChanges();

            MessageBox.Show("Reservation successful!");

            LoadAvailableRooms();
            ClearForm();
        }

        // ===================== CLEAR =====================
        private void ClearForm()
        {
            txtGuestId.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();

            chkFoodService.Checked = false;
            chkBreakfast.Checked = false;
            chkLunch.Checked = false;
            chkDinner.Checked = false;
        }
    }
}