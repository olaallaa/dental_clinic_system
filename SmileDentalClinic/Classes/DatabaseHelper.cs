using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace SmileDentalClinic
{
    public class DatabaseHelper
    {
        private string connectionString;

        public DatabaseHelper()
        {
            connectionString = ConfigurationManager.ConnectionStrings["SmileDentalClinicDB"].ConnectionString;
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                            cmd.Parameters.AddRange(parameters);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new DataTable();
            }
        }

        public int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                            cmd.Parameters.AddRange(parameters);

                        conn.Open();
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1;
            }
        }

        public object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                            cmd.Parameters.AddRange(parameters);

                        conn.Open();
                        return cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // ============================================
        // دوال DOCTOR_SCHEDULE
        // ============================================

        public DataTable GetDoctorSchedule(int doctorId)
        {
            string query = @"SELECT ScheduleID, DayOfWeek, StartTime, EndTime, IsAvailable 
                             FROM DOCTOR_SCHEDULE 
                             WHERE DoctorID = @DoctorID AND IsAvailable = 1
                             ORDER BY 
                                 CASE DayOfWeek
                                     WHEN 'Saturday' THEN 1
                                     WHEN 'Sunday' THEN 2
                                     WHEN 'Monday' THEN 3
                                     WHEN 'Tuesday' THEN 4
                                     WHEN 'Wednesday' THEN 5
                                     WHEN 'Thursday' THEN 6
                                     WHEN 'Friday' THEN 7
                                 END";
            SqlParameter[] parameters = { new SqlParameter("@DoctorID", doctorId) };
            return ExecuteQuery(query, parameters);
        }

        public bool IsDoctorAvailableOnDay(int doctorId, DateTime date, TimeSpan time)
        {
            string dayName = date.ToString("dddd");
            string timeStr = time.ToString(@"hh\:mm");

            string query = @"SELECT COUNT(*) FROM DOCTOR_SCHEDULE 
                             WHERE DoctorID = @DoctorID 
                             AND DayOfWeek = @DayOfWeek 
                             AND @Time BETWEEN StartTime AND EndTime
                             AND IsAvailable = 1";

            SqlParameter[] parameters = {
                new SqlParameter("@DoctorID", doctorId),
                new SqlParameter("@DayOfWeek", dayName),
                new SqlParameter("@Time", timeStr)
            };

            DataTable dt = ExecuteQuery(query, parameters);
            return Convert.ToInt32(dt.Rows[0][0]) > 0;
        }

        public DataTable GetAllDoctorsWithSchedule()
        {
            string query = @"SELECT d.DoctorID, d.DoctorNumber, d.Name, d.Specialization, d.Phone,
                                    ds.DayOfWeek, ds.StartTime, ds.EndTime
                             FROM DOCTOR d
                             LEFT JOIN DOCTOR_SCHEDULE ds ON d.DoctorID = ds.DoctorID AND ds.IsAvailable = 1
                             WHERE d.IsActive = 1
                             ORDER BY d.Name, 
                                 CASE ds.DayOfWeek
                                     WHEN 'Saturday' THEN 1
                                     WHEN 'Sunday' THEN 2
                                     WHEN 'Monday' THEN 3
                                     WHEN 'Tuesday' THEN 4
                                     WHEN 'Wednesday' THEN 5
                                     WHEN 'Thursday' THEN 6
                                     WHEN 'Friday' THEN 7
                                 END";
            return ExecuteQuery(query);
        }
    }
}