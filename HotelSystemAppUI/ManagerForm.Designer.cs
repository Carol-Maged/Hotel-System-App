using System.Windows.Forms;

namespace HotelSystemAppUI
{
    partial class ManagerForm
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
            components = new System.ComponentModel.Container();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges13 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges14 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges21 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges22 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges19 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges20 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges15 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges16 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges17 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges18 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            TopBar = new Guna.UI2.WinForms.Guna2Panel();
            TxtDashboard = new Guna.UI2.WinForms.Guna2TextBox();
            BtnMenu = new Guna.UI2.WinForms.Guna2Button();
            SideMenu = new Guna.UI2.WinForms.Guna2Panel();
            BtnGuests = new Guna.UI2.WinForms.Guna2Button();
            BtnRooms = new Guna.UI2.WinForms.Guna2Button();
            BtnReservations = new Guna.UI2.WinForms.Guna2Button();
            timerMenu = new System.Windows.Forms.Timer(components);
            panelReservations = new Guna.UI2.WinForms.Guna2Panel();
            ReservationDataGridView = new Guna.UI2.WinForms.Guna2DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colGuestName = new DataGridViewTextBoxColumn();
            colRoomNumber = new DataGridViewTextBoxColumn();
            colCheckIn = new DataGridViewTextBoxColumn();
            colCheckOut = new DataGridViewTextBoxColumn();
            colFoodService = new DataGridViewTextBoxColumn();
            colEdit = new DataGridViewImageColumn();
            colDelete = new DataGridViewImageColumn();
            headerPanel = new Guna.UI2.WinForms.Guna2Panel();
            BtnAddReservation = new Guna.UI2.WinForms.Guna2Button();
            TxtReservationTitle = new Guna.UI2.WinForms.Guna2TextBox();
            TopBar.SuspendLayout();
            SideMenu.SuspendLayout();
            panelReservations.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ReservationDataGridView).BeginInit();
            headerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // TopBar
            // 
            TopBar.BackColor = Color.MidnightBlue;
            TopBar.Controls.Add(TxtDashboard);
            TopBar.Controls.Add(BtnMenu);
            TopBar.CustomizableEdges = customizableEdges5;
            TopBar.Dock = DockStyle.Top;
            TopBar.Location = new Point(0, 0);
            TopBar.Name = "TopBar";
            TopBar.ShadowDecoration.CustomizableEdges = customizableEdges6;
            TopBar.Size = new Size(1143, 65);
            TopBar.TabIndex = 0;
            // 
            // TxtDashboard
            // 
            TxtDashboard.BackColor = Color.White;
            TxtDashboard.BorderColor = Color.Transparent;
            TxtDashboard.BorderThickness = 0;
            TxtDashboard.CustomizableEdges = customizableEdges1;
            TxtDashboard.DefaultText = "Dashboard";
            TxtDashboard.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            TxtDashboard.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            TxtDashboard.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            TxtDashboard.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            TxtDashboard.FillColor = Color.MidnightBlue;
            TxtDashboard.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            TxtDashboard.Font = new Font("Segoe UI", 16F);
            TxtDashboard.ForeColor = Color.White;
            TxtDashboard.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            TxtDashboard.Location = new Point(111, 0);
            TxtDashboard.Margin = new Padding(9, 11, 9, 11);
            TxtDashboard.Name = "TxtDashboard";
            TxtDashboard.PlaceholderText = "";
            TxtDashboard.SelectedText = "";
            TxtDashboard.ShadowDecoration.CustomizableEdges = customizableEdges2;
            TxtDashboard.Size = new Size(648, 68);
            TxtDashboard.TabIndex = 2;
            // 
            // BtnMenu
            // 
            BtnMenu.CustomizableEdges = customizableEdges3;
            BtnMenu.DisabledState.BorderColor = Color.DarkGray;
            BtnMenu.DisabledState.CustomBorderColor = Color.DarkGray;
            BtnMenu.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            BtnMenu.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            BtnMenu.FillColor = Color.Transparent;
            BtnMenu.Font = new Font("Segoe UI", 14F);
            BtnMenu.ForeColor = Color.White;
            BtnMenu.Location = new Point(12, 9);
            BtnMenu.Name = "BtnMenu";
            BtnMenu.ShadowDecoration.CustomizableEdges = customizableEdges4;
            BtnMenu.Size = new Size(62, 53);
            BtnMenu.TabIndex = 0;
            BtnMenu.Text = "☰";
            BtnMenu.Click += BtnMenu_Click;
            // 
            // SideMenu
            // 
            SideMenu.BackColor = Color.MidnightBlue;
            SideMenu.Controls.Add(BtnGuests);
            SideMenu.Controls.Add(BtnRooms);
            SideMenu.Controls.Add(BtnReservations);
            SideMenu.CustomizableEdges = customizableEdges13;
            SideMenu.Dock = DockStyle.Left;
            SideMenu.Location = new Point(0, 65);
            SideMenu.Name = "SideMenu";
            SideMenu.ShadowDecoration.CustomizableEdges = customizableEdges14;
            SideMenu.Size = new Size(263, 519);
            SideMenu.TabIndex = 1;
            // 
            // BtnGuests
            // 
            BtnGuests.BackColor = Color.MidnightBlue;
            BtnGuests.BorderColor = Color.Transparent;
            BtnGuests.CustomizableEdges = customizableEdges7;
            BtnGuests.DisabledState.BorderColor = Color.DarkGray;
            BtnGuests.DisabledState.CustomBorderColor = Color.DarkGray;
            BtnGuests.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            BtnGuests.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            BtnGuests.FillColor = Color.MidnightBlue;
            BtnGuests.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnGuests.ForeColor = Color.White;
            BtnGuests.Image = Properties.Resources.Guests_icon2;
            BtnGuests.ImageAlign = HorizontalAlignment.Left;
            BtnGuests.ImageSize = new Size(30, 30);
            BtnGuests.Location = new Point(19, 157);
            BtnGuests.Name = "BtnGuests";
            BtnGuests.PressedColor = Color.White;
            BtnGuests.ShadowDecoration.CustomizableEdges = customizableEdges8;
            BtnGuests.Size = new Size(241, 71);
            BtnGuests.TabIndex = 2;
            BtnGuests.Text = "Guests";
            BtnGuests.TextAlign = HorizontalAlignment.Left;
            // 
            // BtnRooms
            // 
            BtnRooms.BackColor = Color.MidnightBlue;
            BtnRooms.BorderColor = Color.Transparent;
            BtnRooms.CustomizableEdges = customizableEdges9;
            BtnRooms.DisabledState.BorderColor = Color.DarkGray;
            BtnRooms.DisabledState.CustomBorderColor = Color.DarkGray;
            BtnRooms.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            BtnRooms.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            BtnRooms.FillColor = Color.MidnightBlue;
            BtnRooms.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnRooms.ForeColor = Color.White;
            BtnRooms.Image = Properties.Resources.room_icon;
            BtnRooms.ImageAlign = HorizontalAlignment.Left;
            BtnRooms.ImageSize = new Size(30, 30);
            BtnRooms.Location = new Point(19, 80);
            BtnRooms.Name = "BtnRooms";
            BtnRooms.PressedColor = Color.White;
            BtnRooms.ShadowDecoration.CustomizableEdges = customizableEdges10;
            BtnRooms.Size = new Size(241, 71);
            BtnRooms.TabIndex = 1;
            BtnRooms.Text = "Rooms";
            BtnRooms.TextAlign = HorizontalAlignment.Left;
            // 
            // BtnReservations
            // 
            BtnReservations.BackColor = Color.MidnightBlue;
            BtnReservations.BorderColor = Color.Transparent;
            BtnReservations.CustomizableEdges = customizableEdges11;
            BtnReservations.DisabledState.BorderColor = Color.DarkGray;
            BtnReservations.DisabledState.CustomBorderColor = Color.DarkGray;
            BtnReservations.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            BtnReservations.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            BtnReservations.FillColor = Color.MidnightBlue;
            BtnReservations.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnReservations.ForeColor = Color.White;
            BtnReservations.Image = Properties.Resources.reservation_icon2;
            BtnReservations.ImageAlign = HorizontalAlignment.Left;
            BtnReservations.ImageSize = new Size(30, 30);
            BtnReservations.Location = new Point(19, 3);
            BtnReservations.Name = "BtnReservations";
            BtnReservations.PressedColor = Color.White;
            BtnReservations.ShadowDecoration.CustomizableEdges = customizableEdges12;
            BtnReservations.Size = new Size(241, 71);
            BtnReservations.TabIndex = 0;
            BtnReservations.Text = "Reservations";
            BtnReservations.Click += BtnReservations_Click;
            // 
            // timerMenu
            // 
            timerMenu.Interval = 10;
            timerMenu.Tick += timerMenu_Tick;
            // 
            // panelReservations
            // 
            panelReservations.BackColor = Color.Transparent;
            panelReservations.Controls.Add(ReservationDataGridView);
            panelReservations.Controls.Add(headerPanel);
            panelReservations.CustomizableEdges = customizableEdges21;
            panelReservations.Dock = DockStyle.Fill;
            panelReservations.ForeColor = Color.Transparent;
            panelReservations.Location = new Point(263, 65);
            panelReservations.Name = "panelReservations";
            panelReservations.ShadowDecoration.CustomizableEdges = customizableEdges22;
            panelReservations.Size = new Size(880, 519);
            panelReservations.TabIndex = 2;
            panelReservations.Visible = false;
            // 
            // ReservationDataGridView
            // 
            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;
            ReservationDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.MidnightBlue;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.LightSkyBlue;
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            ReservationDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            ReservationDataGridView.ColumnHeadersHeight = 40;
            ReservationDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            ReservationDataGridView.Columns.AddRange(new DataGridViewColumn[] { colId, colGuestName, colRoomNumber, colCheckIn, colCheckOut, colFoodService, colEdit, colDelete });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.LightBlue;
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            ReservationDataGridView.DefaultCellStyle = dataGridViewCellStyle3;
            ReservationDataGridView.Dock = DockStyle.Fill;
            ReservationDataGridView.GridColor = Color.LightGray;
            ReservationDataGridView.Location = new Point(0, 74);
            ReservationDataGridView.Name = "ReservationDataGridView";
            ReservationDataGridView.RowHeadersVisible = false;
            ReservationDataGridView.RowHeadersWidth = 51;
            ReservationDataGridView.RowTemplate.Height = 35;
            ReservationDataGridView.Size = new Size(880, 445);
            ReservationDataGridView.TabIndex = 1;
            ReservationDataGridView.ThemeStyle.AlternatingRowsStyle.BackColor = Color.WhiteSmoke;
            ReservationDataGridView.ThemeStyle.AlternatingRowsStyle.Font = null;
            ReservationDataGridView.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Black;
            ReservationDataGridView.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            ReservationDataGridView.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            ReservationDataGridView.ThemeStyle.BackColor = Color.White;
            ReservationDataGridView.ThemeStyle.GridColor = Color.LightGray;
            ReservationDataGridView.ThemeStyle.HeaderStyle.BackColor = Color.MidnightBlue;
            ReservationDataGridView.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            ReservationDataGridView.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ReservationDataGridView.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            ReservationDataGridView.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            ReservationDataGridView.ThemeStyle.HeaderStyle.Height = 40;
            ReservationDataGridView.ThemeStyle.ReadOnly = false;
            ReservationDataGridView.ThemeStyle.RowsStyle.BackColor = Color.White;
            ReservationDataGridView.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            ReservationDataGridView.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            ReservationDataGridView.ThemeStyle.RowsStyle.ForeColor = Color.Black;
            ReservationDataGridView.ThemeStyle.RowsStyle.Height = 35;
            ReservationDataGridView.ThemeStyle.RowsStyle.SelectionBackColor = Color.LightBlue;
            ReservationDataGridView.ThemeStyle.RowsStyle.SelectionForeColor = Color.Black;
            ReservationDataGridView.CellContentClick += ReservationDataGridView_CellContentClick;
            // 
            // colId
            // 
            colId.HeaderText = "Id";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            // 
            // colGuestName
            // 
            colGuestName.HeaderText = "Guest";
            colGuestName.MinimumWidth = 6;
            colGuestName.Name = "colGuestName";
            // 
            // colRoomNumber
            // 
            colRoomNumber.HeaderText = "Room";
            colRoomNumber.MinimumWidth = 6;
            colRoomNumber.Name = "colRoomNumber";
            // 
            // colCheckIn
            // 
            colCheckIn.HeaderText = "Check In";
            colCheckIn.MinimumWidth = 6;
            colCheckIn.Name = "colCheckIn";
            // 
            // colCheckOut
            // 
            colCheckOut.HeaderText = "Check Out";
            colCheckOut.MinimumWidth = 6;
            colCheckOut.Name = "colCheckOut";
            // 
            // colFoodService
            // 
            colFoodService.HeaderText = "Food Service";
            colFoodService.MinimumWidth = 6;
            colFoodService.Name = "colFoodService";
            // 
            // colEdit
            // 
            colEdit.HeaderText = "";
            colEdit.Image = Properties.Resources.edit_icon;
            colEdit.ImageLayout = DataGridViewImageCellLayout.Zoom;
            colEdit.MinimumWidth = 6;
            colEdit.Name = "colEdit";
            // 
            // colDelete
            // 
            colDelete.HeaderText = "";
            colDelete.Image = Properties.Resources.delete_icon;
            colDelete.ImageLayout = DataGridViewImageCellLayout.Zoom;
            colDelete.MinimumWidth = 6;
            colDelete.Name = "colDelete";
            // 
            // headerPanel
            // 
            headerPanel.Controls.Add(BtnAddReservation);
            headerPanel.Controls.Add(TxtReservationTitle);
            headerPanel.CustomizableEdges = customizableEdges19;
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.ShadowDecoration.CustomizableEdges = customizableEdges20;
            headerPanel.Size = new Size(880, 74);
            headerPanel.TabIndex = 0;
            // 
            // BtnAddReservation
            // 
            BtnAddReservation.CustomizableEdges = customizableEdges15;
            BtnAddReservation.DisabledState.BorderColor = Color.DarkGray;
            BtnAddReservation.DisabledState.CustomBorderColor = Color.DarkGray;
            BtnAddReservation.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            BtnAddReservation.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            BtnAddReservation.FillColor = Color.MidnightBlue;
            BtnAddReservation.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnAddReservation.ForeColor = Color.White;
            BtnAddReservation.Location = new Point(655, 21);
            BtnAddReservation.Name = "BtnAddReservation";
            BtnAddReservation.ShadowDecoration.CustomizableEdges = customizableEdges16;
            BtnAddReservation.Size = new Size(213, 47);
            BtnAddReservation.TabIndex = 1;
            BtnAddReservation.Text = "+ Add Reservation";
            BtnAddReservation.Click += BtnAddReservation_Click;
            // 
            // TxtReservationTitle
            // 
            TxtReservationTitle.BackColor = Color.White;
            TxtReservationTitle.BorderColor = Color.Transparent;
            TxtReservationTitle.BorderThickness = 0;
            TxtReservationTitle.CustomizableEdges = customizableEdges17;
            TxtReservationTitle.DefaultText = "Reservations";
            TxtReservationTitle.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            TxtReservationTitle.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            TxtReservationTitle.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            TxtReservationTitle.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            TxtReservationTitle.FillColor = Color.WhiteSmoke;
            TxtReservationTitle.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            TxtReservationTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TxtReservationTitle.ForeColor = Color.Black;
            TxtReservationTitle.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            TxtReservationTitle.Location = new Point(0, 0);
            TxtReservationTitle.Margin = new Padding(6, 7, 6, 7);
            TxtReservationTitle.Name = "TxtReservationTitle";
            TxtReservationTitle.PlaceholderText = "";
            TxtReservationTitle.SelectedText = "";
            TxtReservationTitle.ShadowDecoration.CustomizableEdges = customizableEdges18;
            TxtReservationTitle.Size = new Size(299, 74);
            TxtReservationTitle.TabIndex = 0;
            // 
            // ManagerForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 584);
            Controls.Add(panelReservations);
            Controls.Add(SideMenu);
            Controls.Add(TopBar);
            Name = "ManagerForm";
            Text = "ReservationForm";
            TopBar.ResumeLayout(false);
            SideMenu.ResumeLayout(false);
            panelReservations.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)ReservationDataGridView).EndInit();
            headerPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel TopBar;
        private Guna.UI2.WinForms.Guna2Button BtnMenu;
        private Guna.UI2.WinForms.Guna2TextBox TxtDashboard;
        private Guna.UI2.WinForms.Guna2Panel SideMenu;
        private Guna.UI2.WinForms.Guna2Button BtnReservations;
        private Guna.UI2.WinForms.Guna2Button BtnRooms;
        private Guna.UI2.WinForms.Guna2Button BtnGuests;
        private System.Windows.Forms.Timer timerMenu;
        private Guna.UI2.WinForms.Guna2Panel panelReservations;
        private Guna.UI2.WinForms.Guna2Panel headerPanel;
        private Guna.UI2.WinForms.Guna2TextBox TxtReservationTitle;
        private Guna.UI2.WinForms.Guna2Button BtnAddReservation;
        private Guna.UI2.WinForms.Guna2DataGridView ReservationDataGridView;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colGuestName;
        private DataGridViewTextBoxColumn colRoomNumber;
        private DataGridViewTextBoxColumn colCheckIn;
        private DataGridViewTextBoxColumn colCheckOut;
        private DataGridViewTextBoxColumn colFoodService;
        private DataGridViewImageColumn colEdit;
        private DataGridViewImageColumn colDelete;
    }
}