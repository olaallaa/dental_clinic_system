using SmileDentalClinic.Models;
using System;
using System.Collections.Generic;

namespace SmileDentalClinic.Models
{
    /// <summary>
    /// Represents a patient visit
    /// </summary>
    public class Visit
    {
        public int VisitID { get; set; }
        public DateTime VisitDate { get; set; }
        public string Diagnosis { get; set; }
        public string TreatmentNotes { get; set; }
        public string DoctorNotes { get; set; }
        public decimal TotalCost { get; set; }
        public string PaymentStatus { get; set; }
        public int PatientID { get; set; }
        public int DoctorID { get; set; }
        public int? AppointmentID { get; set; }

        // Display properties
        public string PatientName { get; set; }
        public string DoctorName { get; set; }
        public List<VisitTreatment> Treatments { get; set; } = new List<VisitTreatment>();

        public string GetPaymentStatusDisplay()
        {
            return PaymentStatus switch
            {
                "Pending" => "🟡 Pending",
                "Paid" => "✅ Paid",
                "Partial" => "🟠 Partial",
                "Refunded" => "↩️ Refunded",
                _ => PaymentStatus
            };
        }

        public void CalculateTotalCost()
        {
            TotalCost = 0;
            foreach (var treatment in Treatments)
            {
                TotalCost += treatment.Cost * treatment.Quantity;
            }
        }
    }
}