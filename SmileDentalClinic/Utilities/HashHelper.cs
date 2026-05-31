using System;

namespace SmileDentalClinic.Utilities
{
    /// <summary>
    /// TEMPORARY: Plain text password helper (NO HASHING)
    /// </summary>
    public static class HashHelper
    {
        public static string HashPassword(string password)
        {
            // Return password as-is (no hashing)
            return password;
        }

        public static bool VerifyPassword(string password, string storedHash)
        {
            // Direct comparison (no hashing)
            return password == storedHash;
        }
    }
}