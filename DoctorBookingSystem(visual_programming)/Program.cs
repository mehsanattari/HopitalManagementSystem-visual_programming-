using System;
using System.Windows.Forms;
using DoctorBookingSystem_visual_programming_.Database;

namespace DoctorBookingSystem_visual_programming_
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // This creates the database and all tables automatically
            DatabaseHelper.InitializeDatabase();

            // Start with Login Form
            Application.Run(new Forms.LoginForm());
        }
    }
}