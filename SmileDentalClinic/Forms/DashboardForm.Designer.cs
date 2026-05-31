namespace SmileDentalClinic.Forms
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Label lblGreeting;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnPatients;
        private System.Windows.Forms.Button btnAppointments;
        private System.Windows.Forms.Button btnVisits;
        private System.Windows.Forms.Button btnBilling;
        private System.Windows.Forms.Button btnDoctors;
        private System.Windows.Forms.Button btnTreatments;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Label lblTotalPatients;
        private System.Windows.Forms.Label lblTotalDoctors;
        private System.Windows.Forms.Label lblTodayAppointments;
        private System.Windows.Forms.Label lblTodayVisits;
        private System.Windows.Forms.Label lblTodayRevenue;
        private System.Windows.Forms.Label lblPendingInvoices;
        private System.Windows.Forms.Panel pnlPendingInvoices;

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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.panelMain = new System.Windows.Forms.Panel();
            this.lblGreeting = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnPatients = new System.Windows.Forms.Button();
            this.btnAppointments = new System.Windows.Forms.Button();
            this.btnVisits = new System.Windows.Forms.Button();
            this.btnBilling = new System.Windows.Forms.Button();
            this.btnDoctors = new System.Windows.Forms.Button();
            this.btnTreatments = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.lblTotalPatients = new System.Windows.Forms.Label();
            this.lblTotalDoctors = new System.Windows.Forms.Label();
            this.lblTodayAppointments = new System.Windows.Forms.Label();
            this.lblTodayVisits = new System.Windows.Forms.Label();
            this.lblTodayRevenue = new System.Windows.Forms.Label();
            this.lblPendingInvoices = new System.Windows.Forms.Label();
            this.pnlPendingInvoices = new System.Windows.Forms.Panel();

            this.panelHeader.SuspendLayout();
            this.panelSidebar.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.SuspendLayout();

            // ============================================
            // PANEL HEADER (Blue Top Bar)
            // ============================================
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.panelHeader.Controls.Add(this.lblGreeting);
            this.panelHeader.Controls.Add(this.lblTime);
            this.panelHeader.Controls.Add(this.lblDate);
            this.panelHeader.Controls.Add(this.btnRefresh);
            this.panelHeader.Controls.Add(this.btnLogout);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1100, 70);
            this.panelHeader.TabIndex = 0;

            // lblGreeting
            this.lblGreeting.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblGreeting.ForeColor = System.Drawing.Color.White;
            this.lblGreeting.Location = new System.Drawing.Point(20, 15);
            this.lblGreeting.Name = "lblGreeting";
            this.lblGreeting.Size = new System.Drawing.Size(300, 40);
            this.lblGreeting.TabIndex = 0;
            this.lblGreeting.Text = "Welcome!";

            // lblTime
            this.lblTime.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblTime.ForeColor = System.Drawing.Color.White;
            this.lblTime.Location = new System.Drawing.Point(700, 10);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(150, 25);
            this.lblTime.TabIndex = 1;
            this.lblTime.Text = "00:00:00";
            this.lblTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // lblDate
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDate.ForeColor = System.Drawing.Color.White;
            this.lblDate.Location = new System.Drawing.Point(700, 35);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(250, 25);
            this.lblDate.TabIndex = 2;
            this.lblDate.Text = "Monday, 01 January 2026";
            this.lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // btnRefresh
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(60, 160, 255);
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(960, 15);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(55, 40);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "↻";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // btnLogout
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(200, 50, 50);
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(1020, 15);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(60, 40);
            this.btnLogout.TabIndex = 4;
            this.btnLogout.Text = "🚪";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // ============================================
            // PANEL SIDEBAR (Dark Left Navigation)
            // ============================================
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(45, 45, 45);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 70);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(200, 530);
            this.panelSidebar.TabIndex = 1;

            // ✅ ADDED: Clinic Brand at top of sidebar
            var lblClinicBrand = new System.Windows.Forms.Label();
            lblClinicBrand.Text = "😁 Smile Dental";
            lblClinicBrand.ForeColor = System.Drawing.Color.White;
            lblClinicBrand.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            lblClinicBrand.Size = new System.Drawing.Size(180, 35);
            lblClinicBrand.Location = new System.Drawing.Point(10, 15);
            lblClinicBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.panelSidebar.Controls.Add(lblClinicBrand);

            // ✅ ADDED: Separator line below brand
            var separator = new System.Windows.Forms.Label();
            separator.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            separator.Size = new System.Drawing.Size(180, 2);
            separator.Location = new System.Drawing.Point(10, 55);
            this.panelSidebar.Controls.Add(separator);

            // ✅ MODIFIED: Buttons start at yPos = 70 (below brand + separator)
            int yPos = 70;
            this.btnPatients = CreateSidebarButton("👤 Patients", yPos); yPos += 60;
            this.btnAppointments = CreateSidebarButton("📅 Appointments", yPos); yPos += 60;
            this.btnVisits = CreateSidebarButton("🩺 Visits", yPos); yPos += 60;
            this.btnBilling = CreateSidebarButton("💰 Billing", yPos); yPos += 60;
            this.btnDoctors = CreateSidebarButton("👨‍⚕️ Doctors", yPos); yPos += 60;
            this.btnTreatments = CreateSidebarButton("🦷 Treatments", yPos); yPos += 60;
            this.btnReports = CreateSidebarButton("📊 Reports", yPos);

            this.btnPatients.Click += new System.EventHandler(this.btnPatients_Click);
            this.btnAppointments.Click += new System.EventHandler(this.btnAppointments_Click);
            this.btnVisits.Click += new System.EventHandler(this.btnVisits_Click);
            this.btnBilling.Click += new System.EventHandler(this.btnBilling_Click);
            this.btnDoctors.Click += new System.EventHandler(this.btnDoctors_Click);
            this.btnTreatments.Click += new System.EventHandler(this.btnTreatments_Click);
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);

            // ============================================
            // PANEL MAIN (Light Gray Content Area)
            // ============================================
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.panelMain.Controls.Add(CreateStatCard("Total Patients", "👥", 20, 20, ref this.lblTotalPatients));
            this.panelMain.Controls.Add(CreateStatCard("Total Doctors", "🩺", 280, 20, ref this.lblTotalDoctors));
            this.panelMain.Controls.Add(CreateStatCard("Today's Appointments", "📋", 540, 20, ref this.lblTodayAppointments));
            this.panelMain.Controls.Add(CreateStatCard("Today's Visits", "✅", 20, 160, ref this.lblTodayVisits));
            this.panelMain.Controls.Add(CreateStatCard("Today's Revenue", "💵", 280, 160, ref this.lblTodayRevenue));
            this.panelMain.Controls.Add(CreateStatCard("Pending Invoices", "⏳", 540, 160, ref this.lblPendingInvoices));
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(200, 70);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(900, 530);
            this.panelMain.TabIndex = 2;

            // ============================================
            // DASHBOARD FORM
            // ============================================
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelSidebar);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "DashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Smile Dental Clinic - Dashboard";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.DashboardForm_FormClosed);
            this.panelHeader.ResumeLayout(false);
            this.panelSidebar.ResumeLayout(false);
            this.panelMain.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Button CreateSidebarButton(string text, int yPos)
        {
            var btn = new System.Windows.Forms.Button();
            btn.Text = text;
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = System.Drawing.Color.FromArgb(45, 45, 45);
            btn.ForeColor = System.Drawing.Color.White;
            btn.Font = new System.Drawing.Font("Segoe UI", 12F);
            btn.Size = new System.Drawing.Size(180, 50);
            btn.Location = new System.Drawing.Point(10, yPos);
            btn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btn.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.panelSidebar.Controls.Add(btn);
            return btn;
        }

        private System.Windows.Forms.Panel CreateStatCard(string title, string icon, int x, int y, ref System.Windows.Forms.Label valueLabel)
        {
            var panel = new System.Windows.Forms.Panel();
            panel.BackColor = System.Drawing.Color.White;
            panel.Size = new System.Drawing.Size(240, 120);
            panel.Location = new System.Drawing.Point(x, y);
            panel.BorderStyle = System.Windows.Forms.BorderStyle.None;

            var lblIcon = new System.Windows.Forms.Label();
            lblIcon.Text = icon;
            lblIcon.Font = new System.Drawing.Font("Segoe UI", 36F);
            lblIcon.Size = new System.Drawing.Size(60, 60);
            lblIcon.Location = new System.Drawing.Point(15, 30);

            var lblTitle = new System.Windows.Forms.Label();
            lblTitle.Text = title;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 11F);
            lblTitle.ForeColor = System.Drawing.Color.Gray;
            lblTitle.Size = new System.Drawing.Size(160, 25);
            lblTitle.Location = new System.Drawing.Point(75, 25);

            valueLabel = new System.Windows.Forms.Label();
            valueLabel.Text = "0";
            valueLabel.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            valueLabel.Size = new System.Drawing.Size(160, 45);
            valueLabel.Location = new System.Drawing.Point(75, 55);

            panel.Controls.Add(lblIcon);
            panel.Controls.Add(lblTitle);
            panel.Controls.Add(valueLabel);
            return panel;
        }
    }
}