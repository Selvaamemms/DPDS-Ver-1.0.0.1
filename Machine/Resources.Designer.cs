namespace EfCoreWinFormsApp.Machine
{
    partial class Resources
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListBox listBoxKeys;
        private System.Windows.Forms.TextBox txtKey;
        private System.Windows.Forms.TextBox txtValue;
        private System.Windows.Forms.Label lblKey;
        private System.Windows.Forms.Label lblValue;
        private System.Windows.Forms.Button btnAddOrUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnRefresh;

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
            listBoxKeys = new ListBox();
            txtKey = new TextBox();
            txtValue = new TextBox();
            lblKey = new Label();
            lblValue = new Label();
            btnAddOrUpdate = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            btnCPUSerialNumber = new Button();
            txtCPUSerialNumber = new TextBox();
            SuspendLayout();
            // 
            // listBoxKeys
            // 
            listBoxKeys.FormattingEnabled = true;
            listBoxKeys.Location = new Point(12, 12);
            listBoxKeys.Name = "listBoxKeys";
            listBoxKeys.Size = new Size(200, 274);
            listBoxKeys.TabIndex = 0;
            listBoxKeys.SelectedIndexChanged += listBoxKeys_SelectedIndexChanged;
            // 
            // txtKey
            // 
            txtKey.Location = new Point(270, 30);
            txtKey.Name = "txtKey";
            txtKey.Size = new Size(250, 23);
            txtKey.TabIndex = 1;
            // 
            // txtValue
            // 
            txtValue.Location = new Point(270, 80);
            txtValue.Multiline = true;
            txtValue.Name = "txtValue";
            txtValue.Size = new Size(250, 100);
            txtValue.TabIndex = 2;
            // 
            // lblKey
            // 
            lblKey.AutoSize = true;
            lblKey.Location = new Point(220, 33);
            lblKey.Name = "lblKey";
            lblKey.Size = new Size(29, 15);
            lblKey.TabIndex = 3;
            lblKey.Text = "Key:";
            // 
            // lblValue
            // 
            lblValue.AutoSize = true;
            lblValue.Location = new Point(220, 83);
            lblValue.Name = "lblValue";
            lblValue.Size = new Size(38, 15);
            lblValue.TabIndex = 4;
            lblValue.Text = "Value:";
            // 
            // btnAddOrUpdate
            // 
            btnAddOrUpdate.Location = new Point(270, 200);
            btnAddOrUpdate.Name = "btnAddOrUpdate";
            btnAddOrUpdate.Size = new Size(110, 30);
            btnAddOrUpdate.TabIndex = 5;
            btnAddOrUpdate.Text = "Add/Update";
            btnAddOrUpdate.UseVisualStyleBackColor = true;
            btnAddOrUpdate.Click += btnAddOrUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(410, 200);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 30);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(270, 256);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(110, 30);
            btnRefresh.TabIndex = 7;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnCPUSerialNumber
            // 
            btnCPUSerialNumber.Location = new Point(12, 328);
            btnCPUSerialNumber.Name = "btnCPUSerialNumber";
            btnCPUSerialNumber.Size = new Size(141, 30);
            btnCPUSerialNumber.TabIndex = 8;
            btnCPUSerialNumber.Text = "CPU Serial Number";
            btnCPUSerialNumber.UseVisualStyleBackColor = true;
            btnCPUSerialNumber.Click += btnCPUSerialNumber_Click;
            // 
            // txtCPUSerialNumber
            // 
            txtCPUSerialNumber.Location = new Point(159, 333);
            txtCPUSerialNumber.Name = "txtCPUSerialNumber";
            txtCPUSerialNumber.Size = new Size(250, 23);
            txtCPUSerialNumber.TabIndex = 9;
            // 
            // Resources
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(540, 435);
            Controls.Add(txtCPUSerialNumber);
            Controls.Add(btnCPUSerialNumber);
            Controls.Add(btnRefresh);
            Controls.Add(btnDelete);
            Controls.Add(btnAddOrUpdate);
            Controls.Add(lblValue);
            Controls.Add(lblKey);
            Controls.Add(txtValue);
            Controls.Add(txtKey);
            Controls.Add(listBoxKeys);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Resources";
            Text = "Resource Manager";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCPUSerialNumber;
        private TextBox txtCPUSerialNumber;


    }
}