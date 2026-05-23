namespace DoctorBookingSystem_visual_programming_.Forms
{
    partial class DashboardForm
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
            panel1 = new Panel();
            q4panel = new Panel();
            i7_pictureBox = new PictureBox();
            lblAdminPanel = new Label();
            picDashboard = new PictureBox();
            lblQuickActions = new Label();
            lblWelcome = new Label();
            q2panel = new Panel();
            i5_pictureBox = new PictureBox();
            lblQuickAppointments = new Label();
            q3panel = new Panel();
            i6_pictureBox = new PictureBox();
            lblQuickBookAppointment = new Label();
            q1panel = new Panel();
            lblViewDoctors = new Label();
            i4_pictureBox = new PictureBox();
            c1_panel = new Panel();
            i1_pictureBox = new PictureBox();
            lblTotalDoctors = new Label();
            c3_panel = new Panel();
            lblMyAppointments = new Label();
            i3_pictureBox = new PictureBox();
            c2_panel = new Panel();
            i2_pictureBox = new PictureBox();
            lblUpcoming = new Label();
            panel3 = new Panel();
            lblDashboard = new Label();
            btnLogout = new Button();
            btnAdmin = new Button();
            btnDashboard = new Button();
            btnMyAppointments = new Button();
            btnBookAppointment = new Button();
            btnDoctors = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            panel1.SuspendLayout();
            q4panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)i7_pictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picDashboard).BeginInit();
            q2panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)i5_pictureBox).BeginInit();
            q3panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)i6_pictureBox).BeginInit();
            q1panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)i4_pictureBox).BeginInit();
            c1_panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)i1_pictureBox).BeginInit();
            c3_panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)i3_pictureBox).BeginInit();
            c2_panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)i2_pictureBox).BeginInit();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(q4panel);
            panel1.Controls.Add(picDashboard);
            panel1.Controls.Add(lblQuickActions);
            panel1.Controls.Add(lblWelcome);
            panel1.Controls.Add(q2panel);
            panel1.Controls.Add(q3panel);
            panel1.Controls.Add(q1panel);
            panel1.Controls.Add(c1_panel);
            panel1.Controls.Add(c3_panel);
            panel1.Controls.Add(c2_panel);
            panel1.Controls.Add(panel3);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1344, 712);
            panel1.TabIndex = 0;
            // 
            // q4panel
            // 
            q4panel.BackColor = Color.FromArgb(245, 247, 250);
            q4panel.Controls.Add(i7_pictureBox);
            q4panel.Controls.Add(lblAdminPanel);
            q4panel.Location = new Point(810, 445);
            q4panel.Name = "q4panel";
            q4panel.Size = new Size(145, 160);
            q4panel.TabIndex = 12;
            q4panel.Click += q4panel_Click_1;
            // 
            // i7_pictureBox
            // 
            i7_pictureBox.Dock = DockStyle.Top;
            i7_pictureBox.Image = Properties.Resources.icons8_admin_100;
            i7_pictureBox.Location = new Point(0, 0);
            i7_pictureBox.Name = "i7_pictureBox";
            i7_pictureBox.Size = new Size(145, 75);
            i7_pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            i7_pictureBox.TabIndex = 7;
            i7_pictureBox.TabStop = false;
            // 
            // lblAdminPanel
            // 
            lblAdminPanel.AutoSize = true;
            lblAdminPanel.Location = new Point(37, 92);
            lblAdminPanel.Name = "lblAdminPanel";
            lblAdminPanel.Size = new Size(65, 50);
            lblAdminPanel.TabIndex = 8;
            lblAdminPanel.Text = "Admin\r\nPanel";
            lblAdminPanel.TextAlign = ContentAlignment.TopCenter;
            lblAdminPanel.Click += lblAdminPanel_Click;
            // 
            // picDashboard
            // 
            picDashboard.Image = Properties.Resources.Thermometer_rafiki;
            picDashboard.Location = new Point(1014, 373);
            picDashboard.Name = "picDashboard";
            picDashboard.Size = new Size(307, 303);
            picDashboard.SizeMode = PictureBoxSizeMode.Zoom;
            picDashboard.TabIndex = 15;
            picDashboard.TabStop = false;
            // 
            // lblQuickActions
            // 
            lblQuickActions.AutoSize = true;
            lblQuickActions.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblQuickActions.Location = new Point(234, 355);
            lblQuickActions.Name = "lblQuickActions";
            lblQuickActions.Size = new Size(155, 30);
            lblQuickActions.TabIndex = 14;
            lblQuickActions.Text = "Quick Actions";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblWelcome.Location = new Point(234, 65);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(253, 45);
            lblWelcome.TabIndex = 13;
            lblWelcome.Text = "Welcome, User!";
            // 
            // q2panel
            // 
            q2panel.BackColor = Color.FromArgb(245, 247, 250);
            q2panel.Controls.Add(i5_pictureBox);
            q2panel.Controls.Add(lblQuickAppointments);
            q2panel.Location = new Point(426, 445);
            q2panel.Name = "q2panel";
            q2panel.Size = new Size(145, 160);
            q2panel.TabIndex = 9;
            q2panel.Click += q2panel_Click_1;
            // 
            // i5_pictureBox
            // 
            i5_pictureBox.Dock = DockStyle.Top;
            i5_pictureBox.Image = Properties.Resources.icons8_appointment_100;
            i5_pictureBox.Location = new Point(0, 0);
            i5_pictureBox.Name = "i5_pictureBox";
            i5_pictureBox.Size = new Size(145, 75);
            i5_pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            i5_pictureBox.TabIndex = 9;
            i5_pictureBox.TabStop = false;
            // 
            // lblQuickAppointments
            // 
            lblQuickAppointments.AutoSize = true;
            lblQuickAppointments.Location = new Point(11, 92);
            lblQuickAppointments.Name = "lblQuickAppointments";
            lblQuickAppointments.Size = new Size(131, 50);
            lblQuickAppointments.TabIndex = 8;
            lblQuickAppointments.Text = "My\r\nAppointments ";
            lblQuickAppointments.TextAlign = ContentAlignment.TopCenter;
            lblQuickAppointments.Click += lblQuickAppointments_Click;
            // 
            // q3panel
            // 
            q3panel.BackColor = Color.FromArgb(245, 247, 250);
            q3panel.Controls.Add(i6_pictureBox);
            q3panel.Controls.Add(lblQuickBookAppointment);
            q3panel.Location = new Point(620, 445);
            q3panel.Name = "q3panel";
            q3panel.Size = new Size(145, 160);
            q3panel.TabIndex = 10;
            q3panel.Click += q3panel_Click_1;
            // 
            // i6_pictureBox
            // 
            i6_pictureBox.Dock = DockStyle.Top;
            i6_pictureBox.Image = Properties.Resources.icons8_calendar_plus_1001;
            i6_pictureBox.Location = new Point(0, 0);
            i6_pictureBox.Name = "i6_pictureBox";
            i6_pictureBox.Size = new Size(145, 75);
            i6_pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            i6_pictureBox.TabIndex = 8;
            i6_pictureBox.TabStop = false;
            // 
            // lblQuickBookAppointment
            // 
            lblQuickBookAppointment.AutoSize = true;
            lblQuickBookAppointment.Location = new Point(3, 92);
            lblQuickBookAppointment.Name = "lblQuickBookAppointment";
            lblQuickBookAppointment.Size = new Size(126, 50);
            lblQuickBookAppointment.TabIndex = 7;
            lblQuickBookAppointment.Text = "Book\r\nAppointments";
            lblQuickBookAppointment.TextAlign = ContentAlignment.TopCenter;
            lblQuickBookAppointment.Click += lblQuickBookAppointment_Click;
            // 
            // q1panel
            // 
            q1panel.BackColor = Color.FromArgb(245, 247, 250);
            q1panel.Controls.Add(lblViewDoctors);
            q1panel.Controls.Add(i4_pictureBox);
            q1panel.Location = new Point(234, 445);
            q1panel.Name = "q1panel";
            q1panel.Size = new Size(145, 160);
            q1panel.TabIndex = 11;
            q1panel.Click += q1panel_Click_1;
            // 
            // lblViewDoctors
            // 
            lblViewDoctors.AutoSize = true;
            lblViewDoctors.Location = new Point(30, 92);
            lblViewDoctors.Name = "lblViewDoctors";
            lblViewDoctors.Size = new Size(75, 50);
            lblViewDoctors.TabIndex = 6;
            lblViewDoctors.Text = "View\r\nDoctors";
            lblViewDoctors.TextAlign = ContentAlignment.TopCenter;
            lblViewDoctors.Click += lblViewDoctors_Click;
            // 
            // i4_pictureBox
            // 
            i4_pictureBox.Dock = DockStyle.Top;
            i4_pictureBox.Image = Properties.Resources.icons8_doctor_100;
            i4_pictureBox.Location = new Point(0, 0);
            i4_pictureBox.Name = "i4_pictureBox";
            i4_pictureBox.Size = new Size(145, 75);
            i4_pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            i4_pictureBox.TabIndex = 6;
            i4_pictureBox.TabStop = false;
            // 
            // c1_panel
            // 
            c1_panel.BackColor = Color.FromArgb(245, 247, 250);
            c1_panel.Controls.Add(label1);
            c1_panel.Controls.Add(i1_pictureBox);
            c1_panel.Controls.Add(lblTotalDoctors);
            c1_panel.Location = new Point(234, 177);
            c1_panel.Name = "c1_panel";
            c1_panel.Size = new Size(220, 100);
            c1_panel.TabIndex = 7;
            // 
            // i1_pictureBox
            // 
            i1_pictureBox.Dock = DockStyle.Left;
            i1_pictureBox.Image = Properties.Resources.icons8_medical_100;
            i1_pictureBox.Location = new Point(0, 0);
            i1_pictureBox.Name = "i1_pictureBox";
            i1_pictureBox.Size = new Size(60, 100);
            i1_pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            i1_pictureBox.TabIndex = 6;
            i1_pictureBox.TabStop = false;
            // 
            // lblTotalDoctors
            // 
            lblTotalDoctors.AutoSize = true;
            lblTotalDoctors.Font = new Font("Segoe UI", 9F);
            lblTotalDoctors.Location = new Point(66, 51);
            lblTotalDoctors.Name = "lblTotalDoctors";
            lblTotalDoctors.Size = new Size(117, 25);
            lblTotalDoctors.TabIndex = 5;
            lblTotalDoctors.Text = "Total Doctors";
            // 
            // c3_panel
            // 
            c3_panel.BackColor = Color.FromArgb(245, 247, 250);
            c3_panel.Controls.Add(label3);
            c3_panel.Controls.Add(lblMyAppointments);
            c3_panel.Controls.Add(i3_pictureBox);
            c3_panel.Location = new Point(922, 177);
            c3_panel.Name = "c3_panel";
            c3_panel.Size = new Size(220, 100);
            c3_panel.TabIndex = 8;
            // 
            // lblMyAppointments
            // 
            lblMyAppointments.AutoSize = true;
            lblMyAppointments.Font = new Font("Segoe UI", 9F);
            lblMyAppointments.Location = new Point(61, 51);
            lblMyAppointments.Name = "lblMyAppointments";
            lblMyAppointments.Size = new Size(156, 25);
            lblMyAppointments.TabIndex = 7;
            lblMyAppointments.Text = "My Appointments";
            // 
            // i3_pictureBox
            // 
            i3_pictureBox.Dock = DockStyle.Left;
            i3_pictureBox.Image = Properties.Resources.icons8_user_100;
            i3_pictureBox.Location = new Point(0, 0);
            i3_pictureBox.Name = "i3_pictureBox";
            i3_pictureBox.Size = new Size(60, 100);
            i3_pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            i3_pictureBox.TabIndex = 7;
            i3_pictureBox.TabStop = false;
            // 
            // c2_panel
            // 
            c2_panel.BackColor = Color.FromArgb(245, 247, 250);
            c2_panel.Controls.Add(label2);
            c2_panel.Controls.Add(i2_pictureBox);
            c2_panel.Controls.Add(lblUpcoming);
            c2_panel.Location = new Point(557, 177);
            c2_panel.Name = "c2_panel";
            c2_panel.Size = new Size(220, 100);
            c2_panel.TabIndex = 6;
            // 
            // i2_pictureBox
            // 
            i2_pictureBox.Dock = DockStyle.Left;
            i2_pictureBox.Image = Properties.Resources.icons8_calendar_plus_100;
            i2_pictureBox.Location = new Point(0, 0);
            i2_pictureBox.Name = "i2_pictureBox";
            i2_pictureBox.Size = new Size(60, 100);
            i2_pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            i2_pictureBox.TabIndex = 5;
            i2_pictureBox.TabStop = false;
            // 
            // lblUpcoming
            // 
            lblUpcoming.AutoSize = true;
            lblUpcoming.Font = new Font("Segoe UI", 9F);
            lblUpcoming.Location = new Point(75, 51);
            lblUpcoming.Name = "lblUpcoming";
            lblUpcoming.Size = new Size(95, 25);
            lblUpcoming.TabIndex = 6;
            lblUpcoming.Text = "Upcoming";
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(10, 163, 156);
            panel3.Controls.Add(lblDashboard);
            panel3.Controls.Add(btnLogout);
            panel3.Controls.Add(btnAdmin);
            panel3.Controls.Add(btnDashboard);
            panel3.Controls.Add(btnMyAppointments);
            panel3.Controls.Add(btnBookAppointment);
            panel3.Controls.Add(btnDoctors);
            panel3.Dock = DockStyle.Left;
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(220, 712);
            panel3.TabIndex = 2;
            // 
            // lblDashboard
            // 
            lblDashboard.AutoSize = true;
            lblDashboard.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDashboard.ForeColor = Color.White;
            lblDashboard.Location = new Point(35, 14);
            lblDashboard.MaximumSize = new Size(230, 60);
            lblDashboard.Name = "lblDashboard";
            lblDashboard.Size = new Size(138, 32);
            lblDashboard.TabIndex = 7;
            lblDashboard.Text = "Dashboard";
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(15, 185, 175);
            btnLogout.Font = new Font("Segoe UI", 10F);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(0, 649);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(220, 50);
            btnLogout.TabIndex = 11;
            btnLogout.Text = "\u23fbLog Out";
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click_1;
            // 
            // btnAdmin
            // 
            btnAdmin.BackColor = Color.FromArgb(15, 185, 175);
            btnAdmin.Font = new Font("Segoe UI", 10F);
            btnAdmin.ForeColor = Color.White;
            btnAdmin.Location = new Point(0, 430);
            btnAdmin.Name = "btnAdmin";
            btnAdmin.Size = new Size(220, 50);
            btnAdmin.TabIndex = 13;
            btnAdmin.Text = "🛡️Admin";
            btnAdmin.TextAlign = ContentAlignment.MiddleLeft;
            btnAdmin.UseVisualStyleBackColor = false;
            btnAdmin.Click += btnAdmin_Click_1;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(15, 185, 175);
            btnDashboard.Font = new Font("Segoe UI", 10F);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.ImageAlign = ContentAlignment.MiddleLeft;
            btnDashboard.Location = new Point(0, 104);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(220, 50);
            btnDashboard.TabIndex = 8;
            btnDashboard.Text = "🏠Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click_1;
            // 
            // btnMyAppointments
            // 
            btnMyAppointments.BackColor = Color.FromArgb(15, 185, 175);
            btnMyAppointments.Font = new Font("Segoe UI", 10F);
            btnMyAppointments.ForeColor = Color.White;
            btnMyAppointments.Location = new Point(0, 260);
            btnMyAppointments.Name = "btnMyAppointments";
            btnMyAppointments.Size = new Size(220, 50);
            btnMyAppointments.TabIndex = 12;
            btnMyAppointments.Text = "🗓️My Appointment";
            btnMyAppointments.TextAlign = ContentAlignment.MiddleLeft;
            btnMyAppointments.UseVisualStyleBackColor = false;
            btnMyAppointments.Click += btnMyAppointments_Click_1;
            // 
            // btnBookAppointment
            // 
            btnBookAppointment.BackColor = Color.FromArgb(15, 185, 175);
            btnBookAppointment.Font = new Font("Segoe UI", 10F);
            btnBookAppointment.ForeColor = Color.White;
            btnBookAppointment.Location = new Point(0, 345);
            btnBookAppointment.Name = "btnBookAppointment";
            btnBookAppointment.Size = new Size(220, 50);
            btnBookAppointment.TabIndex = 10;
            btnBookAppointment.Text = "📅Book Appointment";
            btnBookAppointment.TextAlign = ContentAlignment.MiddleLeft;
            btnBookAppointment.UseVisualStyleBackColor = false;
            btnBookAppointment.Click += btnBookAppointment_Click_1;
            // 
            // btnDoctors
            // 
            btnDoctors.BackColor = Color.FromArgb(15, 185, 175);
            btnDoctors.Font = new Font("Segoe UI", 10F);
            btnDoctors.ForeColor = Color.White;
            btnDoctors.Location = new Point(0, 177);
            btnDoctors.Name = "btnDoctors";
            btnDoctors.Size = new Size(220, 50);
            btnDoctors.TabIndex = 9;
            btnDoctors.Text = "👨‍⚕️Doctors";
            btnDoctors.TextAlign = ContentAlignment.MiddleLeft;
            btnDoctors.UseVisualStyleBackColor = false;
            btnDoctors.Click += btnDoctors_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F);
            label1.Location = new Point(62, 16);
            label1.Name = "label1";
            label1.Size = new Size(117, 25);
            label1.TabIndex = 7;
            label1.Text = "Total Doctors";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F);
            label2.Location = new Point(75, 16);
            label2.Name = "label2";
            label2.Size = new Size(95, 25);
            label2.TabIndex = 7;
            label2.Text = "Upcoming";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F);
            label3.Location = new Point(61, 16);
            label3.Name = "label3";
            label3.Size = new Size(156, 25);
            label3.TabIndex = 8;
            label3.Text = "My Appointments";
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1344, 712);
            Controls.Add(panel1);
            Name = "DashboardForm";
            Text = "DashboardForm";
            Load += DashboardForm_Load_1;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            q4panel.ResumeLayout(false);
            q4panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)i7_pictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)picDashboard).EndInit();
            q2panel.ResumeLayout(false);
            q2panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)i5_pictureBox).EndInit();
            q3panel.ResumeLayout(false);
            q3panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)i6_pictureBox).EndInit();
            q1panel.ResumeLayout(false);
            q1panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)i4_pictureBox).EndInit();
            c1_panel.ResumeLayout(false);
            c1_panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)i1_pictureBox).EndInit();
            c3_panel.ResumeLayout(false);
            c3_panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)i3_pictureBox).EndInit();
            c2_panel.ResumeLayout(false);
            c2_panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)i2_pictureBox).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel q4panel;
        private PictureBox i7_pictureBox;
        private Label lblAdminPanel;
        private PictureBox picDashboard;
        private Label lblQuickActions;
        private Label lblWelcome;
        private Panel q2panel;
        private PictureBox i5_pictureBox;
        private Label lblQuickAppointments;
        private Panel q3panel;
        private PictureBox i6_pictureBox;
        private Label lblQuickBookAppointment;
        private Panel q1panel;
        private PictureBox i4_pictureBox;
        private Panel c1_panel;
        private PictureBox i1_pictureBox;
        private Label lblTotalDoctors;
        private Panel c3_panel;
        private Label lblMyAppointments;
        private PictureBox i3_pictureBox;
        private Panel c2_panel;
        private PictureBox i2_pictureBox;
        private Label lblUpcoming;
        private Panel panel3;
        private Label lblDashboard;
        private Button btnLogout;
        private Button btnAdmin;
        private Button btnDashboard;
        private Button btnMyAppointments;
        private Button btnBookAppointment;
        private Button btnDoctors;
        private Label lblViewDoctors;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}