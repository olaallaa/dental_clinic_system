namespace SmileDentalClinic.Forms.Patients
{
    partial class PatientForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTotalRecords;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnClearSearch;
        private System.Windows.Forms.DataGridView dgvPatients;
        private System.Windows.Forms.GroupBox grpPatientDetails;
        private System.Windows.Forms.Label lblPatientNumber;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblDateOfBirth;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.TextBox txtPatientNumber;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.DateTimePicker dtpDateOfBirth;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.ComboBox cmbGender;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnClose;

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
            this.panelLeft = new System.Windows.Forms.Panel();
            this.panelRight = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTotalRecords = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnClearSearch = new System.Windows.Forms.Button();
            this.dgvPatients = new System.Windows.Forms.DataGridView();
            this.grpPatientDetails = new System.Windows.Forms.GroupBox();
            this.lblPatientNumber = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblDateOfBirth = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblGender = new System.Windows.Forms.Label();
            this.txtPatientNumber = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.dtpDateOfBirth = new System.Windows.Forms.DateTimePicker();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.cmbGender = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();

            this.panelTop.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.panelRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatients)).BeginInit();
            this.grpPatientDetails.SuspendLayout();
            this.SuspendLayout();

            // panelTop
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Controls.Add(this.btnClose);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1100, 60);
            this.panelTop.TabIndex = 0;

            // lblTitle
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(300, 40);
            this.lblTitle.Text = "Patient Management";

            // btnClose
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(200, 50, 50);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(1020, 12);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(60, 35);
            this.btnClose.Text = "X";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // panelLeft
            this.panelLeft.Controls.Add(this.grpPatientDetails);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 60);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(380, 540);
            this.panelLeft.TabIndex = 1;

            // grpPatientDetails
            this.grpPatientDetails.Controls.Add(this.lblPatientNumber);
            this.grpPatientDetails.Controls.Add(this.txtPatientNumber);
            this.grpPatientDetails.Controls.Add(this.lblName);
            this.grpPatientDetails.Controls.Add(this.txtName);
            this.grpPatientDetails.Controls.Add(this.lblPhone);
            this.grpPatientDetails.Controls.Add(this.txtPhone);
            this.grpPatientDetails.Controls.Add(this.lblDateOfBirth);
            this.grpPatientDetails.Controls.Add(this.dtpDateOfBirth);
            this.grpPatientDetails.Controls.Add(this.lblAddress);
            this.grpPatientDetails.Controls.Add(this.txtAddress);
            this.grpPatientDetails.Controls.Add(this.lblGender);
            this.grpPatientDetails.Controls.Add(this.cmbGender);
            this.grpPatientDetails.Controls.Add(this.btnSave);
            this.grpPatientDetails.Controls.Add(this.btnEdit);
            this.grpPatientDetails.Controls.Add(this.btnDelete);
            this.grpPatientDetails.Controls.Add(this.btnCancel);
            this.grpPatientDetails.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpPatientDetails.Location = new System.Drawing.Point(15, 15);
            this.grpPatientDetails.Name = "grpPatientDetails";
            this.grpPatientDetails.Size = new System.Drawing.Size(350, 510);
            this.grpPatientDetails.Text = "Patient Details";

            int yPos = 30;
            int labelX = 20;
            int controlX = 130;

            // Patient Number
            this.lblPatientNumber.Text = "Patient No:";
            this.lblPatientNumber.Location = new System.Drawing.Point(labelX, yPos);
            this.lblPatientNumber.Size = new System.Drawing.Size(100, 25);
            this.txtPatientNumber.Location = new System.Drawing.Point(controlX, yPos);
            this.txtPatientNumber.Size = new System.Drawing.Size(200, 25);
            this.txtPatientNumber.ReadOnly = true;
            this.txtPatientNumber.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            yPos += 45;

            // Name
            this.lblName.Text = "Name: *";
            this.lblName.Location = new System.Drawing.Point(labelX, yPos);
            this.lblName.Size = new System.Drawing.Size(100, 25);
            this.txtName.Location = new System.Drawing.Point(controlX, yPos);
            this.txtName.Size = new System.Drawing.Size(200, 25);
            yPos += 45;

            // Phone
            this.lblPhone.Text = "Phone: *";
            this.lblPhone.Location = new System.Drawing.Point(labelX, yPos);
            this.lblPhone.Size = new System.Drawing.Size(100, 25);
            this.txtPhone.Location = new System.Drawing.Point(controlX, yPos);
            this.txtPhone.Size = new System.Drawing.Size(200, 25);
            yPos += 45;

            // Date of Birth
            this.lblDateOfBirth.Text = "Date of Birth:";
            this.lblDateOfBirth.Location = new System.Drawing.Point(labelX, yPos);
            this.lblDateOfBirth.Size = new System.Drawing.Size(100, 25);
            this.dtpDateOfBirth.Location = new System.Drawing.Point(controlX, yPos);
            this.dtpDateOfBirth.Size = new System.Drawing.Size(200, 25);
            this.dtpDateOfBirth.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateOfBirth.ShowCheckBox = true;
            this.dtpDateOfBirth.Checked = false;
            yPos += 45;

            // Gender
            this.lblGender.Text = "Gender:";
            this.lblGender.Location = new System.Drawing.Point(labelX, yPos);
            this.lblGender.Size = new System.Drawing.Size(100, 25);
            this.cmbGender.Location = new System.Drawing.Point(controlX, yPos);
            this.cmbGender.Size = new System.Drawing.Size(200, 25);
            this.cmbGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGender.Items.AddRange(new object[] { "Male", "Female" });
            yPos += 45;

            // Address
            this.lblAddress.Text = "Address:";
            this.lblAddress.Location = new System.Drawing.Point(labelX, yPos);
            this.lblAddress.Size = new System.Drawing.Size(100, 25);
            this.txtAddress.Location = new System.Drawing.Point(controlX, yPos);
            this.txtAddress.Size = new System.Drawing.Size(200, 60);
            this.txtAddress.Multiline = true;
            yPos += 75;

            // Buttons
            int btnY = 400;
            int btnWidth = 95;

            this.btnSave.Text = "Save";
            this.btnSave.Location = new System.Drawing.Point(20, btnY);
            this.btnSave.Size = new System.Drawing.Size(btnWidth, 35);
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnEdit.Text = "Edit";
            this.btnEdit.Location = new System.Drawing.Point(125, btnY);
            this.btnEdit.Size = new System.Drawing.Size(btnWidth, 35);
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(255, 140, 0);
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            this.btnDelete.Text = "Delete";
            this.btnDelete.Location = new System.Drawing.Point(230, btnY);
            this.btnDelete.Size = new System.Drawing.Size(btnWidth, 35);
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(200, 50, 50);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            btnY += 45;

            this.btnCancel.Text = "Cancel";
            this.btnCancel.Location = new System.Drawing.Point(125, btnY);
            this.btnCancel.Size = new System.Drawing.Size(btnWidth, 35);
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(150, 150, 150);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // panelRight
            this.panelRight.Controls.Add(this.lblTotalRecords);
            this.panelRight.Controls.Add(this.txtSearch);
            this.panelRight.Controls.Add(this.btnSearch);
            this.panelRight.Controls.Add(this.btnClearSearch);
            this.panelRight.Controls.Add(this.dgvPatients);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Location = new System.Drawing.Point(380, 60);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(720, 540);
            this.panelRight.TabIndex = 2;

            // Search controls
            this.lblTotalRecords.Text = "Total Patients: 0";
            this.lblTotalRecords.Location = new System.Drawing.Point(15, 15);
            this.lblTotalRecords.Size = new System.Drawing.Size(200, 25);
            this.lblTotalRecords.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.txtSearch.Location = new System.Drawing.Point(350, 15);
            this.txtSearch.Size = new System.Drawing.Size(250, 27);
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.btnSearch.Text = "Search";
            this.btnSearch.Location = new System.Drawing.Point(610, 12);
            this.btnSearch.Size = new System.Drawing.Size(80, 32);
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            this.btnClearSearch.Text = "Clear";
            this.btnClearSearch.Location = new System.Drawing.Point(700, 12);
            this.btnClearSearch.Size = new System.Drawing.Size(80, 32);
            this.btnClearSearch.BackColor = System.Drawing.Color.FromArgb(150, 150, 150);
            this.btnClearSearch.ForeColor = System.Drawing.Color.White;
            this.btnClearSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearSearch.Click += new System.EventHandler(this.btnClearSearch_Click);

            // DataGridView
            this.dgvPatients.Location = new System.Drawing.Point(15, 55);
            this.dgvPatients.Size = new System.Drawing.Size(765, 470);
            this.dgvPatients.ReadOnly = true;
            this.dgvPatients.AllowUserToAddRows = false;
            this.dgvPatients.AllowUserToDeleteRows = false;
            this.dgvPatients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPatients.MultiSelect = false;
            this.dgvPatients.RowHeadersVisible = false;
            this.dgvPatients.SelectionChanged += new System.EventHandler(this.dgvPatients_SelectionChanged);
            this.dgvPatients.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPatients_CellDoubleClick);

            // PatientForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "PatientForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Patient Management";
            this.Load += new System.EventHandler(this.PatientForm_Load);

            this.panelTop.ResumeLayout(false);
            this.panelLeft.ResumeLayout(false);
            this.panelRight.ResumeLayout(false);
            this.panelRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatients)).EndInit();
            this.grpPatientDetails.ResumeLayout(false);
            this.grpPatientDetails.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}