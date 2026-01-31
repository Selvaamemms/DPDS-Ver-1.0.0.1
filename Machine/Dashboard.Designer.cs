namespace EfCoreWinFormsApp.Machine
{
    partial class Dashboard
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            label1 = new Label();
            btnDraggableMachine1 = new Button();
            fLPanelProperties = new FlowLayoutPanel();
            btnPanelClose = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            flowLayoutPanel2 = new FlowLayoutPanel();
            label3 = new Label();
            txtBoxMachineName = new TextBox();
            flowLayoutPanel3 = new FlowLayoutPanel();
            label4 = new Label();
            txtBoxX = new TextBox();
            flowLayoutPanel4 = new FlowLayoutPanel();
            label5 = new Label();
            txtBoxY = new TextBox();
            flowLayoutPanel5 = new FlowLayoutPanel();
            lblModel = new Label();
            txtModel = new TextBox();
            flowLayoutPanel6 = new FlowLayoutPanel();
            lblType = new Label();
            txtType = new TextBox();
            flowLayoutPanel7 = new FlowLayoutPanel();
            lblProtocol = new Label();
            txtProtocol = new TextBox();
            flowLayoutPanel8 = new FlowLayoutPanel();
            lblDownloadLocation = new Label();
            txtDownloadLocation = new TextBox();
            flowLayoutPanel9 = new FlowLayoutPanel();
            lblBackUpLocation = new Label();
            txtBackUpLocation = new TextBox();
            flowLayoutPanel10 = new FlowLayoutPanel();
            lblCOM = new Label();
            txtCOM = new TextBox();
            flowLayoutPanel11 = new FlowLayoutPanel();
            lblBaudRate = new Label();
            txtBaudRate = new TextBox();
            flowLayoutPanel12 = new FlowLayoutPanel();
            lblParity = new Label();
            txtParity = new TextBox();
            flowLayoutPanel13 = new FlowLayoutPanel();
            lblDataBits = new Label();
            txtDataBits = new TextBox();
            flowLayoutPanel14 = new FlowLayoutPanel();
            lblLine = new Label();
            txtLineName = new TextBox();
            timerPropertiesPanel = new System.Windows.Forms.Timer(components);
            btnDraggableMachine0 = new Button();
            btnConnector0 = new Button();
            btnConnector1 = new Button();
            fLPanelProperties.SuspendLayout();
            flowLayoutPanel2.SuspendLayout();
            flowLayoutPanel3.SuspendLayout();
            flowLayoutPanel4.SuspendLayout();
            flowLayoutPanel5.SuspendLayout();
            flowLayoutPanel6.SuspendLayout();
            flowLayoutPanel7.SuspendLayout();
            flowLayoutPanel8.SuspendLayout();
            flowLayoutPanel9.SuspendLayout();
            flowLayoutPanel10.SuspendLayout();
            flowLayoutPanel11.SuspendLayout();
            flowLayoutPanel12.SuspendLayout();
            flowLayoutPanel13.SuspendLayout();
            flowLayoutPanel14.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(174, 45);
            label1.TabIndex = 0;
            label1.Text = "Dashboard";
            // 
            // btnDraggableMachine1
            // 
            btnDraggableMachine1.BackColor = SystemColors.ControlLightLight;
            btnDraggableMachine1.Image = (Image)resources.GetObject("btnDraggableMachine1.Image");
            btnDraggableMachine1.ImageAlign = ContentAlignment.TopCenter;
            btnDraggableMachine1.Location = new Point(51, 375);
            btnDraggableMachine1.Name = "btnDraggableMachine1";
            btnDraggableMachine1.Size = new Size(97, 75);
            btnDraggableMachine1.TabIndex = 1;
            btnDraggableMachine1.Text = "Machine 1";
            btnDraggableMachine1.TextAlign = ContentAlignment.BottomCenter;
            btnDraggableMachine1.UseVisualStyleBackColor = false;
            btnDraggableMachine1.Visible = false;
            btnDraggableMachine1.LocationChanged += btnDraggableMachine1_LocationChanged;
            btnDraggableMachine1.Click += btnDraggableMachine1_Click;
            // 
            // fLPanelProperties
            // 
            fLPanelProperties.BorderStyle = BorderStyle.FixedSingle;
            fLPanelProperties.Controls.Add(btnPanelClose);
            fLPanelProperties.Controls.Add(flowLayoutPanel1);
            fLPanelProperties.Controls.Add(flowLayoutPanel2);
            fLPanelProperties.Controls.Add(flowLayoutPanel5);
            fLPanelProperties.Controls.Add(flowLayoutPanel6);
            fLPanelProperties.Controls.Add(flowLayoutPanel7);
            fLPanelProperties.Controls.Add(flowLayoutPanel8);
            fLPanelProperties.Controls.Add(flowLayoutPanel9);
            fLPanelProperties.Controls.Add(flowLayoutPanel10);
            fLPanelProperties.Controls.Add(flowLayoutPanel11);
            fLPanelProperties.Controls.Add(flowLayoutPanel12);
            fLPanelProperties.Controls.Add(flowLayoutPanel13);
            fLPanelProperties.Controls.Add(flowLayoutPanel14);
            fLPanelProperties.Controls.Add(flowLayoutPanel3);
            fLPanelProperties.Controls.Add(flowLayoutPanel4);
            fLPanelProperties.Dock = DockStyle.Right;
            fLPanelProperties.FlowDirection = FlowDirection.TopDown;
            fLPanelProperties.Location = new Point(718, 0);
            fLPanelProperties.Name = "fLPanelProperties";
            fLPanelProperties.Size = new Size(285, 690);
            fLPanelProperties.TabIndex = 2;
            // 
            // btnPanelClose
            // 
            btnPanelClose.Location = new Point(3, 3);
            btnPanelClose.Name = "btnPanelClose";
            btnPanelClose.Size = new Size(28, 23);
            btnPanelClose.TabIndex = 3;
            btnPanelClose.Text = "X";
            btnPanelClose.UseVisualStyleBackColor = true;
            btnPanelClose.Click += btnPanelClose_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoSize = true;
            flowLayoutPanel1.Location = new Point(3, 32);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(0, 0);
            flowLayoutPanel1.TabIndex = 3;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.AutoSize = true;
            flowLayoutPanel2.Controls.Add(label3);
            flowLayoutPanel2.Controls.Add(txtBoxMachineName);
            flowLayoutPanel2.Location = new Point(3, 38);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(248, 32);
            flowLayoutPanel2.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(3, 0);
            label3.Name = "label3";
            label3.Size = new Size(101, 19);
            label3.TabIndex = 4;
            label3.Text = "Machine Name";
            // 
            // txtBoxMachineName
            // 
            txtBoxMachineName.Enabled = false;
            txtBoxMachineName.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBoxMachineName.Location = new Point(110, 3);
            txtBoxMachineName.Name = "txtBoxMachineName";
            txtBoxMachineName.Size = new Size(135, 26);
            txtBoxMachineName.TabIndex = 5;
            // 
            // flowLayoutPanel3
            // 
            flowLayoutPanel3.AutoSize = true;
            flowLayoutPanel3.Controls.Add(label4);
            flowLayoutPanel3.Controls.Add(txtBoxX);
            flowLayoutPanel3.Location = new Point(3, 456);
            flowLayoutPanel3.Name = "flowLayoutPanel3";
            flowLayoutPanel3.Size = new Size(164, 32);
            flowLayoutPanel3.TabIndex = 5;
            flowLayoutPanel3.Visible = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(3, 0);
            label4.Name = "label4";
            label4.Size = new Size(17, 19);
            label4.TabIndex = 4;
            label4.Text = "X";
            // 
            // txtBoxX
            // 
            txtBoxX.Enabled = false;
            txtBoxX.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBoxX.Location = new Point(26, 3);
            txtBoxX.Name = "txtBoxX";
            txtBoxX.Size = new Size(135, 26);
            txtBoxX.TabIndex = 5;
            // 
            // flowLayoutPanel4
            // 
            flowLayoutPanel4.AutoSize = true;
            flowLayoutPanel4.Controls.Add(label5);
            flowLayoutPanel4.Controls.Add(txtBoxY);
            flowLayoutPanel4.Location = new Point(3, 494);
            flowLayoutPanel4.Name = "flowLayoutPanel4";
            flowLayoutPanel4.Size = new Size(164, 32);
            flowLayoutPanel4.TabIndex = 6;
            flowLayoutPanel4.Visible = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(3, 0);
            label5.Name = "label5";
            label5.Size = new Size(17, 19);
            label5.TabIndex = 4;
            label5.Text = "Y";
            // 
            // txtBoxY
            // 
            txtBoxY.Enabled = false;
            txtBoxY.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBoxY.Location = new Point(26, 3);
            txtBoxY.Name = "txtBoxY";
            txtBoxY.Size = new Size(135, 26);
            txtBoxY.TabIndex = 5;
            // 
            // flowLayoutPanel5
            // 
            flowLayoutPanel5.AutoSize = true;
            flowLayoutPanel5.Controls.Add(lblModel);
            flowLayoutPanel5.Controls.Add(txtModel);
            flowLayoutPanel5.Location = new Point(3, 76);
            flowLayoutPanel5.Name = "flowLayoutPanel5";
            flowLayoutPanel5.Size = new Size(195, 32);
            flowLayoutPanel5.TabIndex = 7;
            // 
            // lblModel
            // 
            lblModel.AutoSize = true;
            lblModel.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblModel.Location = new Point(3, 0);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(48, 19);
            lblModel.TabIndex = 4;
            lblModel.Text = "Model";
            // 
            // txtModel
            // 
            txtModel.Enabled = false;
            txtModel.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtModel.Location = new Point(57, 3);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(135, 26);
            txtModel.TabIndex = 5;
            // 
            // flowLayoutPanel6
            // 
            flowLayoutPanel6.AutoSize = true;
            flowLayoutPanel6.Controls.Add(lblType);
            flowLayoutPanel6.Controls.Add(txtType);
            flowLayoutPanel6.Location = new Point(3, 114);
            flowLayoutPanel6.Name = "flowLayoutPanel6";
            flowLayoutPanel6.Size = new Size(184, 32);
            flowLayoutPanel6.TabIndex = 8;
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblType.Location = new Point(3, 0);
            lblType.Name = "lblType";
            lblType.Size = new Size(37, 19);
            lblType.TabIndex = 4;
            lblType.Text = "Type";
            // 
            // txtType
            // 
            txtType.Enabled = false;
            txtType.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtType.Location = new Point(46, 3);
            txtType.Name = "txtType";
            txtType.Size = new Size(135, 26);
            txtType.TabIndex = 5;
            // 
            // flowLayoutPanel7
            // 
            flowLayoutPanel7.AutoSize = true;
            flowLayoutPanel7.Controls.Add(lblProtocol);
            flowLayoutPanel7.Controls.Add(txtProtocol);
            flowLayoutPanel7.Location = new Point(3, 152);
            flowLayoutPanel7.Name = "flowLayoutPanel7";
            flowLayoutPanel7.Size = new Size(207, 32);
            flowLayoutPanel7.TabIndex = 9;
            // 
            // lblProtocol
            // 
            lblProtocol.AutoSize = true;
            lblProtocol.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblProtocol.Location = new Point(3, 0);
            lblProtocol.Name = "lblProtocol";
            lblProtocol.Size = new Size(60, 19);
            lblProtocol.TabIndex = 4;
            lblProtocol.Text = "Protocol";
            // 
            // txtProtocol
            // 
            txtProtocol.Enabled = false;
            txtProtocol.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtProtocol.Location = new Point(69, 3);
            txtProtocol.Name = "txtProtocol";
            txtProtocol.Size = new Size(135, 26);
            txtProtocol.TabIndex = 5;
            // 
            // flowLayoutPanel8
            // 
            flowLayoutPanel8.AutoSize = true;
            flowLayoutPanel8.Controls.Add(lblDownloadLocation);
            flowLayoutPanel8.Controls.Add(txtDownloadLocation);
            flowLayoutPanel8.Location = new Point(3, 190);
            flowLayoutPanel8.Name = "flowLayoutPanel8";
            flowLayoutPanel8.Size = new Size(274, 32);
            flowLayoutPanel8.TabIndex = 10;
            // 
            // lblDownloadLocation
            // 
            lblDownloadLocation.AutoSize = true;
            lblDownloadLocation.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDownloadLocation.Location = new Point(3, 0);
            lblDownloadLocation.Name = "lblDownloadLocation";
            lblDownloadLocation.Size = new Size(127, 19);
            lblDownloadLocation.TabIndex = 4;
            lblDownloadLocation.Text = "Download Location";
            // 
            // txtDownloadLocation
            // 
            txtDownloadLocation.Enabled = false;
            txtDownloadLocation.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDownloadLocation.Location = new Point(136, 3);
            txtDownloadLocation.Name = "txtDownloadLocation";
            txtDownloadLocation.Size = new Size(135, 26);
            txtDownloadLocation.TabIndex = 5;
            // 
            // flowLayoutPanel9
            // 
            flowLayoutPanel9.AutoSize = true;
            flowLayoutPanel9.Controls.Add(lblBackUpLocation);
            flowLayoutPanel9.Controls.Add(txtBackUpLocation);
            flowLayoutPanel9.Location = new Point(3, 228);
            flowLayoutPanel9.Name = "flowLayoutPanel9";
            flowLayoutPanel9.Size = new Size(258, 32);
            flowLayoutPanel9.TabIndex = 11;
            // 
            // lblBackUpLocation
            // 
            lblBackUpLocation.AutoSize = true;
            lblBackUpLocation.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBackUpLocation.Location = new Point(3, 0);
            lblBackUpLocation.Name = "lblBackUpLocation";
            lblBackUpLocation.Size = new Size(111, 19);
            lblBackUpLocation.TabIndex = 4;
            lblBackUpLocation.Text = "BackUp Location";
            // 
            // txtBackUpLocation
            // 
            txtBackUpLocation.Enabled = false;
            txtBackUpLocation.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBackUpLocation.Location = new Point(120, 3);
            txtBackUpLocation.Name = "txtBackUpLocation";
            txtBackUpLocation.Size = new Size(135, 26);
            txtBackUpLocation.TabIndex = 5;
            // 
            // flowLayoutPanel10
            // 
            flowLayoutPanel10.AutoSize = true;
            flowLayoutPanel10.Controls.Add(lblCOM);
            flowLayoutPanel10.Controls.Add(txtCOM);
            flowLayoutPanel10.Location = new Point(3, 266);
            flowLayoutPanel10.Name = "flowLayoutPanel10";
            flowLayoutPanel10.Size = new Size(189, 32);
            flowLayoutPanel10.TabIndex = 12;
            // 
            // lblCOM
            // 
            lblCOM.AutoSize = true;
            lblCOM.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCOM.Location = new Point(3, 0);
            lblCOM.Name = "lblCOM";
            lblCOM.Size = new Size(42, 19);
            lblCOM.TabIndex = 4;
            lblCOM.Text = "COM";
            // 
            // txtCOM
            // 
            txtCOM.Enabled = false;
            txtCOM.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCOM.Location = new Point(51, 3);
            txtCOM.Name = "txtCOM";
            txtCOM.Size = new Size(135, 26);
            txtCOM.TabIndex = 5;
            // 
            // flowLayoutPanel11
            // 
            flowLayoutPanel11.AutoSize = true;
            flowLayoutPanel11.Controls.Add(lblBaudRate);
            flowLayoutPanel11.Controls.Add(txtBaudRate);
            flowLayoutPanel11.Location = new Point(3, 304);
            flowLayoutPanel11.Name = "flowLayoutPanel11";
            flowLayoutPanel11.Size = new Size(214, 32);
            flowLayoutPanel11.TabIndex = 13;
            // 
            // lblBaudRate
            // 
            lblBaudRate.AutoSize = true;
            lblBaudRate.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBaudRate.Location = new Point(3, 0);
            lblBaudRate.Name = "lblBaudRate";
            lblBaudRate.Size = new Size(67, 19);
            lblBaudRate.TabIndex = 4;
            lblBaudRate.Text = "BaudRate";
            // 
            // txtBaudRate
            // 
            txtBaudRate.Enabled = false;
            txtBaudRate.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBaudRate.Location = new Point(76, 3);
            txtBaudRate.Name = "txtBaudRate";
            txtBaudRate.Size = new Size(135, 26);
            txtBaudRate.TabIndex = 5;
            // 
            // flowLayoutPanel12
            // 
            flowLayoutPanel12.AutoSize = true;
            flowLayoutPanel12.Controls.Add(lblParity);
            flowLayoutPanel12.Controls.Add(txtParity);
            flowLayoutPanel12.Location = new Point(3, 342);
            flowLayoutPanel12.Name = "flowLayoutPanel12";
            flowLayoutPanel12.Size = new Size(191, 32);
            flowLayoutPanel12.TabIndex = 14;
            // 
            // lblParity
            // 
            lblParity.AutoSize = true;
            lblParity.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblParity.Location = new Point(3, 0);
            lblParity.Name = "lblParity";
            lblParity.Size = new Size(44, 19);
            lblParity.TabIndex = 4;
            lblParity.Text = "Parity";
            // 
            // txtParity
            // 
            txtParity.Enabled = false;
            txtParity.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtParity.Location = new Point(53, 3);
            txtParity.Name = "txtParity";
            txtParity.Size = new Size(135, 26);
            txtParity.TabIndex = 5;
            // 
            // flowLayoutPanel13
            // 
            flowLayoutPanel13.AutoSize = true;
            flowLayoutPanel13.Controls.Add(lblDataBits);
            flowLayoutPanel13.Controls.Add(txtDataBits);
            flowLayoutPanel13.Location = new Point(3, 380);
            flowLayoutPanel13.Name = "flowLayoutPanel13";
            flowLayoutPanel13.Size = new Size(207, 32);
            flowLayoutPanel13.TabIndex = 15;
            // 
            // lblDataBits
            // 
            lblDataBits.AutoSize = true;
            lblDataBits.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDataBits.Location = new Point(3, 0);
            lblDataBits.Name = "lblDataBits";
            lblDataBits.Size = new Size(60, 19);
            lblDataBits.TabIndex = 4;
            lblDataBits.Text = "DataBits";
            // 
            // txtDataBits
            // 
            txtDataBits.Enabled = false;
            txtDataBits.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDataBits.Location = new Point(69, 3);
            txtDataBits.Name = "txtDataBits";
            txtDataBits.Size = new Size(135, 26);
            txtDataBits.TabIndex = 5;
            // 
            // flowLayoutPanel14
            // 
            flowLayoutPanel14.AutoSize = true;
            flowLayoutPanel14.Controls.Add(lblLine);
            flowLayoutPanel14.Controls.Add(txtLineName);
            flowLayoutPanel14.Location = new Point(3, 418);
            flowLayoutPanel14.Name = "flowLayoutPanel14";
            flowLayoutPanel14.Size = new Size(181, 32);
            flowLayoutPanel14.TabIndex = 16;
            // 
            // lblLine
            // 
            lblLine.AutoSize = true;
            lblLine.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLine.Location = new Point(3, 0);
            lblLine.Name = "lblLine";
            lblLine.Size = new Size(34, 19);
            lblLine.TabIndex = 4;
            lblLine.Text = "Line";
            // 
            // txtLineName
            // 
            txtLineName.Enabled = false;
            txtLineName.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLineName.Location = new Point(43, 3);
            txtLineName.Name = "txtLineName";
            txtLineName.Size = new Size(135, 26);
            txtLineName.TabIndex = 5;
            // 
            // timerPropertiesPanel
            // 
            timerPropertiesPanel.Interval = 30;
            timerPropertiesPanel.Tick += timerPropertiesPanel_Tick;
            // 
            // btnDraggableMachine0
            // 
            btnDraggableMachine0.BackColor = SystemColors.ControlLightLight;
            btnDraggableMachine0.Image = (Image)resources.GetObject("btnDraggableMachine0.Image");
            btnDraggableMachine0.ImageAlign = ContentAlignment.TopCenter;
            btnDraggableMachine0.Location = new Point(51, 201);
            btnDraggableMachine0.Name = "btnDraggableMachine0";
            btnDraggableMachine0.Size = new Size(97, 75);
            btnDraggableMachine0.TabIndex = 3;
            btnDraggableMachine0.Text = "Machine 0";
            btnDraggableMachine0.TextAlign = ContentAlignment.BottomCenter;
            btnDraggableMachine0.UseVisualStyleBackColor = false;
            btnDraggableMachine0.Visible = false;
            // 
            // btnConnector0
            // 
            btnConnector0.Location = new Point(51, 303);
            btnConnector0.Name = "btnConnector0";
            btnConnector0.Size = new Size(22, 22);
            btnConnector0.TabIndex = 4;
            btnConnector0.Text = "<";
            btnConnector0.TextAlign = ContentAlignment.TopCenter;
            btnConnector0.UseVisualStyleBackColor = true;
            btnConnector0.Visible = false;
            // 
            // btnConnector1
            // 
            btnConnector1.Location = new Point(51, 351);
            btnConnector1.Name = "btnConnector1";
            btnConnector1.Size = new Size(22, 22);
            btnConnector1.TabIndex = 5;
            btnConnector1.Text = ">";
            btnConnector1.TextAlign = ContentAlignment.TopCenter;
            btnConnector1.UseVisualStyleBackColor = true;
            btnConnector1.Visible = false;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1003, 690);
            Controls.Add(btnConnector1);
            Controls.Add(btnConnector0);
            Controls.Add(btnDraggableMachine0);
            Controls.Add(fLPanelProperties);
            Controls.Add(btnDraggableMachine1);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Dashboard";
            Text = "Dashboard";
            Load += Dashboard_Load;
            Click += Dashboard_Click;
            fLPanelProperties.ResumeLayout(false);
            fLPanelProperties.PerformLayout();
            flowLayoutPanel2.ResumeLayout(false);
            flowLayoutPanel2.PerformLayout();
            flowLayoutPanel3.ResumeLayout(false);
            flowLayoutPanel3.PerformLayout();
            flowLayoutPanel4.ResumeLayout(false);
            flowLayoutPanel4.PerformLayout();
            flowLayoutPanel5.ResumeLayout(false);
            flowLayoutPanel5.PerformLayout();
            flowLayoutPanel6.ResumeLayout(false);
            flowLayoutPanel6.PerformLayout();
            flowLayoutPanel7.ResumeLayout(false);
            flowLayoutPanel7.PerformLayout();
            flowLayoutPanel8.ResumeLayout(false);
            flowLayoutPanel8.PerformLayout();
            flowLayoutPanel9.ResumeLayout(false);
            flowLayoutPanel9.PerformLayout();
            flowLayoutPanel10.ResumeLayout(false);
            flowLayoutPanel10.PerformLayout();
            flowLayoutPanel11.ResumeLayout(false);
            flowLayoutPanel11.PerformLayout();
            flowLayoutPanel12.ResumeLayout(false);
            flowLayoutPanel12.PerformLayout();
            flowLayoutPanel13.ResumeLayout(false);
            flowLayoutPanel13.PerformLayout();
            flowLayoutPanel14.ResumeLayout(false);
            flowLayoutPanel14.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnDraggableMachine1;
        private FlowLayoutPanel fLPanelProperties;
        private System.Windows.Forms.Timer timerPropertiesPanel;
        private FlowLayoutPanel flowLayoutPanel1;
        private FlowLayoutPanel flowLayoutPanel2;
        private Label label3;
        private TextBox txtBoxMachineName;
        private FlowLayoutPanel flowLayoutPanel3;
        private Label label4;
        private TextBox txtBoxX;
        private FlowLayoutPanel flowLayoutPanel4;
        private Label label5;
        private TextBox txtBoxY;
        private Button btnPanelClose;
        private Button btnDraggableMachine0;
        private Button btnConnector0;
        private Button btnConnector1;
        private FlowLayoutPanel flowLayoutPanel5;
        private Label lblModel;
        private TextBox txtModel;
        private FlowLayoutPanel flowLayoutPanel6;
        private Label lblType;
        private TextBox txtType;
        private FlowLayoutPanel flowLayoutPanel7;
        private Label lblProtocol;
        private TextBox txtProtocol;
        private FlowLayoutPanel flowLayoutPanel8;
        private Label lblDownloadLocation;
        private TextBox txtDownloadLocation;
        private FlowLayoutPanel flowLayoutPanel9;
        private Label lblBackUpLocation;
        private TextBox txtBackUpLocation;
        private FlowLayoutPanel flowLayoutPanel10;
        private Label lblCOM;
        private TextBox txtCOM;
        private FlowLayoutPanel flowLayoutPanel11;
        private Label lblBaudRate;
        private TextBox txtBaudRate;
        private FlowLayoutPanel flowLayoutPanel12;
        private Label lblParity;
        private TextBox txtParity;
        private FlowLayoutPanel flowLayoutPanel13;
        private Label lblDataBits;
        private TextBox txtDataBits;
        private FlowLayoutPanel flowLayoutPanel14;
        private Label lblLine;
        private TextBox txtLineName;
    }
}