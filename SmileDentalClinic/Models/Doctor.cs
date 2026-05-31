namespace SmileDentalClinic.Models
{
    /// <summary>
    /// Represents a doctor at the clinic
    /// </summary>
    public class Doctor
    {
        public int DoctorID { get; set; }
        public string DoctorNumber { get; set; }
        public string Name { get; set; }
        public string Specialization { get; set; }
        public string Phone { get; set; }
        public bool IsActive { get; set; }

        public override string ToString()
        {
            return $"Dr.{Name} ({Specialization})";
        }

        public string GetDisplayName()
        {
            return $"Dr.{Name}";
        }
    }
}