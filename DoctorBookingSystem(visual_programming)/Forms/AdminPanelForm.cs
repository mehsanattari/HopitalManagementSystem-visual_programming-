using System;
using System.Windows.Forms;
using DoctorBookingSystem_visual_programming_.Database;
using DoctorBookingSystem_visual_programming_.Models;

namespace DoctorBookingSystem_visual_programming_.Forms
{
    public partial class AdminPanelForm : Form
    {
        public AdminPanelForm()
        {
            InitializeComponent();
        }

        private void AdminPanelForm_Load(object sender, EventArgs e)
        {
            // Load statistics
            lblTotalPatients.Text = UserDB.GetTotalPatients().ToString();
            lblTotalDoctors.Text = DoctorDB.GetTotalDoctors().ToString();
            lblTotalAppointments.Text = AppointmentDB.GetTotalAppointments().ToString();
            lblToday.Text = AppointmentDB.GetTodayAppointments().ToString();

            // Setup grids
            SetupDoctorsGrid();
            SetupPatientsGrid();
            SetupAllAppointmentsGrid();

            // Load data
            LoadDoctors();
            LoadPatients();
            LoadAllAppointments();
        }

        // ==================== GRID SETUP ====================

        private void SetupDoctorsGrid()
        {
            dgvDoctors.Columns.Clear();
            dgvDoctors.AutoGenerateColumns = false;
            dgvDoctors.AllowUserToAddRows = false;

            dgvDoctors.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colId",
                HeaderText = "ID",
                DataPropertyName = "Id",
                Width = 50
            });

            dgvDoctors.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colName",
                HeaderText = "Name",
                DataPropertyName = "Name",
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
                Name = "colTime",
                HeaderText = "Time",
                DataPropertyName = "AvailableTime",
                Width = 130
            });

            dgvDoctors.Columns.Add(new DataGridViewButtonColumn()
            {
                Name = "colEdit",
                HeaderText = "Edit",
                Text = "Edit",
                UseColumnTextForButtonValue = true,
                Width = 80
            });

            dgvDoctors.Columns.Add(new DataGridViewButtonColumn()
            {
                Name = "colDelete",
                HeaderText = "Delete",
                Text = "Delete",
                UseColumnTextForButtonValue = true,
                Width = 80
            });
        }

        private void SetupPatientsGrid()
        {
            dgvPatients.Columns.Clear();
            dgvPatients.AutoGenerateColumns = false;
            dgvPatients.AllowUserToAddRows = false;

            dgvPatients.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colPatientId",
                HeaderText = "ID",
                DataPropertyName = "Id",
                Width = 50
            });

            dgvPatients.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colPatientName",
                HeaderText = "Patient Name",
                DataPropertyName = "PatientName",
                Width = 150
            });

            dgvPatients.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colAppointmentDate",
                HeaderText = "Appointment Date",
                DataPropertyName = "AppointmentDate",
                Width = 130
            });

            dgvPatients.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colAppointmentTime",
                HeaderText = "Appointment Time",
                DataPropertyName = "AppointmentTime",
                Width = 130
            });

            dgvPatients.Columns.Add(new DataGridViewButtonColumn()
            {
                Name = "colPatientEdit",
                HeaderText = "Edit",
                Text = "Edit",
                UseColumnTextForButtonValue = true,
                Width = 80
            });

            dgvPatients.Columns.Add(new DataGridViewButtonColumn()
            {
                Name = "colRemove",
                HeaderText = "Remove",
                Text = "Remove",
                UseColumnTextForButtonValue = true,
                Width = 80
            });
        }

        private void SetupAllAppointmentsGrid()
        {
            dgvAllAppointment.Columns.Clear();
            dgvAllAppointment.AutoGenerateColumns = false;
            dgvAllAppointment.AllowUserToAddRows = false;

            dgvAllAppointment.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colAppointmentId",
                HeaderText = "ID",
                DataPropertyName = "Id",
                Width = 50
            });

            dgvAllAppointment.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colAppointmentName",
                HeaderText = "Patient Name",
                DataPropertyName = "PatientName",
                Width = 150
            });

            dgvAllAppointment.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colAllAppointmentDate",
                HeaderText = "Date",
                DataPropertyName = "AppointmentDate",
                Width = 120
            });

            dgvAllAppointment.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colAllAppointmentTime",
                HeaderText = "Time",
                DataPropertyName = "AppointmentTime",
                Width = 120
            });

            dgvAllAppointment.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colAppointmentStatus",
                HeaderText = "Status",
                DataPropertyName = "Status",
                Width = 100
            });

            dgvAllAppointment.Columns.Add(new DataGridViewButtonColumn()
            {
                Name = "colVerify",
                HeaderText = "Action",
                Text = "Verify",
                UseColumnTextForButtonValue = true,
                Width = 80
            });

            dgvAllAppointment.Columns.Add(new DataGridViewButtonColumn()
            {
                Name = "colDeleteAppointment",
                HeaderText = "Delete",
                Text = "Delete",
                UseColumnTextForButtonValue = true,
                Width = 80
            });
        }

        // ==================== LOAD DATA ====================

        private void LoadDoctors()
        {
            dgvDoctors.DataSource = null;
            dgvDoctors.DataSource = DoctorDB.GetAllDoctors();
        }

        private void LoadPatients()
        {
            dgvPatients.DataSource = null;
            dgvPatients.DataSource = AppointmentDB.GetAllAppointments();
        }

        private void LoadAllAppointments()
        {
            dgvAllAppointment.DataSource = null;
            dgvAllAppointment.DataSource = AppointmentDB.GetAllAppointments();
        }

        // ==================== MANAGE DOCTORS TAB ====================

        private void btnAddDoctor_Click_1(object sender, EventArgs e)
        {
            // Validate fields
            if (string.IsNullOrWhiteSpace(txtEnterDoctorName.Text) ||
                string.IsNullOrWhiteSpace(txtEnterSpecialization.Text) ||
                string.IsNullOrWhiteSpace(txtAvailableTime.Text))
            {
                MessageBox.Show("Please fill in all doctor fields.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if Update mode or Add mode
            if (btnAddDoctor.Tag != null)
            {
                // UPDATE existing doctor
                DoctorModel doctor = new DoctorModel
                {
                    Id = Convert.ToInt32(btnAddDoctor.Tag),
                    Name = txtEnterDoctorName.Text.Trim(),
                    Specialization = txtEnterSpecialization.Text.Trim(),
                    AvailableTime = txtAvailableTime.Text.Trim()
                };

                bool updated = DoctorDB.UpdateDoctor(doctor);

                if (updated)
                {
                    MessageBox.Show("Doctor updated successfully!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Reset button back to Add mode
                    btnAddDoctor.Text = "Add Doctor";
                    btnAddDoctor.Tag = null;
                    ClearDoctorForm();
                    LoadDoctors();
                }
                else
                {
                    MessageBox.Show("Failed to update doctor.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // ADD new doctor
                DoctorModel doctor = new DoctorModel
                {
                    Name = txtEnterDoctorName.Text.Trim(),
                    Specialization = txtEnterSpecialization.Text.Trim(),
                    AvailableTime = txtAvailableTime.Text.Trim()
                };

                bool success = DoctorDB.AddDoctor(doctor);

                if (success)
                {
                    MessageBox.Show("Doctor added successfully!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearDoctorForm();
                    LoadDoctors();
                    lblTotalDoctors.Text = DoctorDB.GetTotalDoctors().ToString();
                }
                else
                {
                    MessageBox.Show("Failed to add doctor. Please try again.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void dgvDoctors_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int doctorId = Convert.ToInt32(dgvDoctors
                          .Rows[e.RowIndex]
                          .Cells["colId"].Value);

            // Delete button clicked
            if (e.ColumnIndex == dgvDoctors.Columns["colDelete"].Index)
            {
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this doctor?",
                    "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    DoctorDB.DeleteDoctor(doctorId);
                    LoadDoctors();
                    lblTotalDoctors.Text = DoctorDB.GetTotalDoctors().ToString();
                    MessageBox.Show("Doctor deleted successfully!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            // Edit button clicked
            if (e.ColumnIndex == dgvDoctors.Columns["colEdit"].Index)
            {
                // Fill form with selected doctor data
                txtEnterDoctorName.Text = dgvDoctors
                                         .Rows[e.RowIndex]
                                         .Cells["colName"].Value.ToString();
                txtEnterSpecialization.Text = dgvDoctors
                                             .Rows[e.RowIndex]
                                             .Cells["colSpecialization"].Value.ToString();
                txtAvailableTime.Text = dgvDoctors
                                       .Rows[e.RowIndex]
                                       .Cells["colTime"].Value.ToString();

                // Change Add button to Update button
                btnAddDoctor.Text = "Update Doctor";
                btnAddDoctor.Tag = doctorId;
            }
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            ClearDoctorForm();
            // Reset to Add mode if was in Update mode
            btnAddDoctor.Text = "Add Doctor";
            btnAddDoctor.Tag = null;
        }

        private void ClearDoctorForm()
        {
            txtEnterDoctorName.Text = "";
            txtEnterSpecialization.Text = "";
            txtAvailableTime.Text = "";
        }

        // ==================== PATIENTS GRID CLICK ====================

        private void dgvPatients_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int appointmentId = Convert.ToInt32(dgvPatients
                               .Rows[e.RowIndex]
                               .Cells["colPatientId"].Value);

            // Remove button clicked
            if (e.ColumnIndex == dgvPatients.Columns["colRemove"].Index)
            {
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to remove this appointment?",
                    "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    AppointmentDB.DeleteAppointment(appointmentId);
                    LoadPatients();
                    LoadAllAppointments();
                    lblTotalAppointments.Text = AppointmentDB
                                               .GetTotalAppointments().ToString();
                    MessageBox.Show("Appointment removed successfully!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            // Edit button clicked
            if (e.ColumnIndex == dgvPatients.Columns["colPatientEdit"].Index)
            {
                MessageBox.Show("Edit feature coming soon!",
                    "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void dgvAllAppointment_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int appointmentId = Convert.ToInt32(dgvAllAppointment
                               .Rows[e.RowIndex]
                               .Cells["colAppointmentId"].Value);

            string currentStatus = dgvAllAppointment
                                  .Rows[e.RowIndex]
                                  .Cells["colAppointmentStatus"].Value.ToString();

            // Verify button clicked
            if (e.ColumnIndex == dgvAllAppointment.Columns["colVerify"].Index)
            {
                // Check current status
                if (currentStatus == "Verified")
                {
                    MessageBox.Show("This appointment is already verified.",
                        "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to verify this appointment?",
                    "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    bool success = AppointmentDB
                                  .UpdateAppointmentStatus(appointmentId, "Verified");

                    if (success)
                    {
                        MessageBox.Show("Appointment verified successfully!",
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadAllAppointments();
                        LoadPatients();
                    }
                    else
                    {
                        MessageBox.Show("Failed to verify appointment.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

            // Delete button clicked
            if (e.ColumnIndex == dgvAllAppointment.Columns["colDeleteAppointment"].Index)
            {
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this appointment?",
                    "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    AppointmentDB.DeleteAppointment(appointmentId);
                    LoadAllAppointments();
                    LoadPatients();
                    lblTotalAppointments.Text = AppointmentDB
                                               .GetTotalAppointments().ToString();
                    MessageBox.Show("Appointment deleted successfully!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // ==================== TAB CHANGED ====================

        private void tabControl1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            LoadDoctors();
            LoadPatients();
            LoadAllAppointments();

            // Refresh stats
            lblTotalPatients.Text = UserDB.GetTotalPatients().ToString();
            lblTotalDoctors.Text = DoctorDB.GetTotalDoctors().ToString();
            lblTotalAppointments.Text = AppointmentDB.GetTotalAppointments().ToString();
            lblToday.Text = AppointmentDB.GetTodayAppointments().ToString();
        }

        // ==================== BACK BUTTON ====================

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            DashboardForm dashboard = new DashboardForm();
            dashboard.Show();
            this.Close();
        }

        

        
    }
}