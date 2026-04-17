using System;
using System.Drawing;
using System.Windows.Forms;

namespace HospitalManagementSystem
{
    public class BillingForm : Form
    {
        private TextBox txtPatientName, txtAmount;
        private ComboBox cmbPaymentStatus;
        private Button btnSave, btnClear;

        public BillingForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Billing Record";
            this.Size = new Size(450, 360);
            this.BackColor = Color.White;
            this.StartPosition = FormStartPosition.Manual;

        
            Panel titlePanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.FromArgb(204, 102, 0)
            };
            Label lblTitle = new Label
            {
                Text = "Billing Record Form",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };
            titlePanel.Controls.Add(lblTitle);

        
            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 5,
                Padding = new Padding(20),
                BackColor = Color.White
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int i = 0; i < 4; i++)
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Action<string, int> addLabel = (text, row) =>
            {
                layout.Controls.Add(new Label
                {
                    Text = text,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(60, 40, 10),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft
                }, 0, row);
            };

        
            addLabel("Patient Name:", 0);
            txtPatientName = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(255, 250, 240)
            };
            layout.Controls.Add(txtPatientName, 1, 0);

          
            addLabel("Amount (₱):", 1);
            txtAmount = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(255, 250, 240)
            };
            layout.Controls.Add(txtAmount, 1, 1);

           
            addLabel("Payment Status:", 2);
            cmbPaymentStatus = new ComboBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(255, 250, 240)
            };
            cmbPaymentStatus.Items.AddRange(new string[]
            {
                "Pending", "Paid", "Partially Paid",
                "Insurance Claimed", "Overdue"
            });
            cmbPaymentStatus.SelectedIndex = 0;
            layout.Controls.Add(cmbPaymentStatus, 1, 2);

          
            FlowLayoutPanel btnPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, 6, 0, 0),
                BackColor = Color.White
            };

            btnSave = new Button
            {
                Text = "Save Record",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(204, 102, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(145, 36),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            btnClear = new Button
            {
                Text = "Clear",
                Font = new Font("Segoe UI", 10F),
                BackColor = Color.FromArgb(180, 180, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(100, 36),
                Cursor = Cursors.Hand
            };
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Click += BtnClear_Click;

            btnPanel.Controls.Add(btnSave);
            btnPanel.Controls.Add(btnClear);
            layout.Controls.Add(btnPanel, 0, 4);
            layout.SetColumnSpan(btnPanel, 2);

            this.Controls.Add(layout);
            this.Controls.Add(titlePanel);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPatientName.Text) ||
                string.IsNullOrWhiteSpace(txtAmount.Text))
            {
                MessageBox.Show("Please fill in all required fields.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(txtAmount.Text, out _))
            {
                MessageBox.Show("Please enter a valid amount.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show(
                $"Billing record saved!\n\nPatient: {txtPatientName.Text}\nAmount: ₱{decimal.Parse(txtAmount.Text):N2}\nStatus: {cmbPaymentStatus.SelectedItem}",
                "Record Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtPatientName.Clear();
            txtAmount.Clear();
            cmbPaymentStatus.SelectedIndex = 0;
            txtPatientName.Focus();
        }
    }
}
