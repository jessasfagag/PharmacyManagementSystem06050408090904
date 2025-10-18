using System;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;

namespace PharmacyManagementSystem
{
    public partial class AdminDashboard : UserControl
    {
        public AdminDashboard()
        {
            InitializeComponent();

            totalMed.ReadOnly = true;
            lowStockMed.ReadOnly = true;
            soonExp.ReadOnly = true;

            Inventory.OnProductsChanged += UpdateDashboardStats;
            UpdateDashboardStats();

            soonExp.DoubleClick += SoonExp_DoubleClick;

            // ✅ para mag-refresh critical stock display kapag nagbago inventory
            Inventory.OnProductsChanged += () => critiStckView.Invalidate();

            // ✅ siguraduhin naka-link ang Paint handler kahit hindi sa designer
            critiStckView.Paint += critiStckView_Paint;
        }

        private void UpdateDashboardStats()
        {
            try
            {
                var allProducts = Inventory.GetProducts();

                int total = allProducts.Sum(p => p.Quantity);
                totalMed.Text = total.ToString();

                int lowStockCount = allProducts.Count(p => p.Quantity < 10);
                lowStockMed.Text = lowStockCount.ToString();

                int soonExpCount = Inventory.GetSoonToExpireCount(60);
                soonExp.Text = soonExpCount.ToString();
            }
            catch
            {
                totalMed.Text = "0";
                lowStockMed.Text = "0";
                soonExp.Text = "0";
            }
        }

        private void totalMed_TextChanged(object sender, EventArgs e) { }

        private void lowStockMed_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(lowStockMed.Text, out int lowCount))
            {
                ToolTip tip = new ToolTip();
                tip.SetToolTip(lowStockMed, lowCount > 0 ? $"⚠️ {lowCount} item(s) are low in stock!" : "✅ All stocks are sufficient!");
            }
        }

        private void soonExp_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(soonExp.Text, out int expCount))
            {
                ToolTip tip = new ToolTip();
                tip.SetToolTip(soonExp, expCount > 0 ? $"⚠️ {expCount} product(s) expiring within 60 days!" : "✅ No products expiring soon!");
            }
        }

        private void SoonExp_DoubleClick(object sender, EventArgs e)
        {
            MainForm parentForm = this.FindForm() as MainForm;
            if (parentForm == null) return;

            Inventory inventoryUC = parentForm.GetInventoryInstance();
            if (inventoryUC == null) return;

            Panel mainPanel = parentForm.Controls["mainPanel"] as Panel;
            if (mainPanel == null) return;

            if (!mainPanel.Controls.Contains(inventoryUC))
            {
                mainPanel.Controls.Clear();
                inventoryUC.Dock = DockStyle.Fill;
                mainPanel.Controls.Add(inventoryUC);
            }

            inventoryUC.BringToFront();

            // Load only soon-to-expire products (freeze refresh)
            inventoryUC.LoadSoonToExpireProducts();
        }

        // 🔥 Draw all low-stock products dynamically
        private void critiStckView_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);

            try
            {
                var lowStockList = Inventory.GetLowStockProducts();
                Font font = new Font("Segoe UI", 10, FontStyle.Regular);
                Brush normalBrush = Brushes.Black;
                Brush criticalBrush = Brushes.Red;

                int y = 10;

                if (lowStockList == null || lowStockList.Count == 0)
                {
                    g.DrawString("✅ No critical stock items", font, Brushes.Green, 10, y);
                    return;
                }

                foreach (var product in lowStockList)
                {
                    string text = $"{product.Name} — {product.Quantity} left";
                    Brush brush = (product.Quantity <= 2) ? criticalBrush : normalBrush;
                    g.DrawString(text, font, brush, 10, y);
                    y += 22;
                }
            }
            catch
            {
                g.DrawString("⚠️ Error loading critical stocks.", new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Red, 10, 10);
            }
        }


    }
}
