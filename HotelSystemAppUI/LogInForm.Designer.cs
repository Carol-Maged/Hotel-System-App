namespace HotelSystemAppUI
{
    partial class LogInForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LogInForm));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            CustmGradPanelLogin = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            BtnLogin = new Guna.UI2.WinForms.Guna2Button();
            TxtBoxPassword = new Guna.UI2.WinForms.Guna2TextBox();
            TxtBoxUserName = new Guna.UI2.WinForms.Guna2TextBox();
            CirclePictureBoxLogin = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            CustmGradPanelLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)CirclePictureBoxLogin).BeginInit();
            SuspendLayout();
            // 
            // CustmGradPanelLogin
            // 
            CustmGradPanelLogin.BackColor = Color.MidnightBlue;
            CustmGradPanelLogin.BackgroundImageLayout = ImageLayout.Center;
            CustmGradPanelLogin.Controls.Add(BtnLogin);
            CustmGradPanelLogin.Controls.Add(TxtBoxPassword);
            CustmGradPanelLogin.Controls.Add(TxtBoxUserName);
            CustmGradPanelLogin.Controls.Add(CirclePictureBoxLogin);
            CustmGradPanelLogin.CustomizableEdges = customizableEdges8;
            CustmGradPanelLogin.Dock = DockStyle.Fill;
            CustmGradPanelLogin.FillColor = Color.MidnightBlue;
            CustmGradPanelLogin.FillColor2 = Color.Lavender;
            CustmGradPanelLogin.FillColor3 = Color.MidnightBlue;
            CustmGradPanelLogin.FillColor4 = Color.MidnightBlue;
            CustmGradPanelLogin.ForeColor = SystemColors.ActiveBorder;
            CustmGradPanelLogin.Location = new Point(0, 0);
            CustmGradPanelLogin.Margin = new Padding(2);
            CustmGradPanelLogin.Name = "CustmGradPanelLogin";
            CustmGradPanelLogin.ShadowDecoration.CustomizableEdges = customizableEdges9;
            CustmGradPanelLogin.Size = new Size(445, 487);
            CustmGradPanelLogin.TabIndex = 0;
            // 
            // BtnLogin
            // 
            BtnLogin.CustomizableEdges = customizableEdges1;
            BtnLogin.DisabledState.BorderColor = Color.DarkGray;
            BtnLogin.DisabledState.CustomBorderColor = Color.DarkGray;
            BtnLogin.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            BtnLogin.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            BtnLogin.FillColor = Color.MidnightBlue;
            BtnLogin.Font = new Font("Segoe UI", 9F);
            BtnLogin.ForeColor = Color.White;
            BtnLogin.Location = new Point(154, 406);
            BtnLogin.Name = "BtnLogin";
            BtnLogin.ShadowDecoration.CustomizableEdges = customizableEdges2;
            BtnLogin.Size = new Size(122, 46);
            BtnLogin.TabIndex = 3;
            BtnLogin.Text = "Log in";
            BtnLogin.Click += BtnLogin_Click;
            // 
            // TxtBoxPassword
            // 
            TxtBoxPassword.CustomizableEdges = customizableEdges3;
            TxtBoxPassword.DefaultText = "";
            TxtBoxPassword.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            TxtBoxPassword.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            TxtBoxPassword.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            TxtBoxPassword.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            TxtBoxPassword.FillColor = Color.FromArgb(192, 192, 255);
            TxtBoxPassword.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            TxtBoxPassword.Font = new Font("Segoe UI", 9F);
            TxtBoxPassword.ForeColor = Color.Gray;
            TxtBoxPassword.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            TxtBoxPassword.Location = new Point(86, 333);
            TxtBoxPassword.Margin = new Padding(3, 4, 3, 4);
            TxtBoxPassword.Name = "TxtBoxPassword";
            TxtBoxPassword.PlaceholderForeColor = Color.Gray;
            TxtBoxPassword.PlaceholderText = "Password";
            TxtBoxPassword.SelectedText = "";
            TxtBoxPassword.ShadowDecoration.CustomizableEdges = customizableEdges4;
            TxtBoxPassword.Size = new Size(271, 46);
            TxtBoxPassword.Style = Guna.UI2.WinForms.Enums.TextBoxStyle.Material;
            TxtBoxPassword.TabIndex = 2;
            // 
            // TxtBoxUserName
            // 
            TxtBoxUserName.CustomizableEdges = customizableEdges5;
            TxtBoxUserName.DefaultText = "";
            TxtBoxUserName.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            TxtBoxUserName.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            TxtBoxUserName.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            TxtBoxUserName.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            TxtBoxUserName.FillColor = Color.FromArgb(192, 192, 255);
            TxtBoxUserName.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            TxtBoxUserName.Font = new Font("Segoe UI", 9F);
            TxtBoxUserName.ForeColor = Color.Gray;
            TxtBoxUserName.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            TxtBoxUserName.Location = new Point(86, 261);
            TxtBoxUserName.Margin = new Padding(3, 4, 3, 4);
            TxtBoxUserName.Name = "TxtBoxUserName";
            TxtBoxUserName.PlaceholderForeColor = Color.Gray;
            TxtBoxUserName.PlaceholderText = "User Name";
            TxtBoxUserName.SelectedText = "";
            TxtBoxUserName.ShadowDecoration.CustomizableEdges = customizableEdges6;
            TxtBoxUserName.Size = new Size(271, 46);
            TxtBoxUserName.TabIndex = 1;
            // 
            // CirclePictureBoxLogin
            // 
            CirclePictureBoxLogin.BackColor = Color.Transparent;
            CirclePictureBoxLogin.BackgroundImageLayout = ImageLayout.Stretch;
            CirclePictureBoxLogin.Cursor = Cursors.No;
            CirclePictureBoxLogin.FillColor = Color.Transparent;
            CirclePictureBoxLogin.Image = (Image)resources.GetObject("CirclePictureBoxLogin.Image");
            CirclePictureBoxLogin.ImageRotate = 0F;
            CirclePictureBoxLogin.InitialImage = (Image)resources.GetObject("CirclePictureBoxLogin.InitialImage");
            CirclePictureBoxLogin.Location = new Point(96, 52);
            CirclePictureBoxLogin.Name = "CirclePictureBoxLogin";
            CirclePictureBoxLogin.ShadowDecoration.CustomizableEdges = customizableEdges7;
            CirclePictureBoxLogin.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            CirclePictureBoxLogin.Size = new Size(237, 154);
            CirclePictureBoxLogin.TabIndex = 0;
            CirclePictureBoxLogin.TabStop = false;
            // 
            // LogInForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(445, 487);
            Controls.Add(CustmGradPanelLogin);
            Name = "LogInForm";
            Text = "Form1";
            CustmGradPanelLogin.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)CirclePictureBoxLogin).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2CustomGradientPanel CustmGradPanelLogin;
        private Guna.UI2.WinForms.Guna2CirclePictureBox CirclePictureBoxLogin;
        private Guna.UI2.WinForms.Guna2TextBox TxtBoxUserName;
        private Guna.UI2.WinForms.Guna2TextBox TxtBoxPassword;
        private Guna.UI2.WinForms.Guna2Button BtnLogin;
    }
}
