using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SmileDentalClinic.Models;

namespace SmileDentalClinic.DataAccess
{
    /// <summary>
    /// Handles all database operations for Appointment entity
    /// </summary>
    public class AppointmentRepository
    {
        private readonly DatabaseHelper _db;

        public AppointmentRepository()
        {
            _db = DatabaseHelper.Instance;
        }

        /// <summary>
        /// Get appointments for a specific date
        /// </summary>
        public List<Appointment> GetAppointmentsByDate(DateTime date)
        {
            string query = @"
                SELECT a.AppointmentID, a.AppointmentDate, a.AppointmentTime, a.Duration, 
                       a.Status, a.PatientID, a.DoctorID, a.CreatedDate,
                       p.Name AS PatientName, p.Phone AS PatientPhone,
                       d.Name AS DoctorName
                FROM APPOINTMENT a
                JOIN PATIENT p ON a.PatientID = p.PatientID
                JOIN DOCTOR d ON a.DoctorID = d.DoctorID
                WHERE a.AppointmentDate = @Date
                ORDER BY a.AppointmentTime";

            var parameter = new SqlParameter("@Date", date.Date);
            var dt = _db.ExecuteQuery(query, new[] { parameter });
            return MapToAppointmentList(dt);
        }

        /// <summary>
        /// Get appointments for a specific doctor on a date
        /// </summary>
        public List<Appointment> GetAppointmentsByDoctorAndDate(int doctorId, DateTime date)
        {
            string query = @"
                SELECT a.AppointmentID, a.AppointmentDate, a.AppointmentTime, a.Duration, 
                       a.Status, a.PatientID, a.DoctorID, a.CreatedDate,
                       p.Name AS PatientName, p.Phone AS PatientPhone,
                       d.Name AS DoctorName
                FROM APPOINTMENT a
                JOIN PATIENT p ON a.PatientID = p.PatientID
                JOIN DOCTOR d ON a.DoctorID = d.DoctorID
                WHERE a.DoctorID = @DoctorID AND a.AppointmentDate = @Date
                ORDER BY a.AppointmentTime";

            var parameters = new[]
            {
                new SqlParameter("@DoctorID", doctorId),
                new SqlParameter("@Date", date.Date)
            };

            var dt = _db.ExecuteQuery(query, parameters);
            return MapToAppointmentList(dt);
        }

        /// <summary>
        /// Get appointment by ID
        /// </summary>
        public Appointment GetAppointmentById(int appointmentId)
        {
            string query = @"
                SELECT a.AppointmentID, a.AppointmentDate, a.AppointmentTime, a.Duration, 
                       a.Status, a.PatientID, a.DoctorID, a.CreatedDate,
                       p.Name AS PatientName, p.Phone AS PatientPhone,
                       d.Name AS DoctorName
                FROM APPOINTMENT a
                JOIN PATIENT p ON a.PatientID = p.PatientID
                JOIN DOCTOR d ON a.DoctorID = d.DoctorID
                WHERE a.AppointmentID = @AppointmentID";

            var parameter = new SqlParameter("@AppointmentID", appointmentId);
            var dt = _db.ExecuteQuery(query, new[] { parameter });

            if (dt.Rows.Count == 0) return null;
            return MapToAppointment(dt.Rows[0]);
        }

        /// <summary>
        /// Get appointments by patient
        /// </summary>
        public List<Appointment> GetAppointmentsByPatient(int patientId)
        {
            string query = @"
                SELECT a.AppointmentID, a.AppointmentDate, a.AppointmentTime, a.Duration, 
                       a.Status, a.PatientID, a.DoctorID, a.CreatedDate,
                       p.Name AS PatientName, p.Phone AS PatientPhone,
                       d.Name AS DoctorName
                FROM APPOINTMENT a
                JOIN PATIENT p ON a.PatientID = p.PatientID
                JOIN DOCTOR d ON a.DoctorID = d.DoctorID
                WHERE a.PatientID = @PatientID
                ORDER BY a.AppointmentDate DESC, a.AppointmentTime";

            var parameter = new SqlParameter("@PatientID", patientId);
            var dt = _db.ExecuteQuery(query, new[] { parameter });
            return MapToAppointmentList(dt);
        }

        /// <summary>
        /// Add a new appointment
        /// </summary>
        public int AddAppointment(Appointment appointment)
        {
            string query = @"
                INSERT INTO APPOINTMENT 
                    (AppointmentDate, AppointmentTime, Duration, Status, PatientID, DoctorID, CreatedDate)
                VALUES 
                    (@AppointmentDate, @AppointmentTime, @Duration, @Status, @PatientID, @DoctorID, GETDATE());
                SELECT SCOPE_IDENTITY();";

            var parameters = new[]
            {
                new SqlParameter("@AppointmentDate", appointment.AppointmentDate.Date),
                new SqlParameter("@AppointmentTime", appointment.AppointmentTime),
                new SqlParameter("@Duration", appointment.Duration),
                new SqlParameter("@Status", appointment.Status ?? "Scheduled"),
                new SqlParameter("@PatientID", appointment.PatientID),
                new SqlParameter("@DoctorID", appointment.DoctorID)
            };

            return Convert.ToInt32(_db.ExecuteScalar(query, parameters));
        }

        /// <summary>
        /// Update appointment status
        /// </summary>
        public bool UpdateAppointmentStatus(int appointmentId, string status)
        {
            string query = "UPDATE APPOINTMENT SET Status = @Status WHERE AppointmentID = @AppointmentID";

            var parameters = new[]
            {
                new SqlParameter("@AppointmentID", appointmentId),
                new SqlParameter("@Status", status)
            };

            return _db.ExecuteNonQuery(query, parameters) > 0;
        }

        /// <summary>
        /// Cancel appointment
        /// </summary>
        public bool CancelAppointment(int appointmentId)
        {
            return UpdateAppointmentStatus(appointmentId, "Cancelled");
        }

        /// <summary>
        /// Check if doctor is available at given time
        /// EXCLUDES cancelled appointments from the check
        /// </summary>
        public bool IsDoctorAvailable(int doctorId, DateTime date, TimeSpan time, int? excludeAppointmentId = null)
        {
            string query = excludeAppointmentId.HasValue
                ? @"SELECT COUNT(*) FROM APPOINTMENT 
                    WHERE DoctorID = @DoctorID 
                      AND AppointmentDate = @Date 
                      AND AppointmentTime = @Time
                      AND Status NOT IN ('Cancelled')
                      AND AppointmentID != @AppointmentID"
                : @"SELECT COUNT(*) FROM APPOINTMENT 
                    WHERE DoctorID = @DoctorID 
                      AND AppointmentDate = @Date 
                      AND AppointmentTime = @Time
                      AND Status NOT IN ('Cancelled')";

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@DoctorID", doctorId),
                new SqlParameter("@Date", date.Date),
                new SqlParameter("@Time", time)
            };

            if (excludeAppointmentId.HasValue)
                parameters.Add(new SqlParameter("@AppointmentID", excludeAppointmentId.Value));

            return Convert.ToInt32(_db.ExecuteScalar(query, parameters.ToArray())) == 0;
        }

        /// <summary>
        /// Get today's appointments count
        /// </summary>
        public int GetTodayAppointmentsCount()
        {
            string query = @"
                SELECT COUNT(*) FROM APPOINTMENT 
                WHERE AppointmentDate = CAST(GETDATE() AS DATE) 
                  AND Status NOT IN ('Cancelled', 'Completed')";

            return Convert.ToInt32(_db.ExecuteScalar(query));
        }

        /// <summary>
        /// Get upcoming appointments for dashboard
        /// </summary>
        public List<Appointment> GetUpcomingAppointments(int count = 5)
        {
            string query = $@"
                SELECT TOP {count} a.AppointmentID, a.AppointmentDate, a.AppointmentTime, a.Duration, 
                       a.Status, a.PatientID, a.DoctorID, a.CreatedDate,
                       p.Name AS PatientName, p.Phone AS PatientPhone,
                       d.Name AS DoctorName, d.Specialization
                FROM APPOINTMENT a
                JOIN PATIENT p ON a.PatientID = p.PatientID
                JOIN DOCTOR d ON a.DoctorID = d.DoctorID
                WHERE a.AppointmentDate >= CAST(GETDATE() AS DATE)
                  AND a.Status NOT IN ('Cancelled', 'Completed')
                ORDER BY a.AppointmentDate, a.AppointmentTime";

            var dt = _db.ExecuteQuery(query);
            return MapToAppointmentList(dt);
        }

        // ==================== MAPPING METHODS ====================

        private Appointment MapToAppointment(DataRow row)
        {
            return new Appointment
            {
                AppointmentID = Convert.ToInt32(row["AppointmentID"]),
                AppointmentDate = Convert.ToDateTime(row["AppointmentDate"]),
                AppointmentTime = (TimeSpan)row["AppointmentTime"],
                Duration = Convert.ToInt32(row["Duration"]),
                Status = row["Status"].ToString(),
                PatientID = Convert.ToInt32(row["PatientID"]),
                DoctorID = Convert.ToInt32(row["DoctorID"]),
                CreatedDate = Convert.ToDateTime(row["CreatedDate"]),
                PatientName = row["PatientName"].ToString(),
                PatientPhone = row["PatientPhone"].ToString(),
                DoctorName = row["DoctorName"].ToString()
            };
        }

        private List<Appointment> MapToAppointmentList(DataTable dt)
        {
            var appointments = new List<Appointment>();
            foreach (DataRow row in dt.Rows)
            {
                appointments.Add(MapToAppointment(row));
            }
            return appointments;
        }
    }
}