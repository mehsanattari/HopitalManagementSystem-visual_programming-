namespace DoctorBookingSystem_visual_programming_.Forms
{
    partial class DoctorListForm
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
            dgvDoctors = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colSpecialization = new DataGridViewTextBoxColumn();
            colAvailableTime = new DataGridViewTextBoxColumn();
            btnSearch = new Button();
            txtSearchDoctor = new TextBox();
            lblDoctorList = new Label();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDoctors).BeginInit();
            SuspendLayout();
            // 
            // dgvDoctors
            // 
            dgvDoctors.BackgroundColor = Color.White;
            dgvDoctors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDoctors.Columns.AddRange(new DataGridViewColumn[] { colId, colName, colSpecialization, colAvailableTime });
            dgvDoctors.Location = new Point(79, 254);
            dgvDoctors.Name = "dgvDoctors";
            dgvDoctors.RowHeadersWidth = 62;
            dgvDoctors.Size = new Size(1020, 321);
            dgvDoctors.TabIndex = 11;
            // 
            // colId
            // 
            colId.HeaderText = "ID";
            colId.MinimumWidth = 8;
            colId.Name = "colId";
            colId.Width = 150;
            // 
            // colName
            // 
            colName.HeaderText = "Name";
            colName.MinimumWidth = 8;
            colName.Name = "colName";
            colName.Width = 150;
            // 
            // colSpecialization
            // 
            colSpecialization.HeaderText = "Specialization";
            colSpecialization.MinimumWidth = 8;
            colSpecialization.Name = "colSpecialization";
            colSpecialization.Width = 150;
            // 
            // colAvailableTime
            // 
            colAvailableTime.HeaderText = "Available Time";
            colAvailableTime.MinimumWidth = 8;
            colAvailableTime.Name = "colAvailableTime";
            colAvailableTime.Width = 200;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(15, 185, 177);
            btnSearch.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(894, 166);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(205, 49);
            btnSearch.TabIndex = 10;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click_1;
            // 
            // txtSearchDoctor
            // 
            txtSearchDoctor.BorderStyle = BorderStyle.FixedSingle;
            txtSearchDoctor.Location = new Point(79, 177);
            txtSearchDoctor.Name = "txtSearchDoctor";
            txtSearchDoctor.PlaceholderText = "Search by name / Specialization";
            txtSearchDoctor.Size = new Size(646, 31);
            txtSearchDoctor.TabIndex = 9;
            txtSearchDoctor.KeyPress += txtSearchDoctor_KeyPress_1;
            // 
            // lblDoctorList
            // 
            lblDoctorList.AutoSize = true;
            lblDoctorList.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblDoctorList.Location = new Point(79, 80);
            lblDoctorList.Name = "lblDoctorList";
            lblDoctorList.Size = new Size(172, 38);
            lblDoctorList.TabIndex = 7;
            lblDoctorList.Text = "Doctors List";
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(15, 185, 177);
            btnBack.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(965, 581);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(134, 49);
            btnBack.TabIndex = 12;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click_1;
            // 
            // DoctorListForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1178, 644);
            Controls.Add(btnBack);
            Controls.Add(dgvDoctors);
            Controls.Add(btnSearch);
            Controls.Add(txtSearchDoctor);
            Controls.Add(lblDoctorList);
            Name = "DoctorListForm";
            Text = "DoctorListForm";
            Load += DoctorListForm_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvDoctors).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvDoctors;
        private Button btnSearch;
        private TextBox txtSearchDoctor;
        private Label lblDoctorList;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colSpecialization;
        private DataGridViewTextBoxColumn colAvailableTime;
        private Button btnBack;
    }
}