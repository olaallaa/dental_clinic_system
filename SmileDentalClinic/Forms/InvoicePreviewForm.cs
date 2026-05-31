using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmileDentalClinic
{
    public partial class InvoicePreviewForm : Form
    {
        public InvoicePreviewForm(string invoiceNumber, decimal amount, string paymentMethod,
                                   string patientName, string treatmentName, DateTime paymentDate)
        {
            InitializeComponent();
            DisplayInvoice(invoiceNumber, amount, paymentMethod, patientName, treatmentName, paymentDate);
        }

        private void DisplayInvoice(string invoiceNumber, decimal amount, string paymentMethod,
                                     string patientName, string treatmentName, DateTime paymentDate)
        {
            lblInvoiceNoValue.Text = invoiceNumber;
            lblDateValue.Text = paymentDate.ToString("yyyy-MM-dd HH:mm");
            lblPatientValue.Text = patientName;
            lblTreatmentValue.Text = treatmentName;
            lblAmountValue.Text = amount.ToString("C");
            lblPaymentValue.Text = paymentMethod;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Print feature coming soon!", "Print",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}