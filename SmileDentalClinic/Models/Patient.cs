using System;

namespace SmileDentalClinic.Models
{
    /// <summary>
    /// Represents a patient in the clinic
    /// </summary>
    public class Patient
    {
        public int PatientID { get; set; }
        public string PatientNumber { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Address { get; set; }
        public string Gender { get; set; }
        public DateTime RegistrationDate { get; set; }
        public bool IsActive { get; set; }

        /// <summary>
        /// Calculates patient's age based on DateOfBirth
        /// </summary>
        public int? Age
        {
            get
            {
                if (!DateOfBirth.HasValue) return null;
                var today = DateTime.Today;
                var age = today.Year - DateOfBirth.Value.Year;
                if (DateOfBirth.Value.Date > today.AddYears(-age)) age--;
                return age;
            }
        }

        public override string ToString()
        {
            return $"{Name} ({PatientNumber})";
        }

        public string GetGenderDisplay()
        {
            return Gender?.ToLower() switch
            {
                "male" => "👨 Male",
                "female" => "👩 Female",
                _ => Gender ?? "Not Specified"
            };
        }
    }
}