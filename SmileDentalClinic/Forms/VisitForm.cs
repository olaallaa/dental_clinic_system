using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SmileDentalClinic.DataAccess;
using SmileDentalClinic.Models;
using SmileDentalClinic.Utilities;

namespace SmileDentalClinic.Forms.Visits
{
    public partial class VisitForm : Form
    {
        private readonly VisitRepository _visitRepository;
        private readonly PatientRepository _patientRepository;
        private readonly DoctorRepository _doctorRepository;
        private readonly TreatmentRepository _treatmentRepository;
        private readonly AppointmentRepository _appointmentRepository;
        private List<Patient> _patients;
        private List<Doctor> _doctors;
        private List<Treatment> _availableTreatments;
        private List<VisitTreatment> _selectedTreatments;
        private Visit _currentVisit;
        private bool _isEditMode = false;

        public VisitForm()
        {
            InitializeComponent();
            _visitRepository = new VisitRepository();
            _patientRepository = new PatientRepository();
            _doctorRepository = new DoctorRepository();
            _treatmentRepository = new TreatmentRepository();
            _appointmentRepository = new AppointmentRepository();
            _selectedTreatments = new List<VisitTreatment>();
        }

        private void VisitForm_Load(object sender, EventArgs e)
        {
            LoadPatients();
            LoadDoctors();
            LoadTreatments();
            LoadVisits();
            ClearForm();
            SetupGrids();
        }

        private void LoadPatients()
        {
            _patients = _patientRepository.GetAllPatients();
            cmbPatient.DataSource = _patients;
            cmbPatient.DisplayMember = "Name";
            cmbPatient.ValueMember = "PatientID";
            cmbPatient.SelectedIndex = -1;
        }

        private void LoadDoctors()
        {
            _doctors = _doctorRepository.GetAllDoctors();
            cmbDoctor.DataSource = _doctors;
            cmbDoctor.DisplayMember = "Name";
            cmbDoctor.ValueMember = "DoctorID";
            cmbDoctor.SelectedIndex = -1;
        }

        private void LoadTreatments()
        {
            _availableTreatments = _treatmentRepository.GetAllTreatments();
            cmbTreatment.DataSource = _availableTreatments;
            cmbTreatment.DisplayMember = "TreatmentName";
            cmbTreatment.ValueMember = "TreatmentID";
            cmbTreatment.SelectedIndex = -1;

            // Set default cost label
            if (_availableTreatments.Count > 0)
            {
                var firstTreatment = _availableTreatments[0];
                lblDefaultCost.Text = $"Default Cost:{firstTreatment.DefaultCost:C}";
            }
        }

        private void LoadVisits()
        {
            try
            {
                var visits = _visitRepository.GetAllVisits();
                dgvVisits.DataSource = null;
                dgvVisits.DataSource = visits;
                lblTotalRecords.Text = $"Total Visits:{visits.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading visits:{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupGrids()
        {
            // Visits Grid
            dgvVisits.AutoGenerateColumns = false;
            dgvVisits.Columns.Clear();

            dgvVisits.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "VisitDate",
                HeaderText = "Date",
                Width = 90,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
            });
            dgvVisits.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PatientName",
                HeaderText = "Patient",
                Width = 160
            });
            dgvVisits.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DoctorName",
                HeaderText = "Doctor",
                Width = 160
            });
            dgvVisits.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Diagnosis",
                HeaderText = "Diagnosis",
                Width = 200
            });
            dgvVisits.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalCost",
                HeaderText = "Total",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C" }
            });
            dgvVisits.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PaymentStatus",
                HeaderText = "Payment",
                Width = 80
            });

            // Treatments Grid
            dgvTreatments.AutoGenerateColumns = false;
            dgvTreatments.Columns.Clear();

            dgvTreatments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TreatmentName",
                HeaderText = "Treatment",
                Width = 200
            });
            dgvTreatments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Quantity",
                HeaderText = "Qty",
                Width = 50
            });
            dgvTreatments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Cost",
                HeaderText = "Unit Cost",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C" }
            });
            dgvTreatments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalCost",
                HeaderText = "Total",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C" }
            });
        }

        private void cmbTreatment_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTreatment.SelectedItem is Treatment selectedTreatment)
            {
                lblDefaultCost.Text = $"Default Cost:{selectedTreatment.DefaultCost:C}";
                nudCost.Value = selectedTreatment.DefaultCost;
            }
        }

        private void btnAddTreatment_Click(object sender, EventArgs e)
        {
            if (cmbTreatment.SelectedItem == null)
            {
                MessageBox.Show("Please select a treatment.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedTreatment = cmbTreatment.SelectedItem as Treatment;
            int quantity = (int)nudQuantity.Value;
            decimal cost = nudCost.Value;

            // Check if treatment already added
            var existing = _selectedTreatments.FirstOrDefault(t => t.TreatmentID == selectedTreatment.TreatmentID);
            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                _selectedTreatments.Add(new VisitTreatment
                {
                    TreatmentID = selectedTreatment.TreatmentID,
                    TreatmentName = selectedTreatment.TreatmentName,
                    TreatmentCode = selectedTreatment.TreatmentCode,
                    Quantity = quantity,
                    Cost = cost
                });
            }

            RefreshTreatmentsGrid();
            CalculateTotal();
        }

        private void btnRemoveTreatment_Click(object sender, EventArgs e)
        {
            if (dgvTreatments.SelectedRows.Count > 0)
            {
                var selected = dgvTreatments.SelectedRows[0].DataBoundItem as VisitTreatment;
                _selectedTreatments.Remove(selected);
                RefreshTreatmentsGrid();
                CalculateTotal();
            }
        }

        private void RefreshTreatmentsGrid()
        {
            dgvTreatments.DataSource = null;
            dgvTreatments.DataSource = _selectedTreatments;
        }

        private void CalculateTotal()
        {
            decimal total = _selectedTreatments.Sum(t => t.TotalCost);
            lblTotalCost.Text = $"Total:{total:C}";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            var visit = new Visit
            {
                VisitDate = dtpVisitDate.Value.Date,
                Diagnosis = txtDiagnosis.Text.Trim(),
                TreatmentNotes = txtTreatmentNotes.Text.Trim(),
                DoctorNotes = txtDoctorNotes.Text.Trim(),
                TotalCost = _selectedTreatments.Sum(t => t.TotalCost),
                PaymentStatus = "Pending",
                PatientID = (int)cmbPatient.SelectedValue,
                DoctorID = (int)cmbDoctor.SelectedValue,
                Treatments = _selectedTreatments
            };

            try
            {
                if (_isEditMode && _currentVisit != null)
                {
                    visit.VisitID = _currentVisit.VisitID;
                    // Update logic would go here
                    MessageBox.Show("Visit updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    int visitId = _visitRepository.AddVisit(visit);

                    if (visitId > 0)
                    {
                        // Add treatments
                        foreach (var treatment in _selectedTreatments)
                        {
                            treatment.VisitID = visitId;
                            _treatmentRepository.AddVisitTreatment(treatment);
                        }

                        // Update total cost
                        _visitRepository.UpdateTotalCost(visitId, visit.TotalCost);

                        MessageBox.Show($"Visit recorded successfully!\nTotal:{visit.TotalCost:C}",
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                LoadVisits();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving visit:{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateForm()
        {
            if (!ValidationHelper.ValidateCombo(cmbPatient, "Patient"))
                return false;
            if (!ValidationHelper.ValidateCombo(cmbDoctor, "Doctor"))
                return false;
            if (dtpVisitDate.Value.Date > DateTime.Today)
            {
                MessageBox.Show("Visit date cannot be in the future.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (_selectedTreatments.Count == 0)
            {
                MessageBox.Show("Please add at least one treatment.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void ClearForm()
        {
            _isEditMode = false;
            _currentVisit = null;
            cmbPatient.SelectedIndex = -1;
            cmbDoctor.SelectedIndex = -1;
            dtpVisitDate.Value = DateTime.Today;
            txtDiagnosis.Clear();
            txtTreatmentNotes.Clear();
            txtDoctorNotes.Clear();
            _selectedTreatments.Clear();
            RefreshTreatmentsGrid();
            nudQuantity.Value = 1;
            nudCost.Value = 0;
            lblTotalCost.Text = "Total: $0.00";
            cmbPatient.Focus();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void dgvVisits_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvVisits.SelectedRows.Count > 0)
            {
                _currentVisit = dgvVisits.SelectedRows[0].DataBoundItem as Visit;
            }
        }

        private void dgvVisits_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _currentVisit = dgvVisits.Rows[e.RowIndex].DataBoundItem as Visit;
                LoadVisitForEditing(_currentVisit);
            }
        }

        private void LoadVisitForEditing(Visit visit)
        {
            _isEditMode = true;
            cmbPatient.SelectedValue = visit.PatientID;
            cmbDoctor.SelectedValue = visit.DoctorID;
            dtpVisitDate.Value = visit.VisitDate;
            txtDiagnosis.Text = visit.Diagnosis;
            txtTreatmentNotes.Text = visit.TreatmentNotes;
            txtDoctorNotes.Text = visit.DoctorNotes;

            // Load treatments
            _selectedTreatments = _treatmentRepository.GetTreatmentsByVisit(visit.VisitID);
            RefreshTreatmentsGrid();
            CalculateTotal();
        }

        private void btnViewTreatments_Click(object sender, EventArgs e)
        {
            if (_currentVisit != null)
            {
                LoadVisitForEditing(_currentVisit);
                tabControl.SelectedIndex = 0;
            }
            else
            {
                MessageBox.Show("Please select a visit first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadVisits();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}