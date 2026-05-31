namespace SmileDentalClinic.Forms.Visits
{
    partial class VisitForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabVisitList;
        private System.Windows.Forms.TabPage tabNewVisit;
        private System.Windows.Forms.DataGridView dgvVisits;
        private System.Windows.Forms.Label lblTotalRecords;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnViewTreatments;
        private System.Windows.Forms.GroupBox grpVisitDetails;
        private System.Windows.Forms.GroupBox grpTreatments;
        private System.Windows.Forms.Label lblPatient;
        private System.Windows.Forms.Label lblDoctor;
        private System.Windows.Forms.Label lblVisitDate;
        private System.Windows.Forms.Label lblDiagnosis;
        private System.Windows.Forms.Label lblTreatmentNotes;
        private System.Windows.Forms.Label lblDoctorNotes;
        private System.Windows.Forms.ComboBox cmbPatient;
        private System.Windows.Forms.ComboBox cmbDoctor;
        private System.Windows.Forms.DateTimePicker dtpVisitDate;
        private System.Windows.Forms.TextBox txtDiagnosis;
        private System.Windows.Forms.TextBox txtTreatmentNotes;
        private System.Windows.Forms.TextBox txtDoctorNotes;
        private System.Windows.Forms.Label lblTreatment;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.Label lblCost;
        private System.Windows.Forms.Label lblDefaultCost;
        private System.Windows.Forms.ComboBox cmbTreatment;
        private System.Windows.Forms.NumericUpDown nudQuantity;
        private System.Windows.Forms.NumericUpDown nudCost;
        private System.Windows.Forms.Button btnAddTreatment;
        private System.Windows.Forms.Button btnRemoveTreatment;
        private System.Windows.Forms.DataGridView dgvTreatments;
        private System.Windows.Forms.Label lblTotalCost;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnCancel;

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
            this.panelMain = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabNewVisit = new System.Windows.Forms.TabPage();
            this.tabVisitList = new System.Windows.Forms.TabPage();
            this.dgvVisits = new System.Windows.Forms.DataGridView();
            this.lblTotalRecords = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnViewTreatments = new System.Windows.Forms.Button();
            this.grpVisitDetails = new System.Windows.Forms.GroupBox();
            this.grpTreatments = new System.Windows.Forms.GroupBox();
            this.lblPatient = new System.Windows.Forms.Label();
            this.lblDoctor = new System.Windows.Forms.Label();
            this.lblVisitDate = new System.Windows.Forms.Label();
            this.lblDiagnosis = new System.Windows.Forms.Label();
            this.lblTreatmentNotes = new System.Windows.Forms.Label();
            this.lblDoctorNotes = new System.Windows.Forms.Label();
            this.cmbPatient = new System.Windows.Forms.ComboBox();
            this.cmbDoctor = new System.Windows.Forms.ComboBox();
            this.dtpVisitDate = new System.Windows.Forms.DateTimePicker();
            this.txtDiagnosis = new System.Windows.Forms.TextBox();
            this.txtTreatmentNotes = new System.Windows.Forms.TextBox();
            this.txtDoctorNotes = new System.Windows.Forms.TextBox();
            this.lblTreatment = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.lblCost = new System.Windows.Forms.Label();
            this.lblDefaultCost = new System.Windows.Forms.Label();
            this.cmbTreatment = new System.Windows.Forms.ComboBox();
            this.nudQuantity = new System.Windows.Forms.NumericUpDown();
            this.nudCost = new System.Windows.Forms.NumericUpDown();
            this.btnAddTreatment = new System.Windows.Forms.Button();
            this.btnRemoveTreatment = new System.Windows.Forms.Button();
            this.dgvTreatments = new System.Windows.Forms.DataGridView();
            this.lblTotalCost = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();

            this.panelTop.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabNewVisit.SuspendLayout();
            this.tabVisitList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVisits)).BeginInit();
            this.grpVisitDetails.SuspendLayout();
            this.grpTreatments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCost)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTreatments)).BeginInit();
            this.SuspendLayout();

            // panelTop
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Controls.Add(this.btnClose);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1050, 60);
            this.panelTop.TabIndex = 0;

            // lblTitle
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(300, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Visit Management";

            // btnClose
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(200, 50, 50);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(970, 12);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(60, 35);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "✕";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // panelMain
            this.panelMain.Controls.Add(this.tabControl);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 60);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1050, 590);
            this.panelMain.TabIndex = 1;

            // tabControl
            this.tabControl.Controls.Add(this.tabNewVisit);
            this.tabControl.Controls.Add(this.tabVisitList);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1050, 590);
            this.tabControl.TabIndex = 0;

            // tabNewVisit
            this.tabNewVisit.Controls.Add(this.grpVisitDetails);
            this.tabNewVisit.Controls.Add(this.grpTreatments);
            this.tabNewVisit.Controls.Add(this.btnSave);
            this.tabNewVisit.Controls.Add(this.btnNew);
            this.tabNewVisit.Controls.Add(this.btnCancel);
            this.tabNewVisit.Location = new System.Drawing.Point(4, 26);
            this.tabNewVisit.Name = "tabNewVisit";
            this.tabNewVisit.Padding = new System.Windows.Forms.Padding(3);
            this.tabNewVisit.Size = new System.Drawing.Size(1042, 560);
            this.tabNewVisit.TabIndex = 0;
            this.tabNewVisit.Text = "New Visit";
            this.tabNewVisit.UseVisualStyleBackColor = true;

            // grpVisitDetails
            this.grpVisitDetails.Controls.Add(this.lblPatient);
            this.grpVisitDetails.Controls.Add(this.cmbPatient);
            this.grpVisitDetails.Controls.Add(this.lblDoctor);
            this.grpVisitDetails.Controls.Add(this.cmbDoctor);
            this.grpVisitDetails.Controls.Add(this.lblVisitDate);
            this.grpVisitDetails.Controls.Add(this.dtpVisitDate);
            this.grpVisitDetails.Controls.Add(this.lblDiagnosis);
            this.grpVisitDetails.Controls.Add(this.txtDiagnosis);
            this.grpVisitDetails.Controls.Add(this.lblTreatmentNotes);
            this.grpVisitDetails.Controls.Add(this.txtTreatmentNotes);
            this.grpVisitDetails.Controls.Add(this.lblDoctorNotes);
            this.grpVisitDetails.Controls.Add(this.txtDoctorNotes);
            this.grpVisitDetails.Location = new System.Drawing.Point(15, 15);
            this.grpVisitDetails.Name = "grpVisitDetails";
            this.grpVisitDetails.Size = new System.Drawing.Size(480, 400);
            this.grpVisitDetails.TabIndex = 0;
            this.grpVisitDetails.Text = "Visit Information";

            int yPos = 35;
            this.lblPatient.Text = "Patient: *";
            this.lblPatient.Location = new System.Drawing.Point(20, yPos);
            this.lblPatient.Size = new System.Drawing.Size(100, 25);
            this.cmbPatient.Location = new System.Drawing.Point(130, yPos);
            this.cmbPatient.Size = new System.Drawing.Size(320, 25);
            yPos += 45;

            this.lblDoctor.Text = "Doctor: *";
            this.lblDoctor.Location = new System.Drawing.Point(20, yPos);
            this.lblDoctor.Size = new System.Drawing.Size(100, 25);
            this.cmbDoctor.Location = new System.Drawing.Point(130, yPos);
            this.cmbDoctor.Size = new System.Drawing.Size(320, 25);
            yPos += 45;

            this.lblVisitDate.Text = "Visit Date:";
            this.lblVisitDate.Location = new System.Drawing.Point(20, yPos);
            this.lblVisitDate.Size = new System.Drawing.Size(100, 25);
            this.dtpVisitDate.Location = new System.Drawing.Point(130, yPos);
            this.dtpVisitDate.Size = new System.Drawing.Size(200, 25);
            yPos += 45;

            this.lblDiagnosis.Text = "Diagnosis:";
            this.lblDiagnosis.Location = new System.Drawing.Point(20, yPos);
            this.lblDiagnosis.Size = new System.Drawing.Size(100, 25);
            this.txtDiagnosis.Location = new System.Drawing.Point(130, yPos);
            this.txtDiagnosis.Size = new System.Drawing.Size(320, 50);
            this.txtDiagnosis.Multiline = true;
            yPos += 60;

            this.lblTreatmentNotes.Text = "Treatment Notes:";
            this.lblTreatmentNotes.Location = new System.Drawing.Point(20, yPos);
            this.lblTreatmentNotes.Size = new System.Drawing.Size(100, 25);
            this.txtTreatmentNotes.Location = new System.Drawing.Point(130, yPos);
            this.txtTreatmentNotes.Size = new System.Drawing.Size(320, 50);
            this.txtTreatmentNotes.Multiline = true;
            yPos += 60;

            this.lblDoctorNotes.Text = "Doctor Notes:";
            this.lblDoctorNotes.Location = new System.Drawing.Point(20, yPos);
            this.lblDoctorNotes.Size = new System.Drawing.Size(100, 25);
            this.txtDoctorNotes.Location = new System.Drawing.Point(130, yPos);
            this.txtDoctorNotes.Size = new System.Drawing.Size(320, 50);
            this.txtDoctorNotes.Multiline = true;

            // grpTreatments
            this.grpTreatments.Controls.Add(this.lblTreatment);
            this.grpTreatments.Controls.Add(this.cmbTreatment);
            this.grpTreatments.Controls.Add(this.lblDefaultCost);
            this.grpTreatments.Controls.Add(this.lblQuantity);
            this.grpTreatments.Controls.Add(this.nudQuantity);
            this.grpTreatments.Controls.Add(this.lblCost);
            this.grpTreatments.Controls.Add(this.nudCost);
            this.grpTreatments.Controls.Add(this.btnAddTreatment);
            this.grpTreatments.Controls.Add(this.btnRemoveTreatment);
            this.grpTreatments.Controls.Add(this.dgvTreatments);
            this.grpTreatments.Controls.Add(this.lblTotalCost);
            this.grpTreatments.Location = new System.Drawing.Point(510, 15);
            this.grpTreatments.Name = "grpTreatments";
            this.grpTreatments.Size = new System.Drawing.Size(515, 400);
            this.grpTreatments.TabIndex = 1;
            this.grpTreatments.Text = "Treatments";

            this.lblTreatment.Text = "Treatment:";
            this.lblTreatment.Location = new System.Drawing.Point(20, 35);
            this.lblTreatment.Size = new System.Drawing.Size(70, 25);
            this.cmbTreatment.Location = new System.Drawing.Point(90, 35);
            this.cmbTreatment.Size = new System.Drawing.Size(200, 25);
            this.cmbTreatment.SelectedIndexChanged += new System.EventHandler(this.cmbTreatment_SelectedIndexChanged);

            this.lblDefaultCost.Location = new System.Drawing.Point(300, 35);
            this.lblDefaultCost.Size = new System.Drawing.Size(150, 25);
            this.lblDefaultCost.Text = "Default Cost: $0.00";

            this.lblQuantity.Text = "Qty:";
            this.lblQuantity.Location = new System.Drawing.Point(20, 70);
            this.lblQuantity.Size = new System.Drawing.Size(40, 25);
            this.nudQuantity.Location = new System.Drawing.Point(60, 70);
            this.nudQuantity.Size = new System.Drawing.Size(60, 25);
            this.nudQuantity.Minimum = 1;
            this.nudQuantity.Maximum = 99;
            this.nudQuantity.Value = 1;

            this.lblCost.Text = "Cost:";
            this.lblCost.Location = new System.Drawing.Point(130, 70);
            this.lblCost.Size = new System.Drawing.Size(40, 25);
            this.nudCost.Location = new System.Drawing.Point(170, 70);
            this.nudCost.Size = new System.Drawing.Size(80, 25);
            this.nudCost.DecimalPlaces = 2;
            this.nudCost.Minimum = 0;
            this.nudCost.Maximum = 99999;

            this.btnAddTreatment.Text = "➕ Add";
            this.btnAddTreatment.Location = new System.Drawing.Point(260, 68);
            this.btnAddTreatment.Size = new System.Drawing.Size(80, 30);
            this.btnAddTreatment.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnAddTreatment.ForeColor = System.Drawing.Color.White;
            this.btnAddTreatment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddTreatment.Click += new System.EventHandler(this.btnAddTreatment_Click);

            this.btnRemoveTreatment.Text = "➖ Remove";
            this.btnRemoveTreatment.Location = new System.Drawing.Point(350, 68);
            this.btnRemoveTreatment.Size = new System.Drawing.Size(80, 30);
            this.btnRemoveTreatment.BackColor = System.Drawing.Color.FromArgb(200, 50, 50);
            this.btnRemoveTreatment.ForeColor = System.Drawing.Color.White;
            this.btnRemoveTreatment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveTreatment.Click += new System.EventHandler(this.btnRemoveTreatment_Click);

            this.dgvTreatments.Location = new System.Drawing.Point(20, 110);
            this.dgvTreatments.Size = new System.Drawing.Size(475, 230);
            this.dgvTreatments.ReadOnly = true;
            this.dgvTreatments.AllowUserToAddRows = false;
            this.dgvTreatments.RowHeadersVisible = false;

            this.lblTotalCost.Text = "Total: $0.00";
            this.lblTotalCost.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalCost.Location = new System.Drawing.Point(300, 355);
            this.lblTotalCost.Size = new System.Drawing.Size(195, 30);
            this.lblTotalCost.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // Buttons
            this.btnSave.Text = "💾 Save Visit";
            this.btnSave.Location = new System.Drawing.Point(650, 510);
            this.btnSave.Size = new System.Drawing.Size(120, 40);
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(0, 150, 0);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnNew.Text = "🆕 New";
            this.btnNew.Location = new System.Drawing.Point(780, 510);
            this.btnNew.Size = new System.Drawing.Size(100, 40);
            this.btnNew.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnNew.ForeColor = System.Drawing.Color.White;
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);

            this.btnCancel.Text = "❌ Cancel";
            this.btnCancel.Location = new System.Drawing.Point(890, 510);
            this.btnCancel.Size = new System.Drawing.Size(100, 40);
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(150, 150, 150);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // tabVisitList
            this.tabVisitList.Controls.Add(this.dgvVisits);
            this.tabVisitList.Controls.Add(this.lblTotalRecords);
            this.tabVisitList.Controls.Add(this.btnRefresh);
            this.tabVisitList.Controls.Add(this.btnViewTreatments);
            this.tabVisitList.Location = new System.Drawing.Point(4, 26);
            this.tabVisitList.Name = "tabVisitList";
            this.tabVisitList.Padding = new System.Windows.Forms.Padding(3);
            this.tabVisitList.Size = new System.Drawing.Size(1042, 560);
            this.tabVisitList.TabIndex = 1;
            this.tabVisitList.Text = "Visit History";
            this.tabVisitList.UseVisualStyleBackColor = true;

            this.lblTotalRecords.Text = "Total Visits: 0";
            this.lblTotalRecords.Location = new System.Drawing.Point(15, 15);
            this.lblTotalRecords.Size = new System.Drawing.Size(200, 25);

            this.btnRefresh.Text = "↻ Refresh";
            this.btnRefresh.Location = new System.Drawing.Point(850, 12);
            this.btnRefresh.Size = new System.Drawing.Size(80, 32);
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.btnViewTreatments.Text = "👁 View Treatments";
            this.btnViewTreatments.Location = new System.Drawing.Point(940, 12);
            this.btnViewTreatments.Size = new System.Drawing.Size(90, 32);
            this.btnViewTreatments.Click += new System.EventHandler(this.btnViewTreatments_Click);

            this.dgvVisits.Location = new System.Drawing.Point(15, 55);
            this.dgvVisits.Size = new System.Drawing.Size(1015, 490);
            this.dgvVisits.ReadOnly = true;
            this.dgvVisits.AllowUserToAddRows = false;
            this.dgvVisits.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVisits.RowHeadersVisible = false;
            this.dgvVisits.SelectionChanged += new System.EventHandler(this.dgvVisits_SelectionChanged);
            this.dgvVisits.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvVisits_CellDoubleClick);

            // VisitForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1050, 650);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "VisitForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Visit Management";
            this.Load += new System.EventHandler(this.VisitForm_Load);

            this.panelTop.ResumeLayout(false);
            this.panelMain.ResumeLayout(false);
            this.tabControl.ResumeLayout(false);
            this.tabNewVisit.ResumeLayout(false);
            this.tabVisitList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVisits)).EndInit();
            this.grpVisitDetails.ResumeLayout(false);
            this.grpVisitDetails.PerformLayout();
            this.grpTreatments.ResumeLayout(false);
            this.grpTreatments.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTreatments)).EndInit();
            this.ResumeLayout(false);
        }
    }
}