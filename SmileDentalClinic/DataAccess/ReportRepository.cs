using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace SmileDentalClinic.DataAccess
{
    /// <summary>
    /// Handles reporting and dashboard queries
    /// </summary>
    public class ReportRepository
    {
        private readonly DatabaseHelper _db;

        public ReportRepository()
        {
            _db = DatabaseHelper.Instance;
        }

        /// <summary>
        /// Get dashboard statistics
        /// </summary>
        public DashboardStats GetDashboardStats()
        {
            var stats = new DashboardStats();

            string query = @"
                SELECT
                    (SELECT COUNT(*) FROM PATIENT WHERE IsActive = 1) AS TotalPatients,
                    (SELECT COUNT(*) FROM DOCTOR WHERE IsActive = 1) AS TotalDoctors,
                    (SELECT COUNT(*) FROM APPOINTMENT WHERE AppointmentDate = CAST(GETDATE() AS DATE) AND Status IN ('Scheduled', 'Confirmed', 'InProgress')) AS TodayAppointments,
                    (SELECT COUNT(*) FROM VISIT WHERE VisitDate = CAST(GETDATE() AS DATE)) AS TodayVisits,
                    (SELECT ISNULL(SUM(Amount), 0) FROM INVOICE WHERE PaymentStatus = 'Paid' AND InvoiceDate = CAST(GETDATE() AS DATE)) AS TodayRevenue,
                    (SELECT COUNT(*) FROM INVOICE WHERE PaymentStatus = 'Pending') AS PendingInvoices";

            var dt = _db.ExecuteQuery(query);

            if (dt.Rows.Count > 0)
            {
                var row = dt.Rows[0];
                stats.TotalPatients = Convert.ToInt32(row["TotalPatients"]);
                stats.TotalDoctors = Convert.ToInt32(row["TotalDoctors"]);
                stats.TodayAppointments = Convert.ToInt32(row["TodayAppointments"]);
                stats.TodayVisits = Convert.ToInt32(row["TodayVisits"]);
                stats.TodayRevenue = Convert.ToDecimal(row["TodayRevenue"]);
                stats.PendingInvoices = Convert.ToInt32(row["PendingInvoices"]);
            }

            return stats;
        }

        /// <summary>
        /// Get revenue by date range
        /// </summary>
        public List<RevenueByDate> GetRevenueByDate(DateTime startDate, DateTime endDate)
        {
            string query = @"
                SELECT InvoiceDate,
                       COUNT(*) AS InvoiceCount,
                       ISNULL(SUM(Amount), 0) AS TotalRevenue
                FROM INVOICE
                WHERE InvoiceDate BETWEEN @StartDate AND @EndDate
                  AND PaymentStatus = 'Paid'
                GROUP BY InvoiceDate
                ORDER BY InvoiceDate";

            var parameters = new[]
            {
                new SqlParameter("@StartDate", startDate.Date),
                new SqlParameter("@EndDate", endDate.Date)
            };

            var dt = _db.ExecuteQuery(query, parameters);
            var result = new List<RevenueByDate>();

            foreach (DataRow row in dt.Rows)
            {
                result.Add(new RevenueByDate
                {
                    Date = Convert.ToDateTime(row["InvoiceDate"]),
                    InvoiceCount = Convert.ToInt32(row["InvoiceCount"]),
                    TotalRevenue = Convert.ToDecimal(row["TotalRevenue"])
                });
            }

            return result;
        }

        /// <summary>
        /// Get top patients by visits
        /// </summary>
        public List<PatientStats> GetTopPatients(int top = 10)
        {
            string query = $@"
                SELECT TOP {top}
                       p.PatientID, p.Name AS PatientName, p.Phone,
                       COUNT(v.VisitID) AS VisitCount,
                       ISNULL(SUM(v.TotalCost), 0) AS TotalSpent
                FROM PATIENT p
                LEFT JOIN VISIT v ON p.PatientID = v.PatientID
                WHERE p.IsActive = 1
                GROUP BY p.PatientID, p.Name, p.Phone
                ORDER BY VisitCount DESC, TotalSpent DESC";

            var dt = _db.ExecuteQuery(query);
            var result = new List<PatientStats>();

            foreach (DataRow row in dt.Rows)
            {
                result.Add(new PatientStats
                {
                    PatientID = Convert.ToInt32(row["PatientID"]),
                    PatientName = row["PatientName"].ToString(),
                    Phone = row["Phone"].ToString(),
                    VisitCount = Convert.ToInt32(row["VisitCount"]),
                    TotalSpent = Convert.ToDecimal(row["TotalSpent"])
                });
            }

            return result;
        }
    }

    // Report model classes
    public class DashboardStats
    {
        public int TotalPatients { get; set; }
        public int TotalDoctors { get; set; }
        public int TodayAppointments { get; set; }
        public int TodayVisits { get; set; }
        public decimal TodayRevenue { get; set; }
        public int PendingInvoices { get; set; }
    }

    public class RevenueByDate
    {
        public DateTime Date { get; set; }
        public int InvoiceCount { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class PatientStats
    {
        public int PatientID { get; set; }
        public string PatientName { get; set; }
        public string Phone { get; set; }
        public int VisitCount { get; set; }
        public decimal TotalSpent { get; set; }
    }
}