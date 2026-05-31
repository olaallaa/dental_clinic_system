using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SmileDentalClinic.Models;

namespace SmileDentalClinic.DataAccess
{
    /// <summary>
    /// Handles all database operations for Visit entity
    /// </summary>
    public class VisitRepository
    {
        private readonly DatabaseHelper _db;

        public VisitRepository()
        {
            _db = DatabaseHelper.Instance;
        }

        /// <summary>
        /// Get all visits
        /// </summary>
        public List<Visit> GetAllVisits()
        {
            string query = @"
                SELECT v.VisitID, v.VisitDate, v.Diagnosis, v.TreatmentNotes, v.DoctorNotes,
                       v.TotalCost, v.PaymentStatus, v.PatientID, v.DoctorID, v.AppointmentID,
                       p.Name AS PatientName, d.Name AS DoctorName
                FROM VISIT v
                JOIN PATIENT p ON v.PatientID = p.PatientID
                JOIN DOCTOR d ON v.DoctorID = d.DoctorID
                ORDER BY v.VisitDate DESC";

            var dt = _db.ExecuteQuery(query);
            return MapToVisitList(dt);
        }

        /// <summary>
        /// Get visits by patient
        /// </summary>
        public List<Visit> GetVisitsByPatient(int patientId)
        {
            string query = @"
                SELECT v.VisitID, v.VisitDate, v.Diagnosis, v.TreatmentNotes, v.DoctorNotes,
                       v.TotalCost, v.PaymentStatus, v.PatientID, v.DoctorID, v.AppointmentID,
                       p.Name AS PatientName, d.Name AS DoctorName
                FROM VISIT v
                JOIN PATIENT p ON v.PatientID = p.PatientID
                JOIN DOCTOR d ON v.DoctorID = d.DoctorID
                WHERE v.PatientID = @PatientID
                ORDER BY v.VisitDate DESC";

            var parameter = new SqlParameter("@PatientID", patientId);
            var dt = _db.ExecuteQuery(query, new[] { parameter });
            return MapToVisitList(dt);
        }

        /// <summary>
        /// Get visit by ID
        /// </summary>
        public Visit GetVisitById(int visitId)
        {
            string query = @"
                SELECT v.VisitID, v.VisitDate, v.Diagnosis, v.TreatmentNotes, v.DoctorNotes,
                       v.TotalCost, v.PaymentStatus, v.PatientID, v.DoctorID, v.AppointmentID,
                       p.Name AS PatientName, d.Name AS DoctorName
                FROM VISIT v
                JOIN PATIENT p ON v.PatientID = p.PatientID
                JOIN DOCTOR d ON v.DoctorID = d.DoctorID
                WHERE v.VisitID = @VisitID";

            var parameter = new SqlParameter("@VisitID", visitId);
            var dt = _db.ExecuteQuery(query, new[] { parameter });

            if (dt.Rows.Count == 0) return null;
            return MapToVisit(dt.Rows[0]);
        }

        /// <summary>
        /// Add a new visit
        /// </summary>
        public int AddVisit(Visit visit)
        {
            string query = @"
                INSERT INTO VISIT
                    (VisitDate, Diagnosis, TreatmentNotes, DoctorNotes, TotalCost, PaymentStatus,
                     PatientID, DoctorID, AppointmentID)
                VALUES
                    (@VisitDate, @Diagnosis, @TreatmentNotes, @DoctorNotes, @TotalCost, @PaymentStatus,
                     @PatientID, @DoctorID, @AppointmentID);
                SELECT SCOPE_IDENTITY();";

            var parameters = new[]
            {
                new SqlParameter("@VisitDate", visit.VisitDate.Date),
                new SqlParameter("@Diagnosis", (object)visit.Diagnosis ?? DBNull.Value),
                new SqlParameter("@TreatmentNotes", (object)visit.TreatmentNotes ?? DBNull.Value),
                new SqlParameter("@DoctorNotes", (object)visit.DoctorNotes ?? DBNull.Value),
                new SqlParameter("@TotalCost", visit.TotalCost),
                new SqlParameter("@PaymentStatus", visit.PaymentStatus ?? "Pending"),
                new SqlParameter("@PatientID", visit.PatientID),
                new SqlParameter("@DoctorID", visit.DoctorID),
                new SqlParameter("@AppointmentID", (object)visit.AppointmentID ?? DBNull.Value)
            };

            return Convert.ToInt32(_db.ExecuteScalar(query, parameters));
        }

        /// <summary>
        /// Update visit payment status
        /// </summary>
        public bool UpdatePaymentStatus(int visitId, string paymentStatus)
        {
            string query = "UPDATE VISIT SET PaymentStatus = @PaymentStatus WHERE VisitID = @VisitID";

            var parameters = new[]
            {
                new SqlParameter("@VisitID", visitId),
                new SqlParameter("@PaymentStatus", paymentStatus)
            };

            return _db.ExecuteNonQuery(query, parameters) > 0;
        }

        /// <summary>
        /// Update visit total cost
        /// </summary>
        public bool UpdateTotalCost(int visitId, decimal totalCost)
        {
            string query = "UPDATE VISIT SET TotalCost = @TotalCost WHERE VisitID = @VisitID";

            var parameters = new[]
            {
                new SqlParameter("@VisitID", visitId),
                new SqlParameter("@TotalCost", totalCost)
            };

            return _db.ExecuteNonQuery(query, parameters) > 0;
        }

        /// <summary>
        /// Get today's visit count
        /// </summary>
        public int GetTodayVisitsCount()
        {
            string query = "SELECT COUNT(*) FROM VISIT WHERE VisitDate = CAST(GETDATE() AS DATE)";
            return Convert.ToInt32(_db.ExecuteScalar(query));
        }

        // Mapping methods
        private Visit MapToVisit(DataRow row)
        {
            return new Visit
            {
                VisitID = Convert.ToInt32(row["VisitID"]),
                VisitDate = Convert.ToDateTime(row["VisitDate"]),
                Diagnosis = row["Diagnosis"] != DBNull.Value ? row["Diagnosis"].ToString() : null,
                TreatmentNotes = row["TreatmentNotes"] != DBNull.Value ? row["TreatmentNotes"].ToString() : null,
                DoctorNotes = row["DoctorNotes"] != DBNull.Value ? row["DoctorNotes"].ToString() : null,
                TotalCost = Convert.ToDecimal(row["TotalCost"]),
                PaymentStatus = row["PaymentStatus"].ToString(),
                PatientID = Convert.ToInt32(row["PatientID"]),
                DoctorID = Convert.ToInt32(row["DoctorID"]),
                AppointmentID = row["AppointmentID"] != DBNull.Value ? (int?)Convert.ToInt32(row["AppointmentID"]) : null,
                PatientName = row["PatientName"].ToString(),
                DoctorName = row["DoctorName"].ToString()
            };
        }

        private List<Visit> MapToVisitList(DataTable dt)
        {
            var visits = new List<Visit>();
            foreach (DataRow row in dt.Rows)
            {
                visits.Add(MapToVisit(row));
            }
            return visits;
        }
    }
}