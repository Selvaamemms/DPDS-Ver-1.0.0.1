namespace EfCoreWinFormsApp.Machine
{
    partial class Offset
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
            comboBoxMachineName = new ComboBox();
            txtOffsetX = new TextBox();
            lblOffset1 = new Label();
            lblMachineName = new Label();
            btnCreateOffset = new Button();
            lblWelcome = new Label();
            txtOffsetY = new TextBox();
            lblOffset2 = new Label();
            txtOffsetZ = new TextBox();
            lblOffset3 = new Label();
            btnDeleteOffset = new Button();
            dataGridViewOffsets = new DataGridView();
            inputPanel = new TableLayoutPanel();
            buttonsPanel = new FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOffsets).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewOffsets
            // 
            dataGridViewOffsets.Dock = DockStyle.Top;
            dataGridViewOffsets.Height = 260;
            dataGridViewOffsets.ReadOnly = true;
            dataGridViewOffsets.MultiSelect = false;
            dataGridViewOffsets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewOffsets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewOffsets.Name = "dataGridViewOffsets";
            dataGridViewOffsets.TabIndex = 40;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWelcome.Location = new Point(16, dataGridViewOffsets.Bottom + 12);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(126, 25);
            lblWelcome.TabIndex = 28;
            lblWelcome.Text = "Offset Setting";
            // 
            // inputPanel
            // 
            inputPanel.Dock = DockStyle.Top;
            inputPanel.AutoSize = true;
            inputPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            inputPanel.ColumnCount = 4;
            inputPanel.Padding = new Padding(16, 12, 16, 8);
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // L1
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F)); // I1
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // L2
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F)); // I2
            inputPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            inputPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // 
            // Labels and inputs
            // 
            lblMachineName.AutoSize = true;
            lblMachineName.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMachineName.Margin = new Padding(0, 6, 8, 6);
            lblMachineName.Text = "Machine Name";

            comboBoxMachineName.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxMachineName.Dock = DockStyle.Fill;
            comboBoxMachineName.DropDownStyle = ComboBoxStyle.DropDownList;

            lblOffset1.AutoSize = true;
            lblOffset1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOffset1.Margin = new Padding(0, 6, 8, 6);
            lblOffset1.Text = "Offset 1 (X)";

            txtOffsetX.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtOffsetX.Dock = DockStyle.Fill;

            lblOffset2.AutoSize = true;
            lblOffset2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOffset2.Margin = new Padding(0, 6, 8, 6);
            lblOffset2.Text = "Offset 2 (Y)";

            txtOffsetY.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtOffsetY.Dock = DockStyle.Fill;

            lblOffset3.AutoSize = true;
            lblOffset3.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOffset3.Margin = new Padding(0, 6, 8, 6);
            lblOffset3.Text = "Offset 3 (Z)";

            txtOffsetZ.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtOffsetZ.Dock = DockStyle.Fill;

            // Add to input grid: Row0: Machine, X; Row1: Y, Z
            inputPanel.Controls.Add(lblMachineName, 0, 0);
            inputPanel.Controls.Add(comboBoxMachineName, 1, 0);
            inputPanel.Controls.Add(lblOffset1, 2, 0);
            inputPanel.Controls.Add(txtOffsetX, 3, 0);

            inputPanel.Controls.Add(lblOffset2, 0, 1);
            inputPanel.Controls.Add(txtOffsetY, 1, 1);
            inputPanel.Controls.Add(lblOffset3, 2, 1);
            inputPanel.Controls.Add(txtOffsetZ, 3, 1);

            // 
            // buttonsPanel
            // 
            buttonsPanel.Dock = DockStyle.Top;
            buttonsPanel.AutoSize = true;
            buttonsPanel.FlowDirection = FlowDirection.LeftToRight;
            buttonsPanel.WrapContents = false;
            buttonsPanel.Padding = new Padding(16, 4, 16, 8);

            btnCreateOffset.AutoSize = true;
            btnCreateOffset.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCreateOffset.Text = "Set Offset";
            btnCreateOffset.UseVisualStyleBackColor = true;
            btnCreateOffset.Click += btnCreateOffset_Click;

            btnDeleteOffset.AutoSize = true;
            btnDeleteOffset.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDeleteOffset.Text = "Delete Offset";
            btnDeleteOffset.UseVisualStyleBackColor = true;
            btnDeleteOffset.Click += btnDeleteOffset_Click;

            buttonsPanel.Controls.Add(btnCreateOffset);
            buttonsPanel.Controls.Add(btnDeleteOffset);

            // 
            // Offset (form)
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(800, 723);
            Controls.Add(buttonsPanel);
            Controls.Add(inputPanel);
            Controls.Add(lblWelcome);
            Controls.Add(dataGridViewOffsets);
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = new Size(640, 480);
            Name = "Offset";
            Text = "Offset";
            ((System.ComponentModel.ISupportInitialize)dataGridViewOffsets).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBoxMachineName;
        private TextBox txtOffsetX;
        private Label lblOffset1;
        private Label lblMachineName;
        private Button btnCreateOffset;
        private Label lblWelcome;
        private TextBox txtOffsetY;
        private Label lblOffset2;
        private TextBox txtOffsetZ;
        private Label lblOffset3;
        private Button btnDeleteOffset;
        private DataGridView dataGridViewOffsets;
        private TableLayoutPanel inputPanel;
        private FlowLayoutPanel buttonsPanel;
    }
}