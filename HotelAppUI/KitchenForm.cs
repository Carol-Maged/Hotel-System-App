using HotelApp.Contexts;
using HotelApp.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows.Forms;

namespace HotelAppUI
{
    public partial class KitchenForm : Form
    {
        public KitchenForm()
        {
            InitializeComponent();
            LoadFoodReservations(); // Initial load
        }

        // ===================== METHODS =====================
        private void LoadFoodReservations()
        {
            using var context = new HotelContext();

            var data = context.Reservations
                .Include(r => r.Guest)
                .Include(r => r.Room)
                .Include(r => r.FoodService)
                .Where(r => r.HasFoodService)
                .Select(r => new
                {
                    GuestName = r.Guest.FirstName + " " + r.Guest.LastName,
                    r.Room.RoomNumber,
                    r.FoodService.Breakfast,
                    r.FoodService.Lunch,
                    r.FoodService.Dinner
                })
                .ToList();

            dgvFoodService.DataSource = data;

            dgvFoodService.Columns["GuestName"].HeaderText = "Guest Name";
            dgvFoodService.Columns["RoomNumber"].HeaderText = "Room Number";
            dgvFoodService.Columns["Breakfast"].HeaderText = "Breakfast";
            dgvFoodService.Columns["Lunch"].HeaderText = "Lunch";
            dgvFoodService.Columns["Dinner"].HeaderText = "Dinner";
        }

        private void ServeMeal(string meal)
        {
            using var context = new HotelContext();

            var data = context.Reservations
                .Include(r => r.Guest)
                .Include(r => r.Room)
                .Include(r => r.FoodService)
                .Where(r => r.HasFoodService)
                .Select(r => new
                {
                    GuestName = r.Guest.FirstName + " " + r.Guest.LastName,
                    r.Room.RoomNumber,
                    Breakfast = r.FoodService.Breakfast,
                    Lunch = r.FoodService.Lunch,
                    Dinner = r.FoodService.Dinner
                })
                .ToList();

            var filtered = meal switch
            {
                "Breakfast" => data.Where(d => d.Breakfast).Select(d => new { d.GuestName, d.RoomNumber }).ToList(),
                "Lunch" => data.Where(d => d.Lunch).Select(d => new { d.GuestName, d.RoomNumber }).ToList(),
                "Dinner" => data.Where(d => d.Dinner).Select(d => new { d.GuestName, d.RoomNumber }).ToList(),
                _ => data.Select(d => new { d.GuestName, d.RoomNumber }).ToList()
            };

            dgvFoodService.DataSource = filtered;

            dgvFoodService.Columns["GuestName"].HeaderText = "Guest Name";
            dgvFoodService.Columns["RoomNumber"].HeaderText = "Room Number";
        }

        // ===================== MENU EVENTS =====================
        private void menuLoad_Click(object sender, EventArgs e)
        {
            LoadFoodReservations();
        }

        private void menuServe_Click(object sender, EventArgs e)
        {
            string meal = comboMeals.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(meal))
                ServeMeal(meal);
            else
                MessageBox.Show("Please select a meal from the combo box.");
        }

        private void menuSave_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Save functionality can be implemented here.");
        }
    }
}