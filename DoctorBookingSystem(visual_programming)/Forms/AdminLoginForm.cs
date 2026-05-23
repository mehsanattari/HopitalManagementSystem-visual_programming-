using System;
using System.Windows.Forms;
using DoctorBookingSystem_visual_programming_.Database;
using DoctorBookingSystem_visual_programming_.Models;

namespace DoctorBookingSystem_visual_programming_.Forms
{
    public partial class AdminLoginForm : Form
    {
        public AdminLoginForm()
        {
            InitializeComponent();
        }

        private void btnAdminLogin_Click_1(object sender, EventArgs e)
        {

            // Validate empty fields
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter username and password.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check admin credentials
            bool isValid = UserDB.LoginAdmin(txtUsername.Text.Trim(),
                                             txtPassword.Text.Trim());

            if (isValid)
            {
                // Save to session
                Session.IsAdmin = true;
                Session.UserName = "Admin";

                MessageBox.Show("Welcome Admin!",
                    "Login Successful", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Open Dashboard
                DashboardForm dashboard = new DashboardForm();
                dashboard.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password.",
                    "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void lnkForgotPassword_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {

            MessageBox.Show("Default Admin Credentials:\nUsername: admin\nPassword: admin123",
                "Admin Credentials", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}