using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SmileDentalClinic.Models;

namespace SmileDentalClinic.DataAccess
{
    /// <summary>
    /// Handles all database operations for Doctor entity
    /// </summary>
    public class DoctorRepository
    {
        private readonly DatabaseHelper _db;

        public DoctorRepository()
        {
            _db = DatabaseHelper.Instance;
        }

        /// <summary>
        /// Get all active doctors
        /// </summary>
        public List<Doctor> GetAllDoctors()
        {
            string query = @"
                SELECT DoctorID, DoctorNumber, Name, Specialization, Phone, IsActive
                FROM DOCTOR
                WHERE IsActive = 1
                ORDER BY Name";

            var dt = _db.ExecuteQuery(query);
            return MapToDoctorList(dt);
        }

        /// <summary>
        /// Get doctor by ID
        /// </summary>
        public Doctor GetDoctorById(int doctorId)
        {
            string query = @"
                SELECT DoctorID, DoctorNumber, Name, Specialization, Phone, IsActive
                FROM DOCTOR
                WHERE DoctorID = @DoctorID";

            var parameter = new SqlParameter("@DoctorID", doctorId);
            var dt = _db.ExecuteQuery(query, new[] { parameter });

            if (dt.Rows.Count == 0) return null;
            return MapToDoctor(dt.Rows[0]);
        }

        /// <summary>
        /// Add a new doctor
        /// </summary>
        public int AddDoctor(Doctor doctor)
        {
            string query = @"
                INSERT INTO DOCTOR (DoctorNumber, Name, Specialization, Phone, IsActive)
                VALUES (@DoctorNumber, @Name, @Specialization, @Phone, 1);
                SELECT SCOPE_IDENTITY();";

            var parameters = new[]
            {
                new SqlParameter("@DoctorNumber", doctor.DoctorNumber),
                new SqlParameter("@Name", doctor.Name),
                new SqlParameter("@Specialization", doctor.Specialization),
                new SqlParameter("@Phone", (object)doctor.Phone ?? DBNull.Value)
            };

            return Convert.ToInt32(_db.ExecuteScalar(query, parameters));
        }

        /// <summary>
        /// Update doctor information
        /// </summary>
        public bool UpdateDoctor(Doctor doctor)
        {
            string query = @"
                UPDATE DOCTOR
                SET Name = @Name,
                    Specialization = @Specialization,
                    Phone = @Phone
                WHERE DoctorID = @DoctorID";

            var parameters = new[]
            {
                new SqlParameter("@DoctorID", doctor.DoctorID),
                new SqlParameter("@Name", doctor.Name),
                new SqlParameter("@Specialization", doctor.Specialization),
                new SqlParameter("@Phone", (object)doctor.Phone ?? DBNull.Value)
            };

            return _db.ExecuteNonQuery(query, parameters) > 0;
        }

        /// <summary>
        /// Delete doctor (soft delete)
        /// </summary>
        public bool DeleteDoctor(int doctorId)
        {
            string query = "UPDATE DOCTOR SET IsActive = 0 WHERE DoctorID = @DoctorID";
            var parameter = new SqlParameter("@DoctorID", doctorId);
            return _db.ExecuteNonQuery(query, new[] { parameter }) > 0;
        }

        /// <summary>
        /// Generate new doctor number
        /// </summary>
        public string GenerateDoctorNumber()
        {
            string query = @"
                SELECT 'D' + RIGHT('000' + CAST(ISNULL(MAX(CAST(SUBSTRING(DoctorNumber, 2, 10) AS INT)), 0) + 1 AS VARCHAR), 3)
                FROM DOCTOR";
            return _db.ExecuteScalar(query)?.ToString() ?? "D001";
        }

        /// <summary>
        /// Get all specializations (for dropdown)
        /// </summary>
        public List<string> GetAllSpecializations()
        {
            string query = "SELECT DISTINCT Specialization FROM DOCTOR WHERE IsActive = 1 ORDER BY Specialization";
            var dt = _db.ExecuteQuery(query);

            var specializations = new List<string>();
            foreach (DataRow row in dt.Rows)
            {
                specializations.Add(row["Specialization"].ToString());
            }
            return specializations;
        }

        /// <summary>
        /// Get total doctor count
        /// </summary>
        public int GetTotalDoctorCount()
        {
            string query = "SELECT COUNT(*) FROM DOCTOR WHERE IsActive = 1";
            return Convert.ToInt32(_db.ExecuteScalar(query));
        }

        // Mapping methods
        private Doctor MapToDoctor(DataRow row)
        {
            return new Doctor
            {
                DoctorID = Convert.ToInt32(row["DoctorID"]),
                DoctorNumber = row["DoctorNumber"].ToString(),
                Name = row["Name"].ToString(),
                Specialization = row["Specialization"].ToString(),
                Phone = row["Phone"] != DBNull.Value ? row["Phone"].ToString() : null,
                IsActive = Convert.ToBoolean(row["IsActive"])
            };
        }

        private List<Doctor> MapToDoctorList(DataTable dt)
        {
            var doctors = new List<Doctor>();
            foreach (DataRow row in dt.Rows)
            {
                doctors.Add(MapToDoctor(row));
            }
            return doctors;
        }
    }
}