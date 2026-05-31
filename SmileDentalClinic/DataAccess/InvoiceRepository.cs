using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SmileDentalClinic.Models;

namespace SmileDentalClinic.DataAccess
{
    /// <summary>
    /// Handles all database operations for Invoice entity
    /// </summary>
    public class InvoiceRepository
    {
        private readonly DatabaseHelper _db;

        public InvoiceRepository()
        {
            _db = DatabaseHelper.Instance;
        }

        /// <summary>
        /// Get all invoices
        /// </summary>
        public List<Invoice> GetAllInvoices()
        {
            string query = @"
                SELECT i.InvoiceID, i.InvoiceNumber, i.InvoiceDate, i.PaymentDate,
                       i.Amount, i.PaymentMethod, i.PaymentStatus, i.VisitID,
                       p.Name AS PatientName, d.Name AS DoctorName, v.VisitDate
                FROM INVOICE i
                JOIN VISIT v ON i.VisitID = v.VisitID
                JOIN PATIENT p ON v.PatientID = p.PatientID
                JOIN DOCTOR d ON v.DoctorID = d.DoctorID
                ORDER BY i.InvoiceDate DESC";

            var dt = _db.ExecuteQuery(query);
            return MapToInvoiceList(dt);
        }

        /// <summary>
        /// Get invoice by ID
        /// </summary>
        public Invoice GetInvoiceById(int invoiceId)
        {
            string query = @"
                SELECT i.InvoiceID, i.InvoiceNumber, i.InvoiceDate, i.PaymentDate,
                       i.Amount, i.PaymentMethod, i.PaymentStatus, i.VisitID,
                       p.Name AS PatientName, p.PatientID, p.Phone AS PatientPhone,
                       d.Name AS DoctorName, v.VisitDate, v.TotalCost
                FROM INVOICE i
                JOIN VISIT v ON i.VisitID = v.VisitID
                JOIN PATIENT p ON v.PatientID = p.PatientID
                JOIN DOCTOR d ON v.DoctorID = d.DoctorID
                WHERE i.InvoiceID = @InvoiceID";

            var parameter = new SqlParameter("@InvoiceID", invoiceId);
            var dt = _db.ExecuteQuery(query, new[] { parameter });

            if (dt.Rows.Count == 0) return null;
            return MapToInvoice(dt.Rows[0]);
        }

        /// <summary>
        /// Get invoice by visit ID
        /// </summary>
        public Invoice GetInvoiceByVisitId(int visitId)
        {
            string query = @"
                SELECT i.InvoiceID, i.InvoiceNumber, i.InvoiceDate, i.PaymentDate,
                       i.Amount, i.PaymentMethod, i.PaymentStatus, i.VisitID,
                       p.Name AS PatientName, d.Name AS DoctorName, v.VisitDate
                FROM INVOICE i
                JOIN VISIT v ON i.VisitID = v.VisitID
                JOIN PATIENT p ON v.PatientID = p.PatientID
                JOIN DOCTOR d ON v.DoctorID = d.DoctorID
                WHERE i.VisitID = @VisitID";

            var parameter = new SqlParameter("@VisitID", visitId);
            var dt = _db.ExecuteQuery(query, new[] { parameter });

            if (dt.Rows.Count == 0) return null;
            return MapToInvoice(dt.Rows[0]);
        }

        /// <summary>
        /// Add a new invoice
        /// </summary>
        public int AddInvoice(Invoice invoice)
        {
            string query = @"
                INSERT INTO INVOICE
                    (InvoiceNumber, InvoiceDate, PaymentDate, Amount, PaymentMethod, PaymentStatus, VisitID)
                VALUES
                    (@InvoiceNumber, @InvoiceDate, @PaymentDate, @Amount, @PaymentMethod, @PaymentStatus, @VisitID);
                SELECT SCOPE_IDENTITY();";

            var parameters = new[]
            {
                new SqlParameter("@InvoiceNumber", invoice.InvoiceNumber),
                new SqlParameter("@InvoiceDate", invoice.InvoiceDate.Date),
                new SqlParameter("@PaymentDate", (object)invoice.PaymentDate ?? DBNull.Value),
                new SqlParameter("@Amount", invoice.Amount),
                new SqlParameter("@PaymentMethod", invoice.PaymentMethod ?? "Cash"),
                new SqlParameter("@PaymentStatus", invoice.PaymentStatus ?? "Pending"),
                new SqlParameter("@VisitID", invoice.VisitID)
            };

            return Convert.ToInt32(_db.ExecuteScalar(query, parameters));
        }

        /// <summary>
        /// Mark invoice as paid
        /// </summary>
        public bool MarkAsPaid(int invoiceId, string paymentMethod, DateTime paymentDate)
        {
            string query = @"
                UPDATE INVOICE
                SET PaymentStatus = 'Paid',
                    PaymentMethod = @PaymentMethod,
                    PaymentDate = @PaymentDate
                WHERE InvoiceID = @InvoiceID";

            var parameters = new[]
            {
                new SqlParameter("@InvoiceID", invoiceId),
                new SqlParameter("@PaymentMethod", paymentMethod),
                new SqlParameter("@PaymentDate", paymentDate)
            };

            return _db.ExecuteNonQuery(query, parameters) > 0;
        }

        /// <summary>
        /// Generate new invoice number
        /// </summary>
        public string GenerateInvoiceNumber()
        {
            string yearMonth = DateTime.Now.ToString("yyyyMM");

            // Get the last invoice number
            string query = @"
        SELECT ISNULL(MAX(InvoiceNumber), '') 
        FROM INVOICE 
        WHERE InvoiceNumber LIKE @Pattern";

            var param = new SqlParameter("@Pattern", $"INV-{yearMonth}-%");
            var lastInvoice = _db.ExecuteScalar(query, new[] { param })?.ToString();

            // Generate new number
            if (string.IsNullOrEmpty(lastInvoice))
                return $"INV-{yearMonth}-0001";

            // Extract the numeric part after the last dash
            string[] parts = lastInvoice.Split('-');
            if (parts.Length >= 3 && int.TryParse(parts[2], out int lastNumber))
            {
                return $"INV-{yearMonth}-{lastNumber + 1:D4}";
            }

            return $"INV-{yearMonth}-0001";
        }

        /// <summary>
        /// Check if visit already has an invoice
        /// </summary>
        public bool VisitHasInvoice(int visitId)
        {
            string query = "SELECT COUNT(*) FROM INVOICE WHERE VisitID = @VisitID";
            var parameter = new SqlParameter("@VisitID", visitId);
            return Convert.ToInt32(_db.ExecuteScalar(query, new[] { parameter })) > 0;
        }

        /// <summary>
        /// Get today's revenue
        /// </summary>
        public decimal GetTodayRevenue()
        {
            string query = @"
                SELECT ISNULL(SUM(Amount), 0)
                FROM INVOICE
                WHERE PaymentStatus = 'Paid'
                  AND InvoiceDate = CAST(GETDATE() AS DATE)";

            return Convert.ToDecimal(_db.ExecuteScalar(query));
        }

        /// <summary>
        /// Get pending invoices count
        /// </summary>
        public int GetPendingInvoicesCount()
        {
            string query = "SELECT COUNT(*) FROM INVOICE WHERE PaymentStatus = 'Pending'";
            return Convert.ToInt32(_db.ExecuteScalar(query));
        }

        // Mapping methods
        private Invoice MapToInvoice(DataRow row)
        {
            return new Invoice
            {
                InvoiceID = Convert.ToInt32(row["InvoiceID"]),
                InvoiceNumber = row["InvoiceNumber"].ToString(),
                InvoiceDate = Convert.ToDateTime(row["InvoiceDate"]),
                PaymentDate = row["PaymentDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["PaymentDate"]) : null,
                Amount = Convert.ToDecimal(row["Amount"]),
                PaymentMethod = row["PaymentMethod"].ToString(),
                PaymentStatus = row["PaymentStatus"].ToString(),
                VisitID = Convert.ToInt32(row["VisitID"]),
                PatientName = row["PatientName"].ToString(),
                DoctorName = row["DoctorName"].ToString(),
                VisitDate = Convert.ToDateTime(row["VisitDate"])
            };
        }

        private List<Invoice> MapToInvoiceList(DataTable dt)
        {
            var invoices = new List<Invoice>();
            foreach (DataRow row in dt.Rows)
            {
                invoices.Add(MapToInvoice(row));
            }
            return invoices;
        }
    }
}