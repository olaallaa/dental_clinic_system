using SmileDentalClinic.Forms;
using System;
using System.Windows.Forms;

namespace SmileDentalClinic
{
    internal static class Program
    {
        /// The main entry point for the application.
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles(); // modern button style
            Application.SetCompatibleTextRenderingDefault(false);

            // Start with Login Form
            using (var loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK) // check the login
                {
                    Application.Run(new DashboardForm()); // correct , dashboard
                }
            }
        }
    }
}