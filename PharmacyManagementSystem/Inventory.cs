    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Windows.Forms;
    using System.Drawing;

    namespace PharmacyManagementSystem
    {
        public partial class Inventory : UserControl
        {
            private static List<Product> products = new List<Product>();
            private Archive archiveUC;
            private bool isArchiving = false;
            private bool freezeRefresh = false;

            public static event Action OnProductsChanged;

            public Inventory(Archive archive)
            {
                InitializeComponent();
                archiveUC = archive;

                // Setup DataGridView
                productList.ColumnCount = 6;
                productList.Columns[0].HeaderText = "Medicine Name";
                productList.Columns[1].HeaderText = "Dosage";
                productList.Columns[2].HeaderText = "Quantity";
                productList.Columns[3].HeaderText = "Supplier";
                productList.Columns[4].HeaderText = "Expiration Date";
                productList.Columns[5].HeaderText = "Category";

                productList.RowPostPaint += ProductList_RowPostPaint;
                productList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                productList.MultiSelect = false;
                productList.ReadOnly = true;
                productList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // Button events
                addProduct.Click += AddProduct_Click;
                editProduct.Click += EditProduct_Click;
                dltProduct.Click += DeleteProduct_Click;
                catProduct.SelectedIndexChanged += CatProduct_SelectedIndexChanged;

                // Double click event to reduce quantity
                productList.CellDoubleClick += ProductList_CellDoubleClick;

                CategoriesManagement.OnCategoriesChanged += LoadCategories;

                LoadCategories();
                RefreshProductList();
            }
            public static List<Product> GetLowStockProducts()
            {
                if (products == null)
                    return new List<Product>();

                return products
                    .Where(p => p.Quantity <= 5)
                    .OrderBy(p => p.Quantity)
                    .ToList();
            }
            private void ProductList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
            {
                string rowNumber = (e.RowIndex + 1).ToString();
                Rectangle headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, productList.RowHeadersWidth, e.RowBounds.Height);
                TextRenderer.DrawText(e.Graphics, rowNumber, productList.Font, headerBounds, Color.Black, TextFormatFlags.VerticalCenter | TextFormatFlags.Right);
            }

            public void LoadCategories()
            {
                catProduct.Items.Clear();
                var categories = CategoriesManagement.GetCategories();
                catProduct.Items.Add("All");
                catProduct.Items.AddRange(categories.ToArray());
                catProduct.SelectedIndex = 0;

                RefreshInventoryView();
            }

            // ------------------------
            // Freeze-safe refresh
            // ------------------------
            public void RefreshInventoryView()
            {
                if (freezeRefresh) return; // skip refresh kung frozen
                RefreshProductList(catProduct.SelectedItem?.ToString());
            }

            // ------------------------
            // Filter + optionally show only soon-to-expire
            // ------------------------
            private void RefreshProductList(string categoryFilter = null, bool onlySoonToExpire = false)
            {
                productList.Rows.Clear();
                IEnumerable<Product> list = products;

                if (!string.IsNullOrEmpty(categoryFilter) && categoryFilter != "All")
                    list = list.Where(p => p.Category == categoryFilter);

                if (onlySoonToExpire)
                {
                    DateTime now = DateTime.Now;
                    DateTime limit = now.AddDays(60);
                    list = list.Where(p =>
                    {
                        if (DateTime.TryParse(p.ExpirationDate, out DateTime exp))
                            return exp >= now && exp <= limit;
                        return false;
                    }).OrderBy(p => DateTime.Parse(p.ExpirationDate));
                }
                else
                {
                    list = list.OrderBy(p => p.Name);
                }

                foreach (var p in list)
                    productList.Rows.Add(p.Name, p.Dosage, p.Quantity, p.Supplier, p.ExpirationDate, p.Category);

                productList.ClearSelection();

                if (onlySoonToExpire)
                    HighlightProducts(list.ToList());

                // stockgraph update
                int barHeight = 30;
                int spacing = 15;
                int totalHeight = spacing + list.Count() * (barHeight + spacing);
                stockgraph.Height = Math.Max(totalHeight, stockgraph.Height);
                stockgraph.Invalidate();
            }

            // ------------------------
            // Load soon-to-expire products (freeze refresh)
            // ------------------------
            public void LoadSoonToExpireProducts(string categoryFilter = null)
            {
                freezeRefresh = true; // huwag muna i-refresh sa normal flow
                RefreshProductList(categoryFilter, onlySoonToExpire: true);
            }

            // ------------------------
            // Unfreeze & refresh (after delete/edit)
            // ------------------------
            public void EndFreezeRefresh()
            {
                freezeRefresh = false;
                RefreshInventoryView();
            }

            private Product ShowProductForm(Product existing = null)
            {
                string selectedCategory = catProduct.SelectedItem?.ToString();

                if (existing == null && (string.IsNullOrEmpty(selectedCategory) || selectedCategory == "All"))
                {
                    MessageBox.Show("Please select a specific category first (not 'All') before adding a product.", "Select Category", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }

                if (existing != null)
                    selectedCategory = existing.Category;

                Form form = new Form()
                {
                    Width = 450,
                    Height = 420,
                    Text = existing == null ? "Add Product" : "Edit Product",
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false,
                    MinimizeBox = false
                };

                // ---------- Labels ----------
                Label lblName = new Label() { Text = "Product Name:", Left = 20, Top = 20, Width = 120, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
                Label lblDosage = new Label() { Text = "Dosage:", Left = 20, Top = 70, Width = 120, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
                Label lblQty = new Label() { Text = "Quantity:", Left = 20, Top = 120, Width = 120, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
                Label lblSupplier = new Label() { Text = "Supplier:", Left = 20, Top = 170, Width = 120, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
                Label lblExp = new Label() { Text = "Expiration Date:", Left = 20, Top = 220, Width = 120, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
                Label lblCat = new Label() { Text = $"Category: {selectedCategory}", Left = 20, Top = 270, Width = 400, ForeColor = Color.DarkSlateGray, Font = new Font("Segoe UI", 9, FontStyle.Italic) };

                // ---------- Input Controls ----------
                TextBox txtName = new TextBox() { Left = 150, Top = 18, Width = 250, Font = new Font("Segoe UI", 10) };
                TextBox txtDosage = new TextBox() { Left = 150, Top = 68, Width = 250, Font = new Font("Segoe UI", 10) };
                NumericUpDown numQty = new NumericUpDown() { Left = 150, Top = 118, Width = 250, Minimum = 0, Maximum = 100000, Font = new Font("Segoe UI", 10) };
                TextBox txtSupplier = new TextBox() { Left = 150, Top = 168, Width = 250, Font = new Font("Segoe UI", 10) };
                DateTimePicker dtExp = new DateTimePicker() { Left = 150, Top = 218, Width = 250, Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 10) };

                if (existing != null)
                {
                    txtName.Text = existing.Name;
                    txtDosage.Text = existing.Dosage;
                    numQty.Value = existing.Quantity;
                    txtSupplier.Text = existing.Supplier;
                    dtExp.Value = DateTime.Parse(existing.ExpirationDate);
                }

                // ---------- Buttons ----------
                Button btnOK = new Button() { Text = "OK", Left = 120, Width = 100, Top = 320, DialogResult = DialogResult.OK };
                Button btnCancel = new Button() { Text = "Cancel", Left = 240, Width = 100, Top = 320, DialogResult = DialogResult.Cancel };

                form.Controls.AddRange(new Control[] { lblName, txtName, lblDosage, txtDosage, lblQty, numQty, lblSupplier, txtSupplier, lblExp, dtExp, lblCat, btnOK, btnCancel });
                form.AcceptButton = btnOK;
                form.CancelButton = btnCancel;

                if (form.ShowDialog() == DialogResult.OK)
                {
                    if (string.IsNullOrWhiteSpace(txtName.Text) ||
                        string.IsNullOrWhiteSpace(txtDosage.Text) ||
                        string.IsNullOrWhiteSpace(txtSupplier.Text))
                    {
                        MessageBox.Show("Please fill all fields!");
                        return null;
                    }

                    return new Product
                    {
                        Name = txtName.Text.Trim(),
                        Dosage = txtDosage.Text.Trim(),
                        Quantity = (int)numQty.Value,
                        Supplier = txtSupplier.Text.Trim(),
                        ExpirationDate = dtExp.Value.ToShortDateString(),
                        Category = selectedCategory
                    };
                }

                return null;
            }

            public static int GetSoonToExpireCount(int days = 60)
            {
                DateTime now = DateTime.Now;
                DateTime limit = now.AddDays(days);

                return products.Count(p =>
                {
                    if (DateTime.TryParse(p.ExpirationDate, out DateTime exp))
                        return exp >= now && exp <= limit;
                    return false;
                });
            }

            public void HighlightProducts(List<Product> productsToHighlight)
            {
                if (productList.Rows.Count == 0 || productsToHighlight == null || productsToHighlight.Count == 0)
                    return;

                productList.ClearSelection();

                for (int i = 0; i < productList.Rows.Count; i++)
                {
                    var cellValue = productList.Rows[i].Cells[0].Value;
                    if (cellValue == null) continue;

                    string rowProductName = cellValue.ToString();

                    if (productsToHighlight.Any(p => p.Name == rowProductName))
                    {
                        productList.Rows[i].Selected = true;
                        productList.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 250, 200);
                    }
                    else
                    {
                        productList.Rows[i].DefaultCellStyle.BackColor = Color.White;
                    }
                }

                if (productList.SelectedRows.Count > 0)
                    productList.FirstDisplayedScrollingRowIndex = productList.SelectedRows[0].Index;
            }

            // ==========================
            // ADD / EDIT / DELETE
            // ==========================
            private void AddProduct_Click(object sender, EventArgs e)
            {
                var product = ShowProductForm();
                if (product != null)
                {
                    products.Add(product);
                    products = products.OrderBy(p => p.Name).ToList();
                    RefreshProductList(catProduct.SelectedItem?.ToString());
                    OnProductsChanged?.Invoke();
                }
            }

            private void EditProduct_Click(object sender, EventArgs e)
            {
                if (productList.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Select a product to edit!");
                    return;
                }

                string selectedName = productList.SelectedRows[0].Cells[0].Value?.ToString();
                if (string.IsNullOrEmpty(selectedName)) return;

                // Hanapin ang product sa buong list
                var product = products.FirstOrDefault(p => p.Name == selectedName);
                if (product == null) return;

                var updated = ShowProductForm(product);
                if (updated != null)
                {
                    int idx = products.IndexOf(product);
                    products[idx] = updated;
                    products = products.OrderBy(p => p.Name).ToList();

                    if (freezeRefresh)
                        RefreshProductList(catProduct.SelectedItem?.ToString(), onlySoonToExpire: true);
                    else
                        RefreshInventoryView();

                    OnProductsChanged?.Invoke();
                }
            }


            private void DeleteProduct_Click(object sender, EventArgs e)
            {
                if (archiveUC == null || isArchiving) return;
                if (productList.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select at least one product to delete!", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                isArchiving = true;

                DateTime now = DateTime.Now;
                DateTime limit = now.AddDays(60);

                List<Product> soonToExpireProducts = products
                    .Where(p => DateTime.TryParse(p.ExpirationDate, out DateTime exp) && exp >= now && exp <= limit)
                    .ToList();

                foreach (DataGridViewRow row in productList.SelectedRows)
                {
                    string selectedName = row.Cells[0].Value?.ToString();
                    if (string.IsNullOrEmpty(selectedName)) continue;

                    var product = soonToExpireProducts.FirstOrDefault(p => p.Name == selectedName);
                    if (product == null) continue; // skip kung hindi soon-to-expire

                    var result = MessageBox.Show($"Do you want to move '{product.Name}' to Archive instead of deleting?",
                                                 "Confirm Archive", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        ArchiveProduct(product);
                        MessageBox.Show($"'{product.Name}' has been moved to Archive.", "Archived", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                // Refresh only soon-to-expire view kung frozen
                if (freezeRefresh)
                {
                    RefreshProductList(catProduct.SelectedItem?.ToString(), onlySoonToExpire: true);
                }
                else
                {
                    EndFreezeRefresh();
                }

                isArchiving = false;
            }


            public void ArchiveProduct(Product p)
            {
                if (p == null || archiveUC == null) return;

                isArchiving = true;
                archiveUC.AddProductToArchive(p);
                products.Remove(p);
                products = products.OrderBy(x => x.Name).ToList();
                RefreshProductList(catProduct.SelectedItem?.ToString());
                OnProductsChanged?.Invoke();
                isArchiving = false;
            }

            private void CatProduct_SelectedIndexChanged(object sender, EventArgs e)
            {
                RefreshProductList(catProduct.SelectedItem?.ToString());
            }

            public void RestoreProduct(Product p)
            {
                if (p == null) return;
                products.Add(p);
                products = products.OrderBy(x => x.Name).ToList();
                RefreshProductList(catProduct.SelectedItem?.ToString());
                OnProductsChanged?.Invoke();
                MessageBox.Show($"'{p.Name}' has been restored to Inventory.", "Restored", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            public static List<Product> GetProducts() => new List<Product>(products);

            // ==========================
            // Stock Graph (intact)
            // ==========================
            private void stockgraph_Paint(object sender, PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.WhiteSmoke);

                string selectedCategory = catProduct.SelectedItem?.ToString();
                string search = srchPrd.Text.Trim().ToLower();

                var list = products.AsEnumerable();
                if (!string.IsNullOrEmpty(selectedCategory) && selectedCategory != "All")
                    list = list.Where(p => p.Category == selectedCategory);

                if (!string.IsNullOrEmpty(search))
                    list = list.Where(p => p.Name.ToLower().Contains(search));

                var displayProducts = list.ToList();
                if (displayProducts.Count == 0) return;

                int barHeight = 50;
                int spacing = 30;
                int leftMargin = 200;
                int maxWidth = stockgraph.Width - leftMargin - 50;
                int maxQty = displayProducts.Max(p => p.Quantity);

                using (Font font = new Font("Segoe UI", 12, FontStyle.Bold))
                {
                    for (int i = 0; i < displayProducts.Count; i++)
                    {
                        Product p = displayProducts[i];
                        int barLength = maxQty == 0 ? 0 : (int)(p.Quantity / (float)maxQty * maxWidth);
                        int y = spacing + i * (barHeight + spacing);
                        int x = leftMargin;

                        string displayName = p.Name.Length > 20 ? p.Name.Substring(0, 17) + "..." : p.Name;
                        g.DrawString(displayName, font, Brushes.Black, 10, y + 10);

                        Color startColor = p.Quantity <= 5 ? Color.FromArgb(255, 180, 180) :
                                           p.Quantity <= 15 ? Color.FromArgb(255, 220, 180) :
                                                              Color.FromArgb(180, 255, 180);
                        Color endColor = p.Quantity <= 5 ? Color.Red :
                                         p.Quantity <= 15 ? Color.Orange :
                                                            Color.Green;

                        using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                            new Rectangle(x, y, barLength, barHeight), startColor, endColor, 0f))
                        {
                            g.FillRectangle(brush, x, y, barLength, barHeight);
                        }

                        using (var pen = new Pen(Color.Black, 1.5f))
                        {
                            var rectPath = new System.Drawing.Drawing2D.GraphicsPath();
                            rectPath.AddArc(x, y, 10, 10, 180, 90);
                            rectPath.AddArc(x + barLength - 10, y, 10, 10, 270, 90);
                            rectPath.AddArc(x + barLength - 10, y + barHeight - 10, 10, 10, 0, 90);
                            rectPath.AddArc(x, y + barHeight - 10, 10, 10, 90, 90);
                            rectPath.CloseAllFigures();
                            g.DrawPath(pen, rectPath);
                        }

                        string qtyText = p.Quantity.ToString();
                        SizeF textSize = g.MeasureString(qtyText, font);
                        if (barLength > textSize.Width + 10)
                            g.DrawString(qtyText, font, Brushes.White, x + barLength - textSize.Width - 5, y + 10);
                        else
                            g.DrawString(qtyText, font, Brushes.Black, x + barLength + 5, y + 10);
                    }
                }

                int totalHeight = spacing + displayProducts.Count * (barHeight + spacing);
                stockgraph.Height = Math.Max(totalHeight, stockgraph.Height);
            }

            // ==========================
            // Double click: Reduce Quantity
            // ==========================
            private void ProductList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex < 0) return;

                var product = products[e.RowIndex];

                Form form = new Form()
                {
                    Width = 380,
                    Height = 180,
                    Text = $"Reduce Quantity - {product.Name}",
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false,
                    MinimizeBox = false,
                    BackColor = Color.WhiteSmoke
                };

                Label lblQty = new Label()
                {
                    Text = $"Current Quantity: {product.Quantity}",
                    Left = 20,
                    Top = 20,
                    Width = 330,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    ForeColor = Color.FromArgb(52, 73, 94)
                };

                Label lblReduce = new Label()
                {
                    Text = "Reduce by:",
                    Left = 20,
                    Top = 60,
                    Width = 100,
                    Font = new Font("Segoe UI", 9),
                    ForeColor = Color.FromArgb(44, 62, 80)
                };

                NumericUpDown numReduce = new NumericUpDown()
                {
                    Left = 120,
                    Top = 55,
                    Width = 200,
                    Minimum = 1,
                    Maximum = product.Quantity,
                    Value = 1,
                    Font = new Font("Segoe UI", 10),
                    TextAlign = HorizontalAlignment.Center,
                    BackColor = Color.White
                };

                Button btnOK = new Button()
                {
                    Text = "OK",
                    Left = 70,
                    Top = 100,
                    Width = 90,
                    Height = 35,
                    BackColor = Color.FromArgb(52, 152, 219),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    DialogResult = DialogResult.OK
                };
                btnOK.FlatAppearance.BorderSize = 0;

                Button btnCancel = new Button()
                {
                    Text = "Cancel",
                    Left = 200,
                    Top = 100,
                    Width = 90,
                    Height = 35,
                    BackColor = Color.FromArgb(189, 195, 199),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    DialogResult = DialogResult.Cancel
                };
                btnCancel.FlatAppearance.BorderSize = 0;

                form.Controls.AddRange(new Control[] { lblQty, lblReduce, numReduce, btnOK, btnCancel });
                form.AcceptButton = btnOK;
                form.CancelButton = btnCancel;

                if (form.ShowDialog() == DialogResult.OK)
                {
                    int reduceAmount = (int)numReduce.Value;
                    product.Quantity -= reduceAmount;

                    if (product.Quantity <= 0)
                    {
                        products.Remove(product);
                        MessageBox.Show($"{product.Name} has been removed from inventory.", "Removed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    RefreshProductList(catProduct.SelectedItem?.ToString());
                    OnProductsChanged?.Invoke();
                }
            }

            // ==========================
            // Search / Filter
            // ==========================
            private void srchPrd_TextChanged(object sender, EventArgs e)
            {
                string search = srchPrd.Text.Trim().ToLower();
                string selectedCategory = catProduct.SelectedItem?.ToString();

                var filtered = products.AsEnumerable();

                if (!string.IsNullOrEmpty(selectedCategory) && selectedCategory != "All")
                    filtered = filtered.Where(p => p.Category == selectedCategory);

                if (!string.IsNullOrEmpty(search))
                    filtered = filtered.Where(p =>
                        p.Name.ToLower().Contains(search) ||
                        p.Dosage.ToLower().Contains(search) ||
                        p.Quantity.ToString().Contains(search) ||
                        p.Supplier.ToLower().Contains(search) ||
                        p.ExpirationDate.ToLower().Contains(search) ||
                        p.Category.ToLower().Contains(search)
                    );

                productList.Rows.Clear();
                foreach (var p in filtered.OrderBy(p => p.Name))
                    productList.Rows.Add(p.Name, p.Dosage, p.Quantity, p.Supplier, p.ExpirationDate, p.Category);

                stockgraph.Invalidate();
            }

            private void srcPrdBtn_Click(object sender, EventArgs e)
            {
                srchPrd_TextChanged(sender, EventArgs.Empty);
            }
        }


        public class Product
        {
            public string Name { get; set; }
            public string Dosage { get; set; }
            public int Quantity { get; set; }
            public string Supplier { get; set; }
            public string ExpirationDate { get; set; }
            public string Category { get; set; }
        }

   
        }
