using System;
using System.Windows.Forms;
using DoctorBookingSystem_visual_programming_.Database;

namespace DoctorBookingSystem_visual_programming_.Forms
{
    public partial class DoctorListForm : Form
    {
        public DoctorListForm()
        {
            InitializeComponent();
        }

        private void DoctorListForm_Load_1(object sender, EventArgs e)
        {
            SetupDoctorsGrid();
            LoadDoctors();
        }

        private void SetupDoctorsGrid()
        {
            dgvDoctors.Columns.Clear();
            dgvDoctors.AutoGenerateColumns = false;
            dgvDoctors.AllowUserToAddRows = false;
            dgvDoctors.ReadOnly = true;
            dgvDoctors.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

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
                Width = 200
            });

            dgvDoctors.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colSpecialization",
                HeaderText = "Specialization",
                DataPropertyName = "Specialization",
                Width = 180
            });

            dgvDoctors.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colAvailableTime",
                HeaderText = "Available Time",
                DataPropertyName = "AvailableTime",
                Width = 180
            });
        }

        private void LoadDoctors()
        {
            dgvDoctors.DataSource = null;
            dgvDoctors.DataSource = DoctorDB.GetAllDoctors();
        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            string keyword = txtSearchDoctor.Text.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                LoadDoctors();
                return;
            }

            var results = DoctorDB.SearchDoctors(keyword);

            if (results.Count == 0)
            {
                MessageBox.Show("No doctors found matching your search.",
                    "Search", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                LoadDoctors();
                return;
            }

            dgvDoctors.DataSource = null;
            dgvDoctors.DataSource = results;
        }

        private void txtSearchDoctor_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnSearch_Click_1(sender, e);
            }
        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            DashboardForm dashboard = new DashboardForm();
            dashboard.Show();
            this.Close();
        }
    }
}