using SmileDentalClinic.DataAccess;
using SmileDentalClinic.Forms.Appointments;
using SmileDentalClinic.Forms.Billing;
using SmileDentalClinic.Forms.Doctors;
using SmileDentalClinic.Forms.Patients;
using SmileDentalClinic.Forms.Reports;
using SmileDentalClinic.Forms.Treatments;
using SmileDentalClinic.Forms.Visits;
using SmileDentalClinic.Utilities;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmileDentalClinic.Forms
{
    public partial class DashboardForm : Form
    {
        private readonly ReportRepository _reportRepository;
        private Timer _clockTimer;

        public DashboardForm()
        {
            InitializeComponent();
            _reportRepository = new ReportRepository();
            SetupClock();
            LoadDashboardStats();
            SetPermissions();
        }

        private void SetupClock()
        {
            _clockTimer = new Timer();
            _clockTimer.Interval = 1000;
            _clockTimer.Tick += (s, e) =>
            {
                lblTime.Text = DateTime.Now.ToString("HH:mm:ss");
                lblDate.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");
            };
            _clockTimer.Start();
        }

        private void SetPermissions()
        {
            // Set greeting
            lblGreeting.Text = SessionManager.GetGreeting();

            // Enable/disable buttons based on role
            bool canManageDoctors = SessionManager.IsAdmin;
            bool canManageTreatments = SessionManager.IsAdmin || SessionManager.IsDoctor;
            bool canViewReports = SessionManager.IsAdmin;

            btnDoctors.Enabled = canManageDoctors;
            btnTreatments.Enabled = canManageTreatments;
            btnReports.Enabled = canViewReports;
        }

        private void LoadDashboardStats()
        {
            try
            {
                var stats = _reportRepository.GetDashboardStats();

                lblTotalPatients.Text = stats.TotalPatients.ToString("N0");
                lblTotalDoctors.Text = stats.TotalDoctors.ToString("N0");
                lblTodayAppointments.Text = stats.TodayAppointments.ToString("N0");
                lblTodayVisits.Text = stats.TodayVisits.ToString("N0");
                lblTodayRevenue.Text = stats.TodayRevenue.ToString("C");
                lblPendingInvoices.Text = stats.PendingInvoices.ToString("N0");

                // Color coding
                pnlPendingInvoices.BackColor = stats.PendingInvoices > 0
                    ? Color.FromArgb(255, 200, 200)
                    : Color.FromArgb(200, 255, 200);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading dashboard:{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDashboardStats();
        }

        private void btnPatients_Click(object sender, EventArgs e)
        {
            using (var form = new PatientForm())
            {
                form.ShowDialog();
            }
        }

        private void btnAppointments_Click(object sender, EventArgs e)
        {
            using (var form = new AppointmentForm())
            {
                form.ShowDialog();
            }
        }

        private void btnVisits_Click(object sender, EventArgs e)
        {
            using (var form = new VisitForm())
            {
                form.ShowDialog();
            }
        }

        private void btnBilling_Click(object sender, EventArgs e)
        {
            using (var form = new InvoiceForm())
            {
                form.ShowDialog();
            }
        }

        private void btnDoctors_Click(object sender, EventArgs e)
        {
            using (var form = new DoctorScheduleForm())
            {
                form.ShowDialog();
            }
        }

        private void btnTreatments_Click(object sender, EventArgs e)
        {
            using (var form = new TreatmentForm())
            {
                form.ShowDialog();
            }
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            using (var form = new ReportForm())
            {
                form.ShowDialog();
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SessionManager.Logout();
                this.Close();
            }
        }

        private void DashboardForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _clockTimer?.Stop();
            _clockTimer?.Dispose();
        }
    }
}