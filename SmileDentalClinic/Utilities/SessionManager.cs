using SmileDentalClinic.Models;
using SmileDentalClinic.Models;
using System;

namespace SmileDentalClinic.Utilities
{
    /// <summary>
    /// Manages the currently logged-in user session
    /// </summary>
    public static class SessionManager
    {
        private static User _currentUser;

        public static User CurrentUser => _currentUser;
        public static int CurrentUserId => _currentUser?.UserID ?? 0;
        public static string CurrentUserName => _currentUser?.FullName ?? "Guest";
        public static string CurrentUserRole => _currentUser?.Role ?? "None";
        public static bool IsLoggedIn => _currentUser != null;
        public static bool IsAdmin => _currentUser?.Role == "Admin";
        public static bool IsDoctor => _currentUser?.Role == "Doctor";
        public static bool IsReceptionist => _currentUser?.Role == "Receptionist";

        /// <summary>
        /// Logs in a user and stores their information
        /// </summary>
        public static void Login(User user)
        {
            _currentUser = user;
            _currentUser.LastLogin = DateTime.Now;
        }

        /// <summary>
        /// Logs out the current user
        /// </summary>
        public static void Logout()
        {
            _currentUser = null;
        }

        /// <summary>
        /// Checks if current user has the required role
        /// </summary>
        public static bool HasPermission(string requiredRole)
        {
            if (!IsLoggedIn) return false;
            if (requiredRole == "Any") return true;
            return _currentUser.Role == requiredRole || _currentUser.Role == "Admin";
        }

        /// <summary>
        /// Gets a greeting message for the current user
        /// </summary>
        public static string GetGreeting()
        {
            var hour = DateTime.Now.Hour;
            var greeting = hour < 12 ? "Good Morning" : hour < 18 ? "Good Afternoon" : "Good Evening";
            return $"{greeting},{CurrentUserName}!";
        }
    }
}