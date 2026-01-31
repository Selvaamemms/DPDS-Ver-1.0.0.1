namespace EfCoreWinFormsApp.Machine
{
    partial class Type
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
            btnDeleteType = new Button();
            dataGridViewTypes = new DataGridView();
            txtTypeName = new TextBox();
            lblTypeName = new Label();
            btnCreateType = new Button();
            lblWelcome = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTypes).BeginInit();
            SuspendLayout();
            // 
            // btnDeleteType
            // 
            btnDeleteType.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDeleteType.Location = new Point(54, 378);
            btnDeleteType.Margin = new Padding(3, 2, 3, 2);
            btnDeleteType.Name = "btnDeleteType";
            btnDeleteType.Size = new Size(184, 29);
            btnDeleteType.TabIndex = 46;
            btnDeleteType.Text = "Delete Type";
            btnDeleteType.UseVisualStyleBackColor = true;
            btnDeleteType.Click += btnDeleteType_Click;
            // 
            // dataGridViewTypes
            // 
            dataGridViewTypes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTypes.Location = new Point(54, 145);
            dataGridViewTypes.Name = "dataGridViewTypes";
            dataGridViewTypes.Size = new Size(540, 228);
            dataGridViewTypes.TabIndex = 44;
            // 
            // txtTypeName
            // 
            txtTypeName.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTypeName.Location = new Point(205, 90);
            txtTypeName.Name = "txtTypeName";
            txtTypeName.Size = new Size(180, 29);
            txtTypeName.TabIndex = 43;
            // 
            // lblTypeName
            // 
            lblTypeName.AutoSize = true;
            lblTypeName.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTypeName.Location = new Point(54, 92);
            lblTypeName.Name = "lblTypeName";
            lblTypeName.Size = new Size(88, 21);
            lblTypeName.TabIndex = 42;
            lblTypeName.Text = "Type Name";
            // 
            // btnCreateType
            // 
            btnCreateType.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCreateType.Location = new Point(410, 88);
            btnCreateType.Margin = new Padding(3, 2, 3, 2);
            btnCreateType.Name = "btnCreateType";
            btnCreateType.Size = new Size(184, 29);
            btnCreateType.TabIndex = 41;
            btnCreateType.Text = "Create Type";
            btnCreateType.UseVisualStyleBackColor = true;
            btnCreateType.Click += btnCreateType_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWelcome.Location = new Point(54, 36);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(133, 25);
            lblWelcome.TabIndex = 40;
            lblWelcome.Text = "Add New Type";
            // 
            // Type
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDeleteType);
            Controls.Add(dataGridViewTypes);
            Controls.Add(txtTypeName);
            Controls.Add(lblTypeName);
            Controls.Add(btnCreateType);
            Controls.Add(lblWelcome);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Type";
            Text = "Type";
            ((System.ComponentModel.ISupportInitialize)dataGridViewTypes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnDeleteType;
        private DataGridView dataGridViewTypes;
        private TextBox txtTypeName;
        private Label lblTypeName;
        private Button btnCreateType;
        private Label lblWelcome;
    }
}