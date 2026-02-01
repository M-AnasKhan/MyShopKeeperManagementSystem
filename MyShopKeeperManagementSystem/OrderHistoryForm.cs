using System;
using System.Drawing;
using System.Windows.Forms;
using Shop_Management_System_2._0.Orders;
using System.Collections.Generic;

namespace Shop_Management_System_2._0
{
    public partial class OrderHistoryForm : Form
    {
        private OrderService _service = new OrderService();
        private DataGridView dgvOrders;
        private TextBox txtSearchCustomer;
        private Button btnSearch, btnViewAll;
        private RichTextBox rtbOrderDetails;

        public OrderHistoryForm()
        {
            InitializeComponent();
            LoadAllOrders();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.ClientSize = new Size(1000, 700);
            this.Text = "Order History";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 240, 240);

            // Header
            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(255, 152, 0)
            };
            Label titleLabel = new Label
            {
                Text = "ORDER HISTORY",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(1000, 60),
                TextAlign = ContentAlignment.MiddleCenter
            };
            headerPanel.Controls.Add(titleLabel);
            this.Controls.Add(headerPanel);

            // Search Panel
            Panel searchPanel = new Panel
            {
                Location = new Point(20, 80),
                Size = new Size(960, 60),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblSearch = new Label
            {
                Text = "Search by Customer Name:",
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            txtSearchCustomer = new TextBox
            {
                Location = new Point(220, 17),
                Size = new Size(250, 25)
            };

            btnSearch = new Button
            {
                Text = "Search",
                Location = new Point(490, 15),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSearch.Click += BtnSearch_Click;

            btnViewAll = new Button
            {
                Text = "View All",
                Location = new Point(610, 15),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(96, 125, 139),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnViewAll.Click += (s, e) => LoadAllOrders();

            searchPanel.Controls.AddRange(new Control[] { lblSearch, txtSearchCustomer, btnSearch, btnViewAll });
            this.Controls.Add(searchPanel);

            // Orders Grid
            Label lblOrders = new Label
            {
                Text = "Orders List:",
                Location = new Point(20, 155),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            this.Controls.Add(lblOrders);

            dgvOrders = new DataGridView
            {
                Location = new Point(20, 180),
                Size = new Size(960, 200),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvOrders.CellClick += DgvOrders_CellClick;
            this.Controls.Add(dgvOrders);

            // Order Details
            Label lblDetails = new Label
            {
                Text = "Order Details:",
                Location = new Point(20, 395),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            this.Controls.Add(lblDetails);

            rtbOrderDetails = new RichTextBox
            {
                Location = new Point(20, 420),
                Size = new Size(960, 250),
                BackColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                ReadOnly = true,
                Font = new Font("Consolas", 10)
            };
            this.Controls.Add(rtbOrderDetails);

            this.ResumeLayout(false);
        }

        private void LoadAllOrders()
        {
            try
            {
                var orders = _service.getAll();
                DisplayOrders(orders);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading orders: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtSearchCustomer.Text))
                {
                    MessageBox.Show("Please enter customer name", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var orders = _service.getOrder(txtSearchCustomer.Text);
                if (orders.Count == 0)
                {
                    MessageBox.Show("No orders found for this customer", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvOrders.DataSource = null;
                    rtbOrderDetails.Clear();
                }
                else
                {
                    DisplayOrders(orders);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayOrders(List<OrderModel> orders)
        {
            var orderSummary = new List<dynamic>();

            foreach (var order in orders)
            {
                orderSummary.Add(new
                {
                    OrderID = order.Id,
                    CustomerName = order.Customer.Name,
                    Phone = order.Customer.Phone,
                    Items = order.Orders.Count,
                    TotalAmount = order.Amount()
                });
            }

            dgvOrders.DataSource = null;
            dgvOrders.DataSource = orderSummary;

            if (dgvOrders.Columns.Count > 0)
            {
                dgvOrders.Columns["OrderID"].HeaderText = "Order ID";
                dgvOrders.Columns["CustomerName"].HeaderText = "Customer";
                dgvOrders.Columns["Phone"].HeaderText = "Phone";
                dgvOrders.Columns["Items"].HeaderText = "Items";
                dgvOrders.Columns["TotalAmount"].HeaderText = "Total (Rs.)";
                dgvOrders.Columns["TotalAmount"].DefaultCellStyle.Format = "N2";
            }

            rtbOrderDetails.Clear();
        }

        private void DgvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    int orderId = (int)dgvOrders.Rows[e.RowIndex].Cells["OrderID"].Value;
                    var orders = _service.getAll();

                    OrderModel selectedOrder = null;
                    foreach (var order in orders)
                    {
                        if (order.Id == orderId)
                        {
                            selectedOrder = order;
                            break;
                        }
                    }

                    if (selectedOrder != null)
                    {
                        DisplayOrderDetails(selectedOrder);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DisplayOrderDetails(OrderModel order)
        {
            rtbOrderDetails.Clear();

            rtbOrderDetails.AppendText("═══════════════════════════════════════════════════════════════════════\n");
            rtbOrderDetails.AppendText($"                            ORDER DETAILS\n");
            rtbOrderDetails.AppendText("═══════════════════════════════════════════════════════════════════════\n\n");

            rtbOrderDetails.AppendText($"Order ID      : {order.Id}\n");
            rtbOrderDetails.AppendText($"Customer Name : {order.Customer.Name}\n");
            rtbOrderDetails.AppendText($"Phone         : {order.Customer.Phone}\n");
            rtbOrderDetails.AppendText($"Age           : {order.Customer.Age}\n");
            rtbOrderDetails.AppendText($"Address       : {order.Customer.Address}\n\n");

            rtbOrderDetails.AppendText("───────────────────────────────────────────────────────────────────────\n");
            rtbOrderDetails.AppendText("                           ORDER ITEMS\n");
            rtbOrderDetails.AppendText("───────────────────────────────────────────────────────────────────────\n\n");

            rtbOrderDetails.AppendText(String.Format("{0,-25} {1,-10} {2,-10} {3,-10} {4,-10}\n",
                "Product", "Price", "Discount", "Qty", "Total"));
            rtbOrderDetails.AppendText("───────────────────────────────────────────────────────────────────────\n");

            foreach (var item in order.Orders)
            {
                rtbOrderDetails.AppendText(String.Format("{0,-25} {1,-10:F2} {2,-10:F2} {3,-10} {4,-10:F2}\n",
                    item.Name,
                    item.SalePrice,
                    item.Discount,
                    item.Quantity,
                    item.TotalPrice()));
            }

            rtbOrderDetails.AppendText("\n═══════════════════════════════════════════════════════════════════════\n");
            rtbOrderDetails.AppendText($"                     GRAND TOTAL: Rs. {order.Amount():F2}\n");
            rtbOrderDetails.AppendText("═══════════════════════════════════════════════════════════════════════\n");
        }
    }
}