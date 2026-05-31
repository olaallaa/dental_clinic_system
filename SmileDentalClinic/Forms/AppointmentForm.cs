using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SmileDentalClinic.DataAccess;
using SmileDentalClinic.Models;
using SmileDentalClinic.Utilities;

namespace SmileDentalClinic.Forms.Appointments
{
    public partial class AppointmentForm : Form
    {
        private readonly AppointmentRepository _appointmentRepository;
        private readonly PatientRepository _patientRepository;
        private readonly DoctorRepository _doctorRepository;
        private readonly DoctorScheduleRepository _scheduleRepository;
        private List<Patient> _patients;
        private List<Doctor> _doctors;
        private Appointment _selectedAppointment;
        private DateTime _currentDate;

        public AppointmentForm()
        {
            InitializeComponent();
           
            _appointmentRepository = new AppointmentRepository();
            _patientRepository = new PatientRepository();
            _doctorRepository = new DoctorRepository();
            _scheduleRepository = new DoctorScheduleRepository();
            
        }

        private void AppointmentForm_Load(object sender, EventArgs e)
        {
            _currentDate = DateTime.Today;
            LoadDoctors();
            LoadPatients();
            UpdateCalendar();
            dtpDate.Value = DateTime.Today;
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

            cmbFilterDoctor.DataSource = new List<Doctor>(_doctors) { new Doctor { DoctorID = 0, Name = "All Doctors" } };
            cmbFilterDoctor.DisplayMember = "Name";
            cmbFilterDoctor.ValueMember = "DoctorID";
            cmbFilterDoctor.SelectedValue = 0;
        }

        private void UpdateCalendar()
        {
            lblMonthYear.Text = _currentDate.ToString("MMMM yyyy");
            LoadAppointmentsForDate(_currentDate);
        }

        private void LoadAppointmentsForDate(DateTime date)
        {
            try
            {
                int? doctorFilter = cmbFilterDoctor.SelectedValue as int?;
                List<Appointment> appointments;

                if (doctorFilter.HasValue && doctorFilter.Value > 0)
                {
                    appointments = _appointmentRepository.GetAppointmentsByDoctorAndDate(doctorFilter.Value, date);
                }
                else
                {
                    appointments = _appointmentRepository.GetAppointmentsByDate(date);
                }

                dgvAppointments.DataSource = null;
                dgvAppointments.DataSource = appointments;

                // Setup grid columns
                SetupAppointmentGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading appointments:{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupAppointmentGrid()
        {
            dgvAppointments.AutoGenerateColumns = false;
            dgvAppointments.Columns.Clear();

            dgvAppointments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "AppointmentTime",
                HeaderText = "Time",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "hh\\:mm" }
            });
            dgvAppointments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PatientName",
                HeaderText = "Patient",
                Width = 180
            });
            dgvAppointments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DoctorName",
                HeaderText = "Doctor",
                Width = 180
            });
            dgvAppointments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Duration",
                HeaderText = "Duration",
                Width = 70
            });
            dgvAppointments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Status",
                HeaderText = "Status",
                Width = 100
            });
        }

        private void btnPrevMonth_Click(object sender, EventArgs e)
        {
            _currentDate = _currentDate.AddMonths(-1);
            UpdateCalendar();
        }

        private void btnNextMonth_Click(object sender, EventArgs e)
        {
            _currentDate = _currentDate.AddMonths(1);
            UpdateCalendar();
        }

        private void btnToday_Click(object sender, EventArgs e)
        {
            _currentDate = DateTime.Today;
            UpdateCalendar();
        }

        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            _currentDate = dtpDate.Value;
            UpdateCalendar();
        }

        private void cmbFilterDoctor_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAppointmentsForDate(_currentDate);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAppointmentsForDate(_currentDate);
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            if (!ValidateBookingForm())
                return;

            var appointment = new Appointment
            {
                AppointmentDate = dtpAppointmentDate.Value.Date,
                AppointmentTime = dtpTime.Value.TimeOfDay,
                Duration = (int)nudDuration.Value,
                PatientID = (int)cmbPatient.SelectedValue,
                DoctorID = (int)cmbDoctor.SelectedValue,
                Status = "Scheduled"
            };

            // Check availability
            if (!_appointmentRepository.IsDoctorAvailable(appointment.DoctorID, appointment.AppointmentDate, appointment.AppointmentTime))
            {
                MessageBox.Show("Doctor is not available at this time. Please select another time.",
                    "Not Available", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if doctor works on this day
            if (!_scheduleRepository.IsDoctorWorking(appointment.DoctorID, appointment.AppointmentDate, appointment.AppointmentTime))
            {
                MessageBox.Show("Doctor does not work on this day at this time.",
                    "Not Working", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int appointmentId = _appointmentRepository.AddAppointment(appointment);
                if (appointmentId > 0)
                {
                    MessageBox.Show($"Appointment booked successfully!\nDate:{appointment.AppointmentDate:dd/MM/yyyy}\nTime:{appointment.AppointmentTime:hh\\:mm}",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAppointmentsForDate(_currentDate);
                    ClearBookingForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error booking appointment:{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateBookingForm()
        {
            if (!ValidationHelper.ValidateCombo(cmbPatient, "Patient"))
                return false;
            if (!ValidationHelper.ValidateCombo(cmbDoctor, "Doctor"))
                return false;
            if (dtpAppointmentDate.Value.Date < DateTime.Today)
            {
                MessageBox.Show("Appointment date cannot be in the past.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void ClearBookingForm()
        {
            cmbPatient.SelectedIndex = -1;
            cmbDoctor.SelectedIndex = -1;
            dtpAppointmentDate.Value = DateTime.Today;
            dtpTime.Value = DateTime.Parse("10:00");
            nudDuration.Value = 30;
        }

        private void btnCancelAppointment_Click(object sender, EventArgs e)
        {
            if (_selectedAppointment == null)
            {
                MessageBox.Show("Please select an appointment to cancel.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_selectedAppointment.Status == "Completed" || _selectedAppointment.Status == "Cancelled")
            {
                MessageBox.Show("Cannot cancel a completed or already cancelled appointment.",
                    "Invalid Action", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Cancel appointment for{_selectedAppointment.PatientName} at{_selectedAppointment.AppointmentTime:hh\\:mm}?",
                "Confirm Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    if (_appointmentRepository.CancelAppointment(_selectedAppointment.AppointmentID))
                    {
                        MessageBox.Show("Appointment cancelled successfully.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadAppointmentsForDate(_currentDate);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error cancelling appointment:{ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnComplete_Click(object sender, EventArgs e)
        {
            if (_selectedAppointment == null)
            {
                MessageBox.Show("Please select an appointment.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_selectedAppointment.Status == "Completed")
            {
                MessageBox.Show("This appointment is already completed.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                if (_appointmentRepository.UpdateAppointmentStatus(_selectedAppointment.AppointmentID, "Completed"))
                {
                    MessageBox.Show("Appointment marked as completed.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAppointmentsForDate(_currentDate);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating appointment:{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAppointments_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAppointments.SelectedRows.Count > 0)
            {
                _selectedAppointment = dgvAppointments.SelectedRows[0].DataBoundItem as Appointment;
            }
            else
            {
                _selectedAppointment = null;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}