namespace EfCoreWinFormsApp
{
    partial class Login
    {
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
            lblWelcome = new Label();
            lblCompany = new Label();
            txtUsername = new TextBox();
            underlineUsername = new Panel();
            txtPassword = new TextBox();
            underlinePassword = new Panel();
            btnLogin = new Button();
            btnCancel = new Button();
            lblDeveloper = new Label();
            picUserPhoto = new PictureBox();
            panelBackground = new Panel();
            panelCard = new Panel();
            ((System.ComponentModel.ISupportInitialize)picUserPhoto).BeginInit();
            panelBackground.SuspendLayout();
            panelCard.SuspendLayout();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(34, 34, 34);
            lblWelcome.Location = new Point(28, 21);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(179, 32);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome back";
            // 
            // lblCompany
            // 
            lblCompany.AutoSize = true;
            lblCompany.Font = new Font("Segoe UI", 9F);
            lblCompany.ForeColor = Color.FromArgb(110, 118, 125);
            lblCompany.Location = new Point(30, 56);
            lblCompany.Name = "lblCompany";
            lblCompany.Size = new Size(215, 15);
            lblCompany.TabIndex = 1;
            lblCompany.Text = "Sign in to continue to DPDS application";
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.White;
            txtUsername.BorderStyle = BorderStyle.None;
            txtUsername.Font = new Font("Segoe UI", 11F);
            txtUsername.ForeColor = Color.FromArgb(34, 34, 34);
            txtUsername.Location = new Point(30, 90);
            txtUsername.Margin = new Padding(3, 2, 3, 2);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Username or email";
            txtUsername.Size = new Size(392, 20);
            txtUsername.TabIndex = 2;
            txtUsername.TextChanged += txtUsername_TextChanged_1;
            // 
            // underlineUsername
            // 
            underlineUsername.BackColor = Color.FromArgb(230, 230, 230);
            underlineUsername.Location = new Point(30, 109);
            underlineUsername.Margin = new Padding(3, 2, 3, 2);
            underlineUsername.Name = "underlineUsername";
            underlineUsername.Size = new Size(392, 2);
            underlineUsername.TabIndex = 3;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.ForeColor = Color.FromArgb(34, 34, 34);
            txtPassword.Location = new Point(30, 128);
            txtPassword.Margin = new Padding(3, 2, 3, 2);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Password";
            txtPassword.Size = new Size(392, 20);
            txtPassword.TabIndex = 4;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // underlinePassword
            // 
            underlinePassword.BackColor = Color.FromArgb(230, 230, 230);
            underlinePassword.Location = new Point(30, 146);
            underlinePassword.Margin = new Padding(3, 2, 3, 2);
            underlinePassword.Name = "underlinePassword";
            underlinePassword.Size = new Size(392, 2);
            underlinePassword.TabIndex = 5;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(45, 137, 239);
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 11F);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(30, 165);
            btnLogin.Margin = new Padding(3, 2, 3, 2);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(189, 32);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "Sign in";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(245, 246, 248);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 11F);
            btnCancel.ForeColor = Color.FromArgb(34, 34, 34);
            btnCancel.Location = new Point(233, 165);
            btnCancel.Margin = new Padding(3, 2, 3, 2);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(189, 32);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // lblDeveloper
            // 
            lblDeveloper.AutoSize = true;
            lblDeveloper.Font = new Font("Segoe UI", 8F);
            lblDeveloper.ForeColor = Color.FromArgb(160, 160, 160);
            lblDeveloper.Location = new Point(30, 214);
            lblDeveloper.Name = "lblDeveloper";
            lblDeveloper.Size = new Size(224, 13);
            lblDeveloper.TabIndex = 8;
            lblDeveloper.Text = "Developed by EMMS Tech Sdn Bhd © 2025";
            // 
            // picUserPhoto
            // 
            picUserPhoto.BackColor = Color.White;
            picUserPhoto.BorderStyle = BorderStyle.FixedSingle;
            picUserPhoto.Location = new Point(360, 8);
            picUserPhoto.Margin = new Padding(3, 2, 3, 2);
            picUserPhoto.Name = "picUserPhoto";
            picUserPhoto.Size = new Size(83, 78);
            picUserPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            picUserPhoto.TabIndex = 9;
            picUserPhoto.TabStop = false;
            // 
            // panelBackground
            // 
            panelBackground.BackColor = Color.FromArgb(243, 246, 250);
            panelBackground.Controls.Add(panelCard);
            panelBackground.Dock = DockStyle.Fill;
            panelBackground.Location = new Point(0, 0);
            panelBackground.Margin = new Padding(3, 2, 3, 2);
            panelBackground.Name = "panelBackground";
            panelBackground.Size = new Size(640, 362);
            panelBackground.TabIndex = 0;
            // 
            // panelCard
            // 
            panelCard.BackColor = Color.White;
            panelCard.Controls.Add(picUserPhoto);
            panelCard.Controls.Add(lblDeveloper);
            panelCard.Controls.Add(btnCancel);
            panelCard.Controls.Add(btnLogin);
            panelCard.Controls.Add(underlinePassword);
            panelCard.Controls.Add(txtPassword);
            panelCard.Controls.Add(underlineUsername);
            panelCard.Controls.Add(txtUsername);
            panelCard.Controls.Add(lblCompany);
            panelCard.Controls.Add(lblWelcome);
            panelCard.Location = new Point(93, 57);
            panelCard.Margin = new Padding(3, 2, 3, 2);
            panelCard.Name = "panelCard";
            panelCard.Size = new Size(455, 248);
            panelCard.TabIndex = 1;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(640, 362);
            ControlBox = false;
            Controls.Add(panelBackground);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            Load += Login_Load;
            ((System.ComponentModel.ISupportInitialize)picUserPhoto).EndInit();
            panelBackground.ResumeLayout(false);
            panelCard.ResumeLayout(false);
            panelCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        // single declaration of the designer container for this partial class
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelBackground;
        private System.Windows.Forms.Panel panelCard;
        private System.Windows.Forms.Label lblCompany;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Panel underlineUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Panel underlinePassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblDeveloper;
        private global::System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.PictureBox picUserPhoto;
    }
}