using System.Windows.Forms;

namespace EfCoreWinFormsApp.Machine
{
    partial class RhsRg131Manager
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            cbComPort = new ComboBox();
            cbBaud = new ComboBox();
            cbParity = new ComboBox();
            cbDataBits = new ComboBox();
            cbStopBits = new ComboBox();
            txtProgram = new TextBox();
            txtNcdPath = new TextBox();
            btnBrowseNcd = new Button();
            btnRg131Download = new Button();
            btnRg131Upload = new Button();
            btnInquireProgramRhs = new Button();
            btnInquireProgramRg131 = new Button();
            btnInquireParts = new Button();
            txtInsertItems = new TextBox();
            btnInsert = new Button();
            txtDeleteSpecs = new TextBox();
            btnDelete = new Button();
            btnEnsureAndDownload = new Button();
            txtLog = new TextBox();
            lblCom = new Label();
            lblBaud = new Label();
            lblParity = new Label();
            lblDataBits = new Label();
            lblStopBits = new Label();
            lblProgram = new Label();
            lblNcd = new Label();
            lblInsert = new Label();
            lblDelete = new Label();
            lblLine = new Label();
            lblMachine = new Label();
            cbLineName = new ComboBox();
            cbMachineName = new ComboBox();
            SuspendLayout();
            // 
            // cbComPort
            // 
            cbComPort.DropDownStyle = ComboBoxStyle.DropDownList;
            cbComPort.FormattingEnabled = true;
            cbComPort.Location = new Point(90, 50);
            cbComPort.Name = "cbComPort";
            cbComPort.Size = new Size(100, 23);
            cbComPort.TabIndex = 31;
            // 
            // cbBaud
            // 
            cbBaud.DropDownStyle = ComboBoxStyle.DropDownList;
            cbBaud.FormattingEnabled = true;
            cbBaud.Location = new Point(250, 50);
            cbBaud.Name = "cbBaud";
            cbBaud.Size = new Size(90, 23);
            cbBaud.TabIndex = 30;
            // 
            // cbParity
            // 
            cbParity.DropDownStyle = ComboBoxStyle.DropDownList;
            cbParity.FormattingEnabled = true;
            cbParity.Location = new Point(390, 50);
            cbParity.Name = "cbParity";
            cbParity.Size = new Size(90, 23);
            cbParity.TabIndex = 29;
            // 
            // cbDataBits
            // 
            cbDataBits.DropDownStyle = ComboBoxStyle.DropDownList;
            cbDataBits.FormattingEnabled = true;
            cbDataBits.Location = new Point(530, 50);
            cbDataBits.Name = "cbDataBits";
            cbDataBits.Size = new Size(60, 23);
            cbDataBits.TabIndex = 28;
            // 
            // cbStopBits
            // 
            cbStopBits.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStopBits.FormattingEnabled = true;
            cbStopBits.Location = new Point(670, 50);
            cbStopBits.Name = "cbStopBits";
            cbStopBits.Size = new Size(100, 23);
            cbStopBits.TabIndex = 27;
            // 
            // txtProgram
            // 
            txtProgram.Location = new Point(90, 80);
            txtProgram.Name = "txtProgram";
            txtProgram.Size = new Size(200, 23);
            txtProgram.TabIndex = 26;
            // 
            // txtNcdPath
            // 
            txtNcdPath.Location = new Point(390, 80);
            txtNcdPath.Name = "txtNcdPath";
            txtNcdPath.Size = new Size(300, 23);
            txtNcdPath.TabIndex = 25;
            // 
            // btnBrowseNcd
            // 
            btnBrowseNcd.Location = new Point(700, 80);
            btnBrowseNcd.Name = "btnBrowseNcd";
            btnBrowseNcd.Size = new Size(70, 23);
            btnBrowseNcd.TabIndex = 24;
            btnBrowseNcd.Text = "Browse";
            btnBrowseNcd.UseVisualStyleBackColor = true;
            btnBrowseNcd.Click += btnBrowseNcd_Click;
            // 
            // btnRg131Download
            // 
            btnRg131Download.Location = new Point(20, 120);
            btnRg131Download.Name = "btnRg131Download";
            btnRg131Download.Size = new Size(140, 28);
            btnRg131Download.TabIndex = 23;
            btnRg131Download.Text = "RG131 Download";
            btnRg131Download.UseVisualStyleBackColor = true;
            btnRg131Download.Click += btnRg131Download_Click;
            // 
            // btnRg131Upload
            // 
            btnRg131Upload.Location = new Point(170, 120);
            btnRg131Upload.Name = "btnRg131Upload";
            btnRg131Upload.Size = new Size(140, 28);
            btnRg131Upload.TabIndex = 22;
            btnRg131Upload.Text = "RG131 Upload";
            btnRg131Upload.UseVisualStyleBackColor = true;
            btnRg131Upload.Click += btnRg131Upload_Click;
            // 
            // btnInquireProgramRhs
            // 
            btnInquireProgramRhs.Location = new Point(320, 120);
            btnInquireProgramRhs.Name = "btnInquireProgramRhs";
            btnInquireProgramRhs.Size = new Size(160, 28);
            btnInquireProgramRhs.TabIndex = 21;
            btnInquireProgramRhs.Text = "RHS Inquire Program";
            btnInquireProgramRhs.UseVisualStyleBackColor = true;
            btnInquireProgramRhs.Click += btnInquireProgramRhs_Click;
            // 
            // btnInquireProgramRg131
            // 
            btnInquireProgramRg131.Location = new Point(490, 120);
            btnInquireProgramRg131.Name = "btnInquireProgramRg131";
            btnInquireProgramRg131.Size = new Size(160, 28);
            btnInquireProgramRg131.TabIndex = 20;
            btnInquireProgramRg131.Text = "RG131 Inquire Program";
            btnInquireProgramRg131.UseVisualStyleBackColor = true;
            btnInquireProgramRg131.Click += btnInquireProgramRg131_Click;
            // 
            // btnInquireParts
            // 
            btnInquireParts.Location = new Point(660, 120);
            btnInquireParts.Name = "btnInquireParts";
            btnInquireParts.Size = new Size(110, 28);
            btnInquireParts.TabIndex = 19;
            btnInquireParts.Text = "RHS Parts";
            btnInquireParts.UseVisualStyleBackColor = true;
            btnInquireParts.Click += btnInquireParts_Click;
            // 
            // txtInsertItems
            // 
            txtInsertItems.Location = new Point(20, 165);
            txtInsertItems.Multiline = true;
            txtInsertItems.Name = "txtInsertItems";
            txtInsertItems.ScrollBars = ScrollBars.Vertical;
            txtInsertItems.Size = new Size(330, 80);
            txtInsertItems.TabIndex = 18;
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(20, 255);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(180, 28);
            btnInsert.TabIndex = 17;
            btnInsert.Text = "RHS Insert Program Names";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // txtDeleteSpecs
            // 
            txtDeleteSpecs.Location = new Point(370, 165);
            txtDeleteSpecs.Multiline = true;
            txtDeleteSpecs.Name = "txtDeleteSpecs";
            txtDeleteSpecs.ScrollBars = ScrollBars.Vertical;
            txtDeleteSpecs.Size = new Size(330, 80);
            txtDeleteSpecs.TabIndex = 16;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(370, 255);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(160, 28);
            btnDelete.TabIndex = 15;
            btnDelete.Text = "RHS Delete Lines";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEnsureAndDownload
            // 
            btnEnsureAndDownload.Location = new Point(540, 255);
            btnEnsureAndDownload.Name = "btnEnsureAndDownload";
            btnEnsureAndDownload.Size = new Size(160, 28);
            btnEnsureAndDownload.TabIndex = 14;
            btnEnsureAndDownload.Text = "RHS Ensure + Download";
            btnEnsureAndDownload.UseVisualStyleBackColor = true;
            btnEnsureAndDownload.Click += btnEnsureAndDownload_Click;
            // 
            // txtLog
            // 
            txtLog.Location = new Point(20, 300);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ScrollBars = ScrollBars.Both;
            txtLog.Size = new Size(750, 200);
            txtLog.TabIndex = 13;
            txtLog.WordWrap = false;
            // 
            // lblCom
            // 
            lblCom.AutoSize = true;
            lblCom.Location = new Point(20, 53);
            lblCom.Name = "lblCom";
            lblCom.Size = new Size(35, 15);
            lblCom.TabIndex = 4;
            lblCom.Text = "COM";
            // 
            // lblBaud
            // 
            lblBaud.AutoSize = true;
            lblBaud.Location = new Point(200, 53);
            lblBaud.Name = "lblBaud";
            lblBaud.Size = new Size(34, 15);
            lblBaud.TabIndex = 5;
            lblBaud.Text = "Baud";
            // 
            // lblParity
            // 
            lblParity.AutoSize = true;
            lblParity.Location = new Point(350, 53);
            lblParity.Name = "lblParity";
            lblParity.Size = new Size(37, 15);
            lblParity.TabIndex = 6;
            lblParity.Text = "Parity";
            // 
            // lblDataBits
            // 
            lblDataBits.AutoSize = true;
            lblDataBits.Location = new Point(490, 53);
            lblDataBits.Name = "lblDataBits";
            lblDataBits.Size = new Size(50, 15);
            lblDataBits.TabIndex = 7;
            lblDataBits.Text = "DataBits";
            // 
            // lblStopBits
            // 
            lblStopBits.AutoSize = true;
            lblStopBits.Location = new Point(610, 53);
            lblStopBits.Name = "lblStopBits";
            lblStopBits.Size = new Size(50, 15);
            lblStopBits.TabIndex = 8;
            lblStopBits.Text = "StopBits";
            // 
            // lblProgram
            // 
            lblProgram.AutoSize = true;
            lblProgram.Location = new Point(20, 83);
            lblProgram.Name = "lblProgram";
            lblProgram.Size = new Size(53, 15);
            lblProgram.TabIndex = 9;
            lblProgram.Text = "Program";
            // 
            // lblNcd
            // 
            lblNcd.AutoSize = true;
            lblNcd.Location = new Point(320, 83);
            lblNcd.Name = "lblNcd";
            lblNcd.Size = new Size(53, 15);
            lblNcd.TabIndex = 10;
            lblNcd.Text = "NCD File";
            // 
            // lblInsert
            // 
            lblInsert.AutoSize = true;
            lblInsert.Location = new Point(20, 147);
            lblInsert.Name = "lblInsert";
            lblInsert.Size = new Size(147, 15);
            lblInsert.TabIndex = 11;
            lblInsert.Text = "Insert names (one per line)";
            // 
            // lblDelete
            // 
            lblDelete.AutoSize = true;
            lblDelete.Location = new Point(370, 147);
            lblDelete.Name = "lblDelete";
            lblDelete.Size = new Size(177, 15);
            lblDelete.TabIndex = 12;
            lblDelete.Text = "Delete specs (N003 or N005-006)";
            // 
            // lblLine
            // 
            lblLine.AutoSize = true;
            lblLine.Location = new Point(20, 17);
            lblLine.Name = "lblLine";
            lblLine.Size = new Size(64, 15);
            lblLine.TabIndex = 3;
            lblLine.Text = "Line Name";
            // 
            // lblMachine
            // 
            lblMachine.AutoSize = true;
            lblMachine.Location = new Point(290, 17);
            lblMachine.Name = "lblMachine";
            lblMachine.Size = new Size(88, 15);
            lblMachine.TabIndex = 2;
            lblMachine.Text = "Machine Name";
            // 
            // cbLineName
            // 
            cbLineName.DropDownStyle = ComboBoxStyle.DropDownList;
            cbLineName.FormattingEnabled = true;
            cbLineName.Location = new Point(90, 14);
            cbLineName.Name = "cbLineName";
            cbLineName.Size = new Size(180, 23);
            cbLineName.TabIndex = 1;
            cbLineName.SelectedIndexChanged += cbLineName_SelectedIndexChanged;
            // 
            // cbMachineName
            // 
            cbMachineName.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMachineName.FormattingEnabled = true;
            cbMachineName.Location = new Point(390, 14);
            cbMachineName.Name = "cbMachineName";
            cbMachineName.Size = new Size(180, 23);
            cbMachineName.TabIndex = 0;
            cbMachineName.SelectedIndexChanged += cbMachineName_SelectedIndexChanged;
            // 
            // RhsRg131Manager
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 520);
            Controls.Add(cbMachineName);
            Controls.Add(cbLineName);
            Controls.Add(lblMachine);
            Controls.Add(lblLine);
            Controls.Add(lblCom);
            Controls.Add(lblBaud);
            Controls.Add(lblParity);
            Controls.Add(lblDataBits);
            Controls.Add(lblStopBits);
            Controls.Add(lblProgram);
            Controls.Add(lblNcd);
            Controls.Add(lblInsert);
            Controls.Add(lblDelete);
            Controls.Add(txtLog);
            Controls.Add(btnEnsureAndDownload);
            Controls.Add(btnDelete);
            Controls.Add(txtDeleteSpecs);
            Controls.Add(btnInsert);
            Controls.Add(txtInsertItems);
            Controls.Add(btnInquireParts);
            Controls.Add(btnInquireProgramRg131);
            Controls.Add(btnInquireProgramRhs);
            Controls.Add(btnRg131Upload);
            Controls.Add(btnRg131Download);
            Controls.Add(btnBrowseNcd);
            Controls.Add(txtNcdPath);
            Controls.Add(txtProgram);
            Controls.Add(cbStopBits);
            Controls.Add(cbDataBits);
            Controls.Add(cbParity);
            Controls.Add(cbBaud);
            Controls.Add(cbComPort);
            Name = "RhsRg131Manager";
            StartPosition = FormStartPosition.CenterParent;
            Text = "RHS / RG131 Manager";
            Load += RhsRg131Manager_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private ComboBox cbComPort;
        private ComboBox cbBaud;
        private ComboBox cbParity;
        private ComboBox cbDataBits;
        private ComboBox cbStopBits;
        private TextBox txtProgram;
        private TextBox txtNcdPath;
        private Button btnBrowseNcd;
        private Button btnRg131Download;
        private Button btnRg131Upload;
        private Button btnInquireProgramRhs;
        private Button btnInquireProgramRg131;
        private Button btnInquireParts;
        private TextBox txtInsertItems;
        private Button btnInsert;
        private TextBox txtDeleteSpecs;
        private Button btnDelete;
        private Button btnEnsureAndDownload;
        private TextBox txtLog;
        private Label lblCom, lblBaud, lblParity, lblDataBits, lblStopBits, lblProgram, lblNcd, lblInsert, lblDelete;
        private Label lblLine, lblMachine; // NEW
        private ComboBox cbLineName, cbMachineName; // NEW
    }
}
