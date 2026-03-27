namespace HotelAppUI
{
    partial class ReservationForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tabReservation = new TabControl();
            tabDashboard = new TabPage();
            dgvReservations = new DataGridView();
            tabReserve = new TabPage();

            lblGuest = new Label();
            lblGuestId = new Label();
            txtGuestId = new TextBox();

            lblFirstName = new Label();
            txtFirstName = new TextBox();

            lblLastName = new Label();
            txtLastName = new TextBox();

            lblPhone = new Label();
            txtPhone = new TextBox();

            lblEmail = new Label();
            txtEmail = new TextBox();

            lblRoomType = new Label();
            cbRoomType = new ComboBox();

            lblRoom = new Label();
            cbRoom = new ComboBox();

            lblCheckIn = new Label();
            dtCheckIn = new DateTimePicker();

            lblCheckOut = new Label();
            dtCheckOut = new DateTimePicker();

            chkFoodService = new CheckBox();
            chkBreakfast = new CheckBox();
            chkLunch = new CheckBox();
            chkDinner = new CheckBox();

            btnReserve = new Button();

            tabReservation.SuspendLayout();
            tabDashboard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReservations).BeginInit();
            tabReserve.SuspendLayout();
            SuspendLayout();

            // ================= TAB CONTROL =================
            tabReservation.Controls.Add(tabDashboard);
            tabReservation.Controls.Add(tabReserve);
            tabReservation.Dock = DockStyle.Fill;
            tabReservation.Size = new Size(800, 450);

            // ================= DASHBOARD =================
            tabDashboard.Controls.Add(dgvReservations);
            tabDashboard.Text = "Dashboard";

            dgvReservations.Dock = DockStyle.Fill;

            // ================= RESERVE TAB =================
            tabReserve.Text = "Reserve";

            // ===== Guest Title =====
            lblGuest.Location = new Point(20, 10);
            lblGuest.Size = new Size(200, 23);
            lblGuest.Text = "Guest Information";

            // ===== National ID =====
            lblGuestId.Location = new Point(20, 40);
            lblGuestId.Size = new Size(100, 23);
            lblGuestId.Text = "National ID";

            txtGuestId.Location = new Point(120, 40);
            txtGuestId.Size = new Size(200, 27);

            // ===== First Name =====
            lblFirstName.Location = new Point(20, 80);
            lblFirstName.Text = "First Name";

            txtFirstName.Location = new Point(120, 80);
            txtFirstName.Size = new Size(150, 27);

            // ===== Last Name =====
            lblLastName.Location = new Point(350, 80);
            lblLastName.Text = "Last Name";

            txtLastName.Location = new Point(450, 80);
            txtLastName.Size = new Size(150, 27);

            // ===== Phone =====
            lblPhone.Location = new Point(20, 120);
            lblPhone.Text = "Phone";

            txtPhone.Location = new Point(120, 120);
            txtPhone.Size = new Size(150, 27);

            // ===== Email =====
            lblEmail.Location = new Point(350, 120);
            lblEmail.Text = "Email";

            txtEmail.Location = new Point(450, 120);
            txtEmail.Size = new Size(150, 27);

            // ===== Room Type =====
            lblRoomType.Location = new Point(20, 170);
            lblRoomType.Text = "Room Type";

            cbRoomType.Location = new Point(120, 170);
            cbRoomType.Size = new Size(150, 28);

            // ===== Room =====
            lblRoom.Location = new Point(350, 170);
            lblRoom.Text = "Room";

            cbRoom.Location = new Point(450, 170);
            cbRoom.Size = new Size(150, 28);

            // ===== Dates =====
            lblCheckIn.Location = new Point(20, 210);
            lblCheckIn.Text = "Check In";

            dtCheckIn.Location = new Point(120, 210);
            dtCheckIn.Size = new Size(200, 27);

            lblCheckOut.Location = new Point(350, 210);
            lblCheckOut.Text = "Check Out";

            dtCheckOut.Location = new Point(450, 210);
            dtCheckOut.Size = new Size(200, 27);

            // ===== Food =====
            chkFoodService.Location = new Point(20, 260);
            chkFoodService.Text = "Food Service";
            chkFoodService.CheckedChanged += chkFoodService_CheckedChanged;

            chkBreakfast.Location = new Point(120, 300);
            chkBreakfast.Text = "Breakfast";
            chkBreakfast.Visible = false;

            chkLunch.Location = new Point(250, 300);
            chkLunch.Text = "Lunch";
            chkLunch.Visible = false;

            chkDinner.Location = new Point(380, 300);
            chkDinner.Text = "Dinner";
            chkDinner.Visible = false;

            // ===== Button =====
            btnReserve.Location = new Point(320, 350);
            btnReserve.Size = new Size(120, 35);
            btnReserve.Text = "Reserve";
            btnReserve.Click += btnReserve_Click;

            // ===== ADD CONTROLS =====
            tabReserve.Controls.Add(lblGuest);
            tabReserve.Controls.Add(lblGuestId);
            tabReserve.Controls.Add(txtGuestId);

            tabReserve.Controls.Add(lblFirstName);
            tabReserve.Controls.Add(txtFirstName);

            tabReserve.Controls.Add(lblLastName);
            tabReserve.Controls.Add(txtLastName);

            tabReserve.Controls.Add(lblPhone);
            tabReserve.Controls.Add(txtPhone);

            tabReserve.Controls.Add(lblEmail);
            tabReserve.Controls.Add(txtEmail);

            tabReserve.Controls.Add(lblRoomType);
            tabReserve.Controls.Add(cbRoomType);

            tabReserve.Controls.Add(lblRoom);
            tabReserve.Controls.Add(cbRoom);

            tabReserve.Controls.Add(lblCheckIn);
            tabReserve.Controls.Add(dtCheckIn);

            tabReserve.Controls.Add(lblCheckOut);
            tabReserve.Controls.Add(dtCheckOut);

            tabReserve.Controls.Add(chkFoodService);
            tabReserve.Controls.Add(chkBreakfast);
            tabReserve.Controls.Add(chkLunch);
            tabReserve.Controls.Add(chkDinner);

            tabReserve.Controls.Add(btnReserve);

            // ===== FORM =====
            ClientSize = new Size(800, 450);
            Controls.Add(tabReservation);
            Text = "Reservation Form";

            tabReservation.ResumeLayout(false);
            tabDashboard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReservations).EndInit();
            tabReserve.ResumeLayout(false);
            tabReserve.PerformLayout();
            ResumeLayout(false);
        }

        private TabControl tabReservation;
        private TabPage tabDashboard;
        private TabPage tabReserve;
        private DataGridView dgvReservations;

        private Label lblGuest, lblGuestId, lblFirstName, lblLastName, lblEmail, lblPhone;
        private TextBox txtGuestId, txtFirstName, txtLastName, txtEmail, txtPhone;

        private Label lblRoomType, lblRoom;
        private ComboBox cbRoomType, cbRoom;

        private Label lblCheckIn, lblCheckOut;
        private DateTimePicker dtCheckIn, dtCheckOut;

        private CheckBox chkFoodService, chkBreakfast, chkLunch, chkDinner;

        private Button btnReserve;
    }
}