using System.Windows.Forms;

namespace HotelAppUI
{
    partial class KitchenForm
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvFoodService;
        private Label lblTitle;
        private MenuStrip menuStrip;
        private ToolStripMenuItem manageMenu;
        private ToolStripMenuItem menuLoad;
        private ToolStripMenuItem menuSave;
        private ToolStripMenuItem menuServe;
        private ComboBox comboMeals;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip = new MenuStrip();
            this.manageMenu = new ToolStripMenuItem();
            this.menuLoad = new ToolStripMenuItem();
            this.menuSave = new ToolStripMenuItem();
            this.menuServe = new ToolStripMenuItem();
            this.comboMeals = new ComboBox();
            this.dgvFoodService = new DataGridView();
            this.lblTitle = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvFoodService)).BeginInit();
            this.SuspendLayout();

            // ================= MENU STRIP =================
            this.menuStrip.Items.AddRange(new ToolStripItem[] { this.manageMenu });
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(800, 28);
            this.menuStrip.TabIndex = 2;

            this.manageMenu.DropDownItems.AddRange(new ToolStripItem[] { this.menuLoad, this.menuSave, this.menuServe });
            this.manageMenu.Name = "manageMenu";
            this.manageMenu.Text = "Manage";

            this.menuLoad.Name = "menuLoad";
            this.menuLoad.Text = "Load";
            this.menuLoad.Click += new System.EventHandler(this.menuLoad_Click);

            this.menuSave.Name = "menuSave";
            this.menuSave.Text = "Save";
            this.menuSave.Click += new System.EventHandler(this.menuSave_Click);

            this.menuServe.Name = "menuServe";
            this.menuServe.Text = "Serve";
            this.menuServe.Click += new System.EventHandler(this.menuServe_Click);

            // ================= COMBO BOX =================
            this.comboMeals.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboMeals.Items.AddRange(new object[] { "Breakfast", "Lunch", "Dinner" });
            this.comboMeals.Location = new System.Drawing.Point(500, 35);
            this.comboMeals.Name = "comboMeals";
            this.comboMeals.Size = new System.Drawing.Size(121, 24);
            this.comboMeals.TabIndex = 3;

            // ================= LABEL =================
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(315, 37);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Food Service Reservations";

            // ================= DATAGRIDVIEW =================
            this.dgvFoodService.AllowUserToAddRows = false;
            this.dgvFoodService.AllowUserToDeleteRows = false;
            this.dgvFoodService.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvFoodService.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFoodService.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFoodService.Location = new System.Drawing.Point(12, 80);
            this.dgvFoodService.MultiSelect = false;
            this.dgvFoodService.Name = "dgvFoodService";
            this.dgvFoodService.ReadOnly = true;
            this.dgvFoodService.RowHeadersWidth = 51;
            this.dgvFoodService.RowTemplate.Height = 24;
            this.dgvFoodService.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvFoodService.Size = new System.Drawing.Size(760, 400);
            this.dgvFoodService.TabIndex = 0;

            // ================= FORM =================
            this.Controls.Add(this.comboMeals);
            this.Controls.Add(this.dgvFoodService);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.menuStrip);

            this.MainMenuStrip = this.menuStrip;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Name = "KitchenForm";
            this.Text = "Kitchen Dashboard";

            ((System.ComponentModel.ISupportInitialize)(this.dgvFoodService)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}