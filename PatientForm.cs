using System;
using System.Drawing;
using System.Windows.Forms;

namespace HospitalManagementSystem
{
    public class PatientForm : Form
    {
        // ── Fields ─────────────────────────────────────────────────────
        private TextBox txtName, txtAge, txtAddress, txtDiagnosis;
        private Button btnSave, btnClear;
        private Label lblTitle;

        public PatientForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Patient Record";
            this.Size = new Size(480, 420);
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.StartPosition = FormStartPosition.Manual;

            // ── Title Bar ──────────────────────────────────────────────
            Panel titlePanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.FromArgb(0, 102, 204)
            };
            lblTitle = new Label
            {
                Text = "🧑  Patient Record Form",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };
            titlePanel.Controls.Add(lblTitle);

            // ── Layout Panel ───────────────────────────────────────────
            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 6,
                Padding = new Padding(20),
                BackColor = Color.White
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            // Row heights
            for (int i = 0; i < 5; i++)
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Helper to add a label
            Action<string, int> addLabel = (text, row) =>
            {
                var lbl = new Label
                {
                    Text = text,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(50, 50, 80),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft
                };
                layout.Controls.Add(lbl, 0, row);
            };

            // Helper to create a textbox
            Func<TextBox> makeBox = () => new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(245, 248, 255)
            };

            // Patient Name
            addLabel("Patient Name:", 0);
            txtName = makeBox(); layout.Controls.Add(txtName, 1, 0);

            // Age
            addLabel("Age:", 1);
            txtAge = makeBox(); layout.Controls.Add(txtAge, 1, 1);

            // Address
            addLabel("Address:", 2);
            txtAddress = makeBox(); layout.Controls.Add(txtAddress, 1, 2);

            // Diagnosis
            addLabel("Diagnosis:", 3);
            txtDiagnosis = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(245, 248, 255),
                Multiline = true,
                Height = 60
            };
            layout.Controls.Add(txtDiagnosis, 1, 3);
            layout.SetRowSpan(txtDiagnosis, 2);

            // Buttons row
            FlowLayoutPanel btnPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, 8, 0, 0),
                BackColor = Color.White
            };

            btnSave = new Button
            {
                Text = "💾  Save Record",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 153, 76),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(150, 36),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            btnClear = new Button
            {
                Text = "🗑  Clear",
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
            layout.Controls.Add(btnPanel, 0, 5);
            layout.SetColumnSpan(btnPanel, 2);

            this.Controls.Add(layout);
            this.Controls.Add(titlePanel);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter the patient's name.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show($"Patient record saved!\n\nName: {txtName.Text}\nAge: {txtAge.Text}\nDiagnosis: {txtDiagnosis.Text}",
                "Record Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtName.Clear(); txtAge.Clear();
            txtAddress.Clear(); txtDiagnosis.Clear();
            txtName.Focus();
        }
    }
}
