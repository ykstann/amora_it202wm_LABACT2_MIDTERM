using System;
using System.Drawing;
using System.Windows.Forms;

namespace HospitalManagementSystem
{
    public partial class HospitalDashboard : Form
    {
        public HospitalDashboard()
        {
            InitializeComponent();
            this.Text = "Hospital Management System - Dashboard";
            this.IsMdiContainer = true;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(230, 240, 255);
        }

        // ─── MenuStrip: File ───────────────────────────────────────────
        private void newPatientToolStripMenuItem_Click(object sender, EventArgs e)
            => OpenChildForm(new PatientForm());

        private void newDoctorToolStripMenuItem_Click(object sender, EventArgs e)
            => OpenChildForm(new DoctorForm());

        private void newBillingToolStripMenuItem_Click(object sender, EventArgs e)
            => OpenChildForm(new BillingForm());

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to exit?", "Exit",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit();
        }

        // ─── MenuStrip: Window ─────────────────────────────────────────
        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
            => this.LayoutMdi(MdiLayout.Cascade);

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
            => this.LayoutMdi(MdiLayout.TileHorizontal);

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
            => this.LayoutMdi(MdiLayout.TileVertical);

        // ─── ToolStrip Buttons ─────────────────────────────────────────
        private void btnPatient_Click(object sender, EventArgs e)
            => OpenChildForm(new PatientForm());

        private void btnDoctor_Click(object sender, EventArgs e)
            => OpenChildForm(new DoctorForm());

        private void btnBilling_Click(object sender, EventArgs e)
            => OpenChildForm(new BillingForm());

        private void btnArrangeWindows_Click(object sender, EventArgs e)
            => this.LayoutMdi(MdiLayout.Cascade);

        // ─── ContextMenuStrip ──────────────────────────────────────────
        private void openPatientFormToolStripMenuItem_Click(object sender, EventArgs e)
            => OpenChildForm(new PatientForm());

        private void openDoctorFormToolStripMenuItem_Click(object sender, EventArgs e)
            => OpenChildForm(new DoctorForm());

        private void closeAllWindowsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
                child.Close();
        }

        // ─── Helper ────────────────────────────────────────────────────
        private void OpenChildForm(Form childForm)
        {
            childForm.MdiParent = this;
            childForm.Show();
        }
    }
}
