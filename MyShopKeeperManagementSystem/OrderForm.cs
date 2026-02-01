using System;
using System.Drawing;
using System.Windows.Forms;
using Shop_Management_System_2._0.Customer;
using Shop_Management_System_2._0.Product;
using Shop_Management_System_2._0.Orders;
using System.Collections.Generic;

namespace Shop_Management_System_2._0
{
    public partial class OrderForm : Form
    {
        private OrderService _orderService = new OrderService();
        private CustomerService _customerService = new CustomerService();
        private ProductService _productService = new ProductService();

        private TextBox txtCustomerName, txtPhone, txtAge, txtAddress;
        private TextBox txtProductName, txtQuantity;
        private DataGridView dgvOrderItems;
        private Label lblTotal;
        private Button btnAddItem, btnRemoveItem, btnPlaceOrder;

        private OrderModel currentOrder;
        private List<OrderItem> orderItems = new List<OrderItem>();

        public OrderForm()
        {
            InitializeComponent();
            InitializeOrder();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.ClientSize = new Size(900, 700);
            this.Text = "Create New Sale";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 240, 240);

            // Header
            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(76, 175, 80)
            };
            Label titleLabel = new Label
            {
                Text = "CREATE NEW SALE",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(900, 60),
                TextAlign = ContentAlignment.MiddleCenter
            };
            headerPanel.Controls.Add(titleLabel);
            this.Controls.Add(headerPanel);

            // Customer Info Panel
            GroupBox customerGroup = new GroupBox
            {
                Text = "Customer Information",
                Location = new Point(20, 80),
                Size = new Size(860, 120),
                BackColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            Label lblCustName = new Label { Text = "Name:", Location = new Point(20, 30), AutoSize = true };
            txtCustomerName = new TextBox { Location = new Point(20, 55), Size = new Size(180, 25) };

            Label lblPhone = new Label { Text = "Phone:", Location = new Point(220, 30), AutoSize = true };
            txtPhone = new TextBox { Location = new Point(220, 55), Size = new Size(150, 25) };

            Label lblAge = new Label { Text = "Age:", Location = new Point(390, 30), AutoSize = true };
            txtAge = new TextBox { Location = new Point(390, 55), Size = new Size(80, 25) };

            Label lblAddress = new Label { Text = "Address:", Location = new Point(490, 30), AutoSize = true };
            txtAddress = new TextBox { Location = new Point(490, 55), Size = new Size(220, 25) };

            Button btnSearchCustomer = new Button
            {
                Text = "Search",
                Location = new Point(730, 52),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSearchCustomer.Click += BtnSearchCustomer_Click;

            customerGroup.Controls.AddRange(new Control[] {
                lblCustName, txtCustomerName, lblPhone, txtPhone,
                lblAge, txtAge, lblAddress, txtAddress, btnSearchCustomer
            });
            this.Controls.Add(customerGroup);

            // Product Selection Panel
            GroupBox productGroup = new GroupBox
            {
                Text = "Add Products",
                Location = new Point(20, 220),
                Size = new Size(860, 80),
                BackColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            Label lblProdName = new Label { Text = "Product Name:", Location = new Point(20, 30), AutoSize = true };
            txtProductName = new TextBox { Location = new Point(130, 27), Size = new Size(200, 25) };

            Label lblQty = new Label { Text = "Quantity:", Location = new Point(350, 30), AutoSize = true };
            txtQuantity = new TextBox { Location = new Point(420, 27), Size = new Size(100, 25) };

            btnAddItem = new Button
            {
                Text = "Add to Order",
                Location = new Point(540, 25),
                Size = new Size(120, 30),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnAddItem.Click += BtnAddItem_Click;

            productGroup.Controls.AddRange(new Control[] {
                lblProdName, txtProductName, lblQty, txtQuantity, btnAddItem
            });
            this.Controls.Add(productGroup);

            // Order Items Grid
            Label lblItems = new Label
            {
                Text = "Order Items:",
                Location = new Point(20, 315),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            this.Controls.Add(lblItems);

            dgvOrderItems = new DataGridView
            {
                Location = new Point(20, 340),
                Size = new Size(860, 200),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            this.Controls.Add(dgvOrderItems);

            // Remove Item Button
            btnRemoveItem = new Button
            {
                Text = "Remove Selected Item",
                Location = new Point(20, 550),
                Size = new Size(150, 35),
                BackColor = Color.FromArgb(244, 67, 54),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnRemoveItem.Click += BtnRemoveItem_Click;
            this.Controls.Add(btnRemoveItem);

            // Total Label
            lblTotal = new Label
            {
                Text = "Total Amount: Rs. 0.00",
                Location = new Point(650, 555),
                AutoSize = true,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(76, 175, 80)
            };
            this.Controls.Add(lblTotal);

            // Place Order Button
            btnPlaceOrder = new Button
            {
                Text = "Place Order",
                Location = new Point(350, 610),
                Size = new Size(200, 45),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };
            btnPlaceOrder.Click += BtnPlaceOrder_Click;
            this.Controls.Add(btnPlaceOrder);

            this.ResumeLayout(false);
        }

        private void InitializeOrder()
        {
            int orderId = (_orderService.getAll()).Count + 1;
            currentOrder = new OrderModel(orderId, null);
        }

        private void BtnSearchCustomer_Click(object sender, EventArgs e)
        {
            try
            {
                CustomerModel customer = _customerService.searchCustomer(txtCustomerName.Text);
                if (customer != null)
                {
                    txtPhone.Text = customer.Phone;
                    txtAge.Text = customer.Age.ToString();
                    txtAddress.Text = customer.Address;
                    MessageBox.Show("Customer found!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Customer not found. Please enter customer details.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAddItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtProductName.Text))
                {
                    MessageBox.Show("Please enter product name", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ProductModel product = _productService.searchProduct(txtProductName.Text);
                if (product == null)
                {
                    MessageBox.Show("Product not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int quantity = int.Parse(txtQuantity.Text);
                OrderItem item = new OrderItem(product, quantity);
                orderItems.Add(item);

                RefreshOrderGrid();
                txtProductName.Clear();
                txtQuantity.Clear();
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter a valid quantity", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvOrderItems.SelectedRows.Count > 0)
            {
                int index = dgvOrderItems.SelectedRows[0].Index;
                orderItems.RemoveAt(index);
                RefreshOrderGrid();
            }
        }

        private void RefreshOrderGrid()
        {
            dgvOrderItems.DataSource = null;
            dgvOrderItems.DataSource = orderItems;

            float total = 0;
            foreach (var item in orderItems)
            {
                total += item.TotalPrice();
            }
            lblTotal.Text = $"Total Amount: Rs. {total:F2}";
        }

        private void BtnPlaceOrder_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
                {
                    MessageBox.Show("Please enter customer information", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (orderItems.Count == 0)
                {
                    MessageBox.Show("Please add at least one product to the order", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Get or create customer
                CustomerModel customer = _customerService.searchCustomer(txtCustomerName.Text);
                if (customer == null)
                {
                    customer = new CustomerModel(
                        txtCustomerName.Text,
                        txtPhone.Text,
                        int.Parse(txtAge.Text),
                        txtAddress.Text
                    );
                    _customerService.save(customer);
                }

                // Create and save order
                currentOrder.Customer = customer;
                currentOrder.Orders = orderItems;
                _orderService.save(currentOrder);

                MessageBox.Show($"Order placed successfully!\nOrder ID: {currentOrder.Id}\nTotal: Rs. {currentOrder.Amount():F2}",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}