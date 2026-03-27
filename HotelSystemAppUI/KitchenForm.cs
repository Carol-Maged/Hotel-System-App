using HotelApp.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HotelSystemAppUI
{
    public partial class KitchenForm : Form
    {
        bool isMenuExpanded = false;
        public KitchenForm()
        {
            InitializeComponent();
            // Start collapsed (but visible) instead of hiding 
            SideMenu.Width = 0;
            FoodDataGridView.Visible = false;
            ServeMealPanel.Visible = false;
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

                if (SideMenu.Width >= 200)
                {
                    isMenuExpanded = true;
                    timerMenu.Stop();
                }
            }
        }

        private void btnFoodServices_Click(object sender, EventArgs e)
        {
            FoodDataGridView.Visible = true;
            using (var context = new HotelContext())
            {
                var foodServices = context.FoodServices
                    .Include(f => f.Reservation)
                        .ThenInclude(r => r.Guest)
                    .Include(f => f.Reservation)
                        .ThenInclude(r => r.Room)
                    .Select(f => new
                    {
                        Id = f.FoodServiceId,
                        GuestName = f.Reservation.Guest.FirstName + " " + f.Reservation.Guest.LastName,
                        RoomNumber = f.Reservation.Room.RoomNumber,
                        Breakfast = f.Breakfast,
                        Launch = f.Lunch,
                        Dinner = f.Dinner
                    })
                    .ToList();

                FoodDataGridView.DataSource = foodServices;
            }
        }

        private void LoadFilteredMeals()
        {
            using (var context = new HotelContext())
            {
                string selectedMeal = cmbMealFilter.SelectedItem?.ToString();

                if (string.IsNullOrEmpty(selectedMeal))
                    return;

                var query = context.FoodServices
                    .Include(f => f.Reservation)
                        .ThenInclude(r => r.Guest)
                    .Include(f => f.Reservation)
                        .ThenInclude(r => r.Room)
                    .AsQueryable();

                if (selectedMeal == "Breakfast")
                    query = query.Where(f => f.Breakfast);

                else if (selectedMeal == "Lunch")
                    query = query.Where(f => f.Lunch);

                else if (selectedMeal == "Dinner")
                    query = query.Where(f => f.Dinner);

                var result = query.Select(f => new
                {
                    Id = f.FoodServiceId,
                    GuestName = f.Reservation.Guest.FirstName + " " + f.Reservation.Guest.LastName,
                    RoomNumber = f.Reservation.Room.RoomNumber,
                    Meal = selectedMeal
                }).ToList();

                FoodDataGridView.DataSource = null; // refresh 
                FoodDataGridView.DataSource = result;
            }
        }

        private void btnServeMeals_Click(object sender, EventArgs e)
        {
            FoodDataGridView.Visible = true;
            ServeMealPanel.Visible = true;

            LoadFilteredMeals(); 
        }

        private void cmbMealFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadFilteredMeals(); // auto reload instantly
        }

    }
}
