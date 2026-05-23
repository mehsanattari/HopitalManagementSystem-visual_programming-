namespace DoctorBookingSystem_visual_programming_.Forms
{
    partial class AdminPanelForm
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
            toppanel = new Panel();
            pictureBox1 = new PictureBox();
            lblAdmin = new Label();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            panel5 = new Panel();
            btnClear = new Button();
            txtAvailableTime = new TextBox();
            txtEnterSpecialization = new TextBox();
            lblSpecialization = new Label();
            label3 = new Label();
            txtEnterDoctorName = new TextBox();
            lblDoctorName = new Label();
            btnAddDoctor = new Button();
            dgvDoctors = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colspecialization = new DataGridViewTextBoxColumn();
            colTime = new DataGridViewTextBoxColumn();
            colEdit = new DataGridViewTextBoxColumn();
            colDelete = new DataGridViewTextBoxColumn();
            tabPage2 = new TabPage();
            dgvPatients = new DataGridView();
            colPatientId = new DataGridViewTextBoxColumn();
            colPatientName = new DataGridViewTextBoxColumn();
            colAppointmentDate = new DataGridViewTextBoxColumn();
            colAppointmentTime = new DataGridViewTextBoxColumn();
            colPatientEdit = new DataGridViewTextBoxColumn();
            colRemove = new DataGridViewTextBoxColumn();
            tabPage3 = new TabPage();
            dgvAllAppointment = new DataGridView();
            colAllAppointmentName = new DataGridViewTextBoxColumn();
            colAllAppointmentDate = new DataGridViewTextBoxColumn();
            colAllAppointmentTime = new DataGridViewTextBoxColumn();
            colAppointmentStatus = new DataGridViewTextBoxColumn();
            label5 = new Label();
            panel4 = new Panel();
            label1 = new Label();
            pictureBox2 = new PictureBox();
            lblTotalPatients = new Label();
            panel2 = new Panel();
            label4 = new Label();
            pictureBox4 = new PictureBox();
            lblTotalAppointments = new Label();
            panel3 = new Panel();
            label6 = new Label();
            pictureBox3 = new PictureBox();
            lblToday = new Label();
            panel1 = new Panel();
            label2 = new Label();
            pictureBox5 = new PictureBox();
            lblTotalDoctors = new Label();
            btnBack = new Button();
            toppanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDoctors).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPatients).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAllAppointment).BeginInit();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            SuspendLayout();
            // 
            // toppanel
            // 
            toppanel.Controls.Add(pictureBox1);
            toppanel.Controls.Add(lblAdmin);
            toppanel.Dock = DockStyle.Top;
            toppanel.Location = new Point(0, 0);
            toppanel.Name = "toppanel";
            toppanel.Size = new Size(1178, 87);
            toppanel.TabIndex = 3;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.icons8_settings_1002;
            pictureBox1.Location = new Point(60, 29);
            pictureBox1.Margin = new Padding(0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(50, 45);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // lblAdmin
            // 
            lblAdmin.AutoSize = true;
            lblAdmin.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblAdmin.ImageAlign = ContentAlignment.MiddleLeft;
            lblAdmin.Location = new Point(60, 29);
            lblAdmin.Margin = new Padding(10, 20, 3, 0);
            lblAdmin.Name = "lblAdmin";
            lblAdmin.Size = new Size(255, 45);
            lblAdmin.TabIndex = 1;
            lblAdmin.Text = "     Admin Panel";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Location = new Point(60, 241);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1012, 359);
            tabControl1.TabIndex = 16;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged_1;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(panel5);
            tabPage1.Controls.Add(dgvDoctors);
            tabPage1.Font = new Font("Segoe UI", 11F);
            tabPage1.Location = new Point(4, 34);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1004, 321);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Manage Doctors";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // panel5
            // 
            panel5.Controls.Add(btnClear);
            panel5.Controls.Add(txtAvailableTime);
            panel5.Controls.Add(txtEnterSpecialization);
            panel5.Controls.Add(lblSpecialization);
            panel5.Controls.Add(label3);
            panel5.Controls.Add(txtEnterDoctorName);
            panel5.Controls.Add(lblDoctorName);
            panel5.Controls.Add(btnAddDoctor);
            panel5.Dock = DockStyle.Left;
            panel5.Location = new Point(3, 3);
            panel5.Name = "panel5";
            panel5.Size = new Size(328, 315);
            panel5.TabIndex = 1;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Segoe UI", 9F);
            btnClear.Location = new Point(159, 246);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 46);
            btnClear.TabIndex = 7;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click_1;
            // 
            // txtAvailableTime
            // 
            txtAvailableTime.Font = new Font("Segoe UI", 9F);
            txtAvailableTime.Location = new Point(9, 185);
            txtAvailableTime.Name = "txtAvailableTime";
            txtAvailableTime.PlaceholderText = "eg 09:00 AM - 01:00 PM";
            txtAvailableTime.Size = new Size(280, 31);
            txtAvailableTime.TabIndex = 6;
            // 
            // txtEnterSpecialization
            // 
            txtEnterSpecialization.Font = new Font("Segoe UI", 9F);
            txtEnterSpecialization.Location = new Point(9, 111);
            txtEnterSpecialization.Name = "txtEnterSpecialization";
            txtEnterSpecialization.PlaceholderText = "Enter Specialization";
            txtEnterSpecialization.Size = new Size(280, 31);
            txtEnterSpecialization.TabIndex = 5;
            // 
            // lblSpecialization
            // 
            lblSpecialization.AutoSize = true;
            lblSpecialization.Font = new Font("Segoe UI", 9F);
            lblSpecialization.Location = new Point(9, 83);
            lblSpecialization.Name = "lblSpecialization";
            lblSpecialization.Size = new Size(110, 25);
            lblSpecialization.TabIndex = 3;
            lblSpecialization.Text = "Specializtion";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F);
            label3.Location = new Point(9, 157);
            label3.Name = "label3";
            label3.Size = new Size(123, 25);
            label3.TabIndex = 4;
            label3.Text = "Available time";
            // 
            // txtEnterDoctorName
            // 
            txtEnterDoctorName.Font = new Font("Segoe UI", 9F);
            txtEnterDoctorName.Location = new Point(9, 39);
            txtEnterDoctorName.Name = "txtEnterDoctorName";
            txtEnterDoctorName.PlaceholderText = "Enter Doctor Name";
            txtEnterDoctorName.Size = new Size(280, 31);
            txtEnterDoctorName.TabIndex = 2;
            // 
            // lblDoctorName
            // 
            lblDoctorName.AutoSize = true;
            lblDoctorName.Font = new Font("Segoe UI", 9F);
            lblDoctorName.Location = new Point(9, 11);
            lblDoctorName.Name = "lblDoctorName";
            lblDoctorName.Size = new Size(119, 25);
            lblDoctorName.TabIndex = 2;
            lblDoctorName.Text = "Doctor Name";
            // 
            // btnAddDoctor
            // 
            btnAddDoctor.Font = new Font("Segoe UI", 9F);
            btnAddDoctor.Location = new Point(9, 246);
            btnAddDoctor.Name = "btnAddDoctor";
            btnAddDoctor.Size = new Size(137, 46);
            btnAddDoctor.TabIndex = 3;
            btnAddDoctor.Text = "Add Doctor";
            btnAddDoctor.UseVisualStyleBackColor = true;
            btnAddDoctor.Click += btnAddDoctor_Click_1;
            // 
            // dgvDoctors
            // 
            dgvDoctors.BackgroundColor = Color.White;
            dgvDoctors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDoctors.Columns.AddRange(new DataGridViewColumn[] { colId, colName, colspecialization, colTime, colEdit, colDelete });
            dgvDoctors.Dock = DockStyle.Right;
            dgvDoctors.Location = new Point(337, 3);
            dgvDoctors.Name = "dgvDoctors";
            dgvDoctors.RowHeadersWidth = 62;
            dgvDoctors.Size = new Size(664, 315);
            dgvDoctors.TabIndex = 0;
            dgvDoctors.CellContentClick += dgvDoctors_CellContentClick_1;
            // 
            // colId
            // 
            colId.HeaderText = "ID";
            colId.MinimumWidth = 8;
            colId.Name = "colId";
            colId.Width = 50;
            // 
            // colName
            // 
            colName.HeaderText = "Name";
            colName.MinimumWidth = 8;
            colName.Name = "colName";
            colName.Width = 80;
            // 
            // colspecialization
            // 
            colspecialization.HeaderText = "Specialization";
            colspecialization.MinimumWidth = 8;
            colspecialization.Name = "colspecialization";
            colspecialization.Width = 150;
            // 
            // colTime
            // 
            colTime.HeaderText = "Time";
            colTime.MinimumWidth = 8;
            colTime.Name = "colTime";
            colTime.Width = 70;
            // 
            // colEdit
            // 
            colEdit.HeaderText = "Edit";
            colEdit.MinimumWidth = 8;
            colEdit.Name = "colEdit";
            colEdit.Width = 70;
            // 
            // colDelete
            // 
            colDelete.HeaderText = "Delete";
            colDelete.MinimumWidth = 8;
            colDelete.Name = "colDelete";
            colDelete.Width = 80;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dgvPatients);
            tabPage2.Font = new Font("Segoe UI", 11F);
            tabPage2.Location = new Point(4, 34);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1004, 321);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Manage Patients";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvPatients
            // 
            dgvPatients.BackgroundColor = Color.White;
            dgvPatients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPatients.Columns.AddRange(new DataGridViewColumn[] { colPatientId, colPatientName, colAppointmentDate, colAppointmentTime, colPatientEdit, colRemove });
            dgvPatients.Dock = DockStyle.Fill;
            dgvPatients.Location = new Point(3, 3);
            dgvPatients.Name = "dgvPatients";
            dgvPatients.RowHeadersWidth = 62;
            dgvPatients.Size = new Size(998, 315);
            dgvPatients.TabIndex = 11;
            dgvPatients.CellContentClick += dgvPatients_CellContentClick_1;
            // 
            // colPatientId
            // 
            colPatientId.HeaderText = "ID";
            colPatientId.MinimumWidth = 8;
            colPatientId.Name = "colPatientId";
            colPatientId.Width = 50;
            // 
            // colPatientName
            // 
            colPatientName.HeaderText = "Patient Name";
            colPatientName.MinimumWidth = 8;
            colPatientName.Name = "colPatientName";
            colPatientName.Width = 130;
            // 
            // colAppointmentDate
            // 
            colAppointmentDate.HeaderText = "Appointment Date";
            colAppointmentDate.MinimumWidth = 8;
            colAppointmentDate.Name = "colAppointmentDate";
            colAppointmentDate.Width = 180;
            // 
            // colAppointmentTime
            // 
            colAppointmentTime.HeaderText = "Appointment Time";
            colAppointmentTime.MinimumWidth = 8;
            colAppointmentTime.Name = "colAppointmentTime";
            colAppointmentTime.Width = 180;
            // 
            // colPatientEdit
            // 
            colPatientEdit.HeaderText = "Edit";
            colPatientEdit.MinimumWidth = 8;
            colPatientEdit.Name = "colPatientEdit";
            colPatientEdit.Width = 80;
            // 
            // colRemove
            // 
            colRemove.HeaderText = "Remove";
            colRemove.MinimumWidth = 8;
            colRemove.Name = "colRemove";
            colRemove.Width = 150;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(dgvAllAppointment);
            tabPage3.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tabPage3.Location = new Point(4, 34);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(1004, 321);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "All Appointments";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // dgvAllAppointment
            // 
            dgvAllAppointment.BackgroundColor = Color.White;
            dgvAllAppointment.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAllAppointment.Columns.AddRange(new DataGridViewColumn[] { colAllAppointmentName, colAllAppointmentDate, colAllAppointmentTime, colAppointmentStatus });
            dgvAllAppointment.Dock = DockStyle.Fill;
            dgvAllAppointment.Location = new Point(3, 3);
            dgvAllAppointment.Name = "dgvAllAppointment";
            dgvAllAppointment.RowHeadersWidth = 62;
            dgvAllAppointment.Size = new Size(998, 315);
            dgvAllAppointment.TabIndex = 0;
            dgvAllAppointment.CellContentClick += dgvAllAppointment_CellContentClick_1;
            // 
            // colAllAppointmentName
            // 
            colAllAppointmentName.HeaderText = "Name";
            colAllAppointmentName.MinimumWidth = 8;
            colAllAppointmentName.Name = "colAllAppointmentName";
            colAllAppointmentName.Width = 150;
            // 
            // colAllAppointmentDate
            // 
            colAllAppointmentDate.HeaderText = "Date";
            colAllAppointmentDate.MinimumWidth = 8;
            colAllAppointmentDate.Name = "colAllAppointmentDate";
            colAllAppointmentDate.Width = 150;
            // 
            // colAllAppointmentTime
            // 
            colAllAppointmentTime.HeaderText = "Time";
            colAllAppointmentTime.MinimumWidth = 8;
            colAllAppointmentTime.Name = "colAllAppointmentTime";
            colAllAppointmentTime.Width = 150;
            // 
            // colAppointmentStatus
            // 
            colAppointmentStatus.HeaderText = "Status";
            colAppointmentStatus.MinimumWidth = 8;
            colAppointmentStatus.Name = "colAppointmentStatus";
            colAppointmentStatus.Width = 150;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(584, 324);
            label5.Name = "label5";
            label5.Size = new Size(0, 25);
            label5.TabIndex = 15;
            // 
            // panel4
            // 
            panel4.Controls.Add(label1);
            panel4.Controls.Add(pictureBox2);
            panel4.Controls.Add(lblTotalPatients);
            panel4.Location = new Point(64, 103);
            panel4.Name = "panel4";
            panel4.Size = new Size(200, 116);
            panel4.TabIndex = 12;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 8F);
            label1.Location = new Point(91, 25);
            label1.Name = "label1";
            label1.Size = new Size(100, 21);
            label1.TabIndex = 6;
            label1.Text = "Total Patients";
            // 
            // pictureBox2
            // 
            pictureBox2.Dock = DockStyle.Left;
            pictureBox2.Image = Properties.Resources.icons8_medical_1004;
            pictureBox2.Location = new Point(0, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(85, 116);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 5;
            pictureBox2.TabStop = false;
            // 
            // lblTotalPatients
            // 
            lblTotalPatients.AutoSize = true;
            lblTotalPatients.Location = new Point(122, 68);
            lblTotalPatients.Name = "lblTotalPatients";
            lblTotalPatients.Size = new Size(0, 25);
            lblTotalPatients.TabIndex = 5;
            // 
            // panel2
            // 
            panel2.Controls.Add(label4);
            panel2.Controls.Add(pictureBox4);
            panel2.Controls.Add(lblTotalAppointments);
            panel2.Location = new Point(607, 103);
            panel2.Name = "panel2";
            panel2.Size = new Size(200, 116);
            panel2.TabIndex = 13;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 8F);
            label4.Location = new Point(96, 25);
            label4.Name = "label4";
            label4.Size = new Size(101, 42);
            label4.TabIndex = 9;
            label4.Text = "Total \r\nAppointment\r\n";
            label4.TextAlign = ContentAlignment.TopCenter;
            // 
            // pictureBox4
            // 
            pictureBox4.Dock = DockStyle.Left;
            pictureBox4.Image = Properties.Resources.icons8_event_accepted_1003;
            pictureBox4.Location = new Point(0, 0);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(83, 116);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 7;
            pictureBox4.TabStop = false;
            // 
            // lblTotalAppointments
            // 
            lblTotalAppointments.AutoSize = true;
            lblTotalAppointments.Font = new Font("Segoe UI", 8F);
            lblTotalAppointments.Location = new Point(111, 72);
            lblTotalAppointments.Name = "lblTotalAppointments";
            lblTotalAppointments.Size = new Size(0, 21);
            lblTotalAppointments.TabIndex = 8;
            lblTotalAppointments.TextAlign = ContentAlignment.TopCenter;
            // 
            // panel3
            // 
            panel3.Controls.Add(label6);
            panel3.Controls.Add(pictureBox3);
            panel3.Controls.Add(lblToday);
            panel3.Location = new Point(876, 103);
            panel3.Name = "panel3";
            panel3.Size = new Size(200, 116);
            panel3.TabIndex = 14;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 8F);
            label6.Location = new Point(104, 25);
            label6.Name = "label6";
            label6.Size = new Size(50, 21);
            label6.TabIndex = 12;
            label6.Text = "Today";
            // 
            // pictureBox3
            // 
            pictureBox3.Dock = DockStyle.Left;
            pictureBox3.Image = Properties.Resources.icons8_appointment_1003;
            pictureBox3.Location = new Point(0, 0);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(88, 116);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 6;
            pictureBox3.TabStop = false;
            // 
            // lblToday
            // 
            lblToday.AutoSize = true;
            lblToday.Font = new Font("Segoe UI", 8F);
            lblToday.Location = new Point(120, 68);
            lblToday.Name = "lblToday";
            lblToday.Size = new Size(0, 21);
            lblToday.TabIndex = 11;
            // 
            // panel1
            // 
            panel1.Controls.Add(label2);
            panel1.Controls.Add(pictureBox5);
            panel1.Controls.Add(lblTotalDoctors);
            panel1.Location = new Point(331, 103);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 116);
            panel1.TabIndex = 11;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 8F);
            label2.Location = new Point(91, 25);
            label2.Name = "label2";
            label2.Size = new Size(100, 21);
            label2.TabIndex = 9;
            label2.Text = "Total Doctors";
            // 
            // pictureBox5
            // 
            pictureBox5.Dock = DockStyle.Left;
            pictureBox5.Image = Properties.Resources.icons8_doctor_1004;
            pictureBox5.Location = new Point(0, 0);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(85, 116);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 8;
            pictureBox5.TabStop = false;
            // 
            // lblTotalDoctors
            // 
            lblTotalDoctors.AutoSize = true;
            lblTotalDoctors.Font = new Font("Segoe UI", 8F);
            lblTotalDoctors.Location = new Point(125, 71);
            lblTotalDoctors.Name = "lblTotalDoctors";
            lblTotalDoctors.Size = new Size(0, 21);
            lblTotalDoctors.TabIndex = 6;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(15, 185, 177);
            btnBack.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(952, 598);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(120, 48);
            btnBack.TabIndex = 17;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click_1;
            // 
            // AdminPanelForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1178, 669);
            Controls.Add(btnBack);
            Controls.Add(tabControl1);
            Controls.Add(label5);
            Controls.Add(panel4);
            Controls.Add(panel2);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Controls.Add(toppanel);
            Name = "AdminPanelForm";
            Text = "AdminPanelForm";
            Load += AdminPanelForm_Load;
            toppanel.ResumeLayout(false);
            toppanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDoctors).EndInit();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPatients).EndInit();
            tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAllAppointment).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel toppanel;
        private PictureBox pictureBox1;
        private Label lblAdmin;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private Panel panel5;
        private Button btnClear;
        private TextBox txtAvailableTime;
        private TextBox txtEnterSpecialization;
        private Label lblSpecialization;
        private Label label3;
        private TextBox txtEnterDoctorName;
        private Label lblDoctorName;
        private Button btnAddDoctor;
        private DataGridView dgvDoctors;
        private TabPage tabPage2;
        private DataGridView dgvPatients;
        private TabPage tabPage3;
        private DataGridView dgvAllAppointment;
        private Label label5;
        private Panel panel4;
        private PictureBox pictureBox2;
        private Label lblTotalPatients;
        private Panel panel2;
        private PictureBox pictureBox4;
        private Label lblTotalAppointments;
        private Panel panel3;
        private PictureBox pictureBox3;
        private Label lblToday;
        private Panel panel1;
        private PictureBox pictureBox5;
        private Label lblTotalDoctors;
        private DataGridViewTextBoxColumn colAllAppointmentName;
        private DataGridViewTextBoxColumn colAllAppointmentDate;
        private DataGridViewTextBoxColumn colAllAppointmentTime;
        private DataGridViewTextBoxColumn colAppointmentStatus;
        private DataGridViewTextBoxColumn colPatientId;
        private DataGridViewTextBoxColumn colPatientName;
        private DataGridViewTextBoxColumn colAppointmentDate;
        private DataGridViewTextBoxColumn colAppointmentTime;
        private DataGridViewTextBoxColumn colPatientEdit;
        private DataGridViewTextBoxColumn colRemove;
        private Button btnBack;
        private Label label1;
        private Label label4;
        private Label label6;
        private Label label2;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colspecialization;
        private DataGridViewTextBoxColumn colTime;
        private DataGridViewTextBoxColumn colEdit;
        private DataGridViewTextBoxColumn colDelete;
    }
}