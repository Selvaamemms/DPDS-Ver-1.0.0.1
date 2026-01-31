namespace ConnectivityWFApp.UserAccess
{
    partial class AssignRole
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
            lblRoles = new Label();
            lblUserName = new Label();
            btnCancel = new Button();
            btnUpdateRoles = new Button();
            lblWelcome = new Label();
            checkedListBoxAssignedRoles = new CheckedListBox();
            cbUserName = new ComboBox();
            SuspendLayout();
            // 
            // lblRoles
            // 
            lblRoles.AutoSize = true;
            lblRoles.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRoles.Location = new Point(42, 162);
            lblRoles.Name = "lblRoles";
            lblRoles.Size = new Size(115, 21);
            lblRoles.TabIndex = 19;
            lblRoles.Text = "Assigned Roles";
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUserName.Location = new Point(42, 111);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(88, 21);
            lblUserName.TabIndex = 17;
            lblUserName.Text = "User Name";
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancel.Location = new Point(260, 323);
            btnCancel.Margin = new Padding(3, 2, 3, 2);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(184, 29);
            btnCancel.TabIndex = 16;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Visible = false;
            // 
            // btnUpdateRoles
            // 
            btnUpdateRoles.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdateRoles.Location = new Point(42, 323);
            btnUpdateRoles.Margin = new Padding(3, 2, 3, 2);
            btnUpdateRoles.Name = "btnUpdateRoles";
            btnUpdateRoles.Size = new Size(184, 29);
            btnUpdateRoles.TabIndex = 15;
            btnUpdateRoles.Text = "Update Roles";
            btnUpdateRoles.UseVisualStyleBackColor = true;
            btnUpdateRoles.Click += btnUpdateRoles_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWelcome.Location = new Point(42, 55);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(212, 25);
            lblWelcome.TabIndex = 14;
            lblWelcome.Text = "Assign Roles to Account";
            // 
            // checkedListBoxAssignedRoles
            // 
            checkedListBoxAssignedRoles.FormattingEnabled = true;
            checkedListBoxAssignedRoles.Location = new Point(165, 185);
            checkedListBoxAssignedRoles.Name = "checkedListBoxAssignedRoles";
            checkedListBoxAssignedRoles.Size = new Size(192, 130);
            checkedListBoxAssignedRoles.TabIndex = 23;
            // 
            // cbUserName
            // 
            cbUserName.FormattingEnabled = true;
            cbUserName.Location = new Point(165, 113);
            cbUserName.Name = "cbUserName";
            cbUserName.Size = new Size(192, 23);
            cbUserName.TabIndex = 24;
            // 
            // AssignRole
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cbUserName);
            Controls.Add(checkedListBoxAssignedRoles);
            Controls.Add(lblRoles);
            Controls.Add(lblUserName);
            Controls.Add(btnCancel);
            Controls.Add(btnUpdateRoles);
            Controls.Add(lblWelcome);
            FormBorderStyle = FormBorderStyle.None;
            Name = "AssignRole";
            Text = "Assign Roles";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtConfirmPassword;
        private Label lblConfirmPassword;
        private TextBox txtPassword;
        private Label lblRoles;
        private Label lblUserName;
        private Button btnCancel;
        private Button btnUpdateRoles;
        private Label lblWelcome;
        private CheckedListBox checkedListBoxAssignedRoles;
        private ComboBox cbUserName;
    }
}