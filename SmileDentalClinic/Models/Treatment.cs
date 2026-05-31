namespace SmileDentalClinic.Models
{
    /// <summary>
    /// Represents a treatment type offered by the clinic
    /// </summary>
    public class Treatment
    {
        public int TreatmentID { get; set; }
        public string TreatmentCode { get; set; }
        public string TreatmentName { get; set; }
        public decimal DefaultCost { get; set; }
        public bool IsActive { get; set; }

        public override string ToString()
        {
            return $"{TreatmentName} ({DefaultCost:C})";
        }

        public string GetDisplayText()
        {
            return $"{TreatmentCode} -{TreatmentName}";
        }
    }
}