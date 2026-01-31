namespace EfCoreWinFormsApp
{
    partial class Connectivity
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Connectivity));
            panelBar = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            picLoggedInUserPhoto = new PictureBox();
            lblLoginUserNameAccess = new Label();
            label1 = new Label();
            pictureBoxHamMenu = new PictureBox();
            flowPanelSideBar = new FlowLayoutPanel();
            btnDashboard = new Button();
            btnOffset = new Button();
            btnSetting = new Button();
            btnUpload = new Button();
            btnLine = new Button();
            btnMachine = new Button();
            btnCreateUser = new Button();
            btnModel = new Button();
            btnType = new Button();
            btnProtocol = new Button();
            btnRhsRg131 = new Button();
            btnResources = new Button();
            btnAbout = new Button();
            btnLogout = new Button();
            panel2 = new Panel();
            timerSideBarTransition = new System.Windows.Forms.Timer(components);
            panelBar.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLoggedInUserPhoto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxHamMenu).BeginInit();
            flowPanelSideBar.SuspendLayout();
            SuspendLayout();
            // 
            // panelBar
            // 
            panelBar.BackColor = Color.White;
            panelBar.Controls.Add(flowLayoutPanel1);
            panelBar.Controls.Add(label1);
            panelBar.Controls.Add(pictureBoxHamMenu);
            panelBar.Dock = DockStyle.Top;
            panelBar.Location = new Point(0, 0);
            panelBar.Name = "panelBar";
            panelBar.Size = new Size(895, 57);
            panelBar.TabIndex = 0;
            panelBar.DoubleClick += panelBar_DoubleClick;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.Transparent;
            flowLayoutPanel1.Controls.Add(picLoggedInUserPhoto);
            flowLayoutPanel1.Controls.Add(lblLoginUserNameAccess);
            flowLayoutPanel1.Dock = DockStyle.Right;
            flowLayoutPanel1.Enabled = false;
            flowLayoutPanel1.Location = new Point(702, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(193, 57);
            flowLayoutPanel1.TabIndex = 20;
            flowLayoutPanel1.Paint += flowLayoutPanel1_Paint;
            // 
            // picLoggedInUserPhoto
            // 
            picLoggedInUserPhoto.Margin = new Padding(3, 12, 6, 3);
            picLoggedInUserPhoto.Name = "picLoggedInUserPhoto";
            picLoggedInUserPhoto.Size = new Size(32, 32);
            picLoggedInUserPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            picLoggedInUserPhoto.BackColor = Color.White;
            picLoggedInUserPhoto.BorderStyle = BorderStyle.FixedSingle;
            picLoggedInUserPhoto.TabStop = false;
            // 
            // lblLoginUserNameAccess
            // 
            lblLoginUserNameAccess.AutoSize = true;
            lblLoginUserNameAccess.BackColor = Color.Transparent;
            lblLoginUserNameAccess.Margin = new Padding(3, 18, 3, 0);
            lblLoginUserNameAccess.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLoginUserNameAccess.ForeColor = SystemColors.ActiveCaptionText;
            lblLoginUserNameAccess.Name = "lblLoginUserNameAccess";
            lblLoginUserNameAccess.Size = new Size(95, 19);
            lblLoginUserNameAccess.TabIndex = 21;
            lblLoginUserNameAccess.Text = "No Login user";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.ImeMode = ImeMode.NoControl;
            label1.Location = new Point(47, 19);
            label1.Name = "label1";
            label1.Size = new Size(84, 19);
            label1.TabIndex = 19;
            label1.Text = "DPDS Menu";
            // 
            // pictureBoxHamMenu
            // 
            pictureBoxHamMenu.Image = (Image)resources.GetObject("pictureBoxHamMenu.Image");
            pictureBoxHamMenu.ImeMode = ImeMode.NoControl;
            pictureBoxHamMenu.Location = new Point(8, 19);
            pictureBoxHamMenu.Margin = new Padding(3, 2, 3, 2);
            pictureBoxHamMenu.Name = "pictureBoxHamMenu";
            pictureBoxHamMenu.Size = new Size(33, 20);
            pictureBoxHamMenu.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxHamMenu.TabIndex = 18;
            pictureBoxHamMenu.TabStop = false;
            pictureBoxHamMenu.Click += pictureBoxHamMenu_Click;
            // 
            // flowPanelSideBar
            // 
            flowPanelSideBar.BackColor = SystemColors.ActiveCaptionText;
            flowPanelSideBar.Controls.Add(btnDashboard);
            flowPanelSideBar.Controls.Add(btnOffset);
            flowPanelSideBar.Controls.Add(btnSetting);
            flowPanelSideBar.Controls.Add(btnUpload);
            flowPanelSideBar.Controls.Add(btnLine);
            flowPanelSideBar.Controls.Add(btnMachine);
            flowPanelSideBar.Controls.Add(btnCreateUser);
            flowPanelSideBar.Controls.Add(btnModel);
            flowPanelSideBar.Controls.Add(btnType);
            flowPanelSideBar.Controls.Add(btnProtocol);
            flowPanelSideBar.Controls.Add(btnRhsRg131);
            flowPanelSideBar.Controls.Add(btnResources);
            flowPanelSideBar.Controls.Add(btnAbout);
            flowPanelSideBar.Controls.Add(btnLogout);
            flowPanelSideBar.Dock = DockStyle.Left;
            flowPanelSideBar.Location = new Point(0, 57);
            flowPanelSideBar.Name = "flowPanelSideBar";
            flowPanelSideBar.Size = new Size(261, 692);
            flowPanelSideBar.TabIndex = 1;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(23, 24, 29);
            btnDashboard.BackgroundImageLayout = ImageLayout.None;
            btnDashboard.FlatAppearance.BorderColor = Color.Black;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Image = (Image)resources.GetObject("btnDashboard.Image");
            btnDashboard.ImageAlign = ContentAlignment.MiddleLeft;
            btnDashboard.ImeMode = ImeMode.NoControl;
            btnDashboard.Location = new Point(3, 2);
            btnDashboard.Margin = new Padding(3, 2, 3, 2);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Padding = new Padding(26, 0, 0, 0);
            btnDashboard.Size = new Size(243, 50);
            btnDashboard.TabIndex = 11;
            btnDashboard.Text = "     Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // btnOffset
            // 
            btnOffset.BackColor = Color.Black;
            btnOffset.BackgroundImageLayout = ImageLayout.None;
            btnOffset.FlatAppearance.BorderColor = Color.Black;
            btnOffset.FlatStyle = FlatStyle.Flat;
            btnOffset.ForeColor = Color.White;
            btnOffset.ImageAlign = ContentAlignment.MiddleLeft;
            btnOffset.ImeMode = ImeMode.NoControl;
            btnOffset.Location = new Point(3, 56);
            btnOffset.Margin = new Padding(3, 2, 3, 2);
            btnOffset.Name = "btnOffset";
            btnOffset.Padding = new Padding(26, 0, 0, 0);
            btnOffset.Size = new Size(243, 50);
            btnOffset.TabIndex = 15;
            btnOffset.Text = "     Offset";
            btnOffset.TextAlign = ContentAlignment.MiddleLeft;
            btnOffset.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnOffset.UseVisualStyleBackColor = false;
            btnOffset.Visible = false;
            btnOffset.Click += btnOffset_Click;
            // 
            // btnSetting
            // 
            btnSetting.BackColor = Color.Black;
            btnSetting.BackgroundImageLayout = ImageLayout.None;
            btnSetting.FlatAppearance.BorderColor = Color.Black;
            btnSetting.FlatStyle = FlatStyle.Flat;
            btnSetting.ForeColor = Color.White;
            btnSetting.ImageAlign = ContentAlignment.MiddleLeft;
            btnSetting.ImeMode = ImeMode.NoControl;
            btnSetting.Location = new Point(3, 110);
            btnSetting.Margin = new Padding(3, 2, 3, 2);
            btnSetting.Name = "btnSetting";
            btnSetting.Padding = new Padding(26, 0, 0, 0);
            btnSetting.Size = new Size(243, 50);
            btnSetting.TabIndex = 12;
            btnSetting.Text = "     Configuration Setting";
            btnSetting.TextAlign = ContentAlignment.MiddleLeft;
            btnSetting.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSetting.UseVisualStyleBackColor = false;
            btnSetting.Visible = false;
            btnSetting.Click += btnSetting_Click;
            // 
            // btnUpload
            // 
            btnUpload.BackColor = Color.Black;
            btnUpload.BackgroundImageLayout = ImageLayout.None;
            btnUpload.FlatAppearance.BorderColor = Color.Black;
            btnUpload.FlatStyle = FlatStyle.Flat;
            btnUpload.ForeColor = Color.White;
            btnUpload.ImageAlign = ContentAlignment.MiddleLeft;
            btnUpload.ImeMode = ImeMode.NoControl;
            btnUpload.Location = new Point(3, 164);
            btnUpload.Margin = new Padding(3, 2, 3, 2);
            btnUpload.Name = "btnUpload";
            btnUpload.Padding = new Padding(26, 0, 0, 0);
            btnUpload.Size = new Size(243, 50);
            btnUpload.TabIndex = 17;
            btnUpload.Text = "     Upload Configuration";
            btnUpload.TextAlign = ContentAlignment.MiddleLeft;
            btnUpload.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnUpload.UseVisualStyleBackColor = false;
            btnUpload.Visible = false;
            btnUpload.Click += btnUpload_Click;
            // 
            // btnLine
            // 
            btnLine.BackColor = Color.Black;
            btnLine.BackgroundImageLayout = ImageLayout.None;
            btnLine.FlatAppearance.BorderColor = Color.Black;
            btnLine.FlatStyle = FlatStyle.Flat;
            btnLine.ForeColor = Color.White;
            btnLine.ImageAlign = ContentAlignment.MiddleLeft;
            btnLine.ImeMode = ImeMode.NoControl;
            btnLine.Location = new Point(3, 218);
            btnLine.Margin = new Padding(3, 2, 3, 2);
            btnLine.Name = "btnLine";
            btnLine.Padding = new Padding(26, 0, 0, 0);
            btnLine.Size = new Size(243, 50);
            btnLine.TabIndex = 21;
            btnLine.Text = "     Factory Line";
            btnLine.TextAlign = ContentAlignment.MiddleLeft;
            btnLine.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLine.UseVisualStyleBackColor = false;
            btnLine.Visible = false;
            btnLine.Click += btnLine_Click;
            // 
            // btnMachine
            // 
            btnMachine.BackColor = Color.Black;
            btnMachine.BackgroundImageLayout = ImageLayout.None;
            btnMachine.FlatAppearance.BorderColor = Color.Black;
            btnMachine.FlatStyle = FlatStyle.Flat;
            btnMachine.ForeColor = Color.White;
            btnMachine.ImageAlign = ContentAlignment.MiddleLeft;
            btnMachine.ImeMode = ImeMode.NoControl;
            btnMachine.Location = new Point(3, 272);
            btnMachine.Margin = new Padding(3, 2, 3, 2);
            btnMachine.Name = "btnMachine";
            btnMachine.Padding = new Padding(26, 0, 0, 0);
            btnMachine.Size = new Size(243, 50);
            btnMachine.TabIndex = 16;
            btnMachine.Text = "     Machine";
            btnMachine.TextAlign = ContentAlignment.MiddleLeft;
            btnMachine.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnMachine.UseVisualStyleBackColor = false;
            btnMachine.Visible = false;
            btnMachine.Click += btnMachine_Click;
            // 
            // btnCreateUser
            // 
            btnCreateUser.BackColor = Color.Black;
            btnCreateUser.BackgroundImageLayout = ImageLayout.None;
            btnCreateUser.FlatAppearance.BorderColor = Color.Black;
            btnCreateUser.FlatStyle = FlatStyle.Flat;
            btnCreateUser.ForeColor = Color.White;
            btnCreateUser.ImageAlign = ContentAlignment.MiddleLeft;
            btnCreateUser.ImeMode = ImeMode.NoControl;
            btnCreateUser.Location = new Point(3, 326);
            btnCreateUser.Margin = new Padding(3, 2, 3, 2);
            btnCreateUser.Name = "btnCreateUser";
            btnCreateUser.Padding = new Padding(26, 0, 0, 0);
            btnCreateUser.Size = new Size(243, 50);
            btnCreateUser.TabIndex = 14;
            btnCreateUser.Text = "     Manage Users";
            btnCreateUser.TextAlign = ContentAlignment.MiddleLeft;
            btnCreateUser.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCreateUser.UseVisualStyleBackColor = false;
            btnCreateUser.Visible = false;
            btnCreateUser.Click += btnCreateUser_Click;
            // 
            // btnModel
            // 
            btnModel.BackColor = Color.Black;
            btnModel.BackgroundImageLayout = ImageLayout.None;
            btnModel.FlatAppearance.BorderColor = Color.Black;
            btnModel.FlatStyle = FlatStyle.Flat;
            btnModel.ForeColor = Color.White;
            btnModel.ImageAlign = ContentAlignment.MiddleLeft;
            btnModel.ImeMode = ImeMode.NoControl;
            btnModel.Location = new Point(3, 380);
            btnModel.Margin = new Padding(3, 2, 3, 2);
            btnModel.Name = "btnModel";
            btnModel.Padding = new Padding(26, 0, 0, 0);
            btnModel.Size = new Size(243, 50);
            btnModel.TabIndex = 18;
            btnModel.Text = "     Model";
            btnModel.TextAlign = ContentAlignment.MiddleLeft;
            btnModel.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnModel.UseVisualStyleBackColor = false;
            btnModel.Visible = false;
            btnModel.Click += btnModel_Click;
            // 
            // btnType
            // 
            btnType.BackColor = Color.Black;
            btnType.BackgroundImageLayout = ImageLayout.None;
            btnType.FlatAppearance.BorderColor = Color.Black;
            btnType.FlatStyle = FlatStyle.Flat;
            btnType.ForeColor = Color.White;
            btnType.ImageAlign = ContentAlignment.MiddleLeft;
            btnType.ImeMode = ImeMode.NoControl;
            btnType.Location = new Point(3, 434);
            btnType.Margin = new Padding(3, 2, 3, 2);
            btnType.Name = "btnType";
            btnType.Padding = new Padding(26, 0, 0, 0);
            btnType.Size = new Size(243, 50);
            btnType.TabIndex = 19;
            btnType.Text = "     Type";
            btnType.TextAlign = ContentAlignment.MiddleLeft;
            btnType.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnType.UseVisualStyleBackColor = false;
            btnType.Visible = false;
            btnType.Click += btnType_Click;
            // 
            // btnProtocol
            // 
            btnProtocol.BackColor = Color.Black;
            btnProtocol.BackgroundImageLayout = ImageLayout.None;
            btnProtocol.FlatAppearance.BorderColor = Color.Black;
            btnProtocol.FlatStyle = FlatStyle.Flat;
            btnProtocol.ForeColor = Color.White;
            btnProtocol.ImageAlign = ContentAlignment.MiddleLeft;
            btnProtocol.ImeMode = ImeMode.NoControl;
            btnProtocol.Location = new Point(3, 488);
            btnProtocol.Margin = new Padding(3, 2, 3, 2);
            btnProtocol.Name = "btnProtocol";
            btnProtocol.Padding = new Padding(26, 0, 0, 0);
            btnProtocol.Size = new Size(243, 50);
            btnProtocol.TabIndex = 22;
            btnProtocol.Text = "     Protocol";
            btnProtocol.TextAlign = ContentAlignment.MiddleLeft;
            btnProtocol.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnProtocol.UseVisualStyleBackColor = false;
            btnProtocol.Visible = false;
            btnProtocol.Click += btnProtocol_Click;
            // 
            // btnRhsRg131
            // 
            btnRhsRg131.BackColor = Color.Black;
            btnRhsRg131.BackgroundImageLayout = ImageLayout.None;
            btnRhsRg131.FlatAppearance.BorderColor = Color.Black;
            btnRhsRg131.FlatStyle = FlatStyle.Flat;
            btnRhsRg131.ForeColor = Color.White;
            btnRhsRg131.ImageAlign = ContentAlignment.MiddleLeft;
            btnRhsRg131.ImeMode = ImeMode.NoControl;
            btnRhsRg131.Location = new Point(3, 542);
            btnRhsRg131.Margin = new Padding(3, 2, 3, 2);
            btnRhsRg131.Name = "btnRhsRg131";
            btnRhsRg131.Padding = new Padding(26, 0, 0, 0);
            btnRhsRg131.Size = new Size(243, 50);
            btnRhsRg131.TabIndex = 23;
            btnRhsRg131.Text = "     RHS / RG131";
            btnRhsRg131.TextAlign = ContentAlignment.MiddleLeft;
            btnRhsRg131.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRhsRg131.UseVisualStyleBackColor = false;
            btnRhsRg131.Visible = false;
            // 
            // btnResources
            // 
            btnResources.BackColor = Color.Black;
            btnResources.BackgroundImageLayout = ImageLayout.None;
            btnResources.FlatAppearance.BorderColor = Color.Black;
            btnResources.FlatStyle = FlatStyle.Flat;
            btnResources.ForeColor = Color.White;
            btnResources.ImageAlign = ContentAlignment.MiddleLeft;
            btnResources.ImeMode = ImeMode.NoControl;
            btnResources.Location = new Point(3, 596);
            btnResources.Margin = new Padding(3, 2, 3, 2);
            btnResources.Name = "btnResources";
            btnResources.Padding = new Padding(26, 0, 0, 0);
            btnResources.Size = new Size(243, 50);
            btnResources.TabIndex = 20;
            btnResources.Text = "     Resources";
            btnResources.TextAlign = ContentAlignment.MiddleLeft;
            btnResources.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnResources.UseVisualStyleBackColor = false;
            btnResources.Visible = false;
            btnResources.Click += btnResources_Click;
            // 
            // btnAbout
            // 
            btnAbout.BackColor = Color.Black;
            btnAbout.BackgroundImageLayout = ImageLayout.None;
            btnAbout.FlatAppearance.BorderColor = Color.Black;
            btnAbout.FlatStyle = FlatStyle.Flat;
            btnAbout.ForeColor = Color.White;
            btnAbout.ImageAlign = ContentAlignment.MiddleLeft;
            btnAbout.ImeMode = ImeMode.NoControl;
            btnAbout.Location = new Point(3, 650);
            btnAbout.Margin = new Padding(3, 2, 3, 2);
            btnAbout.Name = "btnAbout";
            btnAbout.Padding = new Padding(26, 0, 0, 0);
            btnAbout.Size = new Size(243, 50);
            btnAbout.TabIndex = 13;
            btnAbout.Text = "     About";
            btnAbout.TextAlign = ContentAlignment.MiddleLeft;
            btnAbout.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAbout.UseVisualStyleBackColor = false;
            btnAbout.Visible = false;
            btnAbout.Click += btnAbout_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.Black;
            btnLogout.BackgroundImageLayout = ImageLayout.None;
            btnLogout.FlatAppearance.BorderColor = Color.Black;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.ForeColor = Color.White;
            btnLogout.ImageAlign = ContentAlignment.MiddleLeft;
            btnLogout.ImeMode = ImeMode.NoControl;
            btnLogout.Location = new Point(3, 704);
            btnLogout.Margin = new Padding(3, 2, 3, 2);
            btnLogout.Name = "btnLogout";
            btnLogout.Padding = new Padding(26, 0, 0, 0);
            btnLogout.Size = new Size(243, 50);
            btnLogout.TabIndex = 14;
            btnLogout.Text = "     Logout";
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // panel2
            // 
            panel2.AutoSize = true;
            panel2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panel2.Location = new Point(307, 193);
            panel2.Name = "panel2";
            panel2.Size = new Size(0, 0);
            panel2.TabIndex = 2;
            // 
            // timerSideBarTransition
            // 
            timerSideBarTransition.Interval = 10;
            timerSideBarTransition.Tick += timerSideBarTransition_Tick;
            // 
            // Connectivity
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 754);
            Controls.Add(panel2);
            Controls.Add(flowPanelSideBar);
            Controls.Add(panelBar);
            Icon = (Icon)resources.GetObject("$this.Icon");
            IsMdiContainer = true;
            Name = "Connectivity";
            Padding = new Padding(0, 0, 5, 5);
            Text = "Discrete Program Download System (DPDS)";
            Load += Connectivity_Load;
            MouseDown += Connectivity_MouseDown;
            MouseMove += Connectivity_MouseMove;
            MouseUp += Connectivity_MouseUp;
            panelBar.ResumeLayout(false);
            panelBar.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLoggedInUserPhoto).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxHamMenu).EndInit();
            flowPanelSideBar.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelBar;
        private FlowLayoutPanel flowPanelSideBar;
        private Panel panel2;
        private Button btnDashboard;
        private Button btnLogout;
        private Button btnAbout;
        private Button btnMachine;
        private Button btnUpload;
        private Button btnOffset;
        private Button btnSetting;
        private Label label1;
        private PictureBox pictureBoxHamMenu;
        private System.Windows.Forms.Timer timerSideBarTransition;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button btnCreateUser;
        private Button btnModel;
        private Button btnType;
        private Label lblLoginUserNameAccess;
        private Button btnResources;
        private Button btnLine;
        private Button btnProtocol;
        private Button btnRhsRg131;
        private PictureBox picLoggedInUserPhoto;
    }
}