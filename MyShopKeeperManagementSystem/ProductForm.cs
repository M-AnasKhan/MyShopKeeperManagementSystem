using System;
using System.Drawing;
using System.Windows.Forms;
using Shop_Management_System_2._0.Product;

namespace Shop_Management_System_2._0
{
    public partial class ProductForm : Form
    {
        private ProductService _service = new ProductService();
        private DataGridView dgvProducts;
        private TextBox txtName, txtPurchasePrice, txtSalePrice, txtDiscount;
        private Button btnAdd, btnUpdate, btnDelete, btnRefresh;

        public ProductForm()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.ClientSize = new Size(900, 600);
            this.Text = "Product Management";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 240, 240);

            // Header
            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(33, 150, 243)
            };
            Label titleLabel = new Label
            {
                Text = "PRODUCT MANAGEMENT",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(900, 60),
                TextAlign = ContentAlignment.MiddleCenter
            };
            headerPanel.Controls.Add(titleLabel);
            this.Controls.Add(headerPanel);

            // Input Panel
            Panel inputPanel = new Panel
            {
                Location = new Point(20, 80),
                Size = new Size(860, 120),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Name
            Label lblName = new Label { Text = "Product Name:", Location = new Point(20, 20), AutoSize = true };
            txtName = new TextBox { Location = new Point(20, 45), Size = new Size(180, 25) };
            inputPanel.Controls.AddRange(new Control[] { lblName, txtName });

            // Purchase Price
            Label lblPurchase = new Label { Text = "Purchase Price:", Location = new Point(220, 20), AutoSize = true };
            txtPurchasePrice = new TextBox { Location = new Point(220, 45), Size = new Size(150, 25) };
            inputPanel.Controls.AddRange(new Control[] { lblPurchase, txtPurchasePrice });

            // Sale Price
            Label lblSale = new Label { Text = "Sale Price:", Location = new Point(390, 20), AutoSize = true };
            txtSalePrice = new TextBox { Location = new Point(390, 45), Size = new Size(150, 25) };
            inputPanel.Controls.AddRange(new Control[] { lblSale, txtSalePrice });

            // Discount
            Label lblDiscount = new Label { Text = "Discount:", Location = new Point(560, 20), AutoSize = true };
            txtDiscount = new TextBox { Location = new Point(560, 45), Size = new Size(150, 25) };
            inputPanel.Controls.AddRange(new Control[] { lblDiscount, txtDiscount });

            // Buttons
            btnAdd = CreateButton("Add", new Point(20, 80), Color.FromArgb(76, 175, 80));
            btnAdd.Click += BtnAdd_Click;

            btnUpdate = CreateButton("Update", new Point(140, 80), Color.FromArgb(255, 152, 0));
            btnUpdate.Click += BtnUpdate_Click;

            btnDelete = CreateButton("Delete", new Point(260, 80), Color.FromArgb(244, 67, 54));
            btnDelete.Click += BtnDelete_Click;

            btnRefresh = CreateButton("Refresh", new Point(380, 80), Color.FromArgb(96, 125, 139));
            btnRefresh.Click += (s, e) => LoadProducts();

            inputPanel.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnRefresh });
            this.Controls.Add(inputPanel);

            // DataGridView
            dgvProducts = new DataGridView
            {
                Location = new Point(20, 220),
                Size = new Size(860, 350),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvProducts.CellClick += DgvProducts_CellClick;
            this.Controls.Add(dgvProducts);

            this.ResumeLayout(false);
        }

        private Button CreateButton(string text, Point location, Color color)
        {
            Button btn = new Button
            {
                Text = text,
                Location = location,
                Size = new Size(100, 30),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void LoadProducts()
        {
            try
            {
                var products = _service.getAll();
                dgvProducts.DataSource = null;
                dgvProducts.DataSource = products;

                if (dgvProducts.Columns.Count > 0)
                {
                    dgvProducts.Columns["Name"].HeaderText = "Product Name";
                    dgvProducts.Columns["PurchasePrice1"].HeaderText = "Purchase Price";
                    dgvProducts.Columns["SalePrice1"].HeaderText = "Sale Price";
                    dgvProducts.Columns["Discount"].HeaderText = "Discount";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProducts.Rows[e.RowIndex];
                txtName.Text = row.Cells["Name"].Value?.ToString();
                txtPurchasePrice.Text = row.Cells["PurchasePrice1"].Value?.ToString();
                txtSalePrice.Text = row.Cells["SalePrice1"].Value?.ToString();
                txtDiscount.Text = row.Cells["Discount"].Value?.ToString();
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Please enter product name", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ProductModel product = new ProductModel(
                    txtName.Text,
                    float.Parse(txtPurchasePrice.Text),
                    float.Parse(txtSalePrice.Text),
                    float.Parse(txtDiscount.Text)
                );

                _service.saveRecord(product);
                MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                LoadProducts();
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numeric values for prices and discount", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Please select a product to update", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_service.updateRecord(txtName.Text, float.Parse(txtSalePrice.Text)))
                {
                    MessageBox.Show("Product updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadProducts();
                }
                else
                {
                    MessageBox.Show("Product not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Please select a product to delete", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this product?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    if (_service.DeleteRecord(txtName.Text))
                    {
                        MessageBox.Show("Product deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputs();
                        LoadProducts();
                    }
                    else
                    {
                        MessageBox.Show("Product not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            txtName.Clear();
            txtPurchasePrice.Clear();
            txtSalePrice.Clear();
            txtDiscount.Clear();
        }
    }
}