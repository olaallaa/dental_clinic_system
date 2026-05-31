using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SmileDentalClinic.Models;

namespace SmileDentalClinic.DataAccess
{
    /// <summary>
    /// Handles all database operations for DoctorSchedule entity
    /// </summary>
    public class DoctorScheduleRepository
    {
        private readonly DatabaseHelper _db;

        public DoctorScheduleRepository()
        {
            _db = DatabaseHelper.Instance;
        }

        /// <summary>
        /// Get schedule for a specific doctor
        /// </summary>
        public List<DoctorSchedule> GetScheduleByDoctor(int doctorId)
        {
            string query = @"
                SELECT ds.ScheduleID, ds.DoctorID, ds.DayOfWeek, ds.StartTime, ds.EndTime, ds.IsActive,
                       d.Name AS DoctorName
                FROM DOCTOR_SCHEDULE ds
                JOIN DOCTOR d ON ds.DoctorID = d.DoctorID
                WHERE ds.DoctorID = @DoctorID AND ds.IsActive = 1
                ORDER BY
                    CASE ds.DayOfWeek
                        WHEN 'Saturday' THEN 1 WHEN 'Sunday' THEN 2
                        WHEN 'Monday' THEN 3 WHEN 'Tuesday' THEN 4
                        WHEN 'Wednesday' THEN 5 WHEN 'Thursday' THEN 6
                        WHEN 'Friday' THEN 7
                    END, ds.StartTime";

            var parameter = new SqlParameter("@DoctorID", doctorId);
            var dt = _db.ExecuteQuery(query, new[] { parameter });
            return MapToScheduleList(dt);
        }

        /// <summary>
        /// Get all active schedules
        /// </summary>
        public List<DoctorSchedule> GetAllSchedules()
        {
            string query = @"
                SELECT ds.ScheduleID, ds.DoctorID, ds.DayOfWeek, ds.StartTime, ds.EndTime, ds.IsActive,
                       d.Name AS DoctorName
                FROM DOCTOR_SCHEDULE ds
                JOIN DOCTOR d ON ds.DoctorID = d.DoctorID
                WHERE ds.IsActive = 1
                ORDER BY d.Name,
                    CASE ds.DayOfWeek
                        WHEN 'Saturday' THEN 1 WHEN 'Sunday' THEN 2
                        WHEN 'Monday' THEN 3 WHEN 'Tuesday' THEN 4
                        WHEN 'Wednesday' THEN 5 WHEN 'Thursday' THEN 6
                        WHEN 'Friday' THEN 7
                    END, ds.StartTime";

            var dt = _db.ExecuteQuery(query);
            return MapToScheduleList(dt);
        }

        /// <summary>
        /// Add a new schedule
        /// </summary>
        public int AddSchedule(DoctorSchedule schedule)
        {
            string query = @"
                INSERT INTO DOCTOR_SCHEDULE (DoctorID, DayOfWeek, StartTime, EndTime, IsActive)
                VALUES (@DoctorID, @DayOfWeek, @StartTime, @EndTime, 1);
                SELECT SCOPE_IDENTITY();";

            var parameters = new[]
            {
                new SqlParameter("@DoctorID", schedule.DoctorID),
                new SqlParameter("@DayOfWeek", schedule.DayOfWeek),
                new SqlParameter("@StartTime", schedule.StartTime),
                new SqlParameter("@EndTime", schedule.EndTime)
            };

            return Convert.ToInt32(_db.ExecuteScalar(query, parameters));
        }

        /// <summary>
        /// Update a schedule
        /// </summary>
        public bool UpdateSchedule(DoctorSchedule schedule)
        {
            string query = @"
                UPDATE DOCTOR_SCHEDULE
                SET DayOfWeek = @DayOfWeek,
                    StartTime = @StartTime,
                    EndTime = @EndTime
                WHERE ScheduleID = @ScheduleID";

            var parameters = new[]
            {
                new SqlParameter("@ScheduleID", schedule.ScheduleID),
                new SqlParameter("@DayOfWeek", schedule.DayOfWeek),
                new SqlParameter("@StartTime", schedule.StartTime),
                new SqlParameter("@EndTime", schedule.EndTime)
            };

            return _db.ExecuteNonQuery(query, parameters) > 0;
        }

        /// <summary>
        /// Delete a schedule (soft delete)
        /// </summary>
        public bool DeleteSchedule(int scheduleId)
        {
            string query = "UPDATE DOCTOR_SCHEDULE SET IsActive = 0 WHERE ScheduleID = @ScheduleID";
            var parameter = new SqlParameter("@ScheduleID", scheduleId);
            return _db.ExecuteNonQuery(query, new[] { parameter }) > 0;
        }

        /// <summary>
        /// Check if doctor works on a specific day and time
        /// </summary>
        public bool IsDoctorWorking(int doctorId, DateTime date, TimeSpan time)
        {
            string dayOfWeek = date.DayOfWeek.ToString();

            string query = @"
                SELECT COUNT(*)
                FROM DOCTOR_SCHEDULE
                WHERE DoctorID = @DoctorID
                  AND DayOfWeek = @DayOfWeek
                  AND IsActive = 1
                  AND @Time BETWEEN StartTime AND EndTime";

            var parameters = new[]
            {
                new SqlParameter("@DoctorID", doctorId),
                new SqlParameter("@DayOfWeek", dayOfWeek),
                new SqlParameter("@Time", time)
            };

            return Convert.ToInt32(_db.ExecuteScalar(query, parameters)) > 0;
        }

        // Mapping methods
        private DoctorSchedule MapToSchedule(DataRow row)
        {
            return new DoctorSchedule
            {
                ScheduleID = Convert.ToInt32(row["ScheduleID"]),
                DoctorID = Convert.ToInt32(row["DoctorID"]),
                DayOfWeek = row["DayOfWeek"].ToString(),
                StartTime = (TimeSpan)row["StartTime"],
                EndTime = (TimeSpan)row["EndTime"],
                IsActive = Convert.ToBoolean(row["IsActive"]),
                DoctorName = row["DoctorName"].ToString()
            };
        }

        private List<DoctorSchedule> MapToScheduleList(DataTable dt)
        {
            var schedules = new List<DoctorSchedule>();
            foreach (DataRow row in dt.Rows)
            {
                schedules.Add(MapToSchedule(row));
            }
            return schedules;
        }
    }
}