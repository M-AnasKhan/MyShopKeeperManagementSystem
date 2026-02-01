using System;
using System.Drawing;
using System.Windows.Forms;
using Shop_Management_System_2._0.Customer;

namespace Shop_Management_System_2._0
{
    public partial class CustomerForm : Form
    {
        private CustomerService _service = new CustomerService();
        private DataGridView dgvCustomers;
        private TextBox txtName, txtPhone, txtAge, txtAddress;
        private Button btnAdd, btnUpdate, btnDelete, btnRefresh;

        public CustomerForm()
        {
            InitializeComponent();
            LoadCustomers();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.ClientSize = new Size(900, 600);
            this.Text = "Customer Management";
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
                Text = "CUSTOMER MANAGEMENT",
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
            Label lblName = new Label { Text = "Customer Name:", Location = new Point(20, 20), AutoSize = true };
            txtName = new TextBox { Location = new Point(20, 45), Size = new Size(180, 25) };
            inputPanel.Controls.AddRange(new Control[] { lblName, txtName });

            // Phone
            Label lblPhone = new Label { Text = "Phone:", Location = new Point(220, 20), AutoSize = true };
            txtPhone = new TextBox { Location = new Point(220, 45), Size = new Size(150, 25) };
            inputPanel.Controls.AddRange(new Control[] { lblPhone, txtPhone });

            // Age
            Label lblAge = new Label { Text = "Age:", Location = new Point(390, 20), AutoSize = true };
            txtAge = new TextBox { Location = new Point(390, 45), Size = new Size(80, 25) };
            inputPanel.Controls.AddRange(new Control[] { lblAge, txtAge });

            // Address
            Label lblAddress = new Label { Text = "Address:", Location = new Point(490, 20), AutoSize = true };
            txtAddress = new TextBox { Location = new Point(490, 45), Size = new Size(220, 25) };
            inputPanel.Controls.AddRange(new Control[] { lblAddress, txtAddress });

            // Buttons
            btnAdd = CreateButton("Add", new Point(20, 80), Color.FromArgb(76, 175, 80));
            btnAdd.Click += BtnAdd_Click;

            btnUpdate = CreateButton("Update", new Point(140, 80), Color.FromArgb(255, 152, 0));
            btnUpdate.Click += BtnUpdate_Click;

            btnDelete = CreateButton("Delete", new Point(260, 80), Color.FromArgb(244, 67, 54));
            btnDelete.Click += BtnDelete_Click;

            btnRefresh = CreateButton("Refresh", new Point(380, 80), Color.FromArgb(96, 125, 139));
            btnRefresh.Click += (s, e) => LoadCustomers();

            inputPanel.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnRefresh });
            this.Controls.Add(inputPanel);

            // DataGridView
            dgvCustomers = new DataGridView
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
            dgvCustomers.CellClick += DgvCustomers_CellClick;
            this.Controls.Add(dgvCustomers);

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

        private void LoadCustomers()
        {
            try
            {
                var customers = _service.getAll();
                dgvCustomers.DataSource = null;
                dgvCustomers.DataSource = customers;

                if (dgvCustomers.Columns.Count > 0)
                {
                    dgvCustomers.Columns["Name"].HeaderText = "Customer Name";
                    dgvCustomers.Columns["Phone"].HeaderText = "Phone Number";
                    dgvCustomers.Columns["Age"].HeaderText = "Age";
                    dgvCustomers.Columns["Address"].HeaderText = "Address";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading customers: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
                txtName.Text = row.Cells["Name"].Value?.ToString();
                txtPhone.Text = row.Cells["Phone"].Value?.ToString();
                txtAge.Text = row.Cells["Age"].Value?.ToString();
                txtAddress.Text = row.Cells["Address"].Value?.ToString();
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Please enter customer name", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                CustomerModel customer = new CustomerModel(
                    txtName.Text,
                    txtPhone.Text,
                    int.Parse(txtAge.Text),
                    txtAddress.Text
                );

                _service.save(customer);
                MessageBox.Show("Customer added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                LoadCustomers();
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter a valid age", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    MessageBox.Show("Please select a customer to update", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_service.update(txtName.Text, txtPhone.Text, int.Parse(txtAge.Text), txtAddress.Text))
                {
                    MessageBox.Show("Customer updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadCustomers();
                }
                else
                {
                    MessageBox.Show("Customer not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    MessageBox.Show("Please select a customer to delete", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this customer?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    if (_service.delete(txtName.Text))
                    {
                        MessageBox.Show("Customer deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputs();
                        LoadCustomers();
                    }
                    else
                    {
                        MessageBox.Show("Customer not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            txtPhone.Clear();
            txtAge.Clear();
            txtAddress.Clear();
        }
    }
}