using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SmileDentalClinic.DataAccess;
using SmileDentalClinic.Models;
using SmileDentalClinic.Utilities;

namespace SmileDentalClinic.Forms.Doctors
{
    public partial class DoctorScheduleForm : Form
    {
        private readonly DoctorRepository _doctorRepository;
        private readonly DoctorScheduleRepository _scheduleRepository;
        private List<Doctor> _doctors;
        private DoctorSchedule _selectedSchedule;
        private bool _isEditMode = false;

        public DoctorScheduleForm()
        {
            InitializeComponent();
            _doctorRepository = new DoctorRepository();
            _scheduleRepository = new DoctorScheduleRepository();
        }

        private void DoctorScheduleForm_Load(object sender, EventArgs e)
        {
            LoadDoctors();
            LoadSchedules();
            ClearForm();
            SetupGrid();
        }

        private void LoadDoctors()
        {
            _doctors = _doctorRepository.GetAllDoctors();
            cmbDoctor.DataSource = _doctors;
            cmbDoctor.DisplayMember = "Name";
            cmbDoctor.ValueMember = "DoctorID";
            cmbDoctor.SelectedIndex = -1;

            cmbFilterDoctor.DataSource = new List<Doctor>(_doctors)
            {
                new Doctor { DoctorID = 0, Name = "All Doctors" }
            };
            cmbFilterDoctor.DisplayMember = "Name";
            cmbFilterDoctor.ValueMember = "DoctorID";
            cmbFilterDoctor.SelectedValue = 0;
        }

        private void SetupGrid()
        {
            dgvSchedules.AutoGenerateColumns = false;
            dgvSchedules.Columns.Clear();

            dgvSchedules.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DoctorName",
                HeaderText = "Doctor",
                Width = 180
            });
            dgvSchedules.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DayOfWeek",
                HeaderText = "Day",
                Width = 120
            });
            dgvSchedules.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "StartTime",
                HeaderText = "Start Time",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "hh\\:mm" }
            });
            dgvSchedules.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "EndTime",
                HeaderText = "End Time",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "hh\\:mm" }
            });
        }

        private void LoadSchedules()
        {
            try
            {
                List<DoctorSchedule> schedules;
                int? doctorFilter = cmbFilterDoctor.SelectedValue as int?;

                if (doctorFilter.HasValue && doctorFilter.Value > 0)
                {
                    schedules = _scheduleRepository.GetScheduleByDoctor(doctorFilter.Value);
                }
                else
                {
                    schedules = _scheduleRepository.GetAllSchedules();
                }

                dgvSchedules.DataSource = null;
                dgvSchedules.DataSource = schedules;
                lblTotalRecords.Text = $"Total Schedules: {schedules.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading schedules: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbFilterDoctor_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSchedules();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            // Check if adding a new doctor or a schedule
            if (cmbDoctor.SelectedIndex == -1 && !string.IsNullOrWhiteSpace(cmbDoctor.Text))
            {
                // Adding a new doctor
                var newDoctor = new Doctor
                {
                    DoctorNumber = _doctorRepository.GenerateDoctorNumber(),
                    Name = cmbDoctor.Text.Trim(),
                    Specialization = "General Dentistry",
                    Phone = ""
                };

                int newDoctorId = _doctorRepository.AddDoctor(newDoctor);
                if (newDoctorId > 0)
                {
                    LoadDoctors();
                    cmbDoctor.SelectedValue = newDoctorId;
                    MessageBox.Show("New doctor added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }

            // Saving a schedule
            var schedule = new DoctorSchedule
            {
                DoctorID = (int)cmbDoctor.SelectedValue,
                DayOfWeek = cmbDayOfWeek.SelectedItem.ToString(),
                StartTime = dtpStartTime.Value.TimeOfDay,
                EndTime = dtpEndTime.Value.TimeOfDay
            };

            try
            {
                if (_isEditMode && _selectedSchedule != null)
                {
                    schedule.ScheduleID = _selectedSchedule.ScheduleID;

                    if (_scheduleRepository.UpdateSchedule(schedule))
                    {
                        MessageBox.Show("Schedule updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadSchedules();
                        ClearForm();
                    }
                }
                else
                {
                    int newId = _scheduleRepository.AddSchedule(schedule);
                    if (newId > 0)
                    {
                        MessageBox.Show("Schedule added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadSchedules();
                        ClearForm();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateForm()
        {
            // If typing a new doctor name, just need the name
            if (cmbDoctor.SelectedIndex == -1 && !string.IsNullOrWhiteSpace(cmbDoctor.Text))
                return true;

            if (!ValidationHelper.ValidateCombo(cmbDoctor, "Doctor"))
                return false;
            if (!ValidationHelper.ValidateCombo(cmbDayOfWeek, "Day"))
                return false;
            if (dtpEndTime.Value <= dtpStartTime.Value)
            {
                MessageBox.Show("End time must be after start time.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (_selectedSchedule == null)
            {
                MessageBox.Show("Please select a schedule to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _isEditMode = true;
            LoadScheduleToForm(_selectedSchedule);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedSchedule == null)
            {
                MessageBox.Show("Please select a schedule to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show("Delete this schedule?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    if (_scheduleRepository.DeleteSchedule(_selectedSchedule.ScheduleID))
                    {
                        MessageBox.Show("Schedule deleted!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadSchedules();
                        ClearForm();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void LoadScheduleToForm(DoctorSchedule schedule)
        {
            cmbDoctor.SelectedValue = schedule.DoctorID;
            cmbDayOfWeek.SelectedItem = schedule.DayOfWeek;
            dtpStartTime.Value = DateTime.Today.Add(schedule.StartTime);
            dtpEndTime.Value = DateTime.Today.Add(schedule.EndTime);
        }

        private void ClearForm()
        {
            _isEditMode = false;
            _selectedSchedule = null;
            cmbDoctor.SelectedIndex = -1;
            cmbDayOfWeek.SelectedIndex = -1;
            dtpStartTime.Value = DateTime.Today.AddHours(9);
            dtpEndTime.Value = DateTime.Today.AddHours(17);
            cmbDoctor.Focus();
        }

        private void dgvSchedules_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSchedules.SelectedRows.Count > 0)
            {
                _selectedSchedule = dgvSchedules.SelectedRows[0].DataBoundItem as DoctorSchedule;
            }
            else
            {
                _selectedSchedule = null;
            }
        }

        private void dgvSchedules_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _selectedSchedule = dgvSchedules.Rows[e.RowIndex].DataBoundItem as DoctorSchedule;
                _isEditMode = true;
                LoadScheduleToForm(_selectedSchedule);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSchedules();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}