using HotelApp.Contexts;
using HotelApp.Entities;

namespace HotelAppUI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            //Get username and password from text boxes
            string username = txtUserName.Text.Trim();
            string password = txtPassword.Text.Trim();

            //Check if user entered both fields
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Please enter a username.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUserName.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter a password.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            //Check credentials against the database
            using var context = new HotelContext();
            var user = context.Users.FirstOrDefault(u => u.Username == username);

            if (user == null)
            {
                MessageBox.Show("Username not found.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUserName.Clear();
                txtPassword.Clear();
                txtUserName.Focus();
                return;
            }

            if (user.PasswordHash != password)
            {
                MessageBox.Show("Incorrect password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            // Login successful – check role
            if (user.Role == UserRole.ReservationAdmin)
            {
                ReservationForm resForm = new ReservationForm();
                resForm.Show();
            }
            
            else if (user.Role == UserRole.KitchenAdmin)
            {
                KitchenForm kitForm = new KitchenForm();
                kitForm.Show();
            }

            this.Hide(); // hide login form after successful login
        }
    }
}
