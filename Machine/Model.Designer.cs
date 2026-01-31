namespace EfCoreWinFormsApp.Machine
{
    partial class Model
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
            txtModelName = new TextBox();
            lblModelName = new Label();
            btnCreateModel = new Button();
            lblWelcome = new Label();
            dataGridViewModels = new DataGridView();
            btnDeleteModel = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewModels).BeginInit();
            SuspendLayout();
            // 
            // txtModelName
            // 
            txtModelName.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtModelName.Location = new Point(221, 105);
            txtModelName.Name = "txtModelName";
            txtModelName.Size = new Size(180, 29);
            txtModelName.TabIndex = 33;
            // 
            // lblModelName
            // 
            lblModelName.AutoSize = true;
            lblModelName.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblModelName.Location = new Point(70, 107);
            lblModelName.Name = "lblModelName";
            lblModelName.Size = new Size(100, 21);
            lblModelName.TabIndex = 30;
            lblModelName.Text = "Model Name";
            // 
            // btnCreateModel
            // 
            btnCreateModel.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCreateModel.Location = new Point(426, 103);
            btnCreateModel.Margin = new Padding(3, 2, 3, 2);
            btnCreateModel.Name = "btnCreateModel";
            btnCreateModel.Size = new Size(184, 29);
            btnCreateModel.TabIndex = 29;
            btnCreateModel.Text = "Create Model";
            btnCreateModel.UseVisualStyleBackColor = true;
            btnCreateModel.Click += btnCreateModel_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWelcome.Location = new Point(70, 51);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(148, 25);
            lblWelcome.TabIndex = 28;
            lblWelcome.Text = "Add New Model";
            // 
            // dataGridViewModels
            // 
            dataGridViewModels.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewModels.Location = new Point(70, 160);
            dataGridViewModels.Name = "dataGridViewModels";
            dataGridViewModels.Size = new Size(540, 245);
            dataGridViewModels.TabIndex = 34;
            // 
            // btnDeleteModel
            // 
            btnDeleteModel.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDeleteModel.Location = new Point(70, 410);
            btnDeleteModel.Margin = new Padding(3, 2, 3, 2);
            btnDeleteModel.Name = "btnDeleteModel";
            btnDeleteModel.Size = new Size(184, 29);
            btnDeleteModel.TabIndex = 36;
            btnDeleteModel.Text = "Delete Model";
            btnDeleteModel.UseVisualStyleBackColor = true;
            // 
            // Model
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDeleteModel);
            Controls.Add(dataGridViewModels);
            Controls.Add(txtModelName);
            Controls.Add(lblModelName);
            Controls.Add(btnCreateModel);
            Controls.Add(lblWelcome);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Model";
            Text = "Model";
            ((System.ComponentModel.ISupportInitialize)dataGridViewModels).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtModelName;
        private Label lblModelName;
        private Button btnCreateModel;
        private Label lblWelcome;
        private DataGridView dataGridViewModels;
        private TextBox textBox1;
        private Button btnDeleteModel;
    }
}