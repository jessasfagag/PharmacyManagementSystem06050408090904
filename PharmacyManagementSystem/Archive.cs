using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace PharmacyManagementSystem
{
    public partial class Archive : UserControl
    {
        public Archive()
        {
            InitializeComponent();

            // Init DataGridView columns
            arcProd.ColumnCount = 6;
            arcProd.Columns[0].Name = "Product Name";
            arcProd.Columns[1].Name = "Dosage";
            arcProd.Columns[2].Name = "Quantity";
            arcProd.Columns[3].Name = "Supplier";
            arcProd.Columns[4].Name = "Expiration Date";
            arcProd.Columns[5].Name = "Category";

            arcProd.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            arcProd.MultiSelect = true;
            arcProd.ReadOnly = true;
            arcProd.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void Archive_Load(object sender, EventArgs e)
        {
            // Optional init code
        }

        private void arcProd_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // intentionally empty
        }

        // --------------------------
        // Helper functions para sa Inventory
        // --------------------------

        public void AddProductToArchive(Product p)
        {
            arcProd.Rows.Add(p.Name, p.Dosage, p.Quantity, p.Supplier, p.ExpirationDate, p.Category);
        }

        public void ClearArchive()
        {
            arcProd.Rows.Clear();
        }

        public List<Product> GetSelectedProducts()
        {
            List<Product> selectedProducts = new List<Product>();
            foreach (DataGridViewRow row in arcProd.SelectedRows)
            {
                selectedProducts.Add(new Product
                {
                    Name = row.Cells[0].Value.ToString(),
                    Dosage = row.Cells[1].Value.ToString(),
                    Quantity = int.Parse(row.Cells[2].Value.ToString()),
                    Supplier = row.Cells[3].Value.ToString(),
                    ExpirationDate = row.Cells[4].Value.ToString(),
                    Category = row.Cells[5].Value.ToString()
                });
            }
            return selectedProducts;
        }

        public void RemoveProductFromArchive(Product p)
        {
            foreach (DataGridViewRow row in arcProd.Rows)
            {
                if (row.Cells[0].Value.ToString() == p.Name &&
                    row.Cells[1].Value.ToString() == p.Dosage &&
                    row.Cells[5].Value.ToString() == p.Category)
                {
                    arcProd.Rows.Remove(row);
                    break;
                }
            }
        }

        // --------------------------
        // Restore Button Click
        // --------------------------
        private void restBtn_Click(object sender, EventArgs e)
        {
            var main = this.ParentForm as MainForm;
            if (main == null) return;

            var selectedProducts = GetSelectedProducts();
            if (selectedProducts.Count == 0)
            {
                MessageBox.Show("Please select at least one product to restore.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (var product in selectedProducts)
            {
                // ✅ 1. Restore product sa Inventory
                main.GetInventoryInstance().RestoreProduct(product);

                // ✅ 2. Restore category sa CategoriesManagement (kung wala pa)
                var categoryManager = main.GetCategoriesInstance();
                if (!categoryManager.CategoryExists(product.Category))
                {
                    categoryManager.AddCategory(product.Category);
                }

                // ✅ 3. Remove from archive list
                RemoveProductFromArchive(product);
            }

            MessageBox.Show("Selected product(s) and their categories have been restored.", "Restored", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void TriggerArcProdClick()
        {
            if (arcProd.Rows.Count > 0)
            {
                DataGridViewCellEventArgs args = new DataGridViewCellEventArgs(0, 0);
                arcProd_CellContentClick(arcProd, args);
            }
        }
    }
}
