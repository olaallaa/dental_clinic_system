namespace SmileDentalClinic.Forms.Appointments
{
    partial class AppointmentForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.GroupBox grpBooking;
        private System.Windows.Forms.GroupBox grpCalendar;
        private System.Windows.Forms.Label lblMonthYear;
        private System.Windows.Forms.Button btnPrevMonth;
        private System.Windows.Forms.Button btnNextMonth;
        private System.Windows.Forms.Button btnToday;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.ComboBox cmbFilterDoctor;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvAppointments;
        private System.Windows.Forms.Label lblPatient;
        private System.Windows.Forms.Label lblDoctor;
        private System.Windows.Forms.Label lblAppointmentDate;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label lblDuration;
        private System.Windows.Forms.ComboBox cmbPatient;
        private System.Windows.Forms.ComboBox cmbDoctor;
        private System.Windows.Forms.DateTimePicker dtpAppointmentDate;
        private System.Windows.Forms.DateTimePicker dtpTime;
        private System.Windows.Forms.NumericUpDown nudDuration;
        private System.Windows.Forms.Button btnBook;
        private System.Windows.Forms.Button btnCancelAppointment;
        private System.Windows.Forms.Button btnComplete;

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
            this.grpBooking = new System.Windows.Forms.GroupBox();
            this.grpCalendar = new System.Windows.Forms.GroupBox();
            this.lblMonthYear = new System.Windows.Forms.Label();
            this.btnPrevMonth = new System.Windows.Forms.Button();
            this.btnNextMonth = new System.Windows.Forms.Button();
            this.btnToday = new System.Windows.Forms.Button();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.cmbFilterDoctor = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgvAppointments = new System.Windows.Forms.DataGridView();
            this.lblPatient = new System.Windows.Forms.Label();
            this.lblDoctor = new System.Windows.Forms.Label();
            this.lblAppointmentDate = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.lblDuration = new System.Windows.Forms.Label();
            this.cmbPatient = new System.Windows.Forms.ComboBox();
            this.cmbDoctor = new System.Windows.Forms.ComboBox();
            this.dtpAppointmentDate = new System.Windows.Forms.DateTimePicker();
            this.dtpTime = new System.Windows.Forms.DateTimePicker();
            this.nudDuration = new System.Windows.Forms.NumericUpDown();
            this.btnBook = new System.Windows.Forms.Button();
            this.btnCancelAppointment = new System.Windows.Forms.Button();
            this.btnComplete = new System.Windows.Forms.Button();

            this.panelTop.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.grpBooking.SuspendLayout();
            this.grpCalendar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDuration)).BeginInit();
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
            this.lblTitle.Size = new System.Drawing.Size(350, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Appointment Management";

            // btnClose
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(200, 50, 50);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(1020, 12);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(60, 35);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "✕";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // panelLeft - Booking Panel
            this.panelLeft.Controls.Add(this.grpBooking);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 60);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(350, 540);
            this.panelLeft.TabIndex = 1;

            // grpBooking
            this.grpBooking.Controls.Add(this.lblPatient);
            this.grpBooking.Controls.Add(this.cmbPatient);
            this.grpBooking.Controls.Add(this.lblDoctor);
            this.grpBooking.Controls.Add(this.cmbDoctor);
            this.grpBooking.Controls.Add(this.lblAppointmentDate);
            this.grpBooking.Controls.Add(this.dtpAppointmentDate);
            this.grpBooking.Controls.Add(this.lblTime);
            this.grpBooking.Controls.Add(this.dtpTime);
            this.grpBooking.Controls.Add(this.lblDuration);
            this.grpBooking.Controls.Add(this.nudDuration);
            this.grpBooking.Controls.Add(this.btnBook);
            this.grpBooking.Controls.Add(this.btnCancelAppointment);
            this.grpBooking.Controls.Add(this.btnComplete);
            this.grpBooking.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpBooking.Location = new System.Drawing.Point(15, 15);
            this.grpBooking.Name = "grpBooking";
            this.grpBooking.Size = new System.Drawing.Size(320, 510);
            this.grpBooking.TabIndex = 0;
            this.grpBooking.Text = "Book Appointment";

            int yPos = 35;
            int labelX = 20;
            int controlX = 120;

            this.lblPatient.Text = "Patient: *";
            this.lblPatient.Location = new System.Drawing.Point(labelX, yPos);
            this.lblPatient.Size = new System.Drawing.Size(90, 25);
            this.cmbPatient.Location = new System.Drawing.Point(controlX, yPos);
            this.cmbPatient.Size = new System.Drawing.Size(180, 25);
            this.cmbPatient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            yPos += 45;

            this.lblDoctor.Text = "Doctor: *";
            this.lblDoctor.Location = new System.Drawing.Point(labelX, yPos);
            this.lblDoctor.Size = new System.Drawing.Size(90, 25);
            this.cmbDoctor.Location = new System.Drawing.Point(controlX, yPos);
            this.cmbDoctor.Size = new System.Drawing.Size(180, 25);
            this.cmbDoctor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            yPos += 45;

            this.lblAppointmentDate.Text = "Date: *";
            this.lblAppointmentDate.Location = new System.Drawing.Point(labelX, yPos);
            this.lblAppointmentDate.Size = new System.Drawing.Size(90, 25);
            this.dtpAppointmentDate.Location = new System.Drawing.Point(controlX, yPos);
            this.dtpAppointmentDate.Size = new System.Drawing.Size(180, 25);
            this.dtpAppointmentDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            yPos += 45;

            this.lblTime.Text = "Time:";
            this.lblTime.Location = new System.Drawing.Point(labelX, yPos);
            this.lblTime.Size = new System.Drawing.Size(90, 25);
            this.dtpTime.Location = new System.Drawing.Point(controlX, yPos);
            this.dtpTime.Size = new System.Drawing.Size(100, 25);
            this.dtpTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpTime.ShowUpDown = true;
            yPos += 45;

            this.lblDuration.Text = "Duration (min):";
            this.lblDuration.Location = new System.Drawing.Point(labelX, yPos);
            this.lblDuration.Size = new System.Drawing.Size(100, 25);
            this.nudDuration.Location = new System.Drawing.Point(controlX, yPos);
            this.nudDuration.Size = new System.Drawing.Size(80, 25);
            this.nudDuration.Minimum = 15;
            this.nudDuration.Maximum = 120;
            this.nudDuration.Increment = 15;
            this.nudDuration.Value = 30;
            yPos += 55;

            this.btnBook.Text = "📅 Book Appointment";
            this.btnBook.Location = new System.Drawing.Point(20, yPos);
            this.btnBook.Size = new System.Drawing.Size(280, 40);
            this.btnBook.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnBook.ForeColor = System.Drawing.Color.White;
            this.btnBook.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBook.Click += new System.EventHandler(this.btnBook_Click);
            yPos += 55;

            this.btnComplete.Text = "✅ Mark Completed";
            this.btnComplete.Location = new System.Drawing.Point(20, yPos);
            this.btnComplete.Size = new System.Drawing.Size(135, 40);
            this.btnComplete.BackColor = System.Drawing.Color.FromArgb(0, 150, 0);
            this.btnComplete.ForeColor = System.Drawing.Color.White;
            this.btnComplete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnComplete.Click += new System.EventHandler(this.btnComplete_Click);

            this.btnCancelAppointment.Text = "❌ Cancel";
            this.btnCancelAppointment.Location = new System.Drawing.Point(165, yPos);
            this.btnCancelAppointment.Size = new System.Drawing.Size(135, 40);
            this.btnCancelAppointment.BackColor = System.Drawing.Color.FromArgb(200, 50, 50);
            this.btnCancelAppointment.ForeColor = System.Drawing.Color.White;
            this.btnCancelAppointment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelAppointment.Click += new System.EventHandler(this.btnCancelAppointment_Click);

            // panelRight - Calendar/List Panel
            this.panelRight.Controls.Add(this.grpCalendar);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Location = new System.Drawing.Point(350, 60);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(750, 540);
            this.panelRight.TabIndex = 2;

            // grpCalendar
            this.grpCalendar.Controls.Add(this.lblMonthYear);
            this.grpCalendar.Controls.Add(this.btnPrevMonth);
            this.grpCalendar.Controls.Add(this.btnNextMonth);
            this.grpCalendar.Controls.Add(this.btnToday);
            this.grpCalendar.Controls.Add(this.dtpDate);
            this.grpCalendar.Controls.Add(this.cmbFilterDoctor);
            this.grpCalendar.Controls.Add(this.btnRefresh);
            this.grpCalendar.Controls.Add(this.dgvAppointments);
            this.grpCalendar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpCalendar.Location = new System.Drawing.Point(10, 10);
            this.grpCalendar.Name = "grpCalendar";
            this.grpCalendar.Size = new System.Drawing.Size(730, 520);
            this.grpCalendar.TabIndex = 0;
            this.grpCalendar.Text = "Appointments";

            // Calendar controls
            this.btnPrevMonth.Text = "◀";
            this.btnPrevMonth.Location = new System.Drawing.Point(20, 30);
            this.btnPrevMonth.Size = new System.Drawing.Size(40, 30);
            this.btnPrevMonth.Click += new System.EventHandler(this.btnPrevMonth_Click);

            this.lblMonthYear.Text = "January 2026";
            this.lblMonthYear.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblMonthYear.Location = new System.Drawing.Point(70, 30);
            this.lblMonthYear.Size = new System.Drawing.Size(200, 30);
            this.lblMonthYear.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.btnNextMonth.Text = "▶";
            this.btnNextMonth.Location = new System.Drawing.Point(280, 30);
            this.btnNextMonth.Size = new System.Drawing.Size(40, 30);
            this.btnNextMonth.Click += new System.EventHandler(this.btnNextMonth_Click);

            this.btnToday.Text = "Today";
            this.btnToday.Location = new System.Drawing.Point(340, 30);
            this.btnToday.Size = new System.Drawing.Size(80, 30);
            this.btnToday.Click += new System.EventHandler(this.btnToday_Click);

            this.dtpDate.Location = new System.Drawing.Point(440, 32);
            this.dtpDate.Size = new System.Drawing.Size(120, 25);
            this.dtpDate.ValueChanged += new System.EventHandler(this.dtpDate_ValueChanged);

            this.cmbFilterDoctor.Location = new System.Drawing.Point(20, 75);
            this.cmbFilterDoctor.Size = new System.Drawing.Size(200, 25);
            this.cmbFilterDoctor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterDoctor.SelectedIndexChanged += new System.EventHandler(this.cmbFilterDoctor_SelectedIndexChanged);

            this.btnRefresh.Text = "↻ Refresh";
            this.btnRefresh.Location = new System.Drawing.Point(240, 73);
            this.btnRefresh.Size = new System.Drawing.Size(100, 30);
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // DataGridView
            this.dgvAppointments.Location = new System.Drawing.Point(20, 115);
            this.dgvAppointments.Size = new System.Drawing.Size(690, 390);
            this.dgvAppointments.ReadOnly = true;
            this.dgvAppointments.AllowUserToAddRows = false;
            this.dgvAppointments.AllowUserToDeleteRows = false;
            this.dgvAppointments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAppointments.MultiSelect = false;
            this.dgvAppointments.RowHeadersVisible = false;
            this.dgvAppointments.SelectionChanged += new System.EventHandler(this.dgvAppointments_SelectionChanged);

            // AppointmentForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "AppointmentForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Appointment Management";
            this.Load += new System.EventHandler(this.AppointmentForm_Load);

            this.panelTop.ResumeLayout(false);
            this.panelLeft.ResumeLayout(false);
            this.panelRight.ResumeLayout(false);
            this.grpBooking.ResumeLayout(false);
            this.grpCalendar.ResumeLayout(false);
            this.grpCalendar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDuration)).EndInit();
            this.ResumeLayout(false);
        }
    }
}