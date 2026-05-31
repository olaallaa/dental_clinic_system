using System;
using System.Windows.Forms;
using SmileDentalClinic.DataAccess;
using SmileDentalClinic.Models;
using SmileDentalClinic.Utilities;

namespace SmileDentalClinic.Forms
{
    public partial class LoginForm : Form
    {
        private readonly UserRepository _userRepository;
        private int _loginAttempts = 0;
        private const int MaxLoginAttempts = 3;

        public LoginForm()
        {
            InitializeComponent();
            _userRepository = new UserRepository();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            lblClinicName.Text = "Smile Dental Clinic";
            lblDateTime.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy - HH:mm");
            txtUsername.Focus();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Please enter username.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter password.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            // Check login attempts
            if (_loginAttempts >= MaxLoginAttempts)
            {
                MessageBox.Show("Too many failed attempts. Please contact administrator.",
                    "Login Blocked", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            try
            {
                // Get user from database
                var user = _userRepository.GetUserByUsername(txtUsername.Text);

                if (user == null)
                {
                    _loginAttempts++;
                    MessageBox.Show($"Invalid username or password.\n{MaxLoginAttempts - _loginAttempts} attempts remaining.",
                        "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                // Check password (plain text comparison)
                if (txtPassword.Text != user.PasswordHash)
                {
                    _loginAttempts++;
                    MessageBox.Show($"Invalid username or password.\n{MaxLoginAttempts - _loginAttempts} attempts remaining.",
                        "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                // Check if user is active
                if (!user.IsActive)
                {
                    MessageBox.Show("Your account has been deactivated. Please contact administrator.",
                        "Account Inactive", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Login successful!
                _userRepository.UpdateLastLogin(user.UserID);
                SessionManager.Login(user);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void pictureBoxLogo_Click(object sender, EventArgs e)
        {

        }
    }
}