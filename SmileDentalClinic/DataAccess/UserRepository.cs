using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SmileDentalClinic.Models;

namespace SmileDentalClinic.DataAccess
{
    /// <summary>
    /// Handles all database operations for User entity
    /// </summary>
    public class UserRepository
    {
        private readonly DatabaseHelper _db;

        public UserRepository()
        {
            _db = DatabaseHelper.Instance;
        }

        /// <summary>
        /// Get user by username (for login)
        /// </summary>
        public User GetUserByUsername(string username)
        {
            string query = @"
                SELECT UserID, Username, PasswordHash, FullName, Role,
                       Email, Phone, IsActive, CreatedDate, LastLogin
                FROM [USER]
                WHERE Username = @Username AND IsActive = 1";

            var parameter = new SqlParameter("@Username", username);
            var dt = _db.ExecuteQuery(query, new[] { parameter });

            if (dt.Rows.Count == 0) return null;
            return MapToUser(dt.Rows[0]);
        }

        /// <summary>
        /// Get user by ID
        /// </summary>
        public User GetUserById(int userId)
        {
            string query = @"
                SELECT UserID, Username, PasswordHash, FullName, Role,
                       Email, Phone, IsActive, CreatedDate, LastLogin
                FROM [USER]
                WHERE UserID = @UserID";

            var parameter = new SqlParameter("@UserID", userId);
            var dt = _db.ExecuteQuery(query, new[] { parameter });

            if (dt.Rows.Count == 0) return null;
            return MapToUser(dt.Rows[0]);
        }

        /// <summary>
        /// Get all users
        /// </summary>
        public List<User> GetAllUsers()
        {
            string query = @"
                SELECT UserID, Username, PasswordHash, FullName, Role,
                       Email, Phone, IsActive, CreatedDate, LastLogin
                FROM [USER]
                ORDER BY FullName";

            var dt = _db.ExecuteQuery(query);
            return MapToUserList(dt);
        }

        /// <summary>
        /// Add a new user
        /// </summary>
        public int AddUser(User user)
        {
            string query = @"
                INSERT INTO [USER] (Username, PasswordHash, FullName, Role, Email, Phone, IsActive, CreatedDate)
                VALUES (@Username, @PasswordHash, @FullName, @Role, @Email, @Phone, @IsActive, GETDATE());
                SELECT SCOPE_IDENTITY();";

            var parameters = new[]
            {
                new SqlParameter("@Username", user.Username),
                new SqlParameter("@PasswordHash", user.PasswordHash),
                new SqlParameter("@FullName", user.FullName),
                new SqlParameter("@Role", user.Role),
                new SqlParameter("@Email", (object)user.Email ?? DBNull.Value),
                new SqlParameter("@Phone", (object)user.Phone ?? DBNull.Value),
                new SqlParameter("@IsActive", user.IsActive)
            };

            return Convert.ToInt32(_db.ExecuteScalar(query, parameters));
        }

        /// <summary>
        /// Update user information
        /// </summary>
        public bool UpdateUser(User user)
        {
            string query = @"
                UPDATE [USER]
                SET FullName = @FullName,
                    Role = @Role,
                    Email = @Email,
                    Phone = @Phone,
                    IsActive = @IsActive
                WHERE UserID = @UserID";

            var parameters = new[]
            {
                new SqlParameter("@UserID", user.UserID),
                new SqlParameter("@FullName", user.FullName),
                new SqlParameter("@Role", user.Role),
                new SqlParameter("@Email", (object)user.Email ?? DBNull.Value),
                new SqlParameter("@Phone", (object)user.Phone ?? DBNull.Value),
                new SqlParameter("@IsActive", user.IsActive)
            };

            return _db.ExecuteNonQuery(query, parameters) > 0;
        }

        /// <summary>
        /// Update user password
        /// </summary>
        public bool UpdatePassword(int userId, string passwordHash)
        {
            string query = "UPDATE [USER] SET PasswordHash = @PasswordHash WHERE UserID = @UserID";

            var parameters = new[]
            {
                new SqlParameter("@UserID", userId),
                new SqlParameter("@PasswordHash", passwordHash)
            };

            return _db.ExecuteNonQuery(query, parameters) > 0;
        }

        /// <summary>
        /// Update last login time
        /// </summary>
        public bool UpdateLastLogin(int userId)
        {
            string query = "UPDATE [USER] SET LastLogin = GETDATE() WHERE UserID = @UserID";
            var parameter = new SqlParameter("@UserID", userId);
            return _db.ExecuteNonQuery(query, new[] { parameter }) > 0;
        }

        /// <summary>
        /// Delete user (soft delete)
        /// </summary>
        public bool DeleteUser(int userId)
        {
            string query = "UPDATE [USER] SET IsActive = 0 WHERE UserID = @UserID";
            var parameter = new SqlParameter("@UserID", userId);
            return _db.ExecuteNonQuery(query, new[] { parameter }) > 0;
        }

        /// <summary>
        /// Check if username exists
        /// </summary>
        public bool UsernameExists(string username, int? excludeUserId = null)
        {
            string query = excludeUserId.HasValue
                ? "SELECT COUNT(*) FROM [USER] WHERE Username = @Username AND UserID != @UserID"
                : "SELECT COUNT(*) FROM [USER] WHERE Username = @Username";

            var parameters = new List<SqlParameter> { new SqlParameter("@Username", username) };
            if (excludeUserId.HasValue)
                parameters.Add(new SqlParameter("@UserID", excludeUserId.Value));

            return Convert.ToInt32(_db.ExecuteScalar(query, parameters.ToArray())) > 0;
        }

        /// <summary>
        /// Validate user login
        /// </summary>
        public User ValidateLogin(string username, string passwordHash)
        {
            var user = GetUserByUsername(username);
            if (user == null) return null;

            return user.PasswordHash == passwordHash ? user : null;
        }

        // Mapping methods
        private User MapToUser(DataRow row)
        {
            return new User
            {
                UserID = Convert.ToInt32(row["UserID"]),
                Username = row["Username"].ToString(),
                PasswordHash = row["PasswordHash"].ToString(),
                FullName = row["FullName"].ToString(),
                Role = row["Role"].ToString(),
                Email = row["Email"] != DBNull.Value ? row["Email"].ToString() : null,
                Phone = row["Phone"] != DBNull.Value ? row["Phone"].ToString() : null,
                IsActive = Convert.ToBoolean(row["IsActive"]),
                CreatedDate = Convert.ToDateTime(row["CreatedDate"]),
                LastLogin = row["LastLogin"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["LastLogin"]) : null
            };
        }

        private List<User> MapToUserList(DataTable dt)
        {
            var users = new List<User>();
            foreach (DataRow row in dt.Rows)
            {
                users.Add(MapToUser(row));
            }
            return users;
        }
    }
}