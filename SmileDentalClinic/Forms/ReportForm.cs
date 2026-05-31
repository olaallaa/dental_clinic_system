using System;
using System.Drawing;
using System.Windows.Forms;
using SmileDentalClinic.DataAccess;

namespace SmileDentalClinic.Forms.Reports
{
    public partial class ReportForm : Form
    {
        private readonly ReportRepository _reportRepository;
        private readonly PatientRepository _patientRepository;
        private readonly InvoiceRepository _invoiceRepository;
        private readonly AppointmentRepository _appointmentRepository;

        public ReportForm()
        {
            InitializeComponent();
            _reportRepository = new ReportRepository();
            _patientRepository = new PatientRepository();
            _invoiceRepository = new InvoiceRepository();
            _appointmentRepository = new AppointmentRepository();
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
            dtpStartDate.Value = DateTime.Today.AddDays(-30);
            dtpEndDate.Value = DateTime.Today;
            LoadDashboardStats();
            LoadPatientReport();
            LoadFinancialReport();
            LoadAppointmentReport();
        }

        private void LoadDashboardStats()
        {
            try
            {
                var stats = _reportRepository.GetDashboardStats();
                lblTotalPatients.Text = stats.TotalPatients.ToString("N0");
                lblTotalDoctors.Text = stats.TotalDoctors.ToString("N0");
                lblTotalAppointments.Text = _appointmentRepository.GetTodayAppointmentsCount().ToString();
                lblTotalRevenue.Text = _invoiceRepository.GetTodayRevenue().ToString("C");
            }
            catch { }
        }

        private void LoadPatientReport()
        {
            try
            {
                var topPatients = _reportRepository.GetTopPatients(10);
                dgvPatientReport.DataSource = null;
                dgvPatientReport.DataSource = topPatients;

                // Setup grid
                dgvPatientReport.AutoGenerateColumns = false;
                dgvPatientReport.Columns.Clear();

                dgvPatientReport.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "PatientName",
                    HeaderText = "Patient",
                    Width = 200
                });
                dgvPatientReport.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "Phone",
                    HeaderText = "Phone",
                    Width = 130
                });
                dgvPatientReport.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "VisitCount",
                    HeaderText = "Visits",
                    Width = 80
                });
                dgvPatientReport.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "TotalSpent",
                    HeaderText = "Total Spent",
                    Width = 120,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "C" }
                });
            }
            catch { }
        }

        private void LoadFinancialReport()
        {
            try
            {
                var revenue = _reportRepository.GetRevenueByDate(dtpStartDate.Value, dtpEndDate.Value);
                dgvFinancialReport.DataSource = null;
                dgvFinancialReport.DataSource = revenue;

                // Setup grid
                dgvFinancialReport.AutoGenerateColumns = false;
                dgvFinancialReport.Columns.Clear();

                dgvFinancialReport.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "Date",
                    HeaderText = "Date",
                    Width = 120,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
                });
                dgvFinancialReport.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "InvoiceCount",
                    HeaderText = "Invoices",
                    Width = 80
                });
                dgvFinancialReport.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "TotalRevenue",
                    HeaderText = "Revenue",
                    Width = 120,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "C" }
                });

                // Calculate totals
                decimal totalRevenue = 0;
                int totalInvoices = 0;
                foreach (DataGridViewRow row in dgvFinancialReport.Rows)
                {
                    if (row.DataBoundItem is RevenueByDate item)
                    {
                        totalRevenue += item.TotalRevenue;
                        totalInvoices += item.InvoiceCount;
                    }
                }

                lblPeriodRevenue.Text = totalRevenue.ToString("C");
                lblPeriodInvoices.Text = totalInvoices.ToString();
            }
            catch { }
        }

        private void LoadAppointmentReport()
        {
            try
            {
                // This would load appointment statistics
                // For simplicity, we'll just show a placeholder
            }
            catch { }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDashboardStats();
            LoadPatientReport();
            LoadFinancialReport();
            LoadAppointmentReport();
        }

        private void btnExportPatients_Click(object sender, EventArgs e)
        {
            ExportToCSV(dgvPatientReport, "Patient_Report");
        }

        private void btnExportFinancial_Click(object sender, EventArgs e)
        {
            ExportToCSV(dgvFinancialReport, "Financial_Report");
        }

        private void ExportToCSV(DataGridView dgv, string fileName)
        {
            try
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "CSV Files (*.csv)|*.csv";
                sfd.FileName = $"{fileName}_{DateTime.Now:yyyyMMdd}.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                    {
                        // Headers
                        for (int i = 0; i < dgv.Columns.Count; i++)
                        {
                            sw.Write(dgv.Columns[i].HeaderText);
                            if (i < dgv.Columns.Count - 1) sw.Write(",");
                        }
                        sw.WriteLine();

                        // Data
                        foreach (DataGridViewRow row in dgv.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                for (int i = 0; i < dgv.Columns.Count; i++)
                                {
                                    string value = row.Cells[i].Value?.ToString()?.Replace(",", " ") ?? "";
                                    sw.Write($"\"{value}\"");
                                    if (i < dgv.Columns.Count - 1) sw.Write(",");
                                }
                                sw.WriteLine();
                            }
                        }
                    }

                    MessageBox.Show("Report exported successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting report:{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dtpDateRange_ValueChanged(object sender, EventArgs e)
        {
            LoadFinancialReport();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}