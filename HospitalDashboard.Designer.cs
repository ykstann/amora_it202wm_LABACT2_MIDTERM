using System;
using System.Drawing;
using System.Windows.Forms;

namespace HospitalManagementSystem
{
    partial class HospitalDashboard
    {
        private System.ComponentModel.IContainer components = null;

        
        private MenuStrip menuStrip;
        private ToolStrip toolStrip;
        private ContextMenuStrip contextMenuStrip;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;

      
        private ToolStripMenuItem fileMenu, windowMenu;
        private ToolStripMenuItem newPatientToolStripMenuItem;
        private ToolStripMenuItem newDoctorToolStripMenuItem;
        private ToolStripMenuItem newBillingToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem cascadeToolStripMenuItem;
        private ToolStripMenuItem tileHorizontalToolStripMenuItem;
        private ToolStripMenuItem tileVerticalToolStripMenuItem;

     
        private ToolStripButton btnPatient;
        private ToolStripButton btnDoctor;
        private ToolStripButton btnBilling;
        private ToolStripButton btnArrangeWindows;

    
        private ToolStripMenuItem openPatientFormToolStripMenuItem;
        private ToolStripMenuItem openDoctorFormToolStripMenuItem;
        private ToolStripMenuItem closeAllWindowsToolStripMenuItem;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

          
            menuStrip = new MenuStrip();
            menuStrip.BackColor = Color.FromArgb(0, 102, 204);
            menuStrip.ForeColor = Color.White;
            menuStrip.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            fileMenu = new ToolStripMenuItem("📁  File");
            fileMenu.ForeColor = Color.White;

            newPatientToolStripMenuItem  = new ToolStripMenuItem("🧑  New Patient");
            newDoctorToolStripMenuItem   = new ToolStripMenuItem("👨‍⚕️  New Doctor");
            newBillingToolStripMenuItem  = new ToolStripMenuItem("💳  New Billing");
            exitToolStripMenuItem        = new ToolStripMenuItem("🚪  Exit");

            newPatientToolStripMenuItem.Click  += newPatientToolStripMenuItem_Click;
            newDoctorToolStripMenuItem.Click   += newDoctorToolStripMenuItem_Click;
            newBillingToolStripMenuItem.Click  += newBillingToolStripMenuItem_Click;
            exitToolStripMenuItem.Click        += exitToolStripMenuItem_Click;

            fileMenu.DropDownItems.AddRange(new ToolStripItem[]
            {
                newPatientToolStripMenuItem,
                newDoctorToolStripMenuItem,
                newBillingToolStripMenuItem,
                new ToolStripSeparator(),
                exitToolStripMenuItem
            });

            windowMenu = new ToolStripMenuItem("🪟  Window");
            windowMenu.ForeColor = Color.White;

            cascadeToolStripMenuItem       = new ToolStripMenuItem("Cascade");
            tileHorizontalToolStripMenuItem = new ToolStripMenuItem("Tile Horizontal");
            tileVerticalToolStripMenuItem   = new ToolStripMenuItem("Tile Vertical");

            cascadeToolStripMenuItem.Click       += cascadeToolStripMenuItem_Click;
            tileHorizontalToolStripMenuItem.Click += tileHorizontalToolStripMenuItem_Click;
            tileVerticalToolStripMenuItem.Click   += tileVerticalToolStripMenuItem_Click;

            windowMenu.DropDownItems.AddRange(new ToolStripItem[]
            {
                cascadeToolStripMenuItem,
                tileHorizontalToolStripMenuItem,
                tileVerticalToolStripMenuItem
            });

            menuStrip.Items.AddRange(new ToolStripItem[] { fileMenu, windowMenu });

            
            toolStrip = new ToolStrip();
            toolStrip.BackColor = Color.FromArgb(51, 153, 255);
            toolStrip.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip.Padding = new Padding(4, 2, 4, 2);

            btnPatient = new ToolStripButton("🧑  Patient Form")
            {
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 102, 204),
                DisplayStyle = ToolStripItemDisplayStyle.Text,
                Margin = new Padding(2)
            };
            btnDoctor = new ToolStripButton("👨‍⚕️  Doctor Form")
            {
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 153, 76),
                DisplayStyle = ToolStripItemDisplayStyle.Text,
                Margin = new Padding(2)
            };
            btnBilling = new ToolStripButton("💳  Billing Form")
            {
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(204, 102, 0),
                DisplayStyle = ToolStripItemDisplayStyle.Text,
                Margin = new Padding(2)
            };
            btnArrangeWindows = new ToolStripButton("🪟  Arrange Windows")
            {
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(102, 0, 204),
                DisplayStyle = ToolStripItemDisplayStyle.Text,
                Margin = new Padding(2)
            };

            btnPatient.Click        += btnPatient_Click;
            btnDoctor.Click         += btnDoctor_Click;
            btnBilling.Click        += btnBilling_Click;
            btnArrangeWindows.Click += btnArrangeWindows_Click;

            toolStrip.Items.AddRange(new ToolStripItem[]
            {
                btnPatient,
                new ToolStripSeparator(),
                btnDoctor,
                new ToolStripSeparator(),
                btnBilling,
                new ToolStripSeparator(),
                btnArrangeWindows
            });

           
            contextMenuStrip = new ContextMenuStrip(components);
            contextMenuStrip.Font = new Font("Segoe UI", 9.5F);

            openPatientFormToolStripMenuItem = new ToolStripMenuItem("🧑  Open Patient Form");
            openDoctorFormToolStripMenuItem  = new ToolStripMenuItem("👨‍⚕️  Open Doctor Form");
            closeAllWindowsToolStripMenuItem = new ToolStripMenuItem("✖  Close All Windows");

            openPatientFormToolStripMenuItem.Click += openPatientFormToolStripMenuItem_Click;
            openDoctorFormToolStripMenuItem.Click  += openDoctorFormToolStripMenuItem_Click;
            closeAllWindowsToolStripMenuItem.Click += closeAllWindowsToolStripMenuItem_Click;

            contextMenuStrip.Items.AddRange(new ToolStripItem[]
            {
                openPatientFormToolStripMenuItem,
                openDoctorFormToolStripMenuItem,
                new ToolStripSeparator(),
                closeAllWindowsToolStripMenuItem
            });
            this.ContextMenuStrip = contextMenuStrip;

         
            statusStrip = new StatusStrip();
            statusStrip.BackColor = Color.FromArgb(0, 102, 204);
            lblStatus = new ToolStripStatusLabel("Hospital Management System  |  Ready")
            {
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F)
            };
            statusStrip.Items.Add(lblStatus);

        
            this.Controls.Add(menuStrip);
            this.Controls.Add(toolStrip);
            this.Controls.Add(statusStrip);
            this.MainMenuStrip = menuStrip;
        }
    }
}
