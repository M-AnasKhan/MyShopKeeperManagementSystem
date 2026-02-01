using System;
using System.Drawing;
using System.Windows.Forms;
using Shop_Management_System_2._0.Product;
using Shop_Management_System_2._0.Customer;
using Shop_Management_System_2._0.Orders;

namespace Shop_Management_System_2._0
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            CustomizeForm();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form properties
            this.ClientSize = new Size(800, 600);
            this.Text = "Shop Management System";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 240, 240);

            // Header Panel
            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(46, 125, 50)
            };

            Label titleLabel = new Label
            {
                Text = "SHOP MANAGEMENT SYSTEM",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(800, 80),
                TextAlign = ContentAlignment.MiddleCenter
            };
            headerPanel.Controls.Add(titleLabel);
            this.Controls.Add(headerPanel);

            // Main Panel for buttons
            Panel mainPanel = new Panel
            {
                Location = new Point(100, 150),
                Size = new Size(600, 400)
            };

            // Product Management Button
            Button btnProduct = CreateMenuButton("Product Management", 0);
            btnProduct.Click += BtnProduct_Click;
            mainPanel.Controls.Add(btnProduct);

            // Customer Management Button
            Button btnCustomer = CreateMenuButton("Customer Management", 1);
            btnCustomer.Click += BtnCustomer_Click;
            mainPanel.Controls.Add(btnCustomer);

            // Create New Sale Button
            Button btnNewSale = CreateMenuButton("Create New Sale", 2);
            btnNewSale.Click += BtnNewSale_Click;
            mainPanel.Controls.Add(btnNewSale);

            // View Order History Button
            Button btnOrderHistory = CreateMenuButton("View Order History", 3);
            btnOrderHistory.Click += BtnOrderHistory_Click;
            mainPanel.Controls.Add(btnOrderHistory);

            // Exit Button
            Button btnExit = CreateMenuButton("Exit Application", 4);
            btnExit.BackColor = Color.FromArgb(198, 40, 40);
            btnExit.Click += BtnExit_Click;
            mainPanel.Controls.Add(btnExit);

            this.Controls.Add(mainPanel);
            this.ResumeLayout(false);
        }

        private Button CreateMenuButton(string text, int index)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new Point(150, index * 70),
                Size = new Size(300, 55),
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                BackColor = Color.FromArgb(66, 165, 245),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 150, 243);
            return btn;
        }

        private void CustomizeForm()
        {
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }

        private void BtnProduct_Click(object sender, EventArgs e)
        {
            ProductForm productForm = new ProductForm();
            productForm.ShowDialog();
        }

        private void BtnCustomer_Click(object sender, EventArgs e)
        {
            CustomerForm customerForm = new CustomerForm();
            customerForm.ShowDialog();
        }

        private void BtnNewSale_Click(object sender, EventArgs e)
        {
            OrderForm orderForm = new OrderForm();
            orderForm.ShowDialog();
        }

        private void BtnOrderHistory_Click(object sender, EventArgs e)
        {
            OrderHistoryForm orderHistoryForm = new OrderHistoryForm();
            orderHistoryForm.ShowDialog();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit?",
                "Exit Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}