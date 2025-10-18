using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmacyManagementSystem
{
    public partial class MainForm : Form
    {
        private Archive archiveUC; // single instance ng Archive
        private Inventory inventoryUC; // single instance ng Inventory
        private CategoriesManagement categoriesUC; // single instance ng CategoriesManagement

        public MainForm()
        {
            InitializeComponent();

            // ✅ Create single instances
            archiveUC = new Archive();
            inventoryUC = new Inventory(archiveUC);
            categoriesUC = new CategoriesManagement(inventoryUC);

            // Optional: Auto-load Inventory sa start
            LoadUserControl(inventoryUC);

            // Optional: welcome message
            MessageBox.Show("Welcome to Pharmacy Management System!", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ✅ Accessor para sa Inventory (ginagamit ng Archive.cs)
        public Inventory GetInventoryInstance()
        {
            return inventoryUC;
        }

        // ✅ Accessor para sa CategoriesManagement (para sa Archive.cs restore)
        public CategoriesManagement GetCategoriesInstance()
        {
            return categoriesUC;
        }

        // --------------------------
        // General function: load any UserControl into main panel
        // --------------------------
        private void LoadUserControl(UserControl uc)
        {
            mainPanel.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            mainPanel.Controls.Add(uc);
        }

        // --------------------------
        // Button Events
        // --------------------------

        // Dashboard
        private void button1_Click(object sender, EventArgs e)
        {
            LoadUserControl(new AdminDashboard());
        }

        // Inventory
        private void invBtn_Click(object sender, EventArgs e)
        {
            LoadUserControl(inventoryUC); // existing instance
        }

        // Categories
        private void ordBtn_Click(object sender, EventArgs e)
        {
            LoadUserControl(categoriesUC); // existing instance
        }

        // Orders / Alerts
        private void alertBtn_Click(object sender, EventArgs e)
        {
            LoadUserControl(new OrderManagement());
        }

        // Archive
        private void button1_Click_1(object sender, EventArgs e)
        {
            LoadUserControl(archiveUC); // existing instance
        }

        // User Management
        private void button1_Click_2(object sender, EventArgs e)
        {
            LoadUserControl(new User_management());
        }

        // Settings
        private void button3_Click(object sender, EventArgs e)
        {
            LoadUserControl(new announcement());
        }

        // Announcement
        private void button4_Click(object sender, EventArgs e)
        {
            LoadUserControl(new set());
        }

        private void adminDashboard1_Load(object sender, EventArgs e) { }

        private void panel1_Paint(object sender, PaintEventArgs e) { }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadUserControl(new Reports());
        }
    }
}
