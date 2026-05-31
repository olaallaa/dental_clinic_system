using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SmileDentalClinic
{
    public partial class PatientManagementForm : Form
    {
        private DatabaseHelper db = new DatabaseHelper();
        private bool viewHistoryMode = false;
        private int selectedPatientId = 0;

        public PatientManagementForm(bool historyMode = false)
        {
            InitializeComponent();
            viewHistoryMode = historyMode;
            if (viewHistoryMode)
            {
                this.Text = "Patient History";
                btnAdd.Visible = false;
                btnUpdate.Visible = false;
                btnDelete.Visible = false;
                LoadPatientsForHistory();
            }
            else
            {
                LoadPatients();
            }
        }

        private void LoadPatients()
        {
            string query = "SELECT PatientID, PatientNumber, Name, Phone, Age, Gender, Address FROM PATIENT WHERE IsActive = 1 ORDER BY PatientID";
            DataTable dt = db.ExecuteQuery(query);
            dgvPatients.DataSource = dt;
            if (dgvPatients.Columns.Contains("PatientID"))
                dgvPatients.Columns["PatientID"].Visible = false;

            FormatDataGridView(dgvPatients);
        }

        private void FormatDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(230, 230, 230);
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 248, 248);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(26, 26, 46);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(67, 97, 238);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.EnableHeadersVisualStyles = false;
        }

        private void LoadPatientsForHistory()
        {
            string query = "SELECT PatientID, PatientNumber, Name, Phone FROM PATIENT WHERE IsActive = 1 ORDER BY Name";
            DataTable dt = db.ExecuteQuery(query);
            dgvPatients.DataSource = dt;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchTerm))
            {
                LoadPatients();
                return;
            }

            string query = @"SELECT PatientID, PatientNumber, Name, Phone, Age, Gender, Address
                           FROM PATIENT
                           WHERE IsActive = 1 AND (Name LIKE @Search OR PatientNumber LIKE @Search OR Phone LIKE @Search)";
            SqlParameter[] param = { new SqlParameter("@Search", "%" + searchTerm + "%") };
            DataTable dt = db.ExecuteQuery(query, param);
            dgvPatients.DataSource = dt;
        }

        private void dgvPatients_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPatients.Rows[e.RowIndex];
                selectedPatientId = Convert.ToInt32(row.Cells["PatientID"].Value);

                if (viewHistoryMode)
                {
                    ShowPatientHistory(selectedPatientId);
                    return;
                }

                txtName.Text = row.Cells["Name"].Value.ToString();
                txtPhone.Text = row.Cells["Phone"].Value.ToString();
                txtAge.Text = row.Cells["Age"].Value.ToString();
                txtAddress.Text = row.Cells["Address"].Value.ToString();
                cmbGender.Text = row.Cells["Gender"].Value.ToString();
            }
        }

        private void ShowPatientHistory(int patientId)
        {
            string query = @"SELECT v.VisitDate, v.Diagnosis, v.TreatmentNotes, d.Name as DoctorName,
                                   tt.TreatmentName, v.Cost
                            FROM VISIT v
                            JOIN DOCTOR d ON v.DoctorID = d.DoctorID
                            LEFT JOIN TREATMENT_TYPE tt ON v.TreatmentID = tt.TreatmentID
                            WHERE v.PatientID = @PatientID
                            ORDER BY v.VisitDate DESC";

            SqlParameter[] param = { new SqlParameter("@PatientID", patientId) };
            DataTable dt = db.ExecuteQuery(query, param);

            Form historyForm = new Form();
            historyForm.Text = "Patient Visit History";
            historyForm.Size = new System.Drawing.Size(800, 500);
            historyForm.StartPosition = FormStartPosition.CenterParent;

            DataGridView dgvHistory = new DataGridView();
            dgvHistory.Dock = DockStyle.Fill;
            dgvHistory.DataSource = dt;
            historyForm.Controls.Add(dgvHistory);

            historyForm.ShowDialog();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            string nextNumber = GeneratePatientNumber();
            string query = @"INSERT INTO PATIENT (PatientNumber, Name, Phone, Age, Address, Gender, RegistrationDate)
                           VALUES (@PatientNumber, @Name, @Phone, @Age, @Address, @Gender, GETDATE())";

            SqlParameter[] parameters = {
                new SqlParameter("@PatientNumber", nextNumber),
                new SqlParameter("@Name", txtName.Text.Trim()),
                new SqlParameter("@Phone", txtPhone.Text.Trim()),
                new SqlParameter("@Age", int.Parse(txtAge.Text)),
                new SqlParameter("@Address", txtAddress.Text.Trim()),
                new SqlParameter("@Gender", cmbGender.SelectedItem.ToString())
            };

            int result = db.ExecuteNonQuery(query, parameters);
            if (result > 0)
            {
                MessageBox.Show("Patient added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadPatients();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedPatientId == 0)
            {
                MessageBox.Show("Please select a patient to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput()) return;

            string query = @"UPDATE PATIENT SET Name = @Name, Phone = @Phone, Age = @Age,
                           Address = @Address, Gender = @Gender WHERE PatientID = @PatientID";

            SqlParameter[] parameters = {
                new SqlParameter("@PatientID", selectedPatientId),
                new SqlParameter("@Name", txtName.Text.Trim()),
                new SqlParameter("@Phone", txtPhone.Text.Trim()),
                new SqlParameter("@Age", int.Parse(txtAge.Text)),
                new SqlParameter("@Address", txtAddress.Text.Trim()),
                new SqlParameter("@Gender", cmbGender.SelectedItem.ToString())
            };

            int result = db.ExecuteNonQuery(query, parameters);
            if (result > 0)
            {
                MessageBox.Show("Patient updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadPatients();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedPatientId == 0)
            {
                MessageBox.Show("Please select a patient to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this patient?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string query = "UPDATE PATIENT SET IsActive = 0 WHERE PatientID = @PatientID";
                SqlParameter[] parameters = { new SqlParameter("@PatientID", selectedPatientId) };
                int rows = db.ExecuteNonQuery(query, parameters);
                if (rows > 0)
                {
                    MessageBox.Show("Patient deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadPatients();
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtPhone.Clear();
            txtAge.Clear();
            txtAddress.Clear();
            cmbGender.SelectedIndex = -1;
            selectedPatientId = 0;
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter patient name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Please enter phone number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(txtAge.Text, out int age) || age < 0 || age > 120)
            {
                MessageBox.Show("Please enter a valid age (0-120).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cmbGender.SelectedItem == null)
            {
                MessageBox.Show("Please select gender.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private string GeneratePatientNumber()
        {
            string query = "SELECT TOP 1 PatientNumber FROM PATIENT ORDER BY PatientID DESC";
            DataTable dt = db.ExecuteQuery(query);

            if (dt.Rows.Count == 0)
                return "P001";

            string lastNumber = dt.Rows[0]["PatientNumber"].ToString();
            int num = int.Parse(lastNumber.Substring(1)) + 1;
            return "P" + num.ToString("D3");
        }
    }
}