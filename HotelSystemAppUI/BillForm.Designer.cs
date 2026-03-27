namespace HotelSystemAppUI
{
    partial class BillForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            BillHeaderPanel = new Guna.UI2.WinForms.Guna2Panel();
            guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblRoomCost = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblFoodService = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblTotalCost = new Guna.UI2.WinForms.Guna2HtmlLabel();
            BillHeaderPanel.SuspendLayout();
            SuspendLayout();
            // 
            // BillHeaderPanel
            // 
            BillHeaderPanel.BackColor = Color.MidnightBlue;
            BillHeaderPanel.Controls.Add(guna2HtmlLabel1);
            BillHeaderPanel.CustomizableEdges = customizableEdges1;
            BillHeaderPanel.Dock = DockStyle.Top;
            BillHeaderPanel.ForeColor = Color.White;
            BillHeaderPanel.Location = new Point(0, 0);
            BillHeaderPanel.Name = "BillHeaderPanel";
            BillHeaderPanel.ShadowDecoration.CustomizableEdges = customizableEdges2;
            BillHeaderPanel.Size = new Size(389, 60);
            BillHeaderPanel.TabIndex = 0;
            // 
            // guna2HtmlLabel1
            // 
            guna2HtmlLabel1.BackColor = Color.Transparent;
            guna2HtmlLabel1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            guna2HtmlLabel1.Location = new Point(12, 12);
            guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            guna2HtmlLabel1.Size = new Size(111, 39);
            guna2HtmlLabel1.TabIndex = 0;
            guna2HtmlLabel1.Text = "Your Bill ";
            // 
            // lblRoomCost
            // 
            lblRoomCost.BackColor = Color.Transparent;
            lblRoomCost.Font = new Font("Segoe UI", 10F);
            lblRoomCost.Location = new Point(15, 84);
            lblRoomCost.Name = "lblRoomCost";
            lblRoomCost.Size = new Size(87, 25);
            lblRoomCost.TabIndex = 1;
            lblRoomCost.Text = "Room Cost";
            // 
            // lblFoodService
            // 
            lblFoodService.BackColor = Color.Transparent;
            lblFoodService.Font = new Font("Segoe UI", 10F);
            lblFoodService.Location = new Point(15, 168);
            lblFoodService.Name = "lblFoodService";
            lblFoodService.Size = new Size(138, 25);
            lblFoodService.TabIndex = 2;
            lblFoodService.Text = "Food Service Cost";
            // 
            // lblTotalCost
            // 
            lblTotalCost.BackColor = Color.Transparent;
            lblTotalCost.Font = new Font("Segoe UI", 10F);
            lblTotalCost.Location = new Point(15, 253);
            lblTotalCost.Name = "lblTotalCost";
            lblTotalCost.Size = new Size(80, 25);
            lblTotalCost.TabIndex = 3;
            lblTotalCost.Text = "Total Cost";
            // 
            // BillForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(389, 319);
            Controls.Add(lblTotalCost);
            Controls.Add(lblFoodService);
            Controls.Add(lblRoomCost);
            Controls.Add(BillHeaderPanel);
            ForeColor = SystemColors.ControlText;
            Name = "BillForm";
            Text = "Bill Form";
            BillHeaderPanel.ResumeLayout(false);
            BillHeaderPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel BillHeaderPanel;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblRoomCost;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblFoodService;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTotalCost;
        private Guna.UI2.WinForms.Guna2TextBox guna2TextBox1;
    }
}