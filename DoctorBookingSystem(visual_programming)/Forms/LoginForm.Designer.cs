namespace DoctorBookingSystem_visual_programming_.Forms
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            lnkAdminLogin = new LinkLabel();
            picLogin = new PictureBox();
            lblAccount = new Label();
            lnkRegister = new LinkLabel();
            txtPassword = new TextBox();
            btnLogin = new Button();
            lnkForgotPassword = new LinkLabel();
            lblTitle = new Label();
            chkRememberMe = new CheckBox();
            txtEmail = new TextBox();
            ((System.ComponentModel.ISupportInitialize)picLogin).BeginInit();
            SuspendLayout();
            // 
            // lnkAdminLogin
            // 
            lnkAdminLogin.AutoSize = true;
            lnkAdminLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lnkAdminLogin.LinkColor = Color.FromArgb(15, 185, 177);
            lnkAdminLogin.Location = new Point(28, 534);
            lnkAdminLogin.Name = "lnkAdminLogin";
            lnkAdminLogin.Size = new Size(144, 30);
            lnkAdminLogin.TabIndex = 19;
            lnkAdminLogin.TabStop = true;
            lnkAdminLogin.Text = "Admin Login";
            lnkAdminLogin.LinkClicked += lnkAdminLogin_LinkClicked_1;
            // 
            // picLogin
            // 
            picLogin.Image = (Image)resources.GetObject("picLogin.Image");
            picLogin.Location = new Point(474, 26);
            picLogin.Name = "picLogin";
            picLogin.Size = new Size(342, 571);
            picLogin.SizeMode = PictureBoxSizeMode.Zoom;
            picLogin.TabIndex = 18;
            picLogin.TabStop = false;
            // 
            // lblAccount
            // 
            lblAccount.AutoSize = true;
            lblAccount.Location = new Point(28, 486);
            lblAccount.Name = "lblAccount";
            lblAccount.Size = new Size(197, 25);
            lblAccount.TabIndex = 17;
            lblAccount.Text = "Don't have an account?";
            // 
            // lnkRegister
            // 
            lnkRegister.ActiveLinkColor = Color.Red;
            lnkRegister.AutoSize = true;
            lnkRegister.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lnkRegister.LinkColor = Color.FromArgb(15, 185, 177);
            lnkRegister.Location = new Point(249, 486);
            lnkRegister.Name = "lnkRegister";
            lnkRegister.Size = new Size(82, 25);
            lnkRegister.TabIndex = 16;
            lnkRegister.TabStop = true;
            lnkRegister.Text = "Register";
            lnkRegister.LinkClicked += lnkRegister_LinkClicked_1;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Location = new Point(28, 268);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Password";
            txtPassword.Size = new Size(382, 31);
            txtPassword.TabIndex = 15;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(15, 185, 177);
            btnLogin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(28, 407);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(382, 55);
            btnLogin.TabIndex = 14;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click_1;
            // 
            // lnkForgotPassword
            // 
            lnkForgotPassword.AutoSize = true;
            lnkForgotPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lnkForgotPassword.LinkColor = Color.FromArgb(15, 185, 177);
            lnkForgotPassword.Location = new Point(249, 338);
            lnkForgotPassword.Name = "lnkForgotPassword";
            lnkForgotPassword.Size = new Size(161, 25);
            lnkForgotPassword.TabIndex = 13;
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
            lblTitle.TabIndex = 12;
            lblTitle.Text = "DOCTOR BOOKING SYSTEM";
            // 
            // chkRememberMe
            // 
            chkRememberMe.AutoSize = true;
            chkRememberMe.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkRememberMe.Location = new Point(28, 338);
            chkRememberMe.Name = "chkRememberMe";
            chkRememberMe.Size = new Size(161, 29);
            chkRememberMe.TabIndex = 11;
            chkRememberMe.Text = "Remember me";
            chkRememberMe.UseVisualStyleBackColor = true;
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Location = new Point(28, 192);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Email";
            txtEmail.Size = new Size(382, 31);
            txtEmail.TabIndex = 10;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(845, 622);
            Controls.Add(lnkAdminLogin);
            Controls.Add(picLogin);
            Controls.Add(lblAccount);
            Controls.Add(lnkRegister);
            Controls.Add(txtPassword);
            Controls.Add(btnLogin);
            Controls.Add(lnkForgotPassword);
            Controls.Add(lblTitle);
            Controls.Add(chkRememberMe);
            Controls.Add(txtEmail);
            Name = "LoginForm";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)picLogin).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private LinkLabel lnkAdminLogin;
        private PictureBox picLogin;
        private Label lblAccount;
        private LinkLabel lnkRegister;
        private TextBox txtPassword;
        private Button btnLogin;
        private LinkLabel lnkForgotPassword;
        private Label lblTitle;
        private CheckBox chkRememberMe;
        private TextBox txtEmail;
    }
}
