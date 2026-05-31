using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SmileDentalClinic.Models;

namespace SmileDentalClinic.DataAccess
{
    /// <summary>
    /// Handles all database operations for Patient entity
    /// </summary>
    public class PatientRepository
    {
        private readonly DatabaseHelper _db;

        public PatientRepository()
        {
            _db = DatabaseHelper.Instance;
        }

        /// <summary>
        /// Get all active patients
        /// </summary>
        public List<Patient> GetAllPatients()
        {
            string query = @"
                SELECT PatientID, PatientNumber, Name, Phone, DateOfBirth,
                       Address, Gender, RegistrationDate, IsActive
                FROM PATIENT
                WHERE IsActive = 1
                ORDER BY Name";

            var dt = _db.ExecuteQuery(query);
            return MapToPatientList(dt);
        }

        /// <summary>
        /// Search patients by name, phone, or patient number
        /// </summary>
        public List<Patient> SearchPatients(string searchTerm)
        {
            string query = @"
                SELECT PatientID, PatientNumber, Name, Phone, DateOfBirth,
                       Address, Gender, RegistrationDate, IsActive
                FROM PATIENT
                WHERE IsActive = 1
                  AND (Name LIKE @SearchTerm OR Phone LIKE @SearchTerm OR PatientNumber LIKE @SearchTerm)
                ORDER BY Name";

            var parameter = new SqlParameter("@SearchTerm", $"%{searchTerm}%");
            var dt = _db.ExecuteQuery(query, new[] { parameter });
            return MapToPatientList(dt);
        }

        /// <summary>
        /// Get patient by ID
        /// </summary>
        public Patient GetPatientById(int patientId)
        {
            string query = @"
                SELECT PatientID, PatientNumber, Name, Phone, DateOfBirth,
                       Address, Gender, RegistrationDate, IsActive
                FROM PATIENT
                WHERE PatientID = @PatientID";

            var parameter = new SqlParameter("@PatientID", patientId);
            var dt = _db.ExecuteQuery(query, new[] { parameter });

            if (dt.Rows.Count == 0) return null;
            return MapToPatient(dt.Rows[0]);
        }

        /// <summary>
        /// Add a new patient
        /// </summary>
        public int AddPatient(Patient patient)
        {
            string query = @"
                INSERT INTO PATIENT
                    (PatientNumber, Name, Phone, DateOfBirth, Address, Gender, RegistrationDate, IsActive)
                VALUES
                    (@PatientNumber, @Name, @Phone, @DateOfBirth, @Address, @Gender, GETDATE(), 1);
                SELECT SCOPE_IDENTITY();";

            var parameters = new[]
            {
                new SqlParameter("@PatientNumber", patient.PatientNumber),
                new SqlParameter("@Name", patient.Name),
                new SqlParameter("@Phone", patient.Phone),
                new SqlParameter("@DateOfBirth", (object)patient.DateOfBirth ?? DBNull.Value),
                new SqlParameter("@Address", (object)patient.Address ?? DBNull.Value),
                new SqlParameter("@Gender", (object)patient.Gender ?? DBNull.Value)
            };

            return Convert.ToInt32(_db.ExecuteScalar(query, parameters));
        }

        /// <summary>
        /// Update patient information
        /// </summary>
        public bool UpdatePatient(Patient patient)
        {
            string query = @"
                UPDATE PATIENT
                SET Name = @Name,
                    Phone = @Phone,
                    DateOfBirth = @DateOfBirth,
                    Address = @Address,
                    Gender = @Gender
                WHERE PatientID = @PatientID";

            var parameters = new[]
            {
                new SqlParameter("@PatientID", patient.PatientID),
                new SqlParameter("@Name", patient.Name),
                new SqlParameter("@Phone", patient.Phone),
                new SqlParameter("@DateOfBirth", (object)patient.DateOfBirth ?? DBNull.Value),
                new SqlParameter("@Address", (object)patient.Address ?? DBNull.Value),
                new SqlParameter("@Gender", (object)patient.Gender ?? DBNull.Value)
            };

            return _db.ExecuteNonQuery(query, parameters) > 0;
        }

        /// <summary>
        /// Delete patient (soft delete)
        /// </summary>
        public bool DeletePatient(int patientId)
        {
            string query = "UPDATE PATIENT SET IsActive = 0 WHERE PatientID = @PatientID";
            var parameter = new SqlParameter("@PatientID", patientId);
            return _db.ExecuteNonQuery(query, new[] { parameter }) > 0;
        }

        /// <summary>
        /// Generate new patient number
        /// </summary>
        public string GeneratePatientNumber()
        {
            string query = @"
                SELECT 'P' + RIGHT('00000' + CAST(ISNULL(MAX(CAST(SUBSTRING(PatientNumber, 2, 10) AS INT)), 0) + 1 AS VARCHAR), 5)
                FROM PATIENT";
            return _db.ExecuteScalar(query)?.ToString() ?? "P00001";
        }

        /// <summary>
        /// Check if phone number exists
        /// </summary>
        public bool PhoneExists(string phone, int? excludePatientId = null)
        {
            string query = excludePatientId.HasValue
                ? "SELECT COUNT(*) FROM PATIENT WHERE Phone = @Phone AND PatientID != @PatientID AND IsActive = 1"
                : "SELECT COUNT(*) FROM PATIENT WHERE Phone = @Phone AND IsActive = 1";

            var parameters = new List<SqlParameter> { new SqlParameter("@Phone", phone) };
            if (excludePatientId.HasValue)
                parameters.Add(new SqlParameter("@PatientID", excludePatientId.Value));

            return Convert.ToInt32(_db.ExecuteScalar(query, parameters.ToArray())) > 0;
        }

        /// <summary>
        /// Get total patient count
        /// </summary>
        public int GetTotalPatientCount()
        {
            string query = "SELECT COUNT(*) FROM PATIENT WHERE IsActive = 1";
            return Convert.ToInt32(_db.ExecuteScalar(query));
        }

        // Mapping methods
        private Patient MapToPatient(DataRow row)
        {
            return new Patient
            {
                PatientID = Convert.ToInt32(row["PatientID"]),
                PatientNumber = row["PatientNumber"].ToString(),
                Name = row["Name"].ToString(),
                Phone = row["Phone"].ToString(),
                DateOfBirth = row["DateOfBirth"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["DateOfBirth"]) : null,
                Address = row["Address"] != DBNull.Value ? row["Address"].ToString() : null,
                Gender = row["Gender"] != DBNull.Value ? row["Gender"].ToString() : null,
                RegistrationDate = Convert.ToDateTime(row["RegistrationDate"]),
                IsActive = Convert.ToBoolean(row["IsActive"])
            };
        }

        private List<Patient> MapToPatientList(DataTable dt)
        {
            var patients = new List<Patient>();
            foreach (DataRow row in dt.Rows)
            {
                patients.Add(MapToPatient(row));
            }
            return patients;
        }
    }
}