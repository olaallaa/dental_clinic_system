namespace SmileDentalClinic.Forms.Billing
{
    partial class InvoiceForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabGenerate;
        private System.Windows.Forms.TabPage tabHistory;
        private System.Windows.Forms.GroupBox grpVisitSelection;
        private System.Windows.Forms.GroupBox grpVisitDetails;
        private System.Windows.Forms.GroupBox grpInvoice;
        private System.Windows.Forms.Label lblSelectVisit;
        private System.Windows.Forms.ComboBox cmbVisit;
        private System.Windows.Forms.Label lblPatientName;
        private System.Windows.Forms.Label lblPatientTitle;
        private System.Windows.Forms.Label lblDoctorName;
        private System.Windows.Forms.Label lblDoctorTitle;
        private System.Windows.Forms.Label lblVisitDate;
        private System.Windows.Forms.Label lblVisitDateTitle;
        private System.Windows.Forms.Label lblDiagnosis;
        private System.Windows.Forms.Label lblDiagnosisTitle;
        private System.Windows.Forms.DataGridView dgvTreatments;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.Label lblTotalAmountTitle;
        private System.Windows.Forms.Label lblInvoiceNumber;
        private System.Windows.Forms.Label lblInvoiceNumberTitle;
        private System.Windows.Forms.Label lblInvoiceStatus;
        private System.Windows.Forms.Label lblInvoiceStatusTitle;
        private System.Windows.Forms.Label lblPaymentMethod;
        private System.Windows.Forms.ComboBox cmbPaymentMethod;
        private System.Windows.Forms.Button btnGenerateInvoice;
        private System.Windows.Forms.Button btnProcessPayment;
        private System.Windows.Forms.DataGridView dgvInvoices;
        private System.Windows.Forms.Label lblTotalRecords;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblPendingInvoices;
        private System.Windows.Forms.Label lblPendingInvoicesTitle;
        private System.Windows.Forms.Label lblTodayRevenue;
        private System.Windows.Forms.Label lblTodayRevenueTitle;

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
            this.panelMain = new System.Windows.Forms.Panel();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabGenerate = new System.Windows.Forms.TabPage();
            this.tabHistory = new System.Windows.Forms.TabPage();
            this.grpVisitSelection = new System.Windows.Forms.GroupBox();
            this.lblSelectVisit = new System.Windows.Forms.Label();
            this.cmbVisit = new System.Windows.Forms.ComboBox();
            this.grpVisitDetails = new System.Windows.Forms.GroupBox();
            this.lblPatientTitle = new System.Windows.Forms.Label();
            this.lblPatientName = new System.Windows.Forms.Label();
            this.lblDoctorTitle = new System.Windows.Forms.Label();
            this.lblDoctorName = new System.Windows.Forms.Label();
            this.lblVisitDateTitle = new System.Windows.Forms.Label();
            this.lblVisitDate = new System.Windows.Forms.Label();
            this.lblDiagnosisTitle = new System.Windows.Forms.Label();
            this.lblDiagnosis = new System.Windows.Forms.Label();
            this.dgvTreatments = new System.Windows.Forms.DataGridView();
            this.lblTotalAmountTitle = new System.Windows.Forms.Label();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.grpInvoice = new System.Windows.Forms.GroupBox();
            this.lblInvoiceNumberTitle = new System.Windows.Forms.Label();
            this.lblInvoiceNumber = new System.Windows.Forms.Label();
            this.lblInvoiceStatusTitle = new System.Windows.Forms.Label();
            this.lblInvoiceStatus = new System.Windows.Forms.Label();
            this.lblPaymentMethod = new System.Windows.Forms.Label();
            this.cmbPaymentMethod = new System.Windows.Forms.ComboBox();
            this.btnGenerateInvoice = new System.Windows.Forms.Button();
            this.btnProcessPayment = new System.Windows.Forms.Button();
            this.dgvInvoices = new System.Windows.Forms.DataGridView();
            this.lblTotalRecords = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.lblPendingInvoicesTitle = new System.Windows.Forms.Label();
            this.lblPendingInvoices = new System.Windows.Forms.Label();
            this.lblTodayRevenueTitle = new System.Windows.Forms.Label();
            this.lblTodayRevenue = new System.Windows.Forms.Label();

            this.panelTop.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabGenerate.SuspendLayout();
            this.tabHistory.SuspendLayout();
            this.grpVisitSelection.SuspendLayout();
            this.grpVisitDetails.SuspendLayout();
            this.grpInvoice.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTreatments)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInvoices)).BeginInit();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();

            // ============================================
            // PANEL TOP (Blue Header)
            // ============================================
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Controls.Add(this.btnClose);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1000, 60);
            this.panelTop.TabIndex = 0;

            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(300, 40);
            this.lblTitle.Text = "💰 Billing & Invoicing";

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

            // ============================================
            // PANEL MAIN (Content Area)
            // ============================================
            this.panelMain.Controls.Add(this.tabControl);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 60);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1000, 480);
            this.panelMain.TabIndex = 1;

            this.tabControl.Controls.Add(this.tabGenerate);
            this.tabControl.Controls.Add(this.tabHistory);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1000, 480);
            this.tabControl.TabIndex = 0;

            // ============================================
            // TAB: Generate Invoice
            // ============================================
            this.tabGenerate.Controls.Add(this.grpVisitSelection);
            this.tabGenerate.Controls.Add(this.grpVisitDetails);
            this.tabGenerate.Controls.Add(this.grpInvoice);
            this.tabGenerate.Location = new System.Drawing.Point(4, 26);
            this.tabGenerate.Name = "tabGenerate";
            this.tabGenerate.Size = new System.Drawing.Size(992, 450);
            this.tabGenerate.Text = "📄 Generate Invoice";
            this.tabGenerate.UseVisualStyleBackColor = true;

            // --- grpVisitSelection ---
            this.grpVisitSelection.Controls.Add(this.lblSelectVisit);
            this.grpVisitSelection.Controls.Add(this.cmbVisit);
            this.grpVisitSelection.Location = new System.Drawing.Point(15, 15);
            this.grpVisitSelection.Name = "grpVisitSelection";
            this.grpVisitSelection.Size = new System.Drawing.Size(400, 80);
            this.grpVisitSelection.Text = "Select Visit";

            this.lblSelectVisit.Text = "Pending Visits:";
            this.lblSelectVisit.Location = new System.Drawing.Point(20, 35);
            this.lblSelectVisit.Size = new System.Drawing.Size(100, 25);
            this.cmbVisit.Location = new System.Drawing.Point(120, 35);
            this.cmbVisit.Size = new System.Drawing.Size(260, 25);
            this.cmbVisit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVisit.SelectedIndexChanged += new System.EventHandler(this.cmbVisit_SelectedIndexChanged);

            // --- grpVisitDetails ---
            this.grpVisitDetails.Controls.Add(this.lblPatientTitle);
            this.grpVisitDetails.Controls.Add(this.lblPatientName);
            this.grpVisitDetails.Controls.Add(this.lblDoctorTitle);
            this.grpVisitDetails.Controls.Add(this.lblDoctorName);
            this.grpVisitDetails.Controls.Add(this.lblVisitDateTitle);
            this.grpVisitDetails.Controls.Add(this.lblVisitDate);
            this.grpVisitDetails.Controls.Add(this.lblDiagnosisTitle);
            this.grpVisitDetails.Controls.Add(this.lblDiagnosis);
            this.grpVisitDetails.Controls.Add(this.dgvTreatments);
            this.grpVisitDetails.Controls.Add(this.lblTotalAmountTitle);
            this.grpVisitDetails.Controls.Add(this.lblTotalAmount);
            this.grpVisitDetails.Location = new System.Drawing.Point(15, 105);
            this.grpVisitDetails.Name = "grpVisitDetails";
            this.grpVisitDetails.Size = new System.Drawing.Size(550, 330);
            this.grpVisitDetails.Text = "Visit Details";

            // Title labels (bold, left side)
            this.lblPatientTitle.Text = "Patient:";
            this.lblPatientTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPatientTitle.Location = new System.Drawing.Point(20, 30);
            this.lblPatientTitle.Size = new System.Drawing.Size(80, 20);

            this.lblDoctorTitle.Text = "Doctor:";
            this.lblDoctorTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDoctorTitle.Location = new System.Drawing.Point(20, 55);
            this.lblDoctorTitle.Size = new System.Drawing.Size(80, 20);

            this.lblVisitDateTitle.Text = "Visit Date:";
            this.lblVisitDateTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblVisitDateTitle.Location = new System.Drawing.Point(20, 80);
            this.lblVisitDateTitle.Size = new System.Drawing.Size(80, 20);

            this.lblDiagnosisTitle.Text = "Diagnosis:";
            this.lblDiagnosisTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDiagnosisTitle.Location = new System.Drawing.Point(20, 105);
            this.lblDiagnosisTitle.Size = new System.Drawing.Size(80, 20);

            // Value labels (normal, right side)
            this.lblPatientName.Text = "-";
            this.lblPatientName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPatientName.Location = new System.Drawing.Point(105, 30);
            this.lblPatientName.Size = new System.Drawing.Size(300, 20);

            this.lblDoctorName.Text = "-";
            this.lblDoctorName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDoctorName.Location = new System.Drawing.Point(105, 55);
            this.lblDoctorName.Size = new System.Drawing.Size(300, 20);

            this.lblVisitDate.Text = "-";
            this.lblVisitDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblVisitDate.Location = new System.Drawing.Point(105, 80);
            this.lblVisitDate.Size = new System.Drawing.Size(300, 20);

            this.lblDiagnosis.Text = "-";
            this.lblDiagnosis.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDiagnosis.Location = new System.Drawing.Point(105, 105);
            this.lblDiagnosis.Size = new System.Drawing.Size(420, 40);

            // Treatments grid
            this.dgvTreatments.Location = new System.Drawing.Point(20, 155);
            this.dgvTreatments.Size = new System.Drawing.Size(510, 130);
            this.dgvTreatments.ReadOnly = true;
            this.dgvTreatments.RowHeadersVisible = false;
            this.dgvTreatments.AllowUserToAddRows = false;
            this.dgvTreatments.BackgroundColor = System.Drawing.Color.White;

            // Total amount ✅ FIXED NAMES
            this.lblTotalAmountTitle.Text = "Total Amount:";
            this.lblTotalAmountTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalAmountTitle.Location = new System.Drawing.Point(320, 295);
            this.lblTotalAmountTitle.Size = new System.Drawing.Size(100, 25);
            this.lblTotalAmountTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblTotalAmount.Text = "$0.00";
            this.lblTotalAmount.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalAmount.ForeColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.lblTotalAmount.Location = new System.Drawing.Point(420, 295);
            this.lblTotalAmount.Size = new System.Drawing.Size(110, 25);
            this.lblTotalAmount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // --- grpInvoice --- ✅ FIXED NAMES
            this.grpInvoice.Controls.Add(this.lblInvoiceNumberTitle);
            this.grpInvoice.Controls.Add(this.lblInvoiceNumber);
            this.grpInvoice.Controls.Add(this.lblInvoiceStatusTitle);
            this.grpInvoice.Controls.Add(this.lblInvoiceStatus);
            this.grpInvoice.Controls.Add(this.lblPaymentMethod);
            this.grpInvoice.Controls.Add(this.cmbPaymentMethod);
            this.grpInvoice.Controls.Add(this.btnGenerateInvoice);
            this.grpInvoice.Controls.Add(this.btnProcessPayment);
            this.grpInvoice.Location = new System.Drawing.Point(580, 15);
            this.grpInvoice.Name = "grpInvoice";
            this.grpInvoice.Size = new System.Drawing.Size(395, 420);
            this.grpInvoice.Text = "Invoice";

            // Invoice number ✅ FIXED NAMES
            this.lblInvoiceNumberTitle.Text = "Invoice #:";
            this.lblInvoiceNumberTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblInvoiceNumberTitle.Location = new System.Drawing.Point(20, 35);
            this.lblInvoiceNumberTitle.Size = new System.Drawing.Size(85, 25);

            this.lblInvoiceNumber.Text = "Not Generated";
            this.lblInvoiceNumber.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblInvoiceNumber.ForeColor = System.Drawing.Color.Gray;
            this.lblInvoiceNumber.Location = new System.Drawing.Point(110, 35);
            this.lblInvoiceNumber.Size = new System.Drawing.Size(200, 25);

            // Invoice status ✅ FIXED NAMES
            this.lblInvoiceStatusTitle.Text = "Status:";
            this.lblInvoiceStatusTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblInvoiceStatusTitle.Location = new System.Drawing.Point(20, 70);
            this.lblInvoiceStatusTitle.Size = new System.Drawing.Size(85, 25);

            this.lblInvoiceStatus.Text = "⏳ Pending";
            this.lblInvoiceStatus.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblInvoiceStatus.Location = new System.Drawing.Point(110, 70);
            this.lblInvoiceStatus.Size = new System.Drawing.Size(200, 25);

            // Payment method
            this.lblPaymentMethod.Text = "Payment Method:";
            this.lblPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPaymentMethod.Location = new System.Drawing.Point(20, 120);
            this.lblPaymentMethod.Size = new System.Drawing.Size(130, 25);

            this.cmbPaymentMethod.Location = new System.Drawing.Point(155, 120);
            this.cmbPaymentMethod.Size = new System.Drawing.Size(200, 25);
            this.cmbPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentMethod.Items.AddRange(new object[] { "Cash", "Credit Card", "Debit Card", "Insurance" });
            this.cmbPaymentMethod.SelectedIndex = 0;

            this.btnGenerateInvoice.Text = "📄 Generate Invoice";
            this.btnGenerateInvoice.Location = new System.Drawing.Point(40, 180);
            this.btnGenerateInvoice.Size = new System.Drawing.Size(300, 45);
            this.btnGenerateInvoice.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnGenerateInvoice.ForeColor = System.Drawing.Color.White;
            this.btnGenerateInvoice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerateInvoice.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnGenerateInvoice.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerateInvoice.Click += new System.EventHandler(this.btnGenerateInvoice_Click);

            this.btnProcessPayment.Text = "💰 Process Payment";
            this.btnProcessPayment.Location = new System.Drawing.Point(40, 250);
            this.btnProcessPayment.Size = new System.Drawing.Size(300, 45);
            this.btnProcessPayment.BackColor = System.Drawing.Color.FromArgb(0, 150, 0);
            this.btnProcessPayment.ForeColor = System.Drawing.Color.White;
            this.btnProcessPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProcessPayment.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnProcessPayment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProcessPayment.Enabled = false;
            this.btnProcessPayment.Click += new System.EventHandler(this.btnProcessPayment_Click);

            // ============================================
            // TAB: Invoice History
            // ============================================
            this.tabHistory.Controls.Add(this.dgvInvoices);
            this.tabHistory.Controls.Add(this.lblTotalRecords);
            this.tabHistory.Controls.Add(this.btnRefresh);
            this.tabHistory.Location = new System.Drawing.Point(4, 26);
            this.tabHistory.Name = "tabHistory";
            this.tabHistory.Size = new System.Drawing.Size(992, 450);
            this.tabHistory.Text = "📋 Invoice History";

            this.lblTotalRecords.Text = "Total Invoices: 0";
            this.lblTotalRecords.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTotalRecords.Location = new System.Drawing.Point(15, 15);
            this.lblTotalRecords.Size = new System.Drawing.Size(200, 25);

            this.btnRefresh.Text = "↻ Refresh";
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Location = new System.Drawing.Point(880, 12);
            this.btnRefresh.Size = new System.Drawing.Size(90, 32);
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.dgvInvoices.Location = new System.Drawing.Point(15, 55);
            this.dgvInvoices.Size = new System.Drawing.Size(955, 380);
            this.dgvInvoices.ReadOnly = true;
            this.dgvInvoices.AllowUserToAddRows = false;
            this.dgvInvoices.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvInvoices.RowHeadersVisible = false;
            this.dgvInvoices.BackgroundColor = System.Drawing.Color.White;
            this.dgvInvoices.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvInvoices_CellDoubleClick);

            // ============================================
            // PANEL BOTTOM (Statistics Bar)
            // ============================================
            this.panelBottom.BackColor = System.Drawing.Color.FromArgb(240, 248, 255);
            this.panelBottom.Controls.Add(this.lblPendingInvoicesTitle);
            this.panelBottom.Controls.Add(this.lblPendingInvoices);
            this.panelBottom.Controls.Add(this.lblTodayRevenueTitle);
            this.panelBottom.Controls.Add(this.lblTodayRevenue);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 540);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(1000, 60);
            this.panelBottom.TabIndex = 2;

            // Pending invoices stat
            this.lblPendingInvoicesTitle.Text = "⏳ Pending Invoices";
            this.lblPendingInvoicesTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPendingInvoicesTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblPendingInvoicesTitle.Location = new System.Drawing.Point(30, 8);
            this.lblPendingInvoicesTitle.Size = new System.Drawing.Size(150, 18);

            this.lblPendingInvoices.Text = "0";
            this.lblPendingInvoices.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblPendingInvoices.ForeColor = System.Drawing.Color.FromArgb(200, 50, 50);
            this.lblPendingInvoices.Location = new System.Drawing.Point(30, 25);
            this.lblPendingInvoices.Size = new System.Drawing.Size(150, 28);

            // Today's revenue stat
            this.lblTodayRevenueTitle.Text = "💵 Today's Revenue";
            this.lblTodayRevenueTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTodayRevenueTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblTodayRevenueTitle.Location = new System.Drawing.Point(220, 8);
            this.lblTodayRevenueTitle.Size = new System.Drawing.Size(180, 18);

            this.lblTodayRevenue.Text = "$0.00";
            this.lblTodayRevenue.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTodayRevenue.ForeColor = System.Drawing.Color.FromArgb(0, 150, 0);
            this.lblTodayRevenue.Location = new System.Drawing.Point(220, 25);
            this.lblTodayRevenue.Size = new System.Drawing.Size(180, 28);

            // ============================================
            // INVOICE FORM
            // ============================================
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "InvoiceForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Billing & Invoicing - Smile Dental Clinic";
            this.Load += new System.EventHandler(this.InvoiceForm_Load);

            this.panelTop.ResumeLayout(false);
            this.panelMain.ResumeLayout(false);
            this.tabControl.ResumeLayout(false);
            this.tabGenerate.ResumeLayout(false);
            this.tabHistory.ResumeLayout(false);
            this.grpVisitSelection.ResumeLayout(false);
            this.grpVisitDetails.ResumeLayout(false);
            this.grpInvoice.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTreatments)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInvoices)).EndInit();
            this.panelBottom.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}