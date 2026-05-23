namespace DoctorBookingSystem_visual_programming_.Forms
{
    partial class MyAppointmentForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel2 = new Panel();
            pictureBox4 = new PictureBox();
            lblTotalAppointments = new Label();
            panel3 = new Panel();
            pictureBox3 = new PictureBox();
            lblToday = new Label();
            dgvDoctors = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colDoctorName = new DataGridViewTextBoxColumn();
            colSpecialization = new DataGridViewTextBoxColumn();
            colAppointmentTime = new DataGridViewTextBoxColumn();
            colAppointmentDate = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewButtonColumn();
            btnSearch = new Button();
            txtSearch = new TextBox();
            lblMyAppointments = new Label();
            btnBack = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDoctors).BeginInit();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.Controls.Add(lblTotalAppointments);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(pictureBox4);
            panel2.Location = new Point(536, 53);
            panel2.Name = "panel2";
            panel2.Size = new Size(200, 100);
            panel2.TabIndex = 15;
            // 
            // pictureBox4
            // 
            pictureBox4.Dock = DockStyle.Left;
            pictureBox4.Image = Properties.Resources.icons8_event_accepted_1003;
            pictureBox4.Location = new Point(0, 0);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(83, 100);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 7;
            pictureBox4.TabStop = false;
            // 
            // lblTotalAppointments
            // 
            lblTotalAppointments.AutoSize = true;
            lblTotalAppointments.Font = new Font("Segoe UI", 8F);
            lblTotalAppointments.Location = new Point(117, 74);
            lblTotalAppointments.Name = "lblTotalAppointments";
            lblTotalAppointments.Size = new Size(10, 21);
            lblTotalAppointments.TabIndex = 8;
            lblTotalAppointments.Text = "\r\n";
            lblTotalAppointments.TextAlign = ContentAlignment.TopCenter;
            // 
            // panel3
            // 
            panel3.Controls.Add(label3);
            panel3.Controls.Add(pictureBox3);
            panel3.Controls.Add(lblToday);
            panel3.Location = new Point(868, 53);
            panel3.Name = "panel3";
            panel3.Size = new Size(200, 100);
            panel3.TabIndex = 16;
            // 
            // pictureBox3
            // 
            pictureBox3.Dock = DockStyle.Left;
            pictureBox3.Image = Properties.Resources.icons8_appointment_1003;
            pictureBox3.Location = new Point(0, 0);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(88, 100);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 6;
            pictureBox3.TabStop = false;
            // 
            // lblToday
            // 
            lblToday.AutoSize = true;
            lblToday.Font = new Font("Segoe UI", 8F);
            lblToday.Location = new Point(110, 74);
            lblToday.Name = "lblToday";
            lblToday.Size = new Size(0, 21);
            lblToday.TabIndex = 11;
            // 
            // dgvDoctors
            // 
            dgvDoctors.BackgroundColor = Color.White;
            dgvDoctors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDoctors.Columns.AddRange(new DataGridViewColumn[] { colId, colDoctorName, colSpecialization, colAppointmentTime, colAppointmentDate, colStatus });
            dgvDoctors.Location = new Point(48, 250);
            dgvDoctors.Name = "dgvDoctors";
            dgvDoctors.RowHeadersWidth = 62;
            dgvDoctors.Size = new Size(1020, 321);
            dgvDoctors.TabIndex = 19;
            // 
            // colId
            // 
            colId.HeaderText = "ID";
            colId.MinimumWidth = 8;
            colId.Name = "colId";
            colId.Width = 50;
            // 
            // colDoctorName
            // 
            colDoctorName.HeaderText = "DoctorName";
            colDoctorName.MinimumWidth = 8;
            colDoctorName.Name = "colDoctorName";
            colDoctorName.Width = 150;
            // 
            // colSpecialization
            // 
            colSpecialization.HeaderText = "Specialization";
            colSpecialization.MinimumWidth = 8;
            colSpecialization.Name = "colSpecialization";
            colSpecialization.Width = 150;
            // 
            // colAppointmentTime
            // 
            colAppointmentTime.HeaderText = "Appointment Time";
            colAppointmentTime.MinimumWidth = 8;
            colAppointmentTime.Name = "colAppointmentTime";
            colAppointmentTime.Width = 150;
            // 
            // colAppointmentDate
            // 
            colAppointmentDate.HeaderText = "Appointment Date";
            colAppointmentDate.MinimumWidth = 8;
            colAppointmentDate.Name = "colAppointmentDate";
            colAppointmentDate.Width = 150;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 8;
            colStatus.Name = "colStatus";
            colStatus.Resizable = DataGridViewTriState.True;
            colStatus.SortMode = DataGridViewColumnSortMode.Automatic;
            colStatus.Width = 150;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(15, 185, 177);
            btnSearch.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(863, 182);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(205, 49);
            btnSearch.TabIndex = 18;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click_1;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Location = new Point(48, 193);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by Date";
            txtSearch.Size = new Size(646, 31);
            txtSearch.TabIndex = 17;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblMyAppointments
            // 
            lblMyAppointments.AutoSize = true;
            lblMyAppointments.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblMyAppointments.Location = new Point(48, 108);
            lblMyAppointments.Name = "lblMyAppointments";
            lblMyAppointments.Size = new Size(0, 45);
            lblMyAppointments.TabIndex = 20;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(15, 185, 177);
            btnBack.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(863, 583);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(205, 49);
            btnBack.TabIndex = 21;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label1.Location = new Point(48, 53);
            label1.Name = "label1";
            label1.Size = new Size(291, 45);
            label1.TabIndex = 22;
            label1.Text = "My Appointments";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 8F);
            label2.Location = new Point(89, 19);
            label2.Name = "label2";
            label2.Size = new Size(101, 42);
            label2.TabIndex = 9;
            label2.Text = "Total \r\nAppointment\r\n";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 8F);
            label3.Location = new Point(110, 24);
            label3.Name = "label3";
            label3.Size = new Size(50, 21);
            label3.TabIndex = 12;
            label3.Text = "Today";
            // 
            // MyAppointmentForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1178, 644);
            Controls.Add(label1);
            Controls.Add(btnBack);
            Controls.Add(lblMyAppointments);
            Controls.Add(dgvDoctors);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(panel2);
            Controls.Add(panel3);
            Name = "MyAppointmentForm";
            Text = "MyAppointmentForm";
            Load += MyAppointmentForm_Load_1;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDoctors).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel2;
        private PictureBox pictureBox4;
        private Label lblTotalAppointments;
        private Panel panel3;
        private PictureBox pictureBox3;
        private Label lblToday;
        private DataGridView dgvDoctors;
        private Button btnSearch;
        private TextBox txtSearch;
        private Label lblMyAppointments;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colDoctorName;
        private DataGridViewTextBoxColumn colSpecialization;
        private DataGridViewTextBoxColumn colAppointmentTime;
        private DataGridViewTextBoxColumn colAppointmentDate;
        private DataGridViewButtonColumn colStatus;
        private Button btnBack;
        private Label label2;
        private Label label1;
        private Label label3;
    }
}