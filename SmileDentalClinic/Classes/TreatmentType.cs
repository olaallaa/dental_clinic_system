namespace SmileDentalClinic
{
    public class TreatmentType
    {
        public int TreatmentID { get; set; }
        public string TreatmentName { get; set; }
        public decimal DefaultCost { get; set; }

        public override string ToString()
        {
            return $"{TreatmentName} -{DefaultCost:C}";
        }
    }
}