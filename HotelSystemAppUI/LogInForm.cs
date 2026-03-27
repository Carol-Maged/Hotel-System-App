using HotelApp.Contexts;
using HotelApp.Entities;

namespace HotelSystemAppUI
{
    public partial class LogInForm : Form
    {
        public LogInForm()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = TxtBoxUserName.Text.Trim();
            string password = TxtBoxPassword.Text.Trim();

            //Check if user entered both fields
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Please enter a username.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxtBoxUserName.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter a password.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxtBoxPassword.Focus();
                return;
            }

            using var context = new HotelContext();
            var user = context.Users.FirstOrDefault(u => u.Username==username);

            if (user == null)
            {
                MessageBox.Show("Username not found.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                TxtBoxUserName.Clear();
                TxtBoxPassword.Clear();
                TxtBoxUserName.Focus();
                return;
            }

            if (user.PasswordHash != password)
            {
                MessageBox.Show("Incorrect password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                TxtBoxPassword.Clear();
                TxtBoxPassword.Focus();
                return;
            }

            // Login successful – check role
            if (user.Role == UserRole.ReservationAdmin)
            {
                ManagerForm resForm = new ManagerForm();
                resForm.Show();
            }

            else if (user.Role == UserRole.KitchenAdmin)
            {
                KitchenForm kitForm = new KitchenForm();
                kitForm.Show();
            }

            this.Hide();



        }


        }
}
