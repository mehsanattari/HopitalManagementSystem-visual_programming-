using System;
using System.Windows.Forms;
using DoctorBookingSystem_visual_programming_.Database;
using DoctorBookingSystem_visual_programming_.Models;

namespace DoctorBookingSystem_visual_programming_.Forms
{
    public partial class AppointmentForm : Form
    {
        public AppointmentForm()
        {
            InitializeComponent();
        }

        private void AppointmentForm_Load_1(object sender, EventArgs e)
        {
            // Load doctors into combobox
            LoadDoctors();

            // Set minimum date to today
            dtpAppointmentDate.MinDate = DateTime.Today;
        }

        private void LoadDoctors()
        {
            cmbDoctors.Items.Clear();
            cmbDoctors.Items.Add("--Select Doctor--");
            cmbDoctors.SelectedIndex = 0;

            var doctors = DoctorDB.GetAllDoctors();
            foreach (var doctor in doctors)
            {
                cmbDoctors.Items.Add(doctor.Name);
            }
        }

        private void cmbDoctors_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            // Load available times for selected doctor
            cmbTime.Items.Clear();
            cmbTime.Items.Add("--Select Time--");
            cmbTime.SelectedIndex = 0;

            if (cmbDoctors.SelectedIndex <= 0)
                return;

            string selectedDoctor = cmbDoctors.SelectedItem.ToString();
            var doctors = DoctorDB.GetAllDoctors();

            foreach (var doctor in doctors)
            {
                if (doctor.Name == selectedDoctor)
                {
                    // Split available time and add to combobox
                    // eg: "09:00 AM - 01:00 PM"
                    string[] times = doctor.AvailableTime.Split('-');
                    foreach (var time in times)
                    {
                        cmbTime.Items.Add(time.Trim());
                    }
                    break;
                }
            }
        }

        private void btnBookAppointment_Click_1(object sender, EventArgs e)
        {
            // Validate fields
            if (cmbDoctors.SelectedIndex <= 0)
            {
                MessageBox.Show("Please select a doctor.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbTime.SelectedIndex <= 0)
            {
                MessageBox.Show("Please select a time.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtReason.Text))
            {
                MessageBox.Show("Please enter a reason for appointment.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Get selected doctor details
            string selectedDoctorName = cmbDoctors.SelectedItem.ToString();
            var doctors = DoctorDB.GetAllDoctors();
            int selectedDoctorId = 0;

            foreach (var doctor in doctors)
            {
                if (doctor.Name == selectedDoctorName)
                {
                    selectedDoctorId = doctor.Id;
                    break;
                }
            }

            // Create appointment model
            AppointmentModel appointment = new AppointmentModel
            {
                UserId = Session.UserId,
                PatientName = Session.UserName,
                DoctorId = selectedDoctorId,
                DoctorName = selectedDoctorName,
                AppointmentDate = dtpAppointmentDate.Value.ToString("yyyy-MM-dd"),
                AppointmentTime = cmbTime.SelectedItem.ToString(),
                Reason = txtReason.Text.Trim(),
                Status = "Pending"
            };

            // Save appointment
            bool success = AppointmentDB.BookAppointment(appointment);

            if (success)
            {
                MessageBox.Show("Appointment booked successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Clear form
                ClearForm();

                // Go to My Appointments
                MyAppointmentForm myAppointment = new MyAppointmentForm();
                myAppointment.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Failed to book appointment. Please try again.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            cmbDoctors.SelectedIndex = 0;
            cmbTime.SelectedIndex = 0;
            dtpAppointmentDate.Value = DateTime.Today;
            txtReason.Text = "";
        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            DashboardForm dashboard = new DashboardForm();
            dashboard.Show();
            this.Close();
        }

        

        
    }
}