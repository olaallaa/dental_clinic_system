using System;

namespace SmileDentalClinic.Models
{
    /// <summary>
    /// Represents a system user (Admin, Doctor, Receptionist)
    /// </summary>
    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? LastLogin { get; set; }

        public override string ToString()
        {
            return $"{FullName} ({Role})";
        }

        public string GetRoleDisplay()
        {
            return Role switch
            {
                "Admin" => "👑 Administrator",
                "Doctor" => "🩺 Doctor",
                "Receptionist" => "📋 Receptionist",
                _ => Role
            };
        }
    }
}