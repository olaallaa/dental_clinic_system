using System;

namespace SmileDentalClinic
{
    public class Visit
    {
        public int VisitID { get; set; }
        public DateTime VisitDate { get; set; }
        public string Diagnosis { get; set; }
        public string TreatmentNotes { get; set; }
        public string DoctorNotes { get; set; }
        public decimal Cost { get; set; }
        public int PatientID { get; set; }
        public int DoctorID { get; set; }
        public int? TreatmentID { get; set; }
        public int? AppointmentID { get; set; }
        public string PatientName { get; set; }
        public string DoctorName { get; set; }
        public string TreatmentName { get; set; }
    }
}