using System;
using System.Windows.Forms;

namespace SmileDentalClinic
{
    partial class InvoicePreviewForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblClinicName;
        private Label lblInvoiceHeader;
        private Label lblLine1;
        private Label lblInvoiceNo;
        private Label lblInvoiceNoValue;
        private Label lblDate;
        private Label lblDateValue;
        private Label lblPatient;
        private Label lblPatientValue;
        private Label lblTreatment;
        private Label lblTreatmentValue;
        private Label lblAmount;
        private Label lblAmountValue;
        private Label lblPayment;
        private Label lblPaymentValue;
        private Label lblLine2;
        private Label lblThankYou;
        private Button btnPrint;
        private Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblClinicName = new Label();
            this.lblInvoiceHeader = new Label();
            this.lblLine1 = new Label();
            this.lblInvoiceNo = new Label();
            this.lblInvoiceNoValue = new Label();
            this.lblDate = new Label();
            this.lblDateValue = new Label();
            this.lblPatient = new Label();
            this.lblPatientValue = new Label();
            this.lblTreatment = new Label();
            this.lblTreatmentValue = new Label();
            this.lblAmount = new Label();
            this.lblAmountValue = new Label();
            this.lblPayment = new Label();
            this.lblPaymentValue = new Label();
            this.lblLine2 = new Label();
            this.lblThankYou = new Label();
            this.btnPrint = new Button();
            this.btnClose = new Button();
            this.SuspendLayout();

            // lblClinicName
            this.lblClinicName.Text = "SMILE DENTAL CLINIC";
            this.lblClinicName.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblClinicName.ForeColor = System.Drawing.Color.FromArgb(67, 97, 238);
            this.lblClinicName.Location = new System.Drawing.Point(50, 20);
            this.lblClinicName.Size = new System.Drawing.Size(400, 40);
            this.lblClinicName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblInvoiceHeader
            this.lblInvoiceHeader.Text = "INVOICE";
            this.lblInvoiceHeader.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblInvoiceHeader.Location = new System.Drawing.Point(50, 60);
            this.lblInvoiceHeader.Size = new System.Drawing.Size(400, 30);
            this.lblInvoiceHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblLine1
            this.lblLine1.Text = "═══════════════════════════════════════════════════════════";
            this.lblLine1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLine1.Location = new System.Drawing.Point(50, 95);
            this.lblLine1.Size = new System.Drawing.Size(400, 20);
            this.lblLine1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblInvoiceNo
            this.lblInvoiceNo.Text = "Invoice #:";
            this.lblInvoiceNo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblInvoiceNo.Location = new System.Drawing.Point(50, 130);
            this.lblInvoiceNo.Size = new System.Drawing.Size(120, 25);

            // lblInvoiceNoValue
            this.lblInvoiceNoValue.Text = "INV001";
            this.lblInvoiceNoValue.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblInvoiceNoValue.Location = new System.Drawing.Point(180, 130);
            this.lblInvoiceNoValue.Size = new System.Drawing.Size(270, 25);

            // lblDate
            this.lblDate.Text = "Date:";
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDate.Location = new System.Drawing.Point(50, 160);
            this.lblDate.Size = new System.Drawing.Size(120, 25);

            // lblDateValue
            this.lblDateValue.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            this.lblDateValue.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblDateValue.Location = new System.Drawing.Point(180, 160);
            this.lblDateValue.Size = new System.Drawing.Size(270, 25);

            // lblPatient
            this.lblPatient.Text = "Patient:";
            this.lblPatient.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPatient.Location = new System.Drawing.Point(50, 190);
            this.lblPatient.Size = new System.Drawing.Size(120, 25);

            // lblPatientValue
            this.lblPatientValue.Text = "N/A";
            this.lblPatientValue.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblPatientValue.Location = new System.Drawing.Point(180, 190);
            this.lblPatientValue.Size = new System.Drawing.Size(270, 25);

            // lblTreatment
            this.lblTreatment.Text = "Treatment:";
            this.lblTreatment.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTreatment.Location = new System.Drawing.Point(50, 220);
            this.lblTreatment.Size = new System.Drawing.Size(120, 25);

            // lblTreatmentValue
            this.lblTreatmentValue.Text = "N/A";
            this.lblTreatmentValue.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblTreatmentValue.Location = new System.Drawing.Point(180, 220);
            this.lblTreatmentValue.Size = new System.Drawing.Size(270, 25);

            // lblAmount
            this.lblAmount.Text = "Amount:";
            this.lblAmount.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAmount.Location = new System.Drawing.Point(50, 250);
            this.lblAmount.Size = new System.Drawing.Size(120, 25);

            // lblAmountValue
            this.lblAmountValue.Text = "$0.00";
            this.lblAmountValue.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblAmountValue.ForeColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.lblAmountValue.Location = new System.Drawing.Point(180, 245);
            this.lblAmountValue.Size = new System.Drawing.Size(270, 35);

            // lblPayment
            this.lblPayment.Text = "Payment:";
            this.lblPayment.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPayment.Location = new System.Drawing.Point(50, 285);
            this.lblPayment.Size = new System.Drawing.Size(120, 25);

            // lblPaymentValue
            this.lblPaymentValue.Text = "Cash";
            this.lblPaymentValue.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblPaymentValue.Location = new System.Drawing.Point(180, 285);
            this.lblPaymentValue.Size = new System.Drawing.Size(270, 25);

            // lblLine2
            this.lblLine2.Text = "═══════════════════════════════════════════════════════════";
            this.lblLine2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLine2.Location = new System.Drawing.Point(50, 320);
            this.lblLine2.Size = new System.Drawing.Size(400, 20);
            this.lblLine2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblThankYou
            this.lblThankYou.Text = "Thank you for visiting Smile Dental Clinic!";
            this.lblThankYou.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Italic);
            this.lblThankYou.ForeColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.lblThankYou.Location = new System.Drawing.Point(50, 350);
            this.lblThankYou.Size = new System.Drawing.Size(400, 25);
            this.lblThankYou.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // btnPrint
            this.btnPrint.Text = "🖨️ Print";
            this.btnPrint.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(67, 97, 238);
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.FlatStyle = FlatStyle.Flat;
            this.btnPrint.Size = new System.Drawing.Size(100, 35);
            this.btnPrint.Location = new System.Drawing.Point(150, 400);
            this.btnPrint.Click += new EventHandler(this.btnPrint_Click);

            // btnClose
            this.btnClose.Text = "Close";
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.FlatStyle = FlatStyle.Flat;
            this.btnClose.Size = new System.Drawing.Size(100, 35);
            this.btnClose.Location = new System.Drawing.Point(270, 400);
            this.btnClose.Click += new EventHandler(this.btnClose_Click);

            // Form
            this.Text = "Invoice Preview";
            this.Size = new System.Drawing.Size(520, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = System.Drawing.Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            this.Controls.Add(this.lblClinicName);
            this.Controls.Add(this.lblInvoiceHeader);
            this.Controls.Add(this.lblLine1);
            this.Controls.Add(this.lblInvoiceNo);
            this.Controls.Add(this.lblInvoiceNoValue);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblDateValue);
            this.Controls.Add(this.lblPatient);
            this.Controls.Add(this.lblPatientValue);
            this.Controls.Add(this.lblTreatment);
            this.Controls.Add(this.lblTreatmentValue);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.lblAmountValue);
            this.Controls.Add(this.lblPayment);
            this.Controls.Add(this.lblPaymentValue);
            this.Controls.Add(this.lblLine2);
            this.Controls.Add(this.lblThankYou);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnClose);

            this.ResumeLayout(false);
        }
    }
}