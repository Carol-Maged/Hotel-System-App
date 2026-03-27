using HotelApp.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace HotelSystemAppUI
{

    public partial class ManagerForm : Form
    {
        bool isMenuExpanded = false;

        public ManagerForm()
        {
            InitializeComponent();

            // Start collapsed (but visible) instead of hiding 
            SideMenu.Width = 0;
        }

        private void BtnMenu_Click(object sender, EventArgs e)
        {
            timerMenu.Start();
        }


        //This function creates a sliding animation using a Timer
        private void timerMenu_Tick(object sender, EventArgs e)
        {
            if (isMenuExpanded)
            {
                // Collapse
                SideMenu.Width -= 20;

                if (SideMenu.Width <= 0)
                {
                    isMenuExpanded = false;
                    timerMenu.Stop();
                }
            }
            else
            {
                // Expand
                SideMenu.Width += 20;

                if (SideMenu.Width >= 250)
                {
                    isMenuExpanded = true;
                    timerMenu.Stop();
                }
            }
        }

        private void BtnReservations_Click(object sender, EventArgs e)
        {
            panelReservations.Visible = true;

            LoadReservations();
        }

        private void LoadReservations()
        {

            using var context = new HotelContext();


            var data = context.Reservations
                .Include(r => r.Guest)
                .Include(r => r.Room)
                .Select(r => new
                {
                    Id = r.ReservationId,
                    GuestName = r.Guest.FirstName + " " + r.Guest.LastName, // without include this line fail
                    RoomNumber = r.Room.RoomNumber,
                    CheckIn = r.CheckInDate,
                    CheckOut = r.CheckOutDate,
                    FoodService = r.HasFoodService
                })
                .ToList();

            ReservationDataGridView.AutoGenerateColumns = false;

            // Map designer columns to data properties
            ReservationDataGridView.Columns["colId"].DataPropertyName = "Id";
            ReservationDataGridView.Columns["colGuestName"].DataPropertyName = "GuestName";
            ReservationDataGridView.Columns["colRoomNumber"].DataPropertyName = "RoomNumber";
            ReservationDataGridView.Columns["colCheckIn"].DataPropertyName = "CheckIn";
            ReservationDataGridView.Columns["colCheckOut"].DataPropertyName = "CheckOut";
            ReservationDataGridView.Columns["colFoodService"].DataPropertyName = "FoodService";

            ReservationDataGridView.DataSource = data;
        }

        private void ReservationDataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void BtnAddReservation_Click(object sender, EventArgs e)
        {
            ReservationForm res = new ReservationForm();
            res.Show();
        }

        private void ReservationDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string columnName = ReservationDataGridView.Columns[e.ColumnIndex].Name;

            if (columnName == "colEdit")
            {
                int id = (int)ReservationDataGridView.Rows[e.RowIndex].Cells["colId"].Value;
                var resForm = new ReservationForm(id); 
                resForm.ShowDialog();
                LoadReservations(); // refresh 
            }
            else if (columnName == "colDelete")
            {
                int id = (int)ReservationDataGridView.Rows[e.RowIndex].Cells["colId"].Value;

                var confirm = MessageBox.Show("Are you sure?", "Delete", MessageBoxButtons.YesNo);

                if (confirm == DialogResult.Yes)
                {
                    using (var context = new HotelContext())
                    {
                        var reservation = context.Reservations.Find(id);

                        if (reservation != null)
                        {
                            context.Reservations.Remove(reservation);
                            context.SaveChanges();

                            MessageBox.Show("Reservation deleted successfully!");
                        }
                    }

                    LoadReservations();
                }
            }
        }

    }
}
