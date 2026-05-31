namespace SmileDentalClinic.Forms.Doctors
{
    partial class DoctorScheduleForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.GroupBox grpScheduleDetails;
        private System.Windows.Forms.GroupBox grpSchedulesList;
        private System.Windows.Forms.Label lblDoctor;
        private System.Windows.Forms.Label lblDayOfWeek;
        private System.Windows.Forms.Label lblStartTime;
        private System.Windows.Forms.Label lblEndTime;
        private System.Windows.Forms.ComboBox cmbDoctor;
        private System.Windows.Forms.ComboBox cmbDayOfWeek;
        private System.Windows.Forms.DateTimePicker dtpStartTime;
        private System.Windows.Forms.DateTimePicker dtpEndTime;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblFilterDoctor;
        private System.Windows.Forms.ComboBox cmbFilterDoctor;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvSchedules;
        private System.Windows.Forms.Label lblTotalRecords;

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
            this.btnClose = new System.Windows.Forms.Button();
            this.grpScheduleDetails = new System.Windows.Forms.GroupBox();
            this.grpSchedulesList = new System.Windows.Forms.GroupBox();
            this.lblDoctor = new System.Windows.Forms.Label();
            this.lblDayOfWeek = new System.Windows.Forms.Label();
            this.lblStartTime = new System.Windows.Forms.Label();
            this.lblEndTime = new System.Windows.Forms.Label();
            this.cmbDoctor = new System.Windows.Forms.ComboBox();
            this.cmbDayOfWeek = new System.Windows.Forms.ComboBox();
            this.dtpStartTime = new System.Windows.Forms.DateTimePicker();
            this.dtpEndTime = new System.Windows.Forms.DateTimePicker();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblFilterDoctor = new System.Windows.Forms.Label();
            this.cmbFilterDoctor = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgvSchedules = new System.Windows.Forms.DataGridView();
            this.lblTotalRecords = new System.Windows.Forms.Label();

            this.panelTop.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.grpScheduleDetails.SuspendLayout();
            this.grpSchedulesList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSchedules)).BeginInit();
            this.SuspendLayout();

            // panelTop
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Controls.Add(this.btnClose);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1000, 60);

            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Size = new System.Drawing.Size(400, 40);
            this.lblTitle.Text = "Doctor & Schedule Management";

            this.btnClose.BackColor = System.Drawing.Color.FromArgb(200, 50, 50);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(920, 12);
            this.btnClose.Size = new System.Drawing.Size(60, 35);
            this.btnClose.Text = "X";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // panelLeft
            this.panelLeft.Controls.Add(this.grpScheduleDetails);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 60);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(370, 490);

            // grpScheduleDetails
            this.grpScheduleDetails.Controls.Add(this.lblDoctor);
            this.grpScheduleDetails.Controls.Add(this.cmbDoctor);
            this.grpScheduleDetails.Controls.Add(this.lblDayOfWeek);
            this.grpScheduleDetails.Controls.Add(this.cmbDayOfWeek);
            this.grpScheduleDetails.Controls.Add(this.lblStartTime);
            this.grpScheduleDetails.Controls.Add(this.dtpStartTime);
            this.grpScheduleDetails.Controls.Add(this.lblEndTime);
            this.grpScheduleDetails.Controls.Add(this.dtpEndTime);
            this.grpScheduleDetails.Controls.Add(this.btnSave);
            this.grpScheduleDetails.Controls.Add(this.btnEdit);
            this.grpScheduleDetails.Controls.Add(this.btnDelete);
            this.grpScheduleDetails.Controls.Add(this.btnCancel);
            this.grpScheduleDetails.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpScheduleDetails.Location = new System.Drawing.Point(15, 15);
            this.grpScheduleDetails.Name = "grpScheduleDetails";
            this.grpScheduleDetails.Size = new System.Drawing.Size(340, 460);
            this.grpScheduleDetails.Text = "Schedule Details";

            int yPos = 35;
            this.lblDoctor.Text = "Doctor: * (type to add new)";
            this.lblDoctor.Location = new System.Drawing.Point(20, yPos);
            this.lblDoctor.Size = new System.Drawing.Size(200, 25);
            this.cmbDoctor.Location = new System.Drawing.Point(20, yPos + 25);
            this.cmbDoctor.Size = new System.Drawing.Size(290, 25);
            this.cmbDoctor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cmbDoctor.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDoctor.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            yPos += 65;

            this.lblDayOfWeek.Text = "Day: *";
            this.lblDayOfWeek.Location = new System.Drawing.Point(20, yPos);
            this.lblDayOfWeek.Size = new System.Drawing.Size(90, 25);
            this.cmbDayOfWeek.Location = new System.Drawing.Point(20, yPos + 25);
            this.cmbDayOfWeek.Size = new System.Drawing.Size(290, 25);
            this.cmbDayOfWeek.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDayOfWeek.Items.AddRange(new object[] { "Saturday", "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday" });
            yPos += 65;

            this.lblStartTime.Text = "Start Time:";
            this.lblStartTime.Location = new System.Drawing.Point(20, yPos);
            this.lblStartTime.Size = new System.Drawing.Size(90, 25);
            this.dtpStartTime.Location = new System.Drawing.Point(20, yPos + 25);
            this.dtpStartTime.Size = new System.Drawing.Size(130, 25);
            this.dtpStartTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpStartTime.ShowUpDown = true;
            yPos += 65;

            this.lblEndTime.Text = "End Time:";
            this.lblEndTime.Location = new System.Drawing.Point(170, yPos - 65);
            this.lblEndTime.Size = new System.Drawing.Size(90, 25);
            this.dtpEndTime.Location = new System.Drawing.Point(170, yPos - 40);
            this.dtpEndTime.Size = new System.Drawing.Size(130, 25);
            this.dtpEndTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpEndTime.ShowUpDown = true;

            yPos = 320;
            int btnWidth = 130;

            this.btnSave.Text = "Save";
            this.btnSave.Location = new System.Drawing.Point(20, yPos);
            this.btnSave.Size = new System.Drawing.Size(btnWidth, 35);
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnEdit.Text = "Edit";
            this.btnEdit.Location = new System.Drawing.Point(165, yPos);
            this.btnEdit.Size = new System.Drawing.Size(btnWidth, 35);
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(255, 140, 0);
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            yPos += 45;

            this.btnDelete.Text = "Delete";
            this.btnDelete.Location = new System.Drawing.Point(20, yPos);
            this.btnDelete.Size = new System.Drawing.Size(btnWidth, 35);
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(200, 50, 50);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.btnCancel.Text = "Cancel";
            this.btnCancel.Location = new System.Drawing.Point(165, yPos);
            this.btnCancel.Size = new System.Drawing.Size(btnWidth, 35);
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(150, 150, 150);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // panelRight
            this.panelRight.Controls.Add(this.grpSchedulesList);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Location = new System.Drawing.Point(370, 60);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(630, 490);

            // grpSchedulesList
            this.grpSchedulesList.Controls.Add(this.lblFilterDoctor);
            this.grpSchedulesList.Controls.Add(this.cmbFilterDoctor);
            this.grpSchedulesList.Controls.Add(this.btnRefresh);
            this.grpSchedulesList.Controls.Add(this.dgvSchedules);
            this.grpSchedulesList.Controls.Add(this.lblTotalRecords);
            this.grpSchedulesList.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpSchedulesList.Location = new System.Drawing.Point(10, 15);
            this.grpSchedulesList.Name = "grpSchedulesList";
            this.grpSchedulesList.Size = new System.Drawing.Size(610, 460);
            this.grpSchedulesList.Text = "Doctor Schedules";

            this.lblFilterDoctor.Text = "Filter:";
            this.lblFilterDoctor.Location = new System.Drawing.Point(20, 35);
            this.lblFilterDoctor.Size = new System.Drawing.Size(50, 25);
            this.cmbFilterDoctor.Location = new System.Drawing.Point(70, 35);
            this.cmbFilterDoctor.Size = new System.Drawing.Size(200, 25);
            this.cmbFilterDoctor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterDoctor.SelectedIndexChanged += new System.EventHandler(this.cmbFilterDoctor_SelectedIndexChanged);

            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Location = new System.Drawing.Point(280, 33);
            this.btnRefresh.Size = new System.Drawing.Size(80, 30);
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.lblTotalRecords.Text = "Total Schedules: 0";
            this.lblTotalRecords.Location = new System.Drawing.Point(380, 38);
            this.lblTotalRecords.Size = new System.Drawing.Size(200, 25);

            this.dgvSchedules.Location = new System.Drawing.Point(20, 75);
            this.dgvSchedules.Size = new System.Drawing.Size(570, 370);
            this.dgvSchedules.ReadOnly = true;
            this.dgvSchedules.AllowUserToAddRows = false;
            this.dgvSchedules.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSchedules.RowHeadersVisible = false;
            this.dgvSchedules.SelectionChanged += new System.EventHandler(this.dgvSchedules_SelectionChanged);
            this.dgvSchedules.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSchedules_CellDoubleClick);

            // DoctorScheduleForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 550);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "DoctorScheduleForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Doctor & Schedule Management";
            this.Load += new System.EventHandler(this.DoctorScheduleForm_Load);

            this.panelTop.ResumeLayout(false);
            this.panelLeft.ResumeLayout(false);
            this.panelRight.ResumeLayout(false);
            this.grpScheduleDetails.ResumeLayout(false);
            this.grpSchedulesList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSchedules)).EndInit();
            this.ResumeLayout(false);
        }
    }
}