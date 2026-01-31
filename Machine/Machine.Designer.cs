namespace EfCoreWinFormsApp.Machine
{
    partial class Machine : Form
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
            lblModel = new Label();
            lblMachineName = new Label();
            btnCreateMachine = new Button();
            lblWelcome = new Label();
            lblType = new Label();
            txtMachineName = new TextBox();
            comboBoxModel = new ComboBox();
            comboBoxType = new ComboBox();
            dataGridViewMachine = new DataGridView();
            inputPanel = new TableLayoutPanel();
            lblLineName = new Label();
            comboBoxLineName = new ComboBox();
            buttonPanel = new FlowLayoutPanel();
            btnDeleteMachine = new Button();
            containerPanel = new Panel();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMachine).BeginInit();
            inputPanel.SuspendLayout();
            buttonPanel.SuspendLayout();
            containerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // lblModel
            // 
            lblModel.Anchor = AnchorStyles.Left;
            lblModel.AutoSize = true;
            lblModel.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblModel.Location = new Point(3, 53);
            lblModel.Margin = new Padding(3, 6, 12, 6);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(52, 20);
            lblModel.TabIndex = 4;
            lblModel.Text = "Model";
            lblModel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblMachineName
            // 
            lblMachineName.Anchor = AnchorStyles.Left;
            lblMachineName.AutoSize = true;
            lblMachineName.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMachineName.Location = new Point(3, 9);
            lblMachineName.Margin = new Padding(3, 6, 12, 6);
            lblMachineName.Name = "lblMachineName";
            lblMachineName.Size = new Size(112, 20);
            lblMachineName.TabIndex = 0;
            lblMachineName.Text = "Machine Name";
            lblMachineName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCreateMachine
            // 
            btnCreateMachine.AutoSize = true;
            btnCreateMachine.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCreateMachine.Location = new Point(3, 3);
            btnCreateMachine.Margin = new Padding(3, 3, 12, 3);
            btnCreateMachine.Name = "btnCreateMachine";
            btnCreateMachine.Padding = new Padding(18, 10, 18, 10);
            btnCreateMachine.Size = new Size(164, 46);
            btnCreateMachine.TabIndex = 0;
            btnCreateMachine.Text = "Create Machine";
            btnCreateMachine.UseVisualStyleBackColor = true;
            btnCreateMachine.Click += btnCreateMachine_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.Location = new Point(20, 20);
            lblWelcome.Margin = new Padding(0, 0, 0, 20);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(227, 30);
            lblWelcome.TabIndex = 20;
            lblWelcome.Text = "Machine Management";
            // 
            // lblType
            // 
            lblType.Anchor = AnchorStyles.Left;
            lblType.AutoSize = true;
            lblType.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblType.Location = new Point(3, 97);
            lblType.Margin = new Padding(3, 6, 12, 6);
            lblType.Name = "lblType";
            lblType.Size = new Size(40, 20);
            lblType.TabIndex = 6;
            lblType.Text = "Type";
            lblType.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtMachineName
            // 
            txtMachineName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtMachineName.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMachineName.Location = new Point(133, 6);
            txtMachineName.Margin = new Padding(3, 6, 3, 6);
            txtMachineName.Name = "txtMachineName";
            txtMachineName.Size = new Size(600, 27);
            txtMachineName.TabIndex = 1;
            // 
            // comboBoxModel
            // 
            comboBoxModel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            comboBoxModel.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxModel.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxModel.FormattingEnabled = true;
            comboBoxModel.Location = new Point(133, 50);
            comboBoxModel.Margin = new Padding(3, 6, 3, 6);
            comboBoxModel.Name = "comboBoxModel";
            comboBoxModel.Size = new Size(600, 28);
            comboBoxModel.TabIndex = 5;
            // 
            // comboBoxType
            // 
            comboBoxType.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            comboBoxType.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxType.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxType.FormattingEnabled = true;
            comboBoxType.Location = new Point(133, 94);
            comboBoxType.Margin = new Padding(3, 6, 3, 6);
            comboBoxType.Name = "comboBoxType";
            comboBoxType.Size = new Size(600, 28);
            comboBoxType.TabIndex = 7;
            // 
            // dataGridViewMachine
            // 
            dataGridViewMachine.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewMachine.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewMachine.Location = new Point(20, 280);
            dataGridViewMachine.Margin = new Padding(20);
            dataGridViewMachine.Name = "dataGridViewMachine";
            dataGridViewMachine.RowHeadersWidth = 51;
            dataGridViewMachine.Size = new Size(760, 370);
            dataGridViewMachine.TabIndex = 28;
            // 
            // inputPanel
            // 
            inputPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            inputPanel.AutoSize = true;
            inputPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            inputPanel.ColumnCount = 2;
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            inputPanel.Controls.Add(lblMachineName, 0, 0);
            inputPanel.Controls.Add(txtMachineName, 1, 0);
            inputPanel.Controls.Add(lblModel, 0, 1);
            inputPanel.Controls.Add(comboBoxModel, 1, 1);
            inputPanel.Controls.Add(lblType, 0, 2);
            inputPanel.Controls.Add(comboBoxType, 1, 2);
            inputPanel.Controls.Add(lblLineName, 0, 3);
            inputPanel.Controls.Add(comboBoxLineName, 1, 3);
            inputPanel.Location = new Point(20, 70);
            inputPanel.Name = "inputPanel";
            inputPanel.Padding = new Padding(0);
            inputPanel.RowCount = 4;
            inputPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            inputPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            inputPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            inputPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            inputPanel.Size = new Size(736, 132);
            inputPanel.TabIndex = 100;
            // 
            // lblLineName
            // 
            lblLineName.Anchor = AnchorStyles.Left;
            lblLineName.AutoSize = true;
            lblLineName.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLineName.Location = new Point(3, 141);
            lblLineName.Margin = new Padding(3, 6, 12, 6);
            lblLineName.Name = "lblLineName";
            lblLineName.Size = new Size(81, 20);
            lblLineName.TabIndex = 2;
            lblLineName.Text = "Line Name";
            lblLineName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // comboBoxLineName
            // 
            comboBoxLineName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            comboBoxLineName.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxLineName.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxLineName.FormattingEnabled = true;
            comboBoxLineName.Location = new Point(133, 138);
            comboBoxLineName.Margin = new Padding(3, 6, 3, 6);
            comboBoxLineName.Name = "comboBoxLineName";
            comboBoxLineName.Size = new Size(600, 28);
            comboBoxLineName.TabIndex = 3;
            // 
            // buttonPanel
            // 
            buttonPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            buttonPanel.AutoSize = true;
            buttonPanel.Controls.Add(btnCreateMachine);
            buttonPanel.Controls.Add(btnDeleteMachine);
            buttonPanel.Location = new Point(20, 220);
            buttonPanel.Name = "buttonPanel";
            buttonPanel.Padding = new Padding(0, 0, 0, 12);
            buttonPanel.Size = new Size(346, 61);
            buttonPanel.TabIndex = 101;
            // 
            // btnDeleteMachine
            // 
            btnDeleteMachine.AutoSize = true;
            btnDeleteMachine.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDeleteMachine.Location = new Point(182, 3);
            btnDeleteMachine.Margin = new Padding(3, 3, 3, 3);
            btnDeleteMachine.Name = "btnDeleteMachine";
            btnDeleteMachine.Padding = new Padding(18, 10, 18, 10);
            btnDeleteMachine.Size = new Size(164, 46);
            btnDeleteMachine.TabIndex = 1;
            btnDeleteMachine.Text = "Delete Machine";
            btnDeleteMachine.UseVisualStyleBackColor = true;
            btnDeleteMachine.Click += btnDeleteMachine_Click;
            // 
            // containerPanel
            // 
            containerPanel.AutoScroll = true;
            containerPanel.Controls.Add(lblWelcome);
            containerPanel.Controls.Add(inputPanel);
            containerPanel.Controls.Add(buttonPanel);
            containerPanel.Controls.Add(dataGridViewMachine);
            containerPanel.Dock = DockStyle.Fill;
            containerPanel.Location = new Point(0, 0);
            containerPanel.Name = "containerPanel";
            containerPanel.Padding = new Padding(0, 0, 20, 20);
            containerPanel.Size = new Size(800, 677);
            containerPanel.TabIndex = 102;
            // 
            // Machine
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(800, 677);
            Controls.Add(containerPanel);
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = new Size(700, 550);
            Name = "Machine";
            Text = "Machine";
            ((System.ComponentModel.ISupportInitialize)dataGridViewMachine).EndInit();
            inputPanel.ResumeLayout(false);
            inputPanel.PerformLayout();
            buttonPanel.ResumeLayout(false);
            buttonPanel.PerformLayout();
            containerPanel.ResumeLayout(false);
            containerPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblModel;
        private Label lblMachineName;
        private Button btnCreateMachine;
        private Label lblWelcome;
        private Label lblType;
        private TextBox txtMachineName;
        private ComboBox comboBoxModel;
        private ComboBox comboBoxType;
        private DataGridView dataGridViewMachine;
        private Button btnDeleteMachine;
        private ComboBox comboBoxLineName;
        private Label lblLineName;
        private TableLayoutPanel inputPanel;
        private FlowLayoutPanel buttonPanel;
        private Panel containerPanel;

        // Add this method to the partial class Machine
        private void btnCreateMachine_Click(object sender, EventArgs e)
        {
            // TODO: Add logic for creating a machine here
        }

        private void btnDeleteMachine_Click(object sender, EventArgs e)
        {
            // TODO: Add logic for deleting a machine here
        }
    }
}