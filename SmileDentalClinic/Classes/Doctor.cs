using System;
using System.Collections.Generic;

namespace SmileDentalClinic
{
    public class Doctor
    {
        public int DoctorID { get; set; }
        public string DoctorNumber { get; set; }
        public string Name { get; set; }
        public string Specialization { get; set; }
        public string Phone { get; set; }
        public bool IsActive { get; set; }

        // قائمة أيام العمل
        public List<DoctorSchedule> Schedules { get; set; }

        public override string ToString()
        {
            return $"{DoctorNumber} - {Name} ({Specialization})";
        }
    }

    public class DoctorSchedule
    {
        public int ScheduleID { get; set; }
        public int DoctorID { get; set; }
        public string DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool IsAvailable { get; set; }

        public override string ToString()
        {
            return $"{DayOfWeek}: {StartTime:hh\\:mm} - {EndTime:hh\\:mm}";
        }
    }
}