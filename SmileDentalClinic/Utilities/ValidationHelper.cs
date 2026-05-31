using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SmileDentalClinic.Utilities
{
    /// <summary>
    /// Provides common validation methods for forms
    /// </summary>
    public static class ValidationHelper
    {
        /// <summary>
        /// Validates Egyptian phone number format (01xxxxxxxxx)
        /// </summary>
        public static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return false;
            phone = phone.Replace(" ", "").Replace("-", "");
            return Regex.IsMatch(phone, @"^01[0-9]{9}$");
        }

        /// <summary>
        /// Validates email format
        /// </summary>
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return true;
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        /// <summary>
        /// Validates date of birth (not in future, not too old)
        /// </summary>
        public static bool IsValidDateOfBirth(DateTime? dob)
        {
            if (!dob.HasValue) return true;
            return dob.Value <= DateTime.Today && dob.Value > DateTime.Today.AddYears(-120);
        }

        /// <summary>
        /// Validates that a required field is not empty
        /// </summary>
        public static bool ValidateRequired(Control control, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(control.Text))
            {
                MessageBox.Show($"{fieldName} is required.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                control.Focus();
                return false;
            }
            return true;
        }

        /// <summary>
        /// Validates phone number in a TextBox
        /// </summary>
        public static bool ValidatePhone(TextBox txtPhone)
        {
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Phone number is required.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return false;
            }

            if (!IsValidPhone(txtPhone.Text))
            {
                MessageBox.Show("Please enter a valid phone number (01xxxxxxxxx).",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return false;
            }
            return true;
        }

        /// <summary>
        /// Validates email in a TextBox (optional field)
        /// </summary>
        public static bool ValidateEmail(TextBox txtEmail)
        {
            if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Please enter a valid email address.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }
            return true;
        }

        /// <summary>
        /// Validates that a ComboBox has a selected item
        /// </summary>
        public static bool ValidateCombo(ComboBox cmb, string fieldName)
        {
            if (cmb.SelectedIndex == -1)
            {
                MessageBox.Show($"Please select{fieldName}.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmb.Focus();
                return false;
            }
            return true;
        }

        /// <summary>
        /// Validates that a NumericUpDown has a value > 0
        /// </summary>
        public static bool ValidateNumeric(NumericUpDown nud, string fieldName)
        {
            if (nud.Value <= 0)
            {
                MessageBox.Show($"{fieldName} must be greater than zero.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nud.Focus();
                return false;
            }
            return true;
        }

        /// <summary>
        /// Validates that a decimal amount is valid
        /// </summary>
        public static bool ValidateAmount(decimal amount, string fieldName = "Amount")
        {
            if (amount <= 0)
            {
                MessageBox.Show($"{fieldName} must be greater than zero.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
    }
}