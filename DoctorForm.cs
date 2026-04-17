using System;
using System.Drawing;
using System.Windows.Forms;

namespace HospitalManagementSystem
{
    public class DoctorForm : Form
    {
        private TextBox txtDoctorName;
        private ComboBox cmbSpecialization;
        private Button btnSave, btnClear;

        public DoctorForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Doctor Profile";
            this.Size = new Size(450, 340);
            this.BackColor = Color.White;
            this.StartPosition = FormStartPosition.Manual;

            // ── Title Panel ────────────────────────────────────────────
            Panel titlePanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.FromArgb(0, 153, 76)
            };
            Label lblTitle = new Label
            {
                Text = "👨‍⚕️  Doctor Profile Form",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };
            titlePanel.Controls.Add(lblTitle);

            // ── Layout ─────────────────────────────────────────────────
            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 4,
                Padding = new Padding(20),
                BackColor = Color.White
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Action<string, int> addLabel = (text, row) =>
            {
                layout.Controls.Add(new Label
                {
                    Text = text,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(50, 50, 80),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft
                }, 0, row);
            };

            // Doctor Name
            addLabel("Doctor Name:", 0);
            txtDoctorName = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(245, 255, 250)
            };
            layout.Controls.Add(txtDoctorName, 1, 0);

            // Specialization
            addLabel("Specialization:", 1);
            cmbSpecialization = new ComboBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(245, 255, 250)
            };
            cmbSpecialization.Items.AddRange(new string[]
            {
                "General Medicine", "Cardiology", "Dermatology",
                "Neurology", "Orthopedics", "Pediatrics",
                "Psychiatry", "Radiology", "Surgery", "Urology"
            });
            cmbSpecialization.SelectedIndex = 0;
            layout.Controls.Add(cmbSpecialization, 1, 1);

            // Buttons
            FlowLayoutPanel btnPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, 6, 0, 0),
                BackColor = Color.White
            };

            btnSave = new Button
            {
                Text = "💾  Save Profile",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 153, 76),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(145, 36),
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
            layout.Controls.Add(btnPanel, 0, 3);
            layout.SetColumnSpan(btnPanel, 2);

            this.Controls.Add(layout);
            this.Controls.Add(titlePanel);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDoctorName.Text))
            {
                MessageBox.Show("Please enter the doctor's name.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show($"Doctor profile saved!\n\nName: {txtDoctorName.Text}\nSpecialization: {cmbSpecialization.SelectedItem}",
                "Profile Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtDoctorName.Clear();
            cmbSpecialization.SelectedIndex = 0;
            txtDoctorName.Focus();
        }
    }
}
