namespace DoctorBookingSystem_visual_programming_.Forms
{
    partial class AdminLoginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminLoginForm));
            picAdminLogin = new PictureBox();
            txtPassword = new TextBox();
            btnAdminLogin = new Button();
            lnkForgotPassword = new LinkLabel();
            lblTitle = new Label();
            chkRememberMe = new CheckBox();
            txtUsername = new TextBox();
            ((System.ComponentModel.ISupportInitialize)picAdminLogin).BeginInit();
            SuspendLayout();
            // 
            // picAdminLogin
            // 
            picAdminLogin.Image = (Image)resources.GetObject("picAdminLogin.Image");
            picAdminLogin.Location = new Point(474, 26);
            picAdminLogin.Name = "picAdminLogin";
            picAdminLogin.Size = new Size(342, 571);
            picAdminLogin.SizeMode = PictureBoxSizeMode.Zoom;
            picAdminLogin.TabIndex = 25;
            picAdminLogin.TabStop = false;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Location = new Point(28, 268);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Password";
            txtPassword.Size = new Size(382, 31);
            txtPassword.TabIndex = 24;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnAdminLogin
            // 
            btnAdminLogin.BackColor = Color.FromArgb(15, 185, 177);
            btnAdminLogin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAdminLogin.ForeColor = Color.White;
            btnAdminLogin.Location = new Point(28, 407);
            btnAdminLogin.Name = "btnAdminLogin";
            btnAdminLogin.Size = new Size(382, 55);
            btnAdminLogin.TabIndex = 23;
            btnAdminLogin.Text = "Login";
            btnAdminLogin.UseVisualStyleBackColor = false;
            btnAdminLogin.Click += btnAdminLogin_Click_1;
            // 
            // lnkForgotPassword
            // 
            lnkForgotPassword.AutoSize = true;
            lnkForgotPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lnkForgotPassword.LinkColor = Color.FromArgb(15, 185, 177);
            lnkForgotPassword.Location = new Point(249, 338);
            lnkForgotPassword.Name = "lnkForgotPassword";
            lnkForgotPassword.Size = new Size(161, 25);
            lnkForgotPassword.TabIndex = 22;
            lnkForgotPassword.TabStop = true;
            lnkForgotPassword.Text = "Forgot Password?";
            lnkForgotPassword.LinkClicked += lnkForgotPassword_LinkClicked_1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(28, 101);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(382, 38);
            lblTitle.TabIndex = 21;
            lblTitle.Text = "DOCTOR BOOKING SYSTEM";
            // 
            // chkRememberMe
            // 
            chkRememberMe.AutoSize = true;
            chkRememberMe.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkRememberMe.Location = new Point(28, 338);
            chkRememberMe.Name = "chkRememberMe";
            chkRememberMe.Size = new Size(161, 29);
            chkRememberMe.TabIndex = 20;
            chkRememberMe.Text = "Remember me";
            chkRememberMe.UseVisualStyleBackColor = true;
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Location = new Point(28, 192);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Username";
            txtUsername.Size = new Size(382, 31);
            txtUsername.TabIndex = 19;
            // 
            // AdminLoginForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(845, 622);
            Controls.Add(picAdminLogin);
            Controls.Add(txtPassword);
            Controls.Add(btnAdminLogin);
            Controls.Add(lnkForgotPassword);
            Controls.Add(lblTitle);
            Controls.Add(chkRememberMe);
            Controls.Add(txtUsername);
            Name = "AdminLoginForm";
            Text = "AdminLoginForm";
            ((System.ComponentModel.ISupportInitialize)picAdminLogin).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picAdminLogin;
        private TextBox txtPassword;
        private Button btnAdminLogin;
        private LinkLabel lnkForgotPassword;
        private Label lblTitle;
        private CheckBox chkRememberMe;
        private TextBox txtUsername;
    }
}