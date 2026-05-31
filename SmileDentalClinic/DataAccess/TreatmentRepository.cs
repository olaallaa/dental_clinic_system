using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SmileDentalClinic.Models;

namespace SmileDentalClinic.DataAccess
{
    /// <summary>
    /// Handles database operations for Treatment and VisitTreatment entities
    /// </summary>
    public class TreatmentRepository
    {
        private readonly DatabaseHelper _db;

        public TreatmentRepository()
        {
            _db = DatabaseHelper.Instance;
        }

        // ==================== TREATMENT TYPE OPERATIONS ====================

        /// <summary>
        /// Get all active treatment types
        /// </summary>
        public List<Treatment> GetAllTreatments()
        {
            string query = @"
                SELECT TreatmentID, TreatmentCode, TreatmentName, DefaultCost, IsActive
                FROM TREATMENT_TYPE
                WHERE IsActive = 1
                ORDER BY TreatmentName";

            var dt = _db.ExecuteQuery(query);
            return MapToTreatmentList(dt);
        }

        /// <summary>
        /// Get treatment by ID
        /// </summary>
        public Treatment GetTreatmentById(int treatmentId)
        {
            string query = @"
                SELECT TreatmentID, TreatmentCode, TreatmentName, DefaultCost, IsActive
                FROM TREATMENT_TYPE
                WHERE TreatmentID = @TreatmentID";

            var parameter = new SqlParameter("@TreatmentID", treatmentId);
            var dt = _db.ExecuteQuery(query, new[] { parameter });

            if (dt.Rows.Count == 0) return null;
            return MapToTreatment(dt.Rows[0]);
        }

        /// <summary>
        /// Add a new treatment type
        /// </summary>
        public int AddTreatment(Treatment treatment)
        {
            string query = @"
                INSERT INTO TREATMENT_TYPE (TreatmentCode, TreatmentName, DefaultCost, IsActive)
                VALUES (@TreatmentCode, @TreatmentName, @DefaultCost, 1);
                SELECT SCOPE_IDENTITY();";

            var parameters = new[]
            {
                new SqlParameter("@TreatmentCode", treatment.TreatmentCode),
                new SqlParameter("@TreatmentName", treatment.TreatmentName),
                new SqlParameter("@DefaultCost", treatment.DefaultCost)
            };

            return Convert.ToInt32(_db.ExecuteScalar(query, parameters));
        }

        /// <summary>
        /// Update treatment type
        /// </summary>
        public bool UpdateTreatment(Treatment treatment)
        {
            string query = @"
                UPDATE TREATMENT_TYPE
                SET TreatmentName = @TreatmentName,
                    DefaultCost = @DefaultCost
                WHERE TreatmentID = @TreatmentID";

            var parameters = new[]
            {
                new SqlParameter("@TreatmentID", treatment.TreatmentID),
                new SqlParameter("@TreatmentName", treatment.TreatmentName),
                new SqlParameter("@DefaultCost", treatment.DefaultCost)
            };

            return _db.ExecuteNonQuery(query, parameters) > 0;
        }

        /// <summary>
        /// Delete treatment (soft delete)
        /// </summary>
        public bool DeleteTreatment(int treatmentId)
        {
            string query = "UPDATE TREATMENT_TYPE SET IsActive = 0 WHERE TreatmentID = @TreatmentID";
            var parameter = new SqlParameter("@TreatmentID", treatmentId);
            return _db.ExecuteNonQuery(query, new[] { parameter }) > 0;
        }

        /// <summary>
        /// Generate new treatment code
        /// </summary>
        public string GenerateTreatmentCode()
        {
            string query = @"
                SELECT 'T' + RIGHT('000' + CAST(ISNULL(MAX(CAST(SUBSTRING(TreatmentCode, 2, 10) AS INT)), 0) + 1 AS VARCHAR), 3)
                FROM TREATMENT_TYPE";
            return _db.ExecuteScalar(query)?.ToString() ?? "T001";
        }

        // ==================== VISIT TREATMENT OPERATIONS ====================

        /// <summary>
        /// Get treatments for a specific visit
        /// </summary>
        public List<VisitTreatment> GetTreatmentsByVisit(int visitId)
        {
            string query = @"
                SELECT vt.VisitTreatmentID, vt.VisitID, vt.TreatmentID, vt.Quantity, vt.Cost, vt.Notes,
                       tt.TreatmentCode, tt.TreatmentName
                FROM VISIT_TREATMENT vt
                JOIN TREATMENT_TYPE tt ON vt.TreatmentID = tt.TreatmentID
                WHERE vt.VisitID = @VisitID
                ORDER BY tt.TreatmentName";

            var parameter = new SqlParameter("@VisitID", visitId);
            var dt = _db.ExecuteQuery(query, new[] { parameter });
            return MapToVisitTreatmentList(dt);
        }

        /// <summary>
        /// Add treatment to visit
        /// </summary>
        public int AddVisitTreatment(VisitTreatment visitTreatment)
        {
            string query = @"
                INSERT INTO VISIT_TREATMENT (VisitID, TreatmentID, Quantity, Cost, Notes)
                VALUES (@VisitID, @TreatmentID, @Quantity, @Cost, @Notes);
                SELECT SCOPE_IDENTITY();";

            var parameters = new[]
            {
                new SqlParameter("@VisitID", visitTreatment.VisitID),
                new SqlParameter("@TreatmentID", visitTreatment.TreatmentID),
                new SqlParameter("@Quantity", visitTreatment.Quantity),
                new SqlParameter("@Cost", visitTreatment.Cost),
                new SqlParameter("@Notes", (object)visitTreatment.Notes ?? DBNull.Value)
            };

            return Convert.ToInt32(_db.ExecuteScalar(query, parameters));
        }

        /// <summary>
        /// Delete a treatment from visit
        /// </summary>
        public bool DeleteVisitTreatment(int visitTreatmentId)
        {
            string query = "DELETE FROM VISIT_TREATMENT WHERE VisitTreatmentID = @VisitTreatmentID";
            var parameter = new SqlParameter("@VisitTreatmentID", visitTreatmentId);
            return _db.ExecuteNonQuery(query, new[] { parameter }) > 0;
        }

        /// <summary>
        /// Calculate total cost for a visit
        /// </summary>
        public decimal CalculateVisitTotal(int visitId)
        {
            string query = "SELECT ISNULL(SUM(Cost * Quantity), 0) FROM VISIT_TREATMENT WHERE VisitID = @VisitID";
            var parameter = new SqlParameter("@VisitID", visitId);
            return Convert.ToDecimal(_db.ExecuteScalar(query, new[] { parameter }));
        }

        // Mapping methods
        private Treatment MapToTreatment(DataRow row)
        {
            return new Treatment
            {
                TreatmentID = Convert.ToInt32(row["TreatmentID"]),
                TreatmentCode = row["TreatmentCode"].ToString(),
                TreatmentName = row["TreatmentName"].ToString(),
                DefaultCost = Convert.ToDecimal(row["DefaultCost"]),
                IsActive = Convert.ToBoolean(row["IsActive"])
            };
        }

        private List<Treatment> MapToTreatmentList(DataTable dt)
        {
            var treatments = new List<Treatment>();
            foreach (DataRow row in dt.Rows)
            {
                treatments.Add(MapToTreatment(row));
            }
            return treatments;
        }

        private VisitTreatment MapToVisitTreatment(DataRow row)
        {
            return new VisitTreatment
            {
                VisitTreatmentID = Convert.ToInt32(row["VisitTreatmentID"]),
                VisitID = Convert.ToInt32(row["VisitID"]),
                TreatmentID = Convert.ToInt32(row["TreatmentID"]),
                Quantity = Convert.ToInt32(row["Quantity"]),
                Cost = Convert.ToDecimal(row["Cost"]),
                Notes = row["Notes"] != DBNull.Value ? row["Notes"].ToString() : null,
                TreatmentCode = row["TreatmentCode"].ToString(),
                TreatmentName = row["TreatmentName"].ToString()
            };
        }

        private List<VisitTreatment> MapToVisitTreatmentList(DataTable dt)
        {
            var treatments = new List<VisitTreatment>();
            foreach (DataRow row in dt.Rows)
            {
                treatments.Add(MapToVisitTreatment(row));
            }
            return treatments;
        }
    }
}