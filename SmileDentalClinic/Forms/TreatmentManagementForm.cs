using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SmileDentalClinic
{
    public partial class TreatmentManagementForm : Form
    {
        private DatabaseHelper db = new DatabaseHelper();
        private int selectedTreatmentId = 0;

        public TreatmentManagementForm()
        {
            InitializeComponent();
            LoadTreatments();
        }

        private void InitializeComponent()
        {
            this.dgvTreatments = new DataGridView();
            this.txtTreatmentName = new TextBox();
            this.txtDefaultCost = new TextBox();
            this.btnAdd = new Button();
            this.btnUpdate = new Button();
            this.btnDelete = new Button();
            this.btnClear = new Button();
            this.lblName = new Label();
            this.lblCost = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTreatments)).BeginInit();
            this.SuspendLayout();

            // dgvTreatments
            this.dgvTreatments.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvTreatments.Location = new System.Drawing.Point(12, 12);
            this.dgvTreatments.Size = new System.Drawing.Size(500, 400);
            this.dgvTreatments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvTreatments.MultiSelect = false;
            this.dgvTreatments.CellClick += new DataGridViewCellEventHandler(this.dgvTreatments_CellClick);

            // Labels and TextBoxes
            this.lblName.Text = "Treatment Name:";
            this.lblName.Location = new System.Drawing.Point(530, 20);
            this.lblName.Size = new System.Drawing.Size(110, 23);
            this.txtTreatmentName.Location = new System.Drawing.Point(650, 17);
            this.txtTreatmentName.Size = new System.Drawing.Size(200, 22);

            this.lblCost.Text = "Default Cost:";
            this.lblCost.Location = new System.Drawing.Point(530, 60);
            this.lblCost.Size = new System.Drawing.Size(110, 23);
            this.txtDefaultCost.Location = new System.Drawing.Point(650, 57);
            this.txtDefaultCost.Size = new System.Drawing.Size(150, 22);

            // Buttons
            this.btnAdd.Text = "Add";
            this.btnAdd.Location = new System.Drawing.Point(530, 100);
            this.btnAdd.Size = new System.Drawing.Size(90, 30);
            this.btnAdd.Click += new EventHandler(this.btnAdd_Click);

            this.btnUpdate.Text = "Update";
            this.btnUpdate.Location = new System.Drawing.Point(630, 100);
            this.btnUpdate.Size = new System.Drawing.Size(90, 30);
            this.btnUpdate.Click += new EventHandler(this.btnUpdate_Click);

            this.btnDelete.Text = "Delete";
            this.btnDelete.Location = new System.Drawing.Point(730, 100);
            this.btnDelete.Size = new System.Drawing.Size(90, 30);
            this.btnDelete.Click += new EventHandler(this.btnDelete_Click);

            this.btnClear.Text = "Clear";
            this.btnClear.Location = new System.Drawing.Point(830, 100);
            this.btnClear.Size = new System.Drawing.Size(90, 30);
            this.btnClear.Click += new EventHandler(this.btnClear_Click);

            // Form
            this.ClientSize = new System.Drawing.Size(940, 430);
            this.Controls.Add(this.dgvTreatments);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtTreatmentName);
            this.Controls.Add(this.lblCost);
            this.Controls.Add(this.txtDefaultCost);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClear);
            this.Text = "Treatment Types Management";
            this.StartPosition = FormStartPosition.CenterParent;

            ((System.ComponentModel.ISupportInitialize)(this.dgvTreatments)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private DataGridView dgvTreatments;
        private TextBox txtTreatmentName;
        private TextBox txtDefaultCost;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Label lblName;
        private Label lblCost;

        private void LoadTreatments()
        {
            string query = "SELECT TreatmentID, TreatmentName, DefaultCost FROM TREATMENT_TYPE ORDER BY TreatmentName";
            DataTable dt = db.ExecuteQuery(query);
            dgvTreatments.DataSource = dt;
            if (dgvTreatments.Columns.Contains("TreatmentID"))
                dgvTreatments.Columns["TreatmentID"].Visible = false;
        }

        private void dgvTreatments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvTreatments.Rows[e.RowIndex];
                selectedTreatmentId = Convert.ToInt32(row.Cells["TreatmentID"].Value);
                txtTreatmentName.Text = row.Cells["TreatmentName"].Value.ToString();
                txtDefaultCost.Text = row.Cells["DefaultCost"].Value.ToString();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            string query = "INSERT INTO TREATMENT_TYPE (TreatmentName, DefaultCost) VALUES (@Name, @Cost)";
            SqlParameter[] parameters = {
                new SqlParameter("@Name", txtTreatmentName.Text.Trim()),
                new SqlParameter("@Cost", decimal.Parse(txtDefaultCost.Text))
            };

            int result = db.ExecuteNonQuery(query, parameters);
            if (result > 0)
            {
                MessageBox.Show("Treatment type added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadTreatments();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedTreatmentId == 0)
            {
                MessageBox.Show("Please select a treatment to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput()) return;

            string query = "UPDATE TREATMENT_TYPE SET TreatmentName = @Name, DefaultCost = @Cost WHERE TreatmentID = @ID";
            SqlParameter[] parameters = {
                new SqlParameter("@ID", selectedTreatmentId),
                new SqlParameter("@Name", txtTreatmentName.Text.Trim()),
                new SqlParameter("@Cost", decimal.Parse(txtDefaultCost.Text))
            };

            int result = db.ExecuteNonQuery(query, parameters);
            if (result > 0)
            {
                MessageBox.Show("Treatment type updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadTreatments();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedTreatmentId == 0)
            {
                MessageBox.Show("Please select a treatment to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this treatment type?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string query = "DELETE FROM TREATMENT_TYPE WHERE TreatmentID = @ID";
                SqlParameter[] parameters = { new SqlParameter("@ID", selectedTreatmentId) };
                int rows = db.ExecuteNonQuery(query, parameters);
                if (rows > 0)
                {
                    MessageBox.Show("Treatment type deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadTreatments();
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtTreatmentName.Clear();
            txtDefaultCost.Clear();
            selectedTreatmentId = 0;
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtTreatmentName.Text))
            {
                MessageBox.Show("Please enter treatment name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(txtDefaultCost.Text, out decimal cost) || cost < 0)
            {
                MessageBox.Show("Please enter a valid cost (positive number).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}