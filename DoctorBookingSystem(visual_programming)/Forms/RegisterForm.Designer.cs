namespace DoctorBookingSystem_visual_programming_.Forms
{
    partial class RegisterForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegisterForm));
            pictureBox1 = new PictureBox();
            lblAccount = new Label();
            txtConfirmPassword = new TextBox();
            txtPassword = new TextBox();
            txtEmail = new TextBox();
            chkTerms = new CheckBox();
            txtFullName = new TextBox();
            btnRegister = new Button();
            lnkLogin = new LinkLabel();
            lblTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(261, 18);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(195, 221);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 19;
            pictureBox1.TabStop = false;
            // 
            // lblAccount
            // 
            lblAccount.AutoSize = true;
            lblAccount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAccount.Location = new Point(145, 747);
            lblAccount.Name = "lblAccount";
            lblAccount.Size = new Size(230, 25);
            lblAccount.TabIndex = 18;
            lblAccount.Text = "Already have an account?";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
            txtConfirmPassword.Location = new Point(145, 548);
            txtConfirmPassword.MinimumSize = new Size(280, 40);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PlaceholderText = "Confirm Password";
            txtConfirmPassword.Size = new Size(500, 40);
            txtConfirmPassword.TabIndex = 17;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Location = new Point(145, 485);
            txtPassword.MinimumSize = new Size(280, 40);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Password";
            txtPassword.Size = new Size(500, 40);
            txtPassword.TabIndex = 16;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Location = new Point(145, 420);
            txtEmail.MinimumSize = new Size(280, 40);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Email";
            txtEmail.Size = new Size(500, 40);
            txtEmail.TabIndex = 15;
            // 
            // chkTerms
            // 
            chkTerms.AutoSize = true;
            chkTerms.BackColor = Color.White;
            chkTerms.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkTerms.Location = new Point(145, 606);
            chkTerms.Name = "chkTerms";
            chkTerms.Size = new Size(337, 29);
            chkTerms.TabIndex = 14;
            chkTerms.Text = "I agree to the terms and conditions";
            chkTerms.UseVisualStyleBackColor = false;
            // 
            // txtFullName
            // 
            txtFullName.BorderStyle = BorderStyle.FixedSingle;
            txtFullName.Location = new Point(145, 353);
            txtFullName.MinimumSize = new Size(280, 40);
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "Full Name";
            txtFullName.Size = new Size(500, 40);
            txtFullName.TabIndex = 13;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(15, 185, 177);
            btnRegister.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(145, 671);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(500, 52);
            btnRegister.TabIndex = 12;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click_1;
            // 
            // lnkLogin
            // 
            lnkLogin.AutoSize = true;
            lnkLogin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lnkLogin.LinkColor = Color.FromArgb(15, 185, 177);
            lnkLogin.Location = new Point(381, 747);
            lnkLogin.Name = "lnkLogin";
            lnkLogin.Size = new Size(59, 25);
            lnkLogin.TabIndex = 11;
            lnkLogin.TabStop = true;
            lnkLogin.Text = "Login";
            lnkLogin.LinkClicked += lnkLogin_LinkClicked_1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(214, 256);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(284, 38);
            lblTitle.TabIndex = 10;
            lblTitle.Text = "Create Your Account";
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(791, 791);
            Controls.Add(pictureBox1);
            Controls.Add(lblAccount);
            Controls.Add(txtConfirmPassword);
            Controls.Add(txtPassword);
            Controls.Add(txtEmail);
            Controls.Add(chkTerms);
            Controls.Add(txtFullName);
            Controls.Add(btnRegister);
            Controls.Add(lnkLogin);
            Controls.Add(lblTitle);
            Name = "RegisterForm";
            Text = "RegisterForm";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label lblAccount;
        private TextBox txtConfirmPassword;
        private TextBox txtPassword;
        private TextBox txtEmail;
        private CheckBox chkTerms;
        private TextBox txtFullName;
        private Button btnRegister;
        private LinkLabel lnkLogin;
        private Label lblTitle;
    }
}