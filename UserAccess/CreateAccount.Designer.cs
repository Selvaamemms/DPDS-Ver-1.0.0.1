namespace EfCoreWinFormsApp.UserAccess
{
    partial class CreateAccount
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
            btnCancel = new Button();
            btnCreateAccount = new Button();
            lblWelcome = new Label();
            lblUserName = new Label();
            txtUserName = new TextBox();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtEmployeeId = new TextBox();
            lblEmployeeId = new Label();
            txtConfirmPassword = new TextBox();
            label1 = new Label();
            flowButtons = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // btnCancel
            // 
            btnCancel.AutoSize = true;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancel.Location = new Point(257, 410);
            btnCancel.Margin = new Padding(8, 4, 0, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(184, 29);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Visible = false;
            // 
            // btnCreateAccount
            // 
            btnCreateAccount.AutoSize = true;
            btnCreateAccount.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCreateAccount.Location = new Point(39, 410);
            btnCreateAccount.Margin = new Padding(0, 4, 8, 4);
            btnCreateAccount.Name = "btnCreateAccount";
            btnCreateAccount.Size = new Size(184, 29);
            btnCreateAccount.TabIndex = 6;
            btnCreateAccount.Text = "Create Account";
            btnCreateAccount.UseVisualStyleBackColor = true;
            btnCreateAccount.Click += btnCreateAccount_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWelcome.Location = new Point(39, 48);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(184, 25);
            lblWelcome.TabIndex = 5;
            lblWelcome.Text = "Create New Account";
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUserName.Location = new Point(39, 104);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(88, 21);
            lblUserName.TabIndex = 8;
            lblUserName.Text = "User Name";
            // 
            // txtUserName
            // 
            txtUserName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtUserName.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUserName.Location = new Point(39, 128);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(726, 29);
            txtUserName.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(39, 270);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(726, 29);
            txtPassword.TabIndex = 2;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPassword.Location = new Point(39, 246);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(76, 21);
            lblPassword.TabIndex = 10;
            lblPassword.Text = "Password";
            // 
            // txtEmployeeId
            // 
            txtEmployeeId.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtEmployeeId.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmployeeId.Location = new Point(39, 197);
            txtEmployeeId.Name = "txtEmployeeId";
            txtEmployeeId.Size = new Size(726, 29);
            txtEmployeeId.TabIndex = 1;
            // 
            // lblEmployeeId
            // 
            lblEmployeeId.AutoSize = true;
            lblEmployeeId.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmployeeId.Location = new Point(39, 173);
            lblEmployeeId.Name = "lblEmployeeId";
            lblEmployeeId.Size = new Size(102, 21);
            lblEmployeeId.TabIndex = 12;
            lblEmployeeId.Text = "Employee ID";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtConfirmPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtConfirmPassword.Location = new Point(39, 346);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(726, 29);
            txtConfirmPassword.TabIndex = 3;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(39, 322);
            label1.Name = "label1";
            label1.Size = new Size(137, 21);
            label1.TabIndex = 14;
            label1.Text = "Confirm Password";
            // 
            // flowButtons
            // 
            flowButtons.Dock = DockStyle.Bottom;
            flowButtons.FlowDirection = FlowDirection.LeftToRight; // align left
            flowButtons.Padding = new Padding(16, 8, 16, 8);
            flowButtons.AutoSize = true;
            flowButtons.WrapContents = false;
            flowButtons.Name = "flowButtons";
            flowButtons.TabIndex = 100;
            flowButtons.Controls.Add(btnCreateAccount);
            flowButtons.Controls.Add(btnCancel);
            // 
            // CreateAccount
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(804, 487);
            Controls.Add(flowButtons);
            Controls.Add(txtConfirmPassword);
            Controls.Add(label1);
            Controls.Add(txtEmployeeId);
            Controls.Add(lblEmployeeId);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtUserName);
            Controls.Add(lblUserName);
            Controls.Add(lblWelcome);
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = new Size(600, 400);
            Name = "CreateAccount";
            Text = "Create Account";
            AcceptButton = btnCreateAccount;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCancel;
        private Button btnCreateAccount;
        private Label lblWelcome;
        private Label lblUserName;
        private TextBox txtUserName;
        private TextBox txtPassword;
        private Label lblPassword;
        private TextBox txtEmployeeId;
        private Label lblEmployeeId;
        private TextBox txtConfirmPassword;
        private Label label1;
        private FlowLayoutPanel flowButtons;
    }
}