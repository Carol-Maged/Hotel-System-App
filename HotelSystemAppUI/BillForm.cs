using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace HotelSystemAppUI
{
    public partial class BillForm : Form
    {
        public BillForm(decimal roomCost, decimal foodCost, decimal totalCost)
        {
            InitializeComponent();

            // Set values to labels
            lblRoomCost.Text = $"Room Cost: {roomCost} EGP";
            lblFoodService.Text = $"Food Service Cost: {foodCost} EGP";
            lblTotalCost.Text = $"Total Cost: {totalCost} EGP";
        }
    }
}
