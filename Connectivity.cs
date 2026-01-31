using ConnectivityWFApp.UserAccess;
using EfCoreWinFormsApp.BusinessLogic.Logging;
using EfCoreWinFormsApp.DB;
using EfCoreWinFormsApp.Machine;
using EfCoreWinFormsApp.UserAccess;
using Microsoft.EntityFrameworkCore;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace EfCoreWinFormsApp
{
    public partial class Connectivity : Form
    {
        Dashboard dashboard;
        About about;
        Configuration setting;
        Backup backup;
        Upload upload;
        Offset offset;
        AssignRole assignRole;
        //CreateAccount createAccount;
        UserRoleManagement createAccount;
        Machine.Model model;
        Machine.Type type;
        //Machine.Machine machine;
        Machine.Resources resources;
        LineManagement lineManagement;
        MachineManagement machine;
        ProtocolManagement protocolManagement;

        bool isLoggedIn = false;

        private readonly ApplicationDbContext _dbContext;
        private readonly Actor _actor;
        private bool isDragging = false;
        private Point dragStartPoint;

        private const int ResizeBorderWidth = 10; // Width of the resize area
        private bool isResizing = false;
        private Point resizeStartPoint;
        private ResizeDirection resizeDirection;

        // Add other forms as needed
        //public Offset(Dashboard dashboard, About about, Settings settings, Help help)
        //{
        //    InitializeComponent();
        //    this.dashboard = dashboard;
        //    this.about = about;
        //    this.settings = settings;
        //    this.help = help;
        //}

        public Connectivity(ApplicationDbContext dbContext, Actor actor)
        {
            InitializeComponent();
            _dbContext = dbContext;
            _actor = actor;


            //// Attach event handlers to panelBar
            //panelBar.MouseDown += PanelBar_MouseDown;
            //panelBar.MouseMove += PanelBar_MouseMove;
            //panelBar.MouseUp += PanelBar_MouseUp;

            //this.MouseDown += Connectivity_MouseDown;
            //this.MouseMove += Connectivity_MouseMove;
            //this.MouseUp += Connectivity_MouseUp;

        }

        private void Connectivity_Load(object sender, EventArgs e)
        {
            if (_actor.UserName == "System" || _actor.Roles.Count > 0)
            {
                isLoggedIn = true;

                SideBarAccessController sideBarAccessController = new SideBarAccessController(_actor);
                sideBarAccessController.ApplyAccess(flowPanelSideBar);

                this.Show();
                lblLoginUserNameAccess.Text = _actor.UserName + " (" + string.Join(", ", _actor.Roles) + ")";
                AppLogger.Log(LogLevel.Info, "User " + lblLoginUserNameAccess.Text + " login successful.");

                LoadLoggedInUserPhoto();
                return;
            }

            isLoggedIn = false;
            Application.Exit();
        }

        private void LoadLoggedInUserPhoto()
        {
            picLoggedInUserPhoto.Image?.Dispose();
            picLoggedInUserPhoto.Image = null;

            try
            {
                var bytes = _dbContext.Aspnetusers
                    .Where(u => u.UserName == _actor.UserName)
                    .Select(u => u.Photo)
                    .FirstOrDefault();

                if (bytes is not { Length: > 0 }) return;

                using var ms = new MemoryStream(bytes);
                using var img = Image.FromStream(ms, useEmbeddedColorManagement: true, validateImageData: true);
                picLoggedInUserPhoto.Image = new Bitmap(img);
            }
            catch (Exception ex)
            {
                AppLogger.Log(LogLevel.Error, $"Failed to load user photo for '{_actor.UserName}'. {ex.Message}");
            }
        }

        bool sideBarExpand = false;
        private void timerSideBarTransition_Tick(object sender, EventArgs e)
        {
            if (sideBarExpand)
            {
                // Expand the sidebar
                if (flowPanelSideBar.Width < 290)
                {
                    flowPanelSideBar.Width += 10;
                }
                else
                {
                    timerSideBarTransition.Stop();
                    sideBarExpand = false;
                }
            }
            else
            {
                // Collapse the sidebar
                if (flowPanelSideBar.Width > 50)
                {
                    flowPanelSideBar.Width -= 10;
                }
                else
                {
                    timerSideBarTransition.Stop();
                    sideBarExpand = true;
                }
            }
        }

        private void pictureBoxHamMenu_Click(object sender, EventArgs e)
        {
            timerSideBarTransition.Start();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            if (dashboard == null || dashboard.IsDisposed)
            {
                // With this line, passing the required dbContext parameter:
                dashboard = new Dashboard(_dbContext);
                dashboard.FormClosed += (s, args) => dashboard = null; // Reset the reference when the form is closed
                dashboard.MdiParent = this;
                dashboard.Dock = DockStyle.Fill; // Set the Dock property to fill the parent form
                dashboard.Show();
            }
            else
            {
                dashboard.BringToFront();
            }
        }

        private void Dashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            dashboard = null; // Reset the reference when the form is closed
        }

        private void btnSetting_Click(object sender, EventArgs e)
        {
            if (setting == null || setting.IsDisposed)
            {
                setting = new Configuration(_dbContext);
                setting.FormClosed += (s, args) => setting = null; // Reset the reference when the form is closed
                setting.MdiParent = this;
                setting.Dock = DockStyle.Fill; // Set the Dock property to fill the parent form
                setting.Show();
            }
            else
            {
                setting.BringToFront();
            }
        }

        private void Setting_FormClosed(object sender, FormClosedEventArgs e)
        {
            setting = null; // Reset the reference when the form is closed
        }

        private void btnOffset_Click(object sender, EventArgs e)
        {
            if (offset == null || offset.IsDisposed)
            {
                offset = new Offset(_dbContext);
                offset.FormClosed += (s, args) => setting = null; // Reset the reference when the form is closed
                offset.MdiParent = this;
                offset.Dock = DockStyle.Fill; // Set the Dock property to fill the parent form
                offset.Show();
            }
            else
            {
                offset.BringToFront();
            }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            if (upload == null || upload.IsDisposed)
            {
                upload = new Upload(_dbContext);
                upload.FormClosed += (s, args) => upload = null; // Reset the reference when the form is closed
                upload.MdiParent = this;
                upload.Dock = DockStyle.Fill; // Set the Dock property to fill the parent form

                // Ensure scrolled to top when shown within MDI
                upload.Shown += (s, args) => upload.ScrollToTop();

                upload.Show();

                // Also force scroll after first layout cycle
                upload.BeginInvoke(new Action(upload.ScrollToTop));
            }
            else
            {
                upload.BringToFront();
                // When reselecting the menu, force top scroll again
                try
                {
                    upload.ScrollToTop();
                    upload.BeginInvoke(new Action(upload.ScrollToTop));
                }
                catch { }
            }
        }
        private void Upload_FormClosed(object sender, FormClosedEventArgs e)
        {
            upload = null; // Reset the reference when the form is closed
        }

        private void btnMachine_Click(object sender, EventArgs e)
        {
            if (machine == null || machine.IsDisposed)
            {
                //machine = new Machine.Machine(_dbContext);
                machine = new MachineManagement(_dbContext);

                machine.FormClosed += (s, args) => machine = null; // Reset the reference when the form is closed
                machine.MdiParent = this;
                machine.Dock = DockStyle.Fill; // Set the Dock property to fill the parent form
                machine.Show();
            }
            else
            {
                machine.BringToFront();
            }
        }
        private void Backup_FormClosed(object sender, FormClosedEventArgs e)
        {
            backup = null; // Reset the reference when the form is closed
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            if (about == null || about.IsDisposed)
            {
                about = new About();
                about.FormClosed += (s, args) => about = null; // Reset the reference when the form is closed
                about.MdiParent = this;
                about.Dock = DockStyle.Fill; // Set the Dock property to fill the parent form
                about.Show();
            }
            else
            {
                about.BringToFront();
            }
        }
        private void About_FormClosed(object sender, FormClosedEventArgs e)
        {
            about = null; // Reset the reference when the form is closed
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (this.IsMdiContainer)
            {
                // Close all child forms
                foreach (Form childForm in this.MdiChildren)
                {
                    childForm.Close();
                }
            }
            // Close the main form
            this.Close();
        }

        private void panelBar_DoubleClick(object sender, EventArgs e)
        {
            if (this != null)
            {
                if (this.WindowState == FormWindowState.Maximized)
                {
                    this.WindowState = FormWindowState.Normal;
                }
                else
                {
                    this.WindowState = FormWindowState.Maximized;
                    //this.Bounds = Screen.FromControl(this).WorkingArea;
                }
            }
        }

        private void PanelBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                dragStartPoint = e.Location; // Store the starting point of the drag
            }
        }

        private void PanelBar_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                // Calculate the new position of the form
                Point newLocation = new Point(
                    this.Location.X + e.X - dragStartPoint.X,
                    this.Location.Y + e.Y - dragStartPoint.Y
                );

                // Update the form's location
                this.Location = newLocation;
            }
        }

        private void PanelBar_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = false; // Stop dragging
            }
        }

        private void Connectivity_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && resizeDirection != ResizeDirection.None)
            {
                isResizing = true;
                resizeStartPoint = e.Location;
            }
        }

        private void Connectivity_MouseMove(object sender, MouseEventArgs e)
        {
            if (isResizing)
            {
                PerformResize(e.Location);
            }
            else
            {
                UpdateResizeDirection(e.Location);
            }
        }

        private void Connectivity_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isResizing = false;
                resizeDirection = ResizeDirection.None;
                this.Cursor = Cursors.Default;
            }
            else
            {
                UpdateResizeDirection(e.Location);
            }
        }

        private void Connectivity_MouseLeave(object sender, MouseEventArgs e)
        {
            isResizing = false;
            resizeDirection = ResizeDirection.None;
            this.Cursor = Cursors.Default;
        }

        private void UpdateResizeDirection(Point mousePosition)
        {
            // Determine which edge or corner the mouse is near
            if (mousePosition.X <= ResizeBorderWidth && mousePosition.Y <= ResizeBorderWidth)
            {
                resizeDirection = ResizeDirection.TopLeft;
                this.Cursor = Cursors.SizeNWSE;
            }
            else if (mousePosition.X >= this.Width - ResizeBorderWidth && mousePosition.Y <= ResizeBorderWidth)
            {
                resizeDirection = ResizeDirection.TopRight;
                this.Cursor = Cursors.SizeNESW;
            }
            else if (mousePosition.X <= ResizeBorderWidth && mousePosition.Y >= this.Height - ResizeBorderWidth)
            {
                resizeDirection = ResizeDirection.BottomLeft;
                this.Cursor = Cursors.SizeNESW;
            }
            else if (mousePosition.X >= this.Width - ResizeBorderWidth && mousePosition.Y >= this.Height - ResizeBorderWidth)
            {
                resizeDirection = ResizeDirection.BottomRight;
                this.Cursor = Cursors.SizeNWSE;
            }
            else if (mousePosition.X <= ResizeBorderWidth)
            {
                resizeDirection = ResizeDirection.Left;
                this.Cursor = Cursors.SizeWE;
            }
            else if (mousePosition.X >= this.Width - ResizeBorderWidth)
            {
                resizeDirection = ResizeDirection.Right;
                this.Cursor = Cursors.SizeWE;
            }
            else if (mousePosition.Y <= ResizeBorderWidth)
            {
                resizeDirection = ResizeDirection.Top;
                this.Cursor = Cursors.SizeNS;
            }
            else if (mousePosition.Y >= this.Height - ResizeBorderWidth)
            {
                resizeDirection = ResizeDirection.Bottom;
                this.Cursor = Cursors.SizeNS;
            }
            else
            {
                resizeDirection = ResizeDirection.None;
                this.Cursor = Cursors.Default;
            }
        }

        private void PerformResize(Point mousePosition)
        {
            // Resize the form based on the resize direction
            switch (resizeDirection)
            {
                case ResizeDirection.Left:
                    this.Width += this.Left - mousePosition.X;
                    this.Left = mousePosition.X;
                    break;
                case ResizeDirection.Right:
                    this.Width = mousePosition.X;
                    break;
                case ResizeDirection.Top:
                    this.Height += this.Top - mousePosition.Y;
                    this.Top = mousePosition.Y;
                    break;
                case ResizeDirection.Bottom:
                    this.Height = mousePosition.Y;
                    break;
                case ResizeDirection.TopLeft:
                    this.Width += this.Left - mousePosition.X;
                    this.Left = mousePosition.X;
                    this.Height += this.Top - mousePosition.Y;
                    this.Top = mousePosition.Y;
                    break;
                case ResizeDirection.TopRight:
                    this.Width = mousePosition.X;
                    this.Height += this.Top - mousePosition.Y;
                    this.Top = mousePosition.Y;
                    break;
                case ResizeDirection.BottomLeft:
                    this.Width += this.Left - mousePosition.X;
                    this.Left = mousePosition.X;
                    this.Height = mousePosition.Y;
                    break;
                case ResizeDirection.BottomRight:
                    this.Width = mousePosition.X;
                    this.Height = mousePosition.Y;
                    break;
            }
        }

        private void btnCreateUser_Click(object sender, EventArgs e)
        {
            if (createAccount == null || createAccount.IsDisposed)
            {
                //createAccount = new CreateAccount(_dbContext);
                createAccount = new UserRoleManagement(_dbContext);
                createAccount.FormClosed += (s, args) => createAccount = null; // Reset the reference when the form is closed
                createAccount.MdiParent = this;
                createAccount.Dock = DockStyle.Fill; // Set the Dock property to fill the parent form
                createAccount.Show();
            }
            else
            {
                createAccount.BringToFront();
            }
        }

        private void btnModel_Click(object sender, EventArgs e)
        {
            if (model == null || model.IsDisposed)
            {
                model = new Machine.Model(_dbContext);
                model.FormClosed += (s, args) => model = null; // Reset the reference when the form is closed
                model.MdiParent = this;
                model.Dock = DockStyle.Fill; // Set the Dock property to fill the parent form
                model.Show();
            }
            else
            {
                model.BringToFront();
            }
        }

        private void btnType_Click(object sender, EventArgs e)
        {
            if (type == null || type.IsDisposed)
            {
                type = new Machine.Type(_dbContext);
                type.FormClosed += (s, args) => type = null; // Reset the reference when the form is closed
                type.MdiParent = this;
                type.Dock = DockStyle.Fill; // Set the Dock property to fill the parent form
                type.Show();
            }
            else
            {
                type.BringToFront();
            }
        }

        private void btnResources_Click(object sender, EventArgs e)
        {
            if (resources == null || resources.IsDisposed)
            {
                resources = new Machine.Resources(@"Resources.resx");
                resources.FormClosed += (s, args) => type = null; // Reset the reference when the form is closed
                resources.MdiParent = this;
                resources.Dock = DockStyle.Fill; // Set the Dock property to fill the parent form
                resources.Show();
            }
            else
            {
                resources.BringToFront();
            }
        }

        private void btnLine_Click(object sender, EventArgs e)
        {
            if (lineManagement == null || lineManagement.IsDisposed)
            {
                lineManagement = new Machine.LineManagement(_dbContext);
                lineManagement.FormClosed += (s, args) => model = null; // Reset the reference when the form is closed
                lineManagement.MdiParent = this;
                lineManagement.Dock = DockStyle.Fill; // Set the Dock property to fill the parent form
                lineManagement.Show();
            }
            else
            {
                lineManagement.BringToFront();
            }
        }

        private void btnProtocol_Click(object sender, EventArgs e)
        {
            if (protocolManagement == null || protocolManagement.IsDisposed)
            {
                protocolManagement = new ProtocolManagement(_dbContext);
                protocolManagement.FormClosed += (s, args) => protocolManagement = null;
                protocolManagement.MdiParent = this;
                protocolManagement.Dock = DockStyle.Fill;
                protocolManagement.Show();
            }
            else
            {
                protocolManagement.BringToFront();
            }
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private enum ResizeDirection
        {
            None,
            Left,
            Right,
            Top,
            Bottom,
            TopLeft,
            TopRight,
            BottomLeft,
            BottomRight
        }
    }
}
