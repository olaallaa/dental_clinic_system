using System;
using System.Windows.Forms;

namespace SmileDentalClinic
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private MenuStrip menuStrip;
        private ToolStripMenuItem patientMenu;
        private ToolStripMenuItem patientManagementToolStripMenuItem;
        private ToolStripMenuItem patientHistoryToolStripMenuItem;
        private ToolStripMenuItem appointmentMenu;
        private ToolStripMenuItem bookAppointmentToolStripMenuItem;
        private ToolStripMenuItem modifyAppointmentToolStripMenuItem;
        private ToolStripMenuItem cancelAppointmentToolStripMenuItem;
        private ToolStripMenuItem treatmentMenu;
        private ToolStripMenuItem recordVisitToolStripMenuItem;
        private ToolStripMenuItem manageTreatmentsToolStripMenuItem;
        private ToolStripMenuItem billingMenu;
        private ToolStripMenuItem generateInvoiceToolStripMenuItem;
        private ToolStripMenuItem paymentRecordsToolStripMenuItem;
        private ToolStripMenuItem reportsMenu;
        private ToolStripMenuItem dailyAppointmentsToolStripMenuItem;
        private ToolStripMenuItem dailyRevenueToolStripMenuItem;
        private ToolStripMenuItem patientHistoryReportToolStripMenuItem;

        private Panel pnlDashboard;
        private Label lblDashboardTitle;
        private Panel pnlTotalPatients;
        private Panel pnlTodayAppointments;
        private Panel pnlTodayRevenue;
        private Panel pnlPendingInvoices;
        private GroupBox grpRecentActivity;
        private DataGridView dgvRecentActivity;
        private GroupBox grpTopTreatments;
        private DataGridView dgvTopTreatments;
        private GroupBox grpAppointmentStatus;
        private DataGridView dgvAppointmentStatus;
        private Timer autoRefreshTimer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip = new MenuStrip();
            this.patientMenu = new ToolStripMenuItem();
            this.patientManagementToolStripMenuItem = new ToolStripMenuItem();
            this.patientHistoryToolStripMenuItem = new ToolStripMenuItem();
            this.appointmentMenu = new ToolStripMenuItem();
            this.bookAppointmentToolStripMenuItem = new ToolStripMenuItem();
            this.modifyAppointmentToolStripMenuItem = new ToolStripMenuItem();
            this.cancelAppointmentToolStripMenuItem = new ToolStripMenuItem();
            this.treatmentMenu = new ToolStripMenuItem();
            this.recordVisitToolStripMenuItem = new ToolStripMenuItem();
            this.manageTreatmentsToolStripMenuItem = new ToolStripMenuItem();
            this.billingMenu = new ToolStripMenuItem();
            this.generateInvoiceToolStripMenuItem = new ToolStripMenuItem();
            this.paymentRecordsToolStripMenuItem = new ToolStripMenuItem();
            this.reportsMenu = new ToolStripMenuItem();
            this.dailyAppointmentsToolStripMenuItem = new ToolStripMenuItem();
            this.dailyRevenueToolStripMenuItem = new ToolStripMenuItem();
            this.patientHistoryReportToolStripMenuItem = new ToolStripMenuItem();

            this.pnlDashboard = new Panel();
            this.lblDashboardTitle = new Label();
            this.autoRefreshTimer = new Timer(this.components);
            this.pnlTotalPatients = new Panel();
            this.pnlTodayAppointments = new Panel();
            this.pnlTodayRevenue = new Panel();
            this.pnlPendingInvoices = new Panel();
            this.grpRecentActivity = new GroupBox();
            this.dgvRecentActivity = new DataGridView();
            this.grpTopTreatments = new GroupBox();
            this.dgvTopTreatments = new DataGridView();
            this.grpAppointmentStatus = new GroupBox();
            this.dgvAppointmentStatus = new DataGridView();

            // menuStrip
            this.menuStrip.Items.AddRange(new ToolStripItem[] {
                this.patientMenu,
                this.appointmentMenu,
                this.treatmentMenu,
                this.billingMenu,
                this.reportsMenu});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1200, 28);
            this.menuStrip.TabIndex = 0;

            // patientMenu
            this.patientMenu.DropDownItems.AddRange(new ToolStripItem[] {
                this.patientManagementToolStripMenuItem,
                this.patientHistoryToolStripMenuItem});
            this.patientMenu.Name = "patientMenu";
            this.patientMenu.Size = new System.Drawing.Size(136, 24);
            this.patientMenu.Text = "Patient Management";

            this.patientManagementToolStripMenuItem.Name = "patientManagementToolStripMenuItem";
            this.patientManagementToolStripMenuItem.Size = new System.Drawing.Size(200, 26);
            this.patientManagementToolStripMenuItem.Text = "Add/Edit/Search Patient";
            this.patientManagementToolStripMenuItem.Click += new EventHandler(this.patientManagementToolStripMenuItem_Click);

            this.patientHistoryToolStripMenuItem.Name = "patientHistoryToolStripMenuItem";
            this.patientHistoryToolStripMenuItem.Size = new System.Drawing.Size(200, 26);
            this.patientHistoryToolStripMenuItem.Text = "View Patient History";
            this.patientHistoryToolStripMenuItem.Click += new EventHandler(this.patientHistoryToolStripMenuItem_Click);

            // appointmentMenu
            this.appointmentMenu.DropDownItems.AddRange(new ToolStripItem[] {
                this.bookAppointmentToolStripMenuItem,
                this.modifyAppointmentToolStripMenuItem,
                this.cancelAppointmentToolStripMenuItem});
            this.appointmentMenu.Name = "appointmentMenu";
            this.appointmentMenu.Size = new System.Drawing.Size(108, 24);
            this.appointmentMenu.Text = "Appointments";

            this.bookAppointmentToolStripMenuItem.Name = "bookAppointmentToolStripMenuItem";
            this.bookAppointmentToolStripMenuItem.Size = new System.Drawing.Size(210, 26);
            this.bookAppointmentToolStripMenuItem.Text = "Book Appointment";
            this.bookAppointmentToolStripMenuItem.Click += new EventHandler(this.bookAppointmentToolStripMenuItem_Click);

            this.modifyAppointmentToolStripMenuItem.Name = "modifyAppointmentToolStripMenuItem";
            this.modifyAppointmentToolStripMenuItem.Size = new System.Drawing.Size(210, 26);
            this.modifyAppointmentToolStripMenuItem.Text = "Modify Appointment";
            this.modifyAppointmentToolStripMenuItem.Click += new EventHandler(this.modifyAppointmentToolStripMenuItem_Click);

            this.cancelAppointmentToolStripMenuItem.Name = "cancelAppointmentToolStripMenuItem";
            this.cancelAppointmentToolStripMenuItem.Size = new System.Drawing.Size(210, 26);
            this.cancelAppointmentToolStripMenuItem.Text = "Cancel Appointment";
            this.cancelAppointmentToolStripMenuItem.Click += new EventHandler(this.cancelAppointmentToolStripMenuItem_Click);

            // treatmentMenu
            this.treatmentMenu.DropDownItems.AddRange(new ToolStripItem[] {
                this.recordVisitToolStripMenuItem,
                this.manageTreatmentsToolStripMenuItem});
            this.treatmentMenu.Name = "treatmentMenu";
            this.treatmentMenu.Size = new System.Drawing.Size(140, 24);
            this.treatmentMenu.Text = "Treatment & Visits";

            this.recordVisitToolStripMenuItem.Name = "recordVisitToolStripMenuItem";
            this.recordVisitToolStripMenuItem.Size = new System.Drawing.Size(210, 26);
            this.recordVisitToolStripMenuItem.Text = "Record Visit";
            this.recordVisitToolStripMenuItem.Click += new EventHandler(this.recordVisitToolStripMenuItem_Click);

            this.manageTreatmentsToolStripMenuItem.Name = "manageTreatmentsToolStripMenuItem";
            this.manageTreatmentsToolStripMenuItem.Size = new System.Drawing.Size(210, 26);
            this.manageTreatmentsToolStripMenuItem.Text = "Manage Treatment Types";
            this.manageTreatmentsToolStripMenuItem.Click += new EventHandler(this.manageTreatmentsToolStripMenuItem_Click);

            // billingMenu
            this.billingMenu.DropDownItems.AddRange(new ToolStripItem[] {
                this.generateInvoiceToolStripMenuItem,
                this.paymentRecordsToolStripMenuItem});
            this.billingMenu.Name = "billingMenu";
            this.billingMenu.Size = new System.Drawing.Size(63, 24);
            this.billingMenu.Text = "Billing";

            this.generateInvoiceToolStripMenuItem.Name = "generateInvoiceToolStripMenuItem";
            this.generateInvoiceToolStripMenuItem.Size = new System.Drawing.Size(200, 26);
            this.generateInvoiceToolStripMenuItem.Text = "Generate Invoice";
            this.generateInvoiceToolStripMenuItem.Click += new EventHandler(this.generateInvoiceToolStripMenuItem_Click);

            this.paymentRecordsToolStripMenuItem.Name = "paymentRecordsToolStripMenuItem";
            this.paymentRecordsToolStripMenuItem.Size = new System.Drawing.Size(200, 26);
            this.paymentRecordsToolStripMenuItem.Text = "Payment Records";
            this.paymentRecordsToolStripMenuItem.Click += new EventHandler(this.paymentRecordsToolStripMenuItem_Click);

            // reportsMenu
            this.reportsMenu.DropDownItems.AddRange(new ToolStripItem[] {
                this.dailyAppointmentsToolStripMenuItem,
                this.dailyRevenueToolStripMenuItem,
                this.patientHistoryReportToolStripMenuItem});
            this.reportsMenu.Name = "reportsMenu";
            this.reportsMenu.Size = new System.Drawing.Size(68, 24);
            this.reportsMenu.Text = "Reports";

            this.dailyAppointmentsToolStripMenuItem.Name = "dailyAppointmentsToolStripMenuItem";
            this.dailyAppointmentsToolStripMenuItem.Size = new System.Drawing.Size(210, 26);
            this.dailyAppointmentsToolStripMenuItem.Text = "Daily Appointments";
            this.dailyAppointmentsToolStripMenuItem.Click += new EventHandler(this.dailyAppointmentsToolStripMenuItem_Click);

            this.dailyRevenueToolStripMenuItem.Name = "dailyRevenueToolStripMenuItem";
            this.dailyRevenueToolStripMenuItem.Size = new System.Drawing.Size(210, 26);
            this.dailyRevenueToolStripMenuItem.Text = "Daily Revenue";
            this.dailyRevenueToolStripMenuItem.Click += new EventHandler(this.dailyRevenueToolStripMenuItem_Click);

            this.patientHistoryReportToolStripMenuItem.Name = "patientHistoryReportToolStripMenuItem";
            this.patientHistoryReportToolStripMenuItem.Size = new System.Drawing.Size(210, 26);
            this.patientHistoryReportToolStripMenuItem.Text = "Patient History";
            this.patientHistoryReportToolStripMenuItem.Click += new EventHandler(this.patientHistoryReportToolStripMenuItem_Click);

            // Dashboard Panel
            this.pnlDashboard.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.pnlDashboard.Dock = DockStyle.Fill;
            this.pnlDashboard.Location = new System.Drawing.Point(0, 28);
            this.pnlDashboard.Name = "pnlDashboard";
            this.pnlDashboard.Size = new System.Drawing.Size(1200, 740);

            // Dashboard Title
            this.lblDashboardTitle.Text = "📊 CLINIC DASHBOARD";
            this.lblDashboardTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblDashboardTitle.ForeColor = System.Drawing.Color.FromArgb(26, 26, 46);
            this.lblDashboardTitle.Location = new System.Drawing.Point(20, 15);
            this.lblDashboardTitle.Size = new System.Drawing.Size(400, 40);
            this.pnlDashboard.Controls.Add(this.lblDashboardTitle);

            // Stats Cards
            this.pnlTotalPatients.BackColor = System.Drawing.Color.White;
            this.pnlTotalPatients.Location = new System.Drawing.Point(20, 70);
            this.pnlTotalPatients.Size = new System.Drawing.Size(220, 110);
            this.pnlDashboard.Controls.Add(this.pnlTotalPatients);

            this.pnlTodayAppointments.BackColor = System.Drawing.Color.White;
            this.pnlTodayAppointments.Location = new System.Drawing.Point(260, 70);
            this.pnlTodayAppointments.Size = new System.Drawing.Size(220, 110);
            this.pnlDashboard.Controls.Add(this.pnlTodayAppointments);

            this.pnlTodayRevenue.BackColor = System.Drawing.Color.White;
            this.pnlTodayRevenue.Location = new System.Drawing.Point(500, 70);
            this.pnlTodayRevenue.Size = new System.Drawing.Size(220, 110);
            this.pnlDashboard.Controls.Add(this.pnlTodayRevenue);

            this.pnlPendingInvoices.BackColor = System.Drawing.Color.White;
            this.pnlPendingInvoices.Location = new System.Drawing.Point(740, 70);
            this.pnlPendingInvoices.Size = new System.Drawing.Size(220, 110);
            this.pnlDashboard.Controls.Add(this.pnlPendingInvoices);

            // Refresh Button
            Button btnRefresh = new Button();
            btnRefresh.Text = "🔄 Refresh Dashboard";
            btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F);
            btnRefresh.BackColor = System.Drawing.Color.FromArgb(67, 97, 238);
            btnRefresh.ForeColor = System.Drawing.Color.White;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Size = new System.Drawing.Size(160, 35);
            btnRefresh.Location = new System.Drawing.Point(1000, 20);
            btnRefresh.Click += new EventHandler(this.btnRefresh_Click);
            this.pnlDashboard.Controls.Add(btnRefresh);

            // Auto-refresh Timer
            this.autoRefreshTimer.Interval = 30000;
            this.autoRefreshTimer.Tick += new EventHandler(this.autoRefreshTimer_Tick);
            this.autoRefreshTimer.Start();

            // Recent Activity
            this.grpRecentActivity.Text = "📋 Recent Activity (Last 7 Days)";
            this.grpRecentActivity.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpRecentActivity.Location = new System.Drawing.Point(20, 200);
            this.grpRecentActivity.Size = new System.Drawing.Size(380, 280);
            this.dgvRecentActivity.Dock = DockStyle.Fill;
            this.dgvRecentActivity.AllowUserToAddRows = false;
            this.dgvRecentActivity.ReadOnly = true;
            this.dgvRecentActivity.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.grpRecentActivity.Controls.Add(this.dgvRecentActivity);
            this.pnlDashboard.Controls.Add(this.grpRecentActivity);

            // Top Treatments
            this.grpTopTreatments.Text = "🏆 Most Popular Treatments";
            this.grpTopTreatments.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpTopTreatments.Location = new System.Drawing.Point(410, 200);
            this.grpTopTreatments.Size = new System.Drawing.Size(350, 280);
            this.dgvTopTreatments.Dock = DockStyle.Fill;
            this.dgvTopTreatments.AllowUserToAddRows = false;
            this.dgvTopTreatments.ReadOnly = true;
            this.dgvTopTreatments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.grpTopTreatments.Controls.Add(this.dgvTopTreatments);
            this.pnlDashboard.Controls.Add(this.grpTopTreatments);

            // Appointment Status
            this.grpAppointmentStatus.Text = "📊 Appointment Status Distribution";
            this.grpAppointmentStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpAppointmentStatus.Location = new System.Drawing.Point(770, 200);
            this.grpAppointmentStatus.Size = new System.Drawing.Size(400, 280);
            this.dgvAppointmentStatus.Dock = DockStyle.Fill;
            this.dgvAppointmentStatus.AllowUserToAddRows = false;
            this.dgvAppointmentStatus.ReadOnly = true;
            this.dgvAppointmentStatus.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.grpAppointmentStatus.Controls.Add(this.dgvAppointmentStatus);
            this.pnlDashboard.Controls.Add(this.grpAppointmentStatus);

            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 768);
            this.Controls.Add(this.pnlDashboard);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.Name = "MainForm";
            this.Text = "Smile Dental Clinic System";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.Load += new EventHandler(this.MainForm_Load);

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}