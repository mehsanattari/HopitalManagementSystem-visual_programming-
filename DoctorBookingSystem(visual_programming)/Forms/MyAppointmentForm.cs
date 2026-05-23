using System;
using System.Windows.Forms;
using DoctorBookingSystem_visual_programming_.Database;
using DoctorBookingSystem_visual_programming_.Models;

namespace DoctorBookingSystem_visual_programming_.Forms
{
    public partial class MyAppointmentForm : Form
    {
        public MyAppointmentForm()
        {
            InitializeComponent();
        }

        private void MyAppointmentForm_Load_1(object sender, EventArgs e)
        {
            // Setup grid columns
            SetupGrid();

            // Load statistics
            //lblMyAppointments.Text = AppointmentDB
            //                       .GetUserAppointments(Session.UserId)
            //                       .Count.ToString();
            lblTotalAppointments.Text = AppointmentDB
                                       .GetTotalAppointments().ToString();
            lblToday.Text = AppointmentDB.GetTodayAppointments().ToString();

            // Load appointments
            LoadAppointments();
        }

        private void SetupGrid()
        {
            dgvDoctors.Columns.Clear();
            dgvDoctors.AutoGenerateColumns = false;

            dgvDoctors.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colId",
                HeaderText = "ID",
                DataPropertyName = "Id",
                Width = 50
            });

            dgvDoctors.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colDoctorName",
                HeaderText = "Doctor Name",
                DataPropertyName = "DoctorName",
                Width = 150
            });

            dgvDoctors.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colSpecialization",
                HeaderText = "Specialization",
                DataPropertyName = "Specialization",
                Width = 130
            });

            dgvDoctors.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colAppointmentTime",
                HeaderText = "Appointment Time",
                DataPropertyName = "AppointmentTime",
                Width = 130
            });

            dgvDoctors.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colAppointmentDate",
                HeaderText = "Appointment Date",
                DataPropertyName = "AppointmentDate",
                Width = 130
            });

            dgvDoctors.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colStatus",
                HeaderText = "Status",
                DataPropertyName = "Status",
                Width = 100
            });
        }

        private void LoadAppointments()
        {
            var appointments = AppointmentDB
                              .GetUserAppointmentsWithDetails(Session.UserId);
            dgvDoctors.DataSource = appointments;
        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                LoadAppointments();
                return;
            }

            var allAppointments = AppointmentDB
                                 .GetUserAppointmentsWithDetails(Session.UserId);

            var filtered = allAppointments.FindAll(a =>
                a.DoctorName.ToLower().Contains(keyword.ToLower()) ||
                a.AppointmentDate.ToLower().Contains(keyword.ToLower()) ||
                a.Status.ToLower().Contains(keyword.ToLower()));

            dgvDoctors.DataSource = filtered;
        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            DashboardForm dashboard = new DashboardForm();
            dashboard.Show();
            this.Close();
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        

        

        

        
    }
}