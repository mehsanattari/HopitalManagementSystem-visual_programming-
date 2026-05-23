using System;
using System.Windows.Forms;
using DoctorBookingSystem_visual_programming_.Database;
using DoctorBookingSystem_visual_programming_.Models;

namespace DoctorBookingSystem_visual_programming_.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        

        private void btnLogin_Click_1(object sender, EventArgs e)
        {

            // Validate empty fields
            if (string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter email and password.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check login
            UserModel user = UserDB.LoginUser(txtEmail.Text.Trim(), txtPassword.Text.Trim());

            if (user != null)
            {
                // Save to session
                Session.UserId = user.Id;
                Session.UserName = user.FullName;
                Session.IsAdmin = false;

                MessageBox.Show($"Welcome, {user.FullName}!",
                    "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Open Dashboard
                DashboardForm dashboard = new DashboardForm();
                dashboard.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid email or password. Please try again.",
                    "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void lnkRegister_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {

            RegisterForm register = new RegisterForm();
            register.Show();
            this.Hide();

        }

        private void lnkAdminLogin_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AdminLoginForm adminLogin = new AdminLoginForm();
            adminLogin.Show();
            this.Hide();

        }

        private void lnkForgotPassword_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Please contact admin to reset your password.",
            "Forgot Password", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
    }
}