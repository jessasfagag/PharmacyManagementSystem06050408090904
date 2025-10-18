using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace PharmacyManagementSystem
{
    public partial class CategoriesManagement : UserControl
    {
        private static List<string> categories = new List<string>();
        public static event Action OnCategoriesChanged;

        private Inventory inventoryUC;

        public CategoriesManagement(Inventory inventory)
        {
            InitializeComponent();
            inventoryUC = inventory;

            addCategory.Click += AddCategory_Click;
            ediCategory.Click += EdiCategory_Click;
            dltCategory.Click += DltCategory_Click;

            catView.ColumnCount = 1;
            catView.Columns[0].Name = "Category Name";
            catView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            catView.MultiSelect = false;
            catView.ReadOnly = true;
            catView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            catView.RowHeadersVisible = true;
            catView.RowPostPaint += CatView_RowPostPaint;

            // Subscribe sa event para auto-refresh sa Inventory
            OnCategoriesChanged += inventoryUC.LoadCategories;

            RefreshCatView();
        }

        // --------------------------
        // Modern Form for Add/Edit
        // --------------------------
        private string ShowCategoryForm(string title, string defaultName = "")
        {
            Form form = new Form()
            {
                Width = 350,
                Height = 160,
                Text = title,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.WhiteSmoke
            };

            Label lbl = new Label()
            {
                Text = "Category Name:",
                Left = 20,
                Top = 25,
                Width = 120,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            TextBox txt = new TextBox()
            {
                Left = 150,
                Top = 22,
                Width = 160,
                Font = new Font("Segoe UI", 10),
                Text = defaultName,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };

            Button ok = new Button()
            {
                Text = "OK",
                Left = 70,
                Top = 70,
                Width = 90,
                Height = 35,
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                DialogResult = DialogResult.OK
            };
            ok.FlatAppearance.BorderSize = 0;
            ok.MouseEnter += (s, e) => ok.BackColor = Color.FromArgb(41, 128, 185);
            ok.MouseLeave += (s, e) => ok.BackColor = Color.FromArgb(52, 152, 219);

            Button cancel = new Button()
            {
                Text = "Cancel",
                Left = 180,
                Top = 70,
                Width = 90,
                Height = 35,
                BackColor = Color.FromArgb(189, 195, 199),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                DialogResult = DialogResult.Cancel
            };
            cancel.FlatAppearance.BorderSize = 0;
            cancel.MouseEnter += (s, e) => cancel.BackColor = Color.FromArgb(149, 165, 166);
            cancel.MouseLeave += (s, e) => cancel.BackColor = Color.FromArgb(189, 195, 199);

            form.Controls.AddRange(new Control[] { lbl, txt, ok, cancel });
            form.AcceptButton = ok;
            form.CancelButton = cancel;

            if (form.ShowDialog() == DialogResult.OK)
                return txt.Text.Trim();

            return null;
        }

        // --------------------------
        // Add category automatically (for restore)
        // --------------------------
        public static void AddCategoryAuto(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName)) return;
            categoryName = categoryName.Trim();
            if (!categories.Contains(categoryName))
            {
                categories.Add(categoryName);
                OnCategoriesChanged?.Invoke();
            }
        }

        // --------------------------
        // Public helper (for Archive.cs)
        // --------------------------
        public bool CategoryExists(string categoryName)
        {
            return categories.Contains(categoryName);
        }

        public void AddCategory(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName)) return;

            categoryName = categoryName.Trim();
            if (!categories.Contains(categoryName))
            {
                categories.Add(categoryName);
                OnCategoriesChanged?.Invoke();
                RefreshCatView();
            }
        }

        // --------------------------
        // Add category manually
        // --------------------------
        private void AddCategory_Click(object sender, EventArgs e)
        {
            string newCategory = ShowCategoryForm("Add Category");
            if (string.IsNullOrWhiteSpace(newCategory)) return;

            if (categories.Contains(newCategory))
            {
                MessageBox.Show("Category already exists!", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            categories.Add(newCategory);
            OnCategoriesChanged?.Invoke();
            RefreshCatView();
        }

        // --------------------------
        // Edit category
        // --------------------------
        private void EdiCategory_Click(object sender, EventArgs e)
        {
            if (catView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a category to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int index = catView.SelectedRows[0].Index;
            string currentName = categories[index];

            string newName = ShowCategoryForm("Edit Category", currentName);
            if (string.IsNullOrWhiteSpace(newName)) return;

            if (categories.Contains(newName) && newName != currentName)
            {
                MessageBox.Show("Category already exists!", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Update category name in the list
            categories[index] = newName;

            // Update all products under this category in Inventory
            var affectedProducts = Inventory.GetProducts().Where(p => p.Category == currentName).ToList();
            foreach (var product in affectedProducts)
                product.Category = newName;

            // Refresh Inventory and UI
            inventoryUC.RefreshInventoryView();
            OnCategoriesChanged?.Invoke();
            RefreshCatView();

            MessageBox.Show($"Category '{currentName}' renamed to '{newName}'.\nAll products under this category have been updated.",
                "Category Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // --------------------------
        // Delete category + archive products
        // --------------------------
        private void DltCategory_Click(object sender, EventArgs e)
        {
            if (catView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a category to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int index = catView.SelectedRows[0].Index;
            string selectedCategory = categories[index];

            var confirm = MessageBox.Show(
                $"Are you sure you want to delete the category '{selectedCategory}'?\nAll products under this category will also be moved to Archive.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            // Delete category
            categories.RemoveAt(index);
            OnCategoriesChanged?.Invoke();
            RefreshCatView();

            // Archive all products under this category
            var productsToArchive = Inventory.GetProducts().Where(p => p.Category == selectedCategory).ToList();
            foreach (var product in productsToArchive)
            {
                inventoryUC?.ArchiveProduct(product);
            }

            MessageBox.Show($"Category '{selectedCategory}' and all its products have been moved to Archive.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // --------------------------
        // Refresh DataGridView
        // --------------------------
        private void RefreshCatView()
        {
            catView.Rows.Clear();
            foreach (var cat in categories)
            {
                catView.Rows.Add(cat);
            }
        }

        private void CatView_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            string rowNumber = (e.RowIndex + 1).ToString();
            Rectangle headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            TextRenderer.DrawText(e.Graphics, rowNumber, grid.RowHeadersDefaultCellStyle.Font, headerBounds,
                                  grid.RowHeadersDefaultCellStyle.ForeColor, TextFormatFlags.VerticalCenter | TextFormatFlags.Right);
        }

        // --------------------------
        // Restore category (from Archive)
        // --------------------------
        public static void RestoreCategory(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName)) return;

            categoryName = categoryName.Trim();
            if (!categories.Contains(categoryName))
            {
                categories.Add(categoryName);
                OnCategoriesChanged?.Invoke(); // Magre-refresh agad sa Inventory ComboBox
            }
        }

        public static List<string> GetCategories() => new List<string>(categories);
    }
}
