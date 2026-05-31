using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SmileDentalClinic
{
    public partial class MainForm : Form
    {
        private DatabaseHelper db = new DatabaseHelper();

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            FormatStatCard(pnlTotalPatients, "👥", "Total Patients", "0");
            FormatStatCard(pnlTodayAppointments, "📅", "Today's Appointments", "0");
            FormatStatCard(pnlTodayRevenue, "💰", "Today's Revenue", "$0");
            FormatStatCard(pnlPendingInvoices, "📋", "Pending Invoices", "0");

            LoadDashboardStats();
        }

        private void FormatStatCard(Panel card, string icon, string labelText, string valueText)
        {
            card.Controls.Clear();
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.None;

            Label lblIcon = new Label();
            lblIcon.Text = icon;
            lblIcon.Font = new Font("Segoe UI", 28F);
            lblIcon.Location = new Point(15, 25);
            lblIcon.Size = new Size(60, 50);
            lblIcon.TextAlign = ContentAlignment.MiddleCenter;
            card.Controls.Add(lblIcon);

            Label lblValue = new Label();
            lblValue.Text = valueText;
            lblValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblValue.ForeColor = Color.FromArgb(26, 26, 46);
            lblValue.Location = new Point(80, 25);
            lblValue.Size = new Size(110, 40);
            lblValue.TextAlign = ContentAlignment.MiddleRight;
            card.Controls.Add(lblValue);

            Label lblLabel = new Label();
            lblLabel.Text = labelText;
            lblLabel.Font = new Font("Segoe UI", 9F);
            lblLabel.ForeColor = Color.FromArgb(108, 117, 125);
            lblLabel.Location = new Point(80, 65);
            lblLabel.Size = new Size(110, 20);
            lblLabel.TextAlign = ContentAlignment.MiddleRight;
            card.Controls.Add(lblLabel);

            card.Tag = lblValue;
        }

        private void UpdateStatCardValue(Panel card, string value)
        {
            if (card.Tag is Label lblValue)
            {
                lblValue.Text = value;
            }
        }

        private void autoRefreshTimer_Tick(object sender, EventArgs e)
        {
            LoadDashboardStats();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDashboardStats();
        }

        private void LoadDashboardStats()
        {
            try
            {
                LoadTotalPatients();
                LoadTodayAppointments();
                LoadTodayRevenue();
                LoadPendingInvoices();
                LoadRecentActivity();
                LoadTopTreatments();
                LoadAppointmentStatusDistribution();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading dashboard: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTotalPatients()
        {
            string query = "SELECT COUNT(*) FROM PATIENT WHERE IsActive = 1";
            DataTable dt = db.ExecuteQuery(query);
            if (dt.Rows.Count > 0)
            {
                int count = Convert.ToInt32(dt.Rows[0][0]);
                UpdateStatCardValue(pnlTotalPatients, count.ToString("N0"));
            }
        }

        private void LoadTodayAppointments()
        {
            string query = @"SELECT COUNT(*) FROM APPOINTMENT 
                           WHERE AppointmentDate = CAST(GETDATE() AS DATE)
                           AND Status != 'Cancelled'";
            DataTable dt = db.ExecuteQuery(query);
            if (dt.Rows.Count > 0)
            {
                int count = Convert.ToInt32(dt.Rows[0][0]);
                UpdateStatCardValue(pnlTodayAppointments, count.ToString("N0"));
            }
        }

        private void LoadTodayRevenue()
        {
            string query = @"SELECT ISNULL(SUM(Amount), 0) FROM INVOICE 
                           WHERE CAST(PaymentDate AS DATE) = CAST(GETDATE() AS DATE)";
            DataTable dt = db.ExecuteQuery(query);
            if (dt.Rows.Count > 0)
            {
                decimal amount = Convert.ToDecimal(dt.Rows[0][0]);
                UpdateStatCardValue(pnlTodayRevenue, amount.ToString("C"));
            }
        }

        private void LoadPendingInvoices()
        {
            string query = @"SELECT COUNT(*) FROM VISIT v
                           WHERE v.VisitID NOT IN (SELECT VisitID FROM INVOICE)";
            DataTable dt = db.ExecuteQuery(query);
            if (dt.Rows.Count > 0)
            {
                int count = Convert.ToInt32(dt.Rows[0][0]);
                UpdateStatCardValue(pnlPendingInvoices, count.ToString("N0"));
            }
        }

        private void LoadRecentActivity()
        {
            string query = @"SELECT TOP 10 
                                   'Visit' as ActivityType,
                                   v.VisitDate as ActivityDate,
                                   p.Name as PatientName,
                                   d.Name as DoctorName,
                                   tt.TreatmentName as Details
                            FROM VISIT v
                            JOIN PATIENT p ON v.PatientID = p.PatientID
                            JOIN DOCTOR d ON v.DoctorID = d.DoctorID
                            LEFT JOIN TREATMENT_TYPE tt ON v.TreatmentID = tt.TreatmentID
                            WHERE v.VisitDate >= DATEADD(DAY, -7, GETDATE())
                            
                            UNION ALL
                            
                            SELECT TOP 10
                                   'Appointment' as ActivityType,
                                   a.AppointmentDate as ActivityDate,
                                   p.Name as PatientName,
                                   d.Name as DoctorName,
                                   a.Status as Details
                            FROM APPOINTMENT a
                            JOIN PATIENT p ON a.PatientID = p.PatientID
                            JOIN DOCTOR d ON a.DoctorID = d.DoctorID
                            WHERE a.AppointmentDate >= DATEADD(DAY, -7, GETDATE())
                            
                            ORDER BY ActivityDate DESC";

            DataTable dt = db.ExecuteQuery(query);
            dgvRecentActivity.DataSource = dt;
        }

        private void LoadTopTreatments()
        {
            string query = @"SELECT TOP 5
                                   tt.TreatmentName,
                                   COUNT(v.VisitID) as VisitCount,
                                   SUM(v.Cost) as TotalRevenue
                            FROM VISIT v
                            JOIN TREATMENT_TYPE tt ON v.TreatmentID = tt.TreatmentID
                            WHERE v.VisitDate >= DATEADD(MONTH, -3, GETDATE())
                            GROUP BY tt.TreatmentName
                            ORDER BY VisitCount DESC";

            DataTable dt = db.ExecuteQuery(query);
            dgvTopTreatments.DataSource = dt;
        }

        private void LoadAppointmentStatusDistribution()
        {
            string query = @"SELECT 
                                   Status,
                                   COUNT(*) as Count,
                                   CAST(ROUND(COUNT(*) * 100.0 / SUM(COUNT(*)) OVER(), 1) AS DECIMAL(5,1)) as Percentage
                            FROM APPOINTMENT
                            WHERE AppointmentDate >= DATEADD(MONTH, -1, GETDATE())
                            GROUP BY Status
                            ORDER BY Count DESC";

            DataTable dt = db.ExecuteQuery(query);
            dgvAppointmentStatus.DataSource = dt;
        }

        // Menu click handlers
        private void patientManagementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PatientManagementForm form = new PatientManagementForm();
            form.ShowDialog();
            LoadDashboardStats();
        }

        private void patientHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PatientManagementForm form = new PatientManagementForm(true);
            form.ShowDialog();
        }

        private void bookAppointmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AppointmentForm form = new AppointmentForm();
            form.ShowDialog();
            LoadDashboardStats();
        }

        private void modifyAppointmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AppointmentForm form = new AppointmentForm(true);
            form.ShowDialog();
            LoadDashboardStats();
        }

        private void cancelAppointmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AppointmentForm form = new AppointmentForm(false, true);
            form.ShowDialog();
            LoadDashboardStats();
        }

        private void recordVisitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VisitForm form = new VisitForm();
            form.ShowDialog();
            LoadDashboardStats();
        }

        private void manageTreatmentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TreatmentManagementForm form = new TreatmentManagementForm();
            form.ShowDialog();
            LoadDashboardStats();
        }

        private void generateInvoiceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InvoiceForm form = new InvoiceForm();
            form.ShowDialog();
            LoadDashboardStats();
        }

        private void paymentRecordsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InvoiceForm form = new InvoiceForm(true);
            form.ShowDialog();
        }

        private void dailyAppointmentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReportForm form = new ReportForm("appointments");
            form.ShowDialog();
        }

        private void dailyRevenueToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReportForm form = new ReportForm("revenue");
            form.ShowDialog();
        }

        private void patientHistoryReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReportForm form = new ReportForm("history");
            form.ShowDialog();
        }
    }
}