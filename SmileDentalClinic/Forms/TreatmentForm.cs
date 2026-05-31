using System;
using System.Drawing;
using System.Windows.Forms;
using SmileDentalClinic.DataAccess;
using SmileDentalClinic.Models;
using SmileDentalClinic.Utilities;

namespace SmileDentalClinic.Forms.Treatments
{
    public partial class TreatmentForm : Form
    {
        private readonly TreatmentRepository _treatmentRepository;
        private Treatment _selectedTreatment;
        private bool _isEditMode = false;

        public TreatmentForm()
        {
            InitializeComponent();
            _treatmentRepository = new TreatmentRepository();
        }

        private void TreatmentForm_Load(object sender, EventArgs e)
        {
            LoadTreatments();
            ClearForm();
            SetupGrid();
        }

        private void SetupGrid()
        {
            dgvTreatments.AutoGenerateColumns = false;
            dgvTreatments.Columns.Clear();

            dgvTreatments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TreatmentCode",
                HeaderText = "Code",
                Width = 80
            });
            dgvTreatments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TreatmentName",
                HeaderText = "Treatment Name",
                Width = 250
            });
            dgvTreatments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DefaultCost",
                HeaderText = "Default Cost",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C" }
            });
            dgvTreatments.Columns.Add(new DataGridViewCheckBoxColumn
            {
                DataPropertyName = "IsActive",
                HeaderText = "Active",
                Width = 60
            });
        }

        private void LoadTreatments()
        {
            try
            {
                var treatments = _treatmentRepository.GetAllTreatments();
                dgvTreatments.DataSource = null;
                dgvTreatments.DataSource = treatments;
                lblTotalRecords.Text = $"Total Treatments: {treatments.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading treatments: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            var treatment = new Treatment
            {
                TreatmentCode = txtTreatmentCode.Text.Trim(),
                TreatmentName = txtTreatmentName.Text.Trim(),
                DefaultCost = nudDefaultCost.Value
            };

            try
            {
                if (_isEditMode && _selectedTreatment != null)
                {
                    treatment.TreatmentID = _selectedTreatment.TreatmentID;

                    if (_treatmentRepository.UpdateTreatment(treatment))
                    {
                        MessageBox.Show("Treatment updated successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadTreatments();
                        ClearForm();
                    }
                }
                else
                {
                    int newId = _treatmentRepository.AddTreatment(treatment);
                    if (newId > 0)
                    {
                        MessageBox.Show($"Treatment added successfully!\nCode: {treatment.TreatmentCode}",
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadTreatments();
                        ClearForm();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving treatment: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateForm()
        {
            if (!ValidationHelper.ValidateRequired(txtTreatmentName, "Treatment Name"))
                return false;

            if (nudDefaultCost.Value <= 0)
            {
                MessageBox.Show("Default cost must be greater than zero.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudDefaultCost.Focus();
                return false;
            }

            return true;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (_selectedTreatment == null)
            {
                MessageBox.Show("Please select a treatment to edit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _isEditMode = true;
            LoadTreatmentToForm(_selectedTreatment);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedTreatment == null)
            {
                MessageBox.Show("Please select a treatment to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete {_selectedTreatment.TreatmentName}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    if (_treatmentRepository.DeleteTreatment(_selectedTreatment.TreatmentID))
                    {
                        MessageBox.Show("Treatment deleted successfully.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadTreatments();
                        ClearForm();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting treatment: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void LoadTreatmentToForm(Treatment treatment)
        {
            txtTreatmentCode.Text = treatment.TreatmentCode;
            txtTreatmentName.Text = treatment.TreatmentName;
            nudDefaultCost.Value = treatment.DefaultCost;
        }

        private void ClearForm()
        {
            _isEditMode = false;
            _selectedTreatment = null;
            txtTreatmentCode.Text = _treatmentRepository.GenerateTreatmentCode();
            txtTreatmentName.Clear();
            nudDefaultCost.Value = 0;
            txtTreatmentName.Focus();
        }

        private void dgvTreatments_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvTreatments.SelectedRows.Count > 0)
            {
                _selectedTreatment = dgvTreatments.SelectedRows[0].DataBoundItem as Treatment;
            }
            else
            {
                _selectedTreatment = null;
            }
        }

        private void dgvTreatments_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _selectedTreatment = dgvTreatments.Rows[e.RowIndex].DataBoundItem as Treatment;
                _isEditMode = true;
                LoadTreatmentToForm(_selectedTreatment);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}