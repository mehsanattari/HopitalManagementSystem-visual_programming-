using System;
using System.Windows.Forms;
using DoctorBookingSystem_visual_programming_.Database;
using DoctorBookingSystem_visual_programming_.Models;

namespace DoctorBookingSystem_visual_programming_.Forms
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click_1(object sender, EventArgs e)
        {
            // Validate empty fields
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                MessageBox.Show("Please fill in all fields.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check password match
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check terms and conditions
            if (!chkTerms.Checked)
            {
                MessageBox.Show("Please agree to the terms and conditions.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Create user model
            UserModel user = new UserModel
            {
                FullName = txtFullName.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Password = txtPassword.Text.Trim()
            };

            // Register user
            bool success = UserDB.RegisterUser(user);

            if (success)
            {
                MessageBox.Show("Account created successfully! Please login.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Go back to login
                LoginForm login = new LoginForm();
                login.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Email already exists. Please use a different email.",
                    "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void lnkLogin_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {

            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }
    }
}