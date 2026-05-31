using System;

namespace SmileDentalClinic
{
    public class Invoice
    {
        public int InvoiceID { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime InvoiceDate { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public int VisitID { get; set; }
        public string PatientName { get; set; }
        public string VisitDate { get; set; }
    }
}