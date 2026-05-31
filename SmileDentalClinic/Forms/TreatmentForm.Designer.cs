namespace SmileDentalClinic.Forms.Treatments
{
    partial class TreatmentForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.GroupBox grpTreatmentDetails;
        private System.Windows.Forms.Label lblTreatmentCode;
        private System.Windows.Forms.Label lblTreatmentName;
        private System.Windows.Forms.Label lblDefaultCost;
        private System.Windows.Forms.TextBox txtTreatmentCode;
        private System.Windows.Forms.TextBox txtTreatmentName;
        private System.Windows.Forms.NumericUpDown nudDefaultCost;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.DataGridView dgvTreatments;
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
            this.grpTreatmentDetails = new System.Windows.Forms.GroupBox();
            this.lblTreatmentCode = new System.Windows.Forms.Label();
            this.lblTreatmentName = new System.Windows.Forms.Label();
            this.lblDefaultCost = new System.Windows.Forms.Label();
            this.txtTreatmentCode = new System.Windows.Forms.TextBox();
            this.txtTreatmentName = new System.Windows.Forms.TextBox();
            this.nudDefaultCost = new System.Windows.Forms.NumericUpDown();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.dgvTreatments = new System.Windows.Forms.DataGridView();
            this.lblTotalRecords = new System.Windows.Forms.Label();

            this.panelTop.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.grpTreatmentDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDefaultCost)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTreatments)).BeginInit();
            this.SuspendLayout();

            // panelTop
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Controls.Add(this.btnClose);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Size = new System.Drawing.Size(950, 60);

            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Size = new System.Drawing.Size(350, 40);
            this.lblTitle.Text = "Treatment Management";

            this.btnClose.BackColor = System.Drawing.Color.FromArgb(200, 50, 50);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(870, 12);
            this.btnClose.Size = new System.Drawing.Size(60, 35);
            this.btnClose.Text = "X";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // panelLeft
            this.panelLeft.Controls.Add(this.grpTreatmentDetails);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 60);
            this.panelLeft.Size = new System.Drawing.Size(350, 490);

            // grpTreatmentDetails
            this.grpTreatmentDetails.Controls.Add(this.lblTreatmentCode);
            this.grpTreatmentDetails.Controls.Add(this.txtTreatmentCode);
            this.grpTreatmentDetails.Controls.Add(this.lblTreatmentName);
            this.grpTreatmentDetails.Controls.Add(this.txtTreatmentName);
            this.grpTreatmentDetails.Controls.Add(this.lblDefaultCost);
            this.grpTreatmentDetails.Controls.Add(this.nudDefaultCost);
            this.grpTreatmentDetails.Controls.Add(this.btnSave);
            this.grpTreatmentDetails.Controls.Add(this.btnEdit);
            this.grpTreatmentDetails.Controls.Add(this.btnDelete);
            this.grpTreatmentDetails.Controls.Add(this.btnCancel);
            this.grpTreatmentDetails.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpTreatmentDetails.Location = new System.Drawing.Point(15, 15);
            this.grpTreatmentDetails.Name = "grpTreatmentDetails";
            this.grpTreatmentDetails.Size = new System.Drawing.Size(320, 460);
            this.grpTreatmentDetails.Text = "Treatment Details";

            int yPos = 35;
            this.lblTreatmentCode.Text = "Code:";
            this.lblTreatmentCode.Location = new System.Drawing.Point(20, yPos);
            this.lblTreatmentCode.Size = new System.Drawing.Size(80, 25);
            this.txtTreatmentCode.Location = new System.Drawing.Point(110, yPos);
            this.txtTreatmentCode.Size = new System.Drawing.Size(180, 25);
            this.txtTreatmentCode.ReadOnly = true;
            this.txtTreatmentCode.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            yPos += 50;

            this.lblTreatmentName.Text = "Name: *";
            this.lblTreatmentName.Location = new System.Drawing.Point(20, yPos);
            this.lblTreatmentName.Size = new System.Drawing.Size(80, 25);
            this.txtTreatmentName.Location = new System.Drawing.Point(110, yPos);
            this.txtTreatmentName.Size = new System.Drawing.Size(180, 25);
            yPos += 50;

            this.lblDefaultCost.Text = "Cost: *";
            this.lblDefaultCost.Location = new System.Drawing.Point(20, yPos);
            this.lblDefaultCost.Size = new System.Drawing.Size(80, 25);
            this.nudDefaultCost.Location = new System.Drawing.Point(110, yPos);
            this.nudDefaultCost.Size = new System.Drawing.Size(120, 25);
            this.nudDefaultCost.DecimalPlaces = 2;
            this.nudDefaultCost.Maximum = 99999;
            yPos += 60;

            int btnY = 280;
            int btnWidth = 130;

            this.btnSave.Text = "Save";
            this.btnSave.Location = new System.Drawing.Point(20, btnY);
            this.btnSave.Size = new System.Drawing.Size(btnWidth, 35);
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnEdit.Text = "Edit";
            this.btnEdit.Location = new System.Drawing.Point(165, btnY);
            this.btnEdit.Size = new System.Drawing.Size(btnWidth, 35);
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(255, 140, 0);
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            btnY += 45;

            this.btnDelete.Text = "Delete";
            this.btnDelete.Location = new System.Drawing.Point(20, btnY);
            this.btnDelete.Size = new System.Drawing.Size(btnWidth, 35);
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(200, 50, 50);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.btnCancel.Text = "Cancel";
            this.btnCancel.Location = new System.Drawing.Point(165, btnY);
            this.btnCancel.Size = new System.Drawing.Size(btnWidth, 35);
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(150, 150, 150);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // panelRight
            this.panelRight.Controls.Add(this.lblTotalRecords);
            this.panelRight.Controls.Add(this.dgvTreatments);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Location = new System.Drawing.Point(350, 60);
            this.panelRight.Size = new System.Drawing.Size(600, 490);

            this.lblTotalRecords.Text = "Total Treatments: 0";
            this.lblTotalRecords.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTotalRecords.Location = new System.Drawing.Point(15, 15);
            this.lblTotalRecords.Size = new System.Drawing.Size(200, 25);

            this.dgvTreatments.Location = new System.Drawing.Point(15, 50);
            this.dgvTreatments.Size = new System.Drawing.Size(570, 425);
            this.dgvTreatments.ReadOnly = true;
            this.dgvTreatments.AllowUserToAddRows = false;
            this.dgvTreatments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTreatments.RowHeadersVisible = false;
            this.dgvTreatments.SelectionChanged += new System.EventHandler(this.dgvTreatments_SelectionChanged);
            this.dgvTreatments.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTreatments_CellDoubleClick);

            // TreatmentForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(950, 550);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "TreatmentForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Treatment Management";
            this.Load += new System.EventHandler(this.TreatmentForm_Load);

            this.panelTop.ResumeLayout(false);
            this.panelLeft.ResumeLayout(false);
            this.panelRight.ResumeLayout(false);
            this.grpTreatmentDetails.ResumeLayout(false);
            this.grpTreatmentDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDefaultCost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTreatments)).EndInit();
            this.ResumeLayout(false);
        }
    }
}