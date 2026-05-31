using System;

namespace SmileDentalClinic.Models
{
    /// <summary>
    /// Represents an invoice for a visit
    /// </summary>
    public class Invoice
    {
        public int InvoiceID { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime InvoiceDate { get; set; }
        public DateTime? PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentStatus { get; set; }
        public int VisitID { get; set; }

        // Display properties
        public string PatientName { get; set; }
        public string DoctorName { get; set; }
        public DateTime VisitDate { get; set; }

        public string GetStatusDisplay()
        {
            return PaymentStatus switch
            {
                "Pending" => "🟡 Pending",
                "Paid" => "✅ Paid",
                "Cancelled" => "❌ Cancelled",
                "Refunded" => "↩️ Refunded",
                _ => PaymentStatus
            };
        }

        public string GetPaymentMethodDisplay()
        {
            return PaymentMethod switch
            {
                "Cash" => "💵 Cash",
                "Credit Card" => "💳 Credit Card",
                "Debit Card" => "💳 Debit Card",
                "Insurance" => "🏥 Insurance",
                "Bank Transfer" => "🏦 Bank Transfer",
                _ => PaymentMethod
            };
        }
    }
}