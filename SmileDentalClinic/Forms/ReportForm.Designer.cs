namespace SmileDentalClinic.Forms.Reports
{
    partial class ReportForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabDashboard;
        private System.Windows.Forms.TabPage tabPatients;
        private System.Windows.Forms.TabPage tabFinancial;
        private System.Windows.Forms.TabPage tabAppointments;
        private System.Windows.Forms.Panel panelDashboard;
        private System.Windows.Forms.Label lblTotalPatients;
        private System.Windows.Forms.Label lblTotalDoctors;
        private System.Windows.Forms.Label lblTotalAppointments;
        private System.Windows.Forms.Label lblTotalRevenue;
        private System.Windows.Forms.DataGridView dgvPatientReport;
        private System.Windows.Forms.DataGridView dgvFinancialReport;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.Label lblEndDate;
        private System.Windows.Forms.Label lblPeriodRevenue;
        private System.Windows.Forms.Label lblPeriodInvoices;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnExportPatients;
        private System.Windows.Forms.Button btnExportFinancial;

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
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabDashboard = new System.Windows.Forms.TabPage();
            this.tabPatients = new System.Windows.Forms.TabPage();
            this.tabFinancial = new System.Windows.Forms.TabPage();
            this.tabAppointments = new System.Windows.Forms.TabPage();
            this.panelDashboard = new System.Windows.Forms.Panel();
            this.lblTotalPatients = new System.Windows.Forms.Label();
            this.lblTotalDoctors = new System.Windows.Forms.Label();
            this.lblTotalAppointments = new System.Windows.Forms.Label();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.dgvPatientReport = new System.Windows.Forms.DataGridView();
            this.dgvFinancialReport = new System.Windows.Forms.DataGridView();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.lblEndDate = new System.Windows.Forms.Label();
            this.lblPeriodRevenue = new System.Windows.Forms.Label();
            this.lblPeriodInvoices = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnExportPatients = new System.Windows.Forms.Button();
            this.btnExportFinancial = new System.Windows.Forms.Button();

            this.panelTop.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabDashboard.SuspendLayout();
            this.tabPatients.SuspendLayout();
            this.tabFinancial.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatientReport)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFinancialReport)).BeginInit();
            this.SuspendLayout();

            // panelTop
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Controls.Add(this.btnClose);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1000, 60);

            // lblTitle
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(200, 40);
            this.lblTitle.Text = "Reports";

            // btnClose
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(200, 50, 50);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(920, 12);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(60, 35);
            this.btnClose.Text = "✕";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // tabControl
            this.tabControl.Controls.Add(this.tabDashboard);
            this.tabControl.Controls.Add(this.tabPatients);
            this.tabControl.Controls.Add(this.tabFinancial);
            this.tabControl.Controls.Add(this.tabAppointments);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabControl.Location = new System.Drawing.Point(0, 60);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1000, 540);

            // tabDashboard
            this.tabDashboard.Controls.Add(this.panelDashboard);
            this.tabDashboard.Location = new System.Drawing.Point(4, 26);
            this.tabDashboard.Name = "tabDashboard";
            this.tabDashboard.Size = new System.Drawing.Size(992, 510);
            this.tabDashboard.Text = "Dashboard";
            this.tabDashboard.UseVisualStyleBackColor = true;

            // panelDashboard
            this.panelDashboard.Location = new System.Drawing.Point(20, 20);
            this.panelDashboard.Size = new System.Drawing.Size(950, 470);

            // Create stat cards
            CreateStatCard("Total Patients", 20, 20, ref this.lblTotalPatients);
            CreateStatCard("Total Doctors", 260, 20, ref this.lblTotalDoctors);
            CreateStatCard("Today's Appointments", 500, 20, ref this.lblTotalAppointments);
            CreateStatCard("Today's Revenue", 740, 20, ref this.lblTotalRevenue);

            // tabPatients
            this.tabPatients.Controls.Add(this.dgvPatientReport);
            this.tabPatients.Controls.Add(this.btnExportPatients);
            this.tabPatients.Location = new System.Drawing.Point(4, 26);
            this.tabPatients.Name = "tabPatients";
            this.tabPatients.Size = new System.Drawing.Size(992, 510);
            this.tabPatients.Text = "Patient Report";

            this.btnExportPatients.Text = "📊 Export to CSV";
            this.btnExportPatients.Location = new System.Drawing.Point(850, 15);
            this.btnExportPatients.Size = new System.Drawing.Size(120, 35);
            this.btnExportPatients.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnExportPatients.ForeColor = System.Drawing.Color.White;
            this.btnExportPatients.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportPatients.Click += new System.EventHandler(this.btnExportPatients_Click);

            this.dgvPatientReport.Location = new System.Drawing.Point(20, 60);
            this.dgvPatientReport.Size = new System.Drawing.Size(950, 430);
            this.dgvPatientReport.ReadOnly = true;
            this.dgvPatientReport.AllowUserToAddRows = false;
            this.dgvPatientReport.RowHeadersVisible = false;

            // tabFinancial
            this.tabFinancial.Controls.Add(this.lblStartDate);
            this.tabFinancial.Controls.Add(this.dtpStartDate);
            this.tabFinancial.Controls.Add(this.lblEndDate);
            this.tabFinancial.Controls.Add(this.dtpEndDate);
            this.tabFinancial.Controls.Add(this.btnRefresh);
            this.tabFinancial.Controls.Add(this.btnExportFinancial);
            this.tabFinancial.Controls.Add(this.dgvFinancialReport);
            this.tabFinancial.Controls.Add(this.lblPeriodRevenue);
            this.tabFinancial.Controls.Add(this.lblPeriodInvoices);
            this.tabFinancial.Location = new System.Drawing.Point(4, 26);
            this.tabFinancial.Name = "tabFinancial";
            this.tabFinancial.Size = new System.Drawing.Size(992, 510);
            this.tabFinancial.Text = "Financial Report";

            this.lblStartDate.Text = "Start Date:";
            this.lblStartDate.Location = new System.Drawing.Point(20, 20);
            this.lblStartDate.Size = new System.Drawing.Size(70, 25);
            this.dtpStartDate.Location = new System.Drawing.Point(95, 20);
            this.dtpStartDate.Size = new System.Drawing.Size(120, 25);

            this.lblEndDate.Text = "End Date:";
            this.lblEndDate.Location = new System.Drawing.Point(230, 20);
            this.lblEndDate.Size = new System.Drawing.Size(70, 25);
            this.dtpEndDate.Location = new System.Drawing.Point(305, 20);
            this.dtpEndDate.Size = new System.Drawing.Size(120, 25);
            this.dtpEndDate.ValueChanged += new System.EventHandler(this.dtpDateRange_ValueChanged);

            this.btnRefresh.Text = "↻ Refresh";
            this.btnRefresh.Location = new System.Drawing.Point(440, 17);
            this.btnRefresh.Size = new System.Drawing.Size(80, 30);
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.btnExportFinancial.Text = "📊 Export to CSV";
            this.btnExportFinancial.Location = new System.Drawing.Point(850, 15);
            this.btnExportFinancial.Size = new System.Drawing.Size(120, 35);
            this.btnExportFinancial.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnExportFinancial.ForeColor = System.Drawing.Color.White;
            this.btnExportFinancial.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportFinancial.Click += new System.EventHandler(this.btnExportFinancial_Click);

            this.dgvFinancialReport.Location = new System.Drawing.Point(20, 60);
            this.dgvFinancialReport.Size = new System.Drawing.Size(950, 350);
            this.dgvFinancialReport.ReadOnly = true;
            this.dgvFinancialReport.AllowUserToAddRows = false;
            this.dgvFinancialReport.RowHeadersVisible = false;

            this.lblPeriodRevenue.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPeriodRevenue.Location = new System.Drawing.Point(500, 425);
            this.lblPeriodRevenue.Size = new System.Drawing.Size(200, 30);
            this.lblPeriodRevenue.Text = "$0.00";

            this.lblPeriodInvoices.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblPeriodInvoices.Location = new System.Drawing.Point(720, 425);
            this.lblPeriodInvoices.Size = new System.Drawing.Size(150, 30);
            this.lblPeriodInvoices.Text = "0 Invoices";

            // tabAppointments
            this.tabAppointments.Location = new System.Drawing.Point(4, 26);
            this.tabAppointments.Name = "tabAppointments";
            this.tabAppointments.Size = new System.Drawing.Size(992, 510);
            this.tabAppointments.Text = "Appointment Report";

            // ReportForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "ReportForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Reports";
            this.Load += new System.EventHandler(this.ReportForm_Load);

            this.panelTop.ResumeLayout(false);
            this.tabControl.ResumeLayout(false);
            this.tabDashboard.ResumeLayout(false);
            this.tabPatients.ResumeLayout(false);
            this.tabFinancial.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatientReport)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFinancialReport)).EndInit();
            this.ResumeLayout(false);
        }

        private void CreateStatCard(string title, int x, int y, ref System.Windows.Forms.Label valueLabel)
        {
            var panel = new System.Windows.Forms.Panel();
            panel.BackColor = System.Drawing.Color.White;
            panel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            panel.Location = new System.Drawing.Point(x, y);
            panel.Size = new System.Drawing.Size(220, 100);
            this.panelDashboard.Controls.Add(panel);

            var lblTitle = new System.Windows.Forms.Label();
            lblTitle.Text = title;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblTitle.ForeColor = System.Drawing.Color.Gray;
            lblTitle.Location = new System.Drawing.Point(10, 15);
            lblTitle.Size = new System.Drawing.Size(200, 25);
            panel.Controls.Add(lblTitle);

            valueLabel = new System.Windows.Forms.Label();
            valueLabel.Text = "0";
            valueLabel.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            valueLabel.ForeColor = System.Drawing.Color.FromArgb(0, 120, 215);
            valueLabel.Location = new System.Drawing.Point(10, 45);
            valueLabel.Size = new System.Drawing.Size(200, 40);
            panel.Controls.Add(valueLabel);
        }
    }
}