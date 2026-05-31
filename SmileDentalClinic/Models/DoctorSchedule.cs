using System;

namespace SmileDentalClinic.Models
{
    /// <summary>
    /// Represents a doctor's working schedule
    /// </summary>
    public class DoctorSchedule
    {
        public int ScheduleID { get; set; }
        public int DoctorID { get; set; }
        public string DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool IsActive { get; set; }

        // Display property
        public string DoctorName { get; set; }

        public string GetWorkingHours()
        {
            return $"{StartTime:hh\\:mm} -{EndTime:hh\\:mm}";
        }

        public override string ToString()
        {
            return $"{DayOfWeek}:{GetWorkingHours()}";
        }

        public string GetDayDisplay()
        {
            return DayOfWeek switch
            {
                "Saturday" => "📅 Saturday",
                "Sunday" => "📅 Sunday",
                "Monday" => "📅 Monday",
                "Tuesday" => "📅 Tuesday",
                "Wednesday" => "📅 Wednesday",
                "Thursday" => "📅 Thursday",
                "Friday" => "📅 Friday",
                _ => DayOfWeek
            };
        }
    }
}