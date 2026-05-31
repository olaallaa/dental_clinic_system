using System;

namespace SmileDentalClinic.Models
{
    /// <summary>
    /// Represents a patient appointment
    /// </summary>
    public class Appointment
    {
        public int AppointmentID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }
        public int Duration { get; set; }
        public string Status { get; set; }
        public int PatientID { get; set; }
        public int DoctorID { get; set; }
        public DateTime CreatedDate { get; set; }

        // Display properties
        public string PatientName { get; set; }
        public string DoctorName { get; set; }
        public string PatientPhone { get; set; }

        public DateTime FullDateTime => AppointmentDate.Date.Add(AppointmentTime);
        public DateTime EndTime => FullDateTime.AddMinutes(Duration);

        public string GetStatusDisplay()
        {
            return Status switch
            {
                "Scheduled" => "🟡 Scheduled",
                "Confirmed" => "🟢 Confirmed",
                "InProgress" => "🔵 In Progress",
                "Completed" => "✅ Completed",
                "Cancelled" => "❌ Cancelled",
                "NoShow" => "⚠️ No Show",
                _ => Status
            };
        }

        public string GetTimeDisplay()
        {
            return $"{AppointmentTime:hh\\:mm} -{AppointmentTime.Add(TimeSpan.FromMinutes(Duration)):hh\\:mm}";
        }
    }
}