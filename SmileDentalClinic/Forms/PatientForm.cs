using System;
using System.Drawing;
using System.Windows.Forms;
using SmileDentalClinic.DataAccess;
using SmileDentalClinic.Models;
using SmileDentalClinic.Utilities;

namespace SmileDentalClinic.Forms.Patients
{
    public partial class PatientForm : Form
    {
        private readonly PatientRepository _patientRepository;
        private Patient _selectedPatient;
        private bool _isEditMode = false;

        public PatientForm()
        {
            InitializeComponent();
            _patientRepository = new PatientRepository();
        }

        private void PatientForm_Load(object sender, EventArgs e)
        {
            LoadPatients();
            ClearForm();
            SetupGridView();
        }

        private void SetupGridView()
        {
            dgvPatients.AutoGenerateColumns = false;
            dgvPatients.Columns.Clear();

            dgvPatients.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PatientNumber",
                HeaderText = "ID",
                Width = 80
            });
            dgvPatients.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Name",
                HeaderText = "Patient Name",
                Width = 180
            });
            dgvPatients.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Phone",
                HeaderText = "Phone",
                Width = 120
            });
            dgvPatients.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Age",
                HeaderText = "Age",
                Width = 60
            });
            dgvPatients.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Gender",
                HeaderText = "Gender",
                Width = 80
            });
            dgvPatients.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "RegistrationDate",
                HeaderText = "Registered",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
            });
        }

        private void LoadPatients()
        {
            try
            {
                var patients = _patientRepository.GetAllPatients();
                dgvPatients.DataSource = null;
                dgvPatients.DataSource = patients;
                lblTotalRecords.Text = $"Total Patients: {patients.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading patients: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                LoadPatients();
                return;
            }

            try
            {
                var patients = _patientRepository.SearchPatients(txtSearch.Text);
                dgvPatients.DataSource = null;
                dgvPatients.DataSource = patients;
                lblTotalRecords.Text = $"Search Results: {patients.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching patients: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnSearch_Click(sender, e);
            }
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadPatients();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            var patient = new Patient
            {
                PatientNumber = txtPatientNumber.Text,
                Name = txtName.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                DateOfBirth = dtpDateOfBirth.Checked ? dtpDateOfBirth.Value : (DateTime?)null,
                Address = txtAddress.Text.Trim(),
                Gender = cmbGender.SelectedItem?.ToString()
            };

            try
            {
                if (_isEditMode && _selectedPatient != null)
                {
                    patient.PatientID = _selectedPatient.PatientID;

                    if (_patientRepository.PhoneExists(patient.Phone, patient.PatientID))
                    {
                        MessageBox.Show("This phone number is already registered to another patient.",
                            "Duplicate Phone", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (_patientRepository.UpdatePatient(patient))
                    {
                        MessageBox.Show("Patient updated successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPatients();
                        ClearForm();
                    }
                }
                else
                {
                    if (_patientRepository.PhoneExists(patient.Phone))
                    {
                        MessageBox.Show("This phone number is already registered.",
                            "Duplicate Phone", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int newId = _patientRepository.AddPatient(patient);
                    if (newId > 0)
                    {
                        MessageBox.Show($"Patient registered successfully!\nPatient Number: {patient.PatientNumber}",
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPatients();
                        ClearForm();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving patient: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateForm()
        {
            if (!ValidationHelper.ValidateRequired(txtName, "Patient Name"))
                return false;

            if (!ValidationHelper.ValidatePhone(txtPhone))
                return false;

            if (dtpDateOfBirth.Checked && !ValidationHelper.IsValidDateOfBirth(dtpDateOfBirth.Value))
            {
                MessageBox.Show("Invalid date of birth.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpDateOfBirth.Focus();
                return false;
            }

            return true;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (_selectedPatient == null)
            {
                MessageBox.Show("Please select a patient to edit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _isEditMode = true;
            LoadPatientToForm(_selectedPatient);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedPatient == null)
            {
                MessageBox.Show("Please select a patient to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete {_selectedPatient.Name}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    if (_patientRepository.DeletePatient(_selectedPatient.PatientID))
                    {
                        MessageBox.Show("Patient deleted successfully.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPatients();
                        ClearForm();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting patient: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void dgvPatients_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPatients.SelectedRows.Count > 0)
            {
                _selectedPatient = dgvPatients.SelectedRows[0].DataBoundItem as Patient;
            }
            else
            {
                _selectedPatient = null;
            }
        }

        private void dgvPatients_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _selectedPatient = dgvPatients.Rows[e.RowIndex].DataBoundItem as Patient;
                _isEditMode = true;
                LoadPatientToForm(_selectedPatient);
            }
        }

        private void LoadPatientToForm(Patient patient)
        {
            txtPatientNumber.Text = patient.PatientNumber;
            txtName.Text = patient.Name;
            txtPhone.Text = patient.Phone;
            dtpDateOfBirth.Checked = patient.DateOfBirth.HasValue;
            if (patient.DateOfBirth.HasValue)
                dtpDateOfBirth.Value = patient.DateOfBirth.Value;
            txtAddress.Text = patient.Address;
            cmbGender.SelectedItem = patient.Gender;
        }

        private void ClearForm()
        {
            _isEditMode = false;
            _selectedPatient = null;
            txtPatientNumber.Text = _patientRepository.GeneratePatientNumber();
            txtName.Clear();
            txtPhone.Clear();
            dtpDateOfBirth.Checked = false;
            txtAddress.Clear();
            cmbGender.SelectedIndex = -1;
            txtName.Focus();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}