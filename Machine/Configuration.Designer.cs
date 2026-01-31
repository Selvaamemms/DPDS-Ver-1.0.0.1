namespace EfCoreWinFormsApp.Machine
{
    partial class Configuration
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
            txtBackUpLocation = new TextBox();
            lblBackUpLocation = new Label();
            txtDownloadLocation = new TextBox();
            lblDownloadLocation = new Label();
            comboBoxMachineName = new ComboBox();
            lblOffset = new Label();
            lblMachineName = new Label();
            lblWelcome = new Label();
            lblType = new Label();
            lblModel = new Label();
            txtOffsetX = new TextBox();
            txtOffsetY = new TextBox();
            label3 = new Label();
            txtOffsetZ = new TextBox();
            label4 = new Label();
            txtType = new TextBox();
            txtModel = new TextBox();
            txtConfigName = new TextBox();
            lblConfigName = new Label();
            openFileDialog = new OpenFileDialog();
            btnDownloadLocation = new Button();
            btnBackUpLocation = new Button();
            comboBoxCOM = new ComboBox();
            lblCOM = new Label();
            comboBoxBaudRate = new ComboBox();
            lblBaudRate = new Label();
            comboBoxParity = new ComboBox();
            lblParity = new Label();
            comboBoxDataBits = new ComboBox();
            lblDataBits = new Label();
            comboBoxStopBits = new ComboBox();
            lblStopBits = new Label();
            dgvConfigs = new DataGridView();
            inputPanel = new TableLayoutPanel();
            buttonPanel = new FlowLayoutPanel();
            btnCreate = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvConfigs).BeginInit();
            SuspendLayout();
            // 
            // dgvConfigs
            // 
            dgvConfigs.Dock = DockStyle.Top;
            dgvConfigs.Height = 260;
            dgvConfigs.ReadOnly = true;
            dgvConfigs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvConfigs.MultiSelect = false;
            dgvConfigs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvConfigs.Name = "dgvConfigs";
            dgvConfigs.TabIndex = 0;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWelcome.Location = new Point(16, dgvConfigs.Bottom + 12);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(129, 25);
            lblWelcome.TabIndex = 39;
            lblWelcome.Text = "Configuration";
            // 
            // inputPanel
            // 
            inputPanel.Dock = DockStyle.Top;
            inputPanel.AutoSize = true;
            inputPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            inputPanel.ColumnCount = 6; // L1 I1 B1 L2 I2 B2
            inputPanel.Padding = new Padding(16, 12, 16, 8);
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            // rows will auto-size as added

            // ConfigName + Machine
            lblConfigName.AutoSize = true; lblConfigName.Font = new Font("Segoe UI", 10F); lblConfigName.Margin = new Padding(0,6,8,6);
            txtConfigName.Font = new Font("Segoe UI", 10F); txtConfigName.Dock = DockStyle.Fill; txtConfigName.Margin = new Padding(0,0,16,0);
            lblMachineName.AutoSize = true; lblMachineName.Font = new Font("Segoe UI", 10F); lblMachineName.Margin = new Padding(0,6,8,6);
            comboBoxMachineName.Font = new Font("Segoe UI", 10F); comboBoxMachineName.Dock = DockStyle.Fill; comboBoxMachineName.DropDownStyle = ComboBoxStyle.DropDownList;
            inputPanel.Controls.Add(lblConfigName, 0, 0);
            inputPanel.Controls.Add(txtConfigName, 1, 0);
            inputPanel.Controls.Add(new Label(){AutoSize=true,Width=1},2,0);
            inputPanel.Controls.Add(lblMachineName, 3, 0);
            inputPanel.Controls.Add(comboBoxMachineName, 4, 0);
            inputPanel.Controls.Add(new Label(){AutoSize=true,Width=1},5,0);

            // Download + Backup with browse buttons
            lblDownloadLocation.AutoSize = true; lblDownloadLocation.Font = new Font("Segoe UI", 10F); lblDownloadLocation.Margin = new Padding(0,6,8,6);
            txtDownloadLocation.Font = new Font("Segoe UI", 10F); txtDownloadLocation.Dock = DockStyle.Fill;
            btnDownloadLocation.Text = "..."; btnDownloadLocation.AutoSize = true; btnDownloadLocation.Margin = new Padding(8,0,16,0);
            lblBackUpLocation.AutoSize = true; lblBackUpLocation.Font = new Font("Segoe UI", 10F); lblBackUpLocation.Margin = new Padding(0,6,8,6);
            txtBackUpLocation.Font = new Font("Segoe UI", 10F); txtBackUpLocation.Dock = DockStyle.Fill;
            btnBackUpLocation.Text = "..."; btnBackUpLocation.AutoSize = true; btnBackUpLocation.Margin = new Padding(8,0,0,0);
            inputPanel.Controls.Add(lblDownloadLocation, 0, 1);
            inputPanel.Controls.Add(txtDownloadLocation, 1, 1);
            inputPanel.Controls.Add(btnDownloadLocation, 2, 1);
            inputPanel.Controls.Add(lblBackUpLocation, 3, 1);
            inputPanel.Controls.Add(txtBackUpLocation, 4, 1);
            inputPanel.Controls.Add(btnBackUpLocation, 5, 1);

            // Offsets X/Y/Z
            lblOffset.AutoSize = true; lblOffset.Text = "OffsetX"; lblOffset.Font = new Font("Segoe UI", 10F); lblOffset.Margin = new Padding(0,6,8,6);
            txtOffsetX.Enabled = false; txtOffsetX.Font = new Font("Segoe UI", 10F); txtOffsetX.Dock = DockStyle.Fill; txtOffsetX.Margin = new Padding(0,0,16,0);
            label3.AutoSize = true; label3.Text = "OffsetY"; label3.Font = new Font("Segoe UI", 10F); label3.Margin = new Padding(0,6,8,6);
            txtOffsetY.Enabled = false; txtOffsetY.Font = new Font("Segoe UI", 10F); txtOffsetY.Dock = DockStyle.Fill;
            label4.AutoSize = true; label4.Text = "OffsetZ"; label4.Font = new Font("Segoe UI", 10F); label4.Margin = new Padding(0,6,8,6);
            txtOffsetZ.Enabled = false; txtOffsetZ.Font = new Font("Segoe UI", 10F); txtOffsetZ.Dock = DockStyle.Fill;
            inputPanel.Controls.Add(lblOffset, 0, 2);
            inputPanel.Controls.Add(txtOffsetX, 1, 2);
            inputPanel.Controls.Add(label3, 3, 2);
            inputPanel.Controls.Add(txtOffsetY, 4, 2);
            inputPanel.Controls.Add(label4, 0, 3);
            inputPanel.Controls.Add(txtOffsetZ, 1, 3);

            // Machine Type/Model display
            lblType.AutoSize = true; lblType.Font = new Font("Segoe UI", 10F); lblType.Margin = new Padding(0,6,8,6);
            txtType.Enabled = false; txtType.Font = new Font("Segoe UI", 10F); txtType.Dock = DockStyle.Fill; txtType.Margin = new Padding(0,0,16,0);
            lblModel.AutoSize = true; lblModel.Font = new Font("Segoe UI", 10F); lblModel.Margin = new Padding(0,6,8,6);
            txtModel.Enabled = false; txtModel.Font = new Font("Segoe UI", 10F); txtModel.Dock = DockStyle.Fill;
            inputPanel.Controls.Add(lblType, 3, 3);
            inputPanel.Controls.Add(txtType, 4, 3);
            inputPanel.Controls.Add(lblModel, 0, 4);
            inputPanel.Controls.Add(txtModel, 1, 4);

            // Serial settings rows
            lblCOM.AutoSize = true; lblCOM.Font = new Font("Segoe UI", 10F); lblCOM.Margin = new Padding(0,6,8,6);
            comboBoxCOM.Font = new Font("Segoe UI", 10F); comboBoxCOM.DropDownStyle = ComboBoxStyle.DropDownList; comboBoxCOM.Dock = DockStyle.Fill; comboBoxCOM.Margin = new Padding(0,0,16,0);
            lblBaudRate.AutoSize = true; lblBaudRate.Font = new Font("Segoe UI", 10F); lblBaudRate.Margin = new Padding(0,6,8,6);
            comboBoxBaudRate.Font = new Font("Segoe UI", 10F); comboBoxBaudRate.DropDownStyle = ComboBoxStyle.DropDownList; comboBoxBaudRate.Dock = DockStyle.Fill;
            lblParity.AutoSize = true; lblParity.Font = new Font("Segoe UI", 10F); lblParity.Margin = new Padding(0,6,8,6);
            comboBoxParity.Font = new Font("Segoe UI", 10F); comboBoxParity.DropDownStyle = ComboBoxStyle.DropDownList; comboBoxParity.Dock = DockStyle.Fill;
            lblDataBits.AutoSize = true; lblDataBits.Font = new Font("Segoe UI", 10F); lblDataBits.Margin = new Padding(0,6,8,6);
            comboBoxDataBits.Font = new Font("Segoe UI", 10F); comboBoxDataBits.DropDownStyle = ComboBoxStyle.DropDownList; comboBoxDataBits.Dock = DockStyle.Fill;
            lblStopBits.AutoSize = true; lblStopBits.Font = new Font("Segoe UI", 10F); lblStopBits.Margin = new Padding(0,6,8,6);
            comboBoxStopBits.Font = new Font("Segoe UI", 10F); comboBoxStopBits.DropDownStyle = ComboBoxStyle.DropDownList; comboBoxStopBits.Dock = DockStyle.Fill;

            inputPanel.Controls.Add(lblCOM, 0, 5);
            inputPanel.Controls.Add(comboBoxCOM, 1, 5);
            inputPanel.Controls.Add(lblBaudRate, 3, 5);
            inputPanel.Controls.Add(comboBoxBaudRate, 4, 5);
            inputPanel.Controls.Add(lblParity, 0, 6);
            inputPanel.Controls.Add(comboBoxParity, 1, 6);
            inputPanel.Controls.Add(lblDataBits, 3, 6);
            inputPanel.Controls.Add(comboBoxDataBits, 4, 6);
            inputPanel.Controls.Add(lblStopBits, 0, 7);
            inputPanel.Controls.Add(comboBoxStopBits, 1, 7);

            // 
            // buttonPanel
            // 
            buttonPanel.Dock = DockStyle.Top;
            buttonPanel.AutoSize = true;
            buttonPanel.FlowDirection = FlowDirection.LeftToRight;
            buttonPanel.WrapContents = false;
            buttonPanel.Padding = new Padding(16, 4, 16, 8);

            btnCreate.AutoSize = true; btnCreate.Font = new Font("Segoe UI", 10F); btnCreate.Text = "Create"; btnCreate.Name = "btnCreate";
            btnUpdate.AutoSize = true; btnUpdate.Font = new Font("Segoe UI", 10F); btnUpdate.Text = "Update"; btnUpdate.Name = "btnUpdate";
            btnDelete.AutoSize = true; btnDelete.Font = new Font("Segoe UI", 10F); btnDelete.Text = "Delete"; btnDelete.Name = "btnDelete";
            btnClear.AutoSize = true; btnClear.Font = new Font("Segoe UI", 10F); btnClear.Text = "Clear"; btnClear.Name = "btnClear";

            buttonPanel.Controls.Add(btnCreate);
            buttonPanel.Controls.Add(btnUpdate);
            buttonPanel.Controls.Add(btnDelete);
            buttonPanel.Controls.Add(btnClear);

            // Explicit label texts per request
            lblConfigName.Text = "Configuration Name";
            lblMachineName.Text = "Machine Name";
            lblDownloadLocation.Text = "Download Location";
            lblBackUpLocation.Text = "Backup Location";
            lblType.Text = "Type";
            lblModel.Text = "Model Name";
            lblCOM.Text = "Port Name";
            lblBaudRate.Text = "Baud Rate";
            lblParity.Text = "Parity";
            lblDataBits.Text = "DataBits";
            lblStopBits.Text = "StopBits";

            // 
            // Configuration (form)
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(980, 760);
            Controls.Add(buttonPanel);
            Controls.Add(inputPanel);
            Controls.Add(lblWelcome);
            Controls.Add(dgvConfigs);
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = new Size(720, 560);
            Name = "Configuration";
            Text = "Configuration";
            ((System.ComponentModel.ISupportInitialize)dgvConfigs).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtBackUpLocation;
        private Label lblBackUpLocation;
        private TextBox txtDownloadLocation;
        private Label lblDownloadLocation;
        private ComboBox comboBoxMachineName;
        private Label lblOffset;
        private Label lblMachineName;
        private Label lblWelcome;
        private Label lblType;
        private Label lblModel;
        private TextBox txtOffsetX;
        private TextBox txtOffsetY;
        private Label label3;
        private TextBox txtOffsetZ;
        private Label label4;
        private TextBox txtType;
        private TextBox txtModel;
        private TextBox txtConfigName;
        private Label lblConfigName;
        private OpenFileDialog openFileDialog;
        private Button btnDownloadLocation;
        private Button btnBackUpLocation;
        private ComboBox comboBoxCOM;
        private Label lblCOM;
        private ComboBox comboBoxBaudRate;
        private Label lblBaudRate;
        private ComboBox comboBoxParity;
        private Label lblParity;
        private ComboBox comboBoxDataBits;
        private Label lblDataBits;
        private ComboBox comboBoxStopBits;
        private Label lblStopBits;
        private DataGridView dgvConfigs;
        private TableLayoutPanel inputPanel;
        private FlowLayoutPanel buttonPanel;
        private Button btnCreate;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
    }
}