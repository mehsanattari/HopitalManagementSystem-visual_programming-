namespace DoctorBookingSystem_visual_programming_.Forms
{
    partial class AppointmentForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AppointmentForm));
            panel1 = new Panel();
            txtReason = new TextBox();
            lblReason = new Label();
            dtpAppointmentDate = new DateTimePicker();
            cmbTime = new ComboBox();
            lblSelectTime = new Label();
            lblSelectDate = new Label();
            btnBookAppointment = new Button();
            cmbDoctors = new ComboBox();
            lblSelectDoctor = new Label();
            picAppointment = new PictureBox();
            lblAppointment = new Label();
            btnBack = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAppointment).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(txtReason);
            panel1.Controls.Add(lblReason);
            panel1.Controls.Add(dtpAppointmentDate);
            panel1.Controls.Add(cmbTime);
            panel1.Controls.Add(lblSelectTime);
            panel1.Controls.Add(lblSelectDate);
            panel1.Controls.Add(btnBookAppointment);
            panel1.Controls.Add(cmbDoctors);
            panel1.Controls.Add(lblSelectDoctor);
            panel1.Location = new Point(93, 90);
            panel1.Name = "panel1";
            panel1.Size = new Size(466, 520);
            panel1.TabIndex = 5;
            // 
            // txtReason
            // 
            txtReason.BorderStyle = BorderStyle.FixedSingle;
            txtReason.Location = new Point(18, 346);
            txtReason.Multiline = true;
            txtReason.Name = "txtReason";
            txtReason.Size = new Size(430, 68);
            txtReason.TabIndex = 8;
            // 
            // lblReason
            // 
            lblReason.AutoSize = true;
            lblReason.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblReason.Location = new Point(18, 306);
            lblReason.Name = "lblReason";
            lblReason.Size = new Size(74, 25);
            lblReason.TabIndex = 7;
            lblReason.Text = "Reason";
            // 
            // dtpAppointmentDate
            // 
            dtpAppointmentDate.Location = new Point(18, 165);
            dtpAppointmentDate.Name = "dtpAppointmentDate";
            dtpAppointmentDate.Size = new Size(430, 31);
            dtpAppointmentDate.TabIndex = 6;
            // 
            // cmbTime
            // 
            cmbTime.FormattingEnabled = true;
            cmbTime.Items.AddRange(new object[] { "09:00 AM-10:00 AM", "10:00 AM-11:00 AM", "11:00 AM-12:00 AM", "01:00 PM-02:00 PM" });
            cmbTime.Location = new Point(18, 258);
            cmbTime.Name = "cmbTime";
            cmbTime.Size = new Size(430, 33);
            cmbTime.TabIndex = 5;
            cmbTime.Text = "--Select Time--";
            // 
            // lblSelectTime
            // 
            lblSelectTime.AutoSize = true;
            lblSelectTime.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSelectTime.Location = new Point(16, 214);
            lblSelectTime.Name = "lblSelectTime";
            lblSelectTime.Size = new Size(110, 25);
            lblSelectTime.TabIndex = 4;
            lblSelectTime.Text = "Select Time";
            // 
            // lblSelectDate
            // 
            lblSelectDate.AutoSize = true;
            lblSelectDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSelectDate.Location = new Point(18, 126);
            lblSelectDate.Name = "lblSelectDate";
            lblSelectDate.Size = new Size(108, 25);
            lblSelectDate.TabIndex = 3;
            lblSelectDate.Text = "Select Date";
            // 
            // btnBookAppointment
            // 
            btnBookAppointment.BackColor = Color.FromArgb(15, 185, 177);
            btnBookAppointment.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnBookAppointment.ForeColor = Color.White;
            btnBookAppointment.Location = new Point(18, 440);
            btnBookAppointment.Name = "btnBookAppointment";
            btnBookAppointment.Size = new Size(430, 57);
            btnBookAppointment.TabIndex = 2;
            btnBookAppointment.Text = "Book Appointment";
            btnBookAppointment.UseVisualStyleBackColor = false;
            btnBookAppointment.Click += btnBookAppointment_Click_1;
            // 
            // cmbDoctors
            // 
            cmbDoctors.FormattingEnabled = true;
            cmbDoctors.Location = new Point(18, 75);
            cmbDoctors.Name = "cmbDoctors";
            cmbDoctors.Size = new Size(430, 33);
            cmbDoctors.TabIndex = 1;
            cmbDoctors.Text = "--Select Doctor--";
            cmbDoctors.SelectedIndexChanged += cmbDoctors_SelectedIndexChanged_1;
            // 
            // lblSelectDoctor
            // 
            lblSelectDoctor.AutoSize = true;
            lblSelectDoctor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSelectDoctor.Location = new Point(18, 36);
            lblSelectDoctor.Name = "lblSelectDoctor";
            lblSelectDoctor.Size = new Size(126, 25);
            lblSelectDoctor.TabIndex = 0;
            lblSelectDoctor.Text = "Select Doctor";
            // 
            // picAppointment
            // 
            picAppointment.Image = (Image)resources.GetObject("picAppointment.Image");
            picAppointment.Location = new Point(715, 34);
            picAppointment.Name = "picAppointment";
            picAppointment.Size = new Size(346, 489);
            picAppointment.SizeMode = PictureBoxSizeMode.Zoom;
            picAppointment.TabIndex = 4;
            picAppointment.TabStop = false;
            // 
            // lblAppointment
            // 
            lblAppointment.AutoSize = true;
            lblAppointment.Font = new Font("Segoe UI", 14F);
            lblAppointment.Location = new Point(93, 34);
            lblAppointment.Name = "lblAppointment";
            lblAppointment.Size = new Size(249, 38);
            lblAppointment.TabIndex = 3;
            lblAppointment.Text = "Book Appointment";
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(15, 185, 177);
            btnBack.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(945, 553);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(116, 57);
            btnBack.TabIndex = 9;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click_1;
            // 
            // AppointmentForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1178, 644);
            Controls.Add(btnBack);
            Controls.Add(panel1);
            Controls.Add(picAppointment);
            Controls.Add(lblAppointment);
            Name = "AppointmentForm";
            Text = "AppointmentForm";
            Load += AppointmentForm_Load_1;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picAppointment).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private TextBox txtReason;
        private Label lblReason;
        private DateTimePicker dtpAppointmentDate;
        private ComboBox cmbTime;
        private Label lblSelectTime;
        private Label lblSelectDate;
        private Button btnBookAppointment;
        private ComboBox cmbDoctors;
        private Label lblSelectDoctor;
        private PictureBox picAppointment;
        private Label lblAppointment;
        private Button btnBack;
    }
}