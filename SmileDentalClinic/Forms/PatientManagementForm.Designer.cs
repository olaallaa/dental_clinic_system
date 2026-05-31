using System;
using System.Windows.Forms;

namespace SmileDentalClinic
{
    partial class PatientManagementForm
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvPatients;
        private TextBox txtSearch;
        private Button btnSearch;
        private TextBox txtName;
        private TextBox txtPhone;
        private TextBox txtAge;
        private TextBox txtAddress;
        private ComboBox cmbGender;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Label lblName;
        private Label lblPhone;
        private Label lblAge;
        private Label lblAddress;
        private Label lblGender;
        private Label lblSearch;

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
            this.dgvPatients = new DataGridView();
            this.txtSearch = new TextBox();
            this.btnSearch = new Button();
            this.txtName = new TextBox();
            this.txtPhone = new TextBox();
            this.txtAge = new TextBox();
            this.txtAddress = new TextBox();
            this.cmbGender = new ComboBox();
            this.btnAdd = new Button();
            this.btnUpdate = new Button();
            this.btnDelete = new Button();
            this.btnClear = new Button();
            this.lblName = new Label();
            this.lblPhone = new Label();
            this.lblAge = new Label();
            this.lblAddress = new Label();
            this.lblGender = new Label();
            this.lblSearch = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatients)).BeginInit();
            this.SuspendLayout();

            // dgvPatients
            this.dgvPatients.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvPatients.Location = new System.Drawing.Point(12, 50);
            this.dgvPatients.Size = new System.Drawing.Size(600, 450);
            this.dgvPatients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvPatients.MultiSelect = false;
            this.dgvPatients.CellClick += new DataGridViewCellEventHandler(this.dgvPatients_CellClick);

            // lblSearch
            this.lblSearch.Text = "Search:";
            this.lblSearch.Location = new System.Drawing.Point(12, 20);
            this.lblSearch.Size = new System.Drawing.Size(50, 23);

            // txtSearch
            this.txtSearch.Location = new System.Drawing.Point(70, 17);
            this.txtSearch.Size = new System.Drawing.Size(200, 22);

            // btnSearch
            this.btnSearch.Location = new System.Drawing.Point(280, 15);
            this.btnSearch.Text = "Search";
            this.btnSearch.Size = new System.Drawing.Size(75, 25);
            this.btnSearch.Click += new EventHandler(this.btnSearch_Click);

            // Labels and TextBoxes
            this.lblName.Text = "Name:";
            this.lblName.Location = new System.Drawing.Point(630, 50);
            this.lblName.Size = new System.Drawing.Size(60, 23);
            this.txtName.Location = new System.Drawing.Point(700, 47);
            this.txtName.Size = new System.Drawing.Size(250, 22);

            this.lblPhone.Text = "Phone:";
            this.lblPhone.Location = new System.Drawing.Point(630, 80);
            this.lblPhone.Size = new System.Drawing.Size(60, 23);
            this.txtPhone.Location = new System.Drawing.Point(700, 77);
            this.txtPhone.Size = new System.Drawing.Size(250, 22);

            this.lblAge.Text = "Age:";
            this.lblAge.Location = new System.Drawing.Point(630, 110);
            this.lblAge.Size = new System.Drawing.Size(60, 23);
            this.txtAge.Location = new System.Drawing.Point(700, 107);
            this.txtAge.Size = new System.Drawing.Size(250, 22);

            this.lblAddress.Text = "Address:";
            this.lblAddress.Location = new System.Drawing.Point(630, 140);
            this.lblAddress.Size = new System.Drawing.Size(60, 23);
            this.txtAddress.Location = new System.Drawing.Point(700, 137);
            this.txtAddress.Size = new System.Drawing.Size(250, 22);

            this.lblGender.Text = "Gender:";
            this.lblGender.Location = new System.Drawing.Point(630, 170);
            this.lblGender.Size = new System.Drawing.Size(60, 23);
            this.cmbGender.Location = new System.Drawing.Point(700, 167);
            this.cmbGender.Size = new System.Drawing.Size(150, 24);
            this.cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbGender.Items.AddRange(new object[] { "Male", "Female" });

            // Buttons
            this.btnAdd.Text = "Add";
            this.btnAdd.Location = new System.Drawing.Point(630, 210);
            this.btnAdd.Size = new System.Drawing.Size(90, 30);
            this.btnAdd.Click += new EventHandler(this.btnAdd_Click);

            this.btnUpdate.Text = "Update";
            this.btnUpdate.Location = new System.Drawing.Point(730, 210);
            this.btnUpdate.Size = new System.Drawing.Size(90, 30);
            this.btnUpdate.Click += new EventHandler(this.btnUpdate_Click);

            this.btnDelete.Text = "Delete";
            this.btnDelete.Location = new System.Drawing.Point(830, 210);
            this.btnDelete.Size = new System.Drawing.Size(90, 30);
            this.btnDelete.Click += new EventHandler(this.btnDelete_Click);

            this.btnClear.Text = "Clear";
            this.btnClear.Location = new System.Drawing.Point(930, 210);
            this.btnClear.Size = new System.Drawing.Size(90, 30);
            this.btnClear.Click += new EventHandler(this.btnClear_Click);

            // Form
            this.ClientSize = new System.Drawing.Size(1040, 520);
            this.Controls.Add(this.dgvPatients);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblAge);
            this.Controls.Add(this.txtAge);
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.lblGender);
            this.Controls.Add(this.cmbGender);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClear);
            this.Text = "Patient Management";
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);

            ((System.ComponentModel.ISupportInitialize)(this.dgvPatients)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}