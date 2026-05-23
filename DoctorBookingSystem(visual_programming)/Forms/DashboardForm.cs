using System;
using System.Windows.Forms;
using DoctorBookingSystem_visual_programming_.Database;
using DoctorBookingSystem_visual_programming_.Models;

namespace DoctorBookingSystem_visual_programming_.Forms
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
        }

        private void DashboardForm_Load_1(object sender, EventArgs e)
        {

            // Set welcome message
            lblWelcome.Text = $"Welcome, {Session.UserName}!";

            // Load statistics
            lblTotalDoctors.Text = DoctorDB.GetTotalDoctors().ToString();
            lblUpcoming.Text = AppointmentDB.GetTodayAppointments().ToString();
            lblMyAppointments.Text = AppointmentDB
                                    .GetUserAppointments(Session.UserId)
                                    .Count.ToString();

            // Hide Admin button if not admin
            btnAdmin.Visible = Session.IsAdmin;


        }

        // Sidebar Buttons
        private void btnDashboard_Click_1(object sender, EventArgs e)
        {

            DashboardForm_Load_1(sender, e);
        }

        private void btnDoctors_Click_1(object sender, EventArgs e)
        {
            DoctorListForm doctorList = new DoctorListForm();
            doctorList.Show();
            this.Hide();
        }

        private void btnMyAppointments_Click_1(object sender, EventArgs e)
        {
            MyAppointmentForm myAppointment = new MyAppointmentForm();
            myAppointment.Show();
            this.Hide();
        }

        private void btnBookAppointment_Click_1(object sender, EventArgs e)
        {
            AppointmentForm appointment = new AppointmentForm();
            appointment.Show();
            this.Hide();
        }

        private void btnAdmin_Click_1(object sender, EventArgs e)
        {
            if (Session.IsAdmin)
            {
                AdminPanelForm adminPanel = new AdminPanelForm();
                adminPanel.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("You do not have permission to access this page.",
                    "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Clear session
                Session.UserId = 0;
                Session.UserName = "";
                Session.IsAdmin = false;

                // Go back to login
                LoginForm login = new LoginForm();
                login.Show();
                this.Close();
            }
        }



        // Quick Action Panels
        private void q1Panel_Click(object sender, EventArgs e)
        {
        }

        private void q2Panel_Click(object sender, EventArgs e)
        {
        }

        private void q3Panel_Click(object sender, EventArgs e)
        {
        }

        private void q4Panel_Click(object sender, EventArgs e)
        {
        }

        private void q1panel_Click_1(object sender, EventArgs e)
        {

            DoctorListForm doctorList = new DoctorListForm();
            doctorList.Show();
            this.Hide();
        }

        private void q2panel_Click_1(object sender, EventArgs e)
        {
            MyAppointmentForm myAppointment = new MyAppointmentForm();
            myAppointment.Show();
            this.Hide();

        }

        private void q3panel_Click_1(object sender, EventArgs e)
        {

            AppointmentForm appointment = new AppointmentForm();
            appointment.Show();
            this.Hide();

        }

        private void q4panel_Click_1(object sender, EventArgs e)
        {
            if (Session.IsAdmin)
            {
                AdminPanelForm adminPanel = new AdminPanelForm();
                adminPanel.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("You do not have permission to access this page.",
                    "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void lblViewDoctors_Click(object sender, EventArgs e)
        {
            q1panel_Click_1(sender, e);
        }

        private void lblQuickAppointments_Click(object sender, EventArgs e)
        {
            q2panel_Click_1(sender, e);
        }

        private void lblQuickBookAppointment_Click(object sender, EventArgs e)
        {
            q3panel_Click_1(sender, e);
        }

        private void lblAdminPanel_Click(object sender, EventArgs e)
        {
            q4panel_Click_1(sender, e);
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}