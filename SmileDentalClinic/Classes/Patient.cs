using System;

namespace SmileDentalClinic
{
    public class Patient
    {
        public int PatientID { get; set; }
        public string PatientNumber { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public int Age { get; set; }
        public string Address { get; set; }
        public string Gender { get; set; }
        public DateTime RegistrationDate { get; set; }
        public bool IsActive { get; set; }

        public override string ToString()
        {
            return $"{PatientNumber} - {Name}";
        }
    }
}