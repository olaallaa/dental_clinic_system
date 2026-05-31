using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SmileDentalClinic.DataAccess;
using SmileDentalClinic.Models;
using SmileDentalClinic.Utilities;

namespace SmileDentalClinic.Forms.Billing
{
    public partial class InvoiceForm : Form
    {
        private readonly InvoiceRepository _invoiceRepository;
        private readonly VisitRepository _visitRepository;
        private readonly TreatmentRepository _treatmentRepository;
        private List<Visit> _pendingVisits;
        private Visit _selectedVisit;
        private Invoice _currentInvoice;

        public InvoiceForm()
        {
            InitializeComponent();
            _invoiceRepository = new InvoiceRepository();
            _visitRepository = new VisitRepository();
            _treatmentRepository = new TreatmentRepository();
        }

        private void InvoiceForm_Load(object sender, EventArgs e)
        {
            LoadPendingVisits();
            LoadInvoices();
            SetupGrids();
            UpdateDashboard();
            ClearForm();
        }

        private void SetupGrids()
        {
            // Invoices Grid
            dgvInvoices.AutoGenerateColumns = false;
            dgvInvoices.Columns.Clear();

            dgvInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "InvoiceNumber",
                HeaderText = "Invoice #",
                Width = 120
            });
            dgvInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "InvoiceDate",
                HeaderText = "Date",
                Width = 90,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
            });
            dgvInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PatientName",
                HeaderText = "Patient",
                Width = 160
            });
            dgvInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Amount",
                HeaderText = "Amount",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C" }
            });
            dgvInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PaymentMethod",
                HeaderText = "Method",
                Width = 100
            });
            dgvInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PaymentStatus",
                HeaderText = "Status",
                Width = 90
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
                HeaderText = "Unit Price",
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

        private void LoadPendingVisits()
        {
            try
            {
                var allVisits = _visitRepository.GetAllVisits();
                _pendingVisits = allVisits.Where(v => v.PaymentStatus != "Paid").ToList();

                cmbVisit.DataSource = null;
                cmbVisit.DataSource = _pendingVisits;
                cmbVisit.DisplayMember = "DisplayText";
                cmbVisit.ValueMember = "VisitID";
                cmbVisit.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading visits: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadInvoices()
        {
            try
            {
                var invoices = _invoiceRepository.GetAllInvoices();
                dgvInvoices.DataSource = null;
                dgvInvoices.DataSource = invoices;
                lblTotalRecords.Text = $"Total Invoices: {invoices.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading invoices: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateDashboard()
        {
            try
            {
                var stats = new ReportRepository().GetDashboardStats();
                lblPendingInvoices.Text = stats.PendingInvoices.ToString();
                lblTodayRevenue.Text = stats.TodayRevenue.ToString("C");
            }
            catch { }
        }

        private void cmbVisit_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbVisit.SelectedItem is Visit selectedVisit)
            {
                _selectedVisit = selectedVisit;
                LoadVisitDetails(selectedVisit);
            }
        }

        private void LoadVisitDetails(Visit visit)
        {
            lblPatientName.Text = visit.PatientName ?? "N/A";
            lblDoctorName.Text = visit.DoctorName ?? "N/A";
            lblVisitDate.Text = visit.VisitDate.ToString("dd/MM/yyyy");
            lblDiagnosis.Text = string.IsNullOrEmpty(visit.Diagnosis) ? "No diagnosis recorded" : visit.Diagnosis;

            var treatments = _treatmentRepository.GetTreatmentsByVisit(visit.VisitID);
            decimal total = treatments.Sum(t => t.TotalCost);

            dgvTreatments.DataSource = null;
            dgvTreatments.DataSource = treatments;
            lblTotalAmount.Text = total.ToString("C");

            var existingInvoice = _invoiceRepository.GetInvoiceByVisitId(visit.VisitID);
            if (existingInvoice != null)
            {
                _currentInvoice = existingInvoice;
                lblInvoiceNumber.Text = existingInvoice.InvoiceNumber;
                lblInvoiceStatus.Text = existingInvoice.GetStatusDisplay();
                btnGenerateInvoice.Enabled = false;
                btnProcessPayment.Enabled = existingInvoice.PaymentStatus == "Pending";
                cmbPaymentMethod.SelectedItem = existingInvoice.PaymentMethod;
            }
            else
            {
                _currentInvoice = null;
                lblInvoiceNumber.Text = "Not Generated";
                lblInvoiceStatus.Text = "⏳ Pending";
                btnGenerateInvoice.Enabled = true;
                btnProcessPayment.Enabled = false;
                cmbPaymentMethod.SelectedIndex = 0;
            }
        }

        private void ClearForm()
        {
            cmbVisit.SelectedIndex = -1;
            _selectedVisit = null;
            _currentInvoice = null;
            lblPatientName.Text = "-";
            lblDoctorName.Text = "-";
            lblVisitDate.Text = "-";
            lblDiagnosis.Text = "-";
            lblTotalAmount.Text = "$0.00";
            lblInvoiceNumber.Text = "-";
            lblInvoiceStatus.Text = "-";
            dgvTreatments.DataSource = null;
            btnGenerateInvoice.Enabled = false;
            btnProcessPayment.Enabled = false;
        }

        private void btnGenerateInvoice_Click(object sender, EventArgs e)
        {
            if (_selectedVisit == null)
            {
                MessageBox.Show("Please select a visit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var invoice = new Invoice
                {
                    InvoiceNumber = _invoiceRepository.GenerateInvoiceNumber(),
                    InvoiceDate = DateTime.Today,
                    Amount = _selectedVisit.TotalCost,
                    PaymentMethod = cmbPaymentMethod.SelectedItem?.ToString() ?? "Cash",
                    PaymentStatus = "Pending",
                    VisitID = _selectedVisit.VisitID
                };

                int invoiceId = _invoiceRepository.AddInvoice(invoice);
                if (invoiceId > 0)
                {
                    MessageBox.Show($"Invoice {invoice.InvoiceNumber} generated successfully!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPendingVisits();
                    LoadInvoices();
                    UpdateDashboard();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating invoice: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnProcessPayment_Click(object sender, EventArgs e)
        {
            if (_currentInvoice == null)
            {
                MessageBox.Show("No invoice selected.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_currentInvoice.PaymentStatus == "Paid")
            {
                MessageBox.Show("This invoice is already paid.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string paymentMethod = cmbPaymentMethod.SelectedItem?.ToString() ?? "Cash";

            var result = MessageBox.Show(
                $"Process payment of {_currentInvoice.Amount:C}?\n\nPayment Method: {paymentMethod}",
                "Confirm Payment",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    if (_invoiceRepository.MarkAsPaid(_currentInvoice.InvoiceID, paymentMethod, DateTime.Now))
                    {
                        _visitRepository.UpdatePaymentStatus(_currentInvoice.VisitID, "Paid");
                        PrintReceipt(_currentInvoice);

                        MessageBox.Show("Payment processed successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LoadPendingVisits();
                        LoadInvoices();
                        UpdateDashboard();
                        ClearForm();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error processing payment: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void PrintReceipt(Invoice invoice)
        {
            var visit = _visitRepository.GetVisitById(invoice.VisitID);
            var treatments = _treatmentRepository.GetTreatmentsByVisit(invoice.VisitID);

            var receiptText = $@"
          SMILE DENTAL CLINIC
      123 Nile Street, Cairo, Egypt
         Tel: +20 123 456 7890

        P A Y M E N T   R E C E I P T
        -----------------------------

  Invoice #    :  {invoice.InvoiceNumber}
  Date         :  {invoice.InvoiceDate:dd/MM/yyyy}
  Time         :  {DateTime.Now:HH:mm}

  --------------------------------------
  Patient      :  {invoice.PatientName}
  Doctor       :  {invoice.DoctorName}
  Visit Date   :  {invoice.VisitDate:dd/MM/yyyy}
  --------------------------------------

  Treatments Performed:
{string.Join(Environment.NewLine, treatments.Select(t => $"    - {t.TreatmentName} (x{t.Quantity}) = {t.TotalCost:C}"))}

  --------------------------------------
  Total Amount :  {invoice.Amount:C}
  --------------------------------------

  Payment      :  {invoice.PaymentMethod}
  Status       :  PAID

  Thank you for visiting Smile Dental!
";

            MessageBox.Show(receiptText, "Receipt",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPendingVisits();
            LoadInvoices();
            UpdateDashboard();
        }

        private void dgvInvoices_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var invoice = dgvInvoices.Rows[e.RowIndex].DataBoundItem as Invoice;
                if (invoice != null)
                {
                    PrintReceipt(invoice);
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}