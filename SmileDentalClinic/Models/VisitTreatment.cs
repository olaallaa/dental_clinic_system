namespace SmileDentalClinic.Models
{
    /// <summary>
    /// Junction table linking Visit and Treatment (many-to-many)
    /// </summary>
    public class VisitTreatment
    {
        public int VisitTreatmentID { get; set; }
        public int VisitID { get; set; }
        public int TreatmentID { get; set; }
        public int Quantity { get; set; } = 1;
        public decimal Cost { get; set; }
        public string Notes { get; set; }

        // Display properties
        public string TreatmentName { get; set; }
        public string TreatmentCode { get; set; }

        public decimal TotalCost => Cost * Quantity;

        public override string ToString()
        {
            return $"{TreatmentName} x{Quantity} ={TotalCost:C}";
        }
    }
}