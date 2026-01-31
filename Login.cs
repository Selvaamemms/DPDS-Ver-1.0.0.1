//using Microsoft.AspNetCore.Identity;
using EfCoreWinFormsApp.BusinessLogic.Hash;
using EfCoreWinFormsApp.BusinessLogic.Logging;
using EfCoreWinFormsApp.BusinessLogic.ResourceManager;
using EfCoreWinFormsApp.DB;
using EfCoreWinFormsApp.UserAccess;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace EfCoreWinFormsApp
{
    public partial class Login : Form
    {
        string dongleKey = string.Empty;

        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public Actor? Actor { get; private set; }

        public Login()
        {
            InitializeComponent();

            this.AcceptButton = btnLogin;

            this.StartPosition = FormStartPosition.CenterScreen;
            this.TopMost = true;

            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ControlBox = false;
            this.ShowInTaskbar = false;

            // Ensure we actually react when user types.
            txtUsername.TextChanged -= txtUsername_TextChanged;
            txtUsername.TextChanged -= txtUsername_TextChanged_1;
            txtUsername.TextChanged += txtUsername_TextChanged;

            ClearPhotoPreview();
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            ShowUserPhotoPreview(txtUsername.Text.Trim());
        }

        private void ShowUserPhotoPreview(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                ClearPhotoPreview();
                return;
            }

            try
            {
                using var db = new ApplicationDbContext();

                var photoBytes = db.Aspnetusers
                    .Where(u => u.UserName == username)
                    .Select(u => u.Photo)
                    .FirstOrDefault();

                if (photoBytes is { Length: > 0 })
                {
                    SetPhotoPreview(BytesToImage(photoBytes));
                }
                else
                {
                    ClearPhotoPreview();
                }
            }
            catch
            {
                ClearPhotoPreview();
            }
        }

        private static Image BytesToImage(byte[] bytes)
        {
            using var ms = new MemoryStream(bytes);
            using var tmp = Image.FromStream(ms, useEmbeddedColorManagement: true, validateImageData: true);
            return new Bitmap(tmp);
        }

        private void SetPhotoPreview(Image image)
        {
            picUserPhoto.Image?.Dispose();
            picUserPhoto.Image = image;
        }

        private void ClearPhotoPreview()
        {
            picUserPhoto.Image?.Dispose();
            picUserPhoto.Image = null;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            this.Activate();
        }
        private void Login_Load(object sender, EventArgs e)
        {
            // Set the form's location to the center of the screen
            var workingArea = Screen.PrimaryScreen?.WorkingArea;
            if (workingArea != null)
            {
                // workingArea is Rectangle?, so use .Value to access Width and Height
                this.Location = new Point(
                    (workingArea.Value.Width - this.Width) / 2,
                    (workingArea.Value.Height - this.Height) / 2);
            }

            //Get DongleKey1 from Resource
            //string dongleKey = Properties.Resources.DongleKey1;
            //dongleKey = DongleChecker.EncryptionHelper.Decrypt(dongleKey);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Perform login logic here
            // For example, check username and password against a database or API
            // If login is successful, close the form

            // change mouse pointer to hour glass
            this.Cursor = Cursors.WaitCursor;

            // get the username and password from the textboxes
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                //show dialog message box to enter username
                MessageBox.Show("Please enter both username and password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Cursor = Cursors.Default; // Reset cursor to default
                return;
            }

            if (!IsValidCPUSerialNumber() && username != "System")
            {
                // If CPU serial number is not valid, close the application
                MessageBox.Show("Invalid Host license. Application will now exit.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                this.Cursor = Cursors.Default; // Reset cursor to default
                return;
            }

            //get actor info using username
            ActorProvider actorProvider = new ActorProvider(new ApplicationDbContext());
            Actor? actor = actorProvider.GetActorByUserName(username);
            if (actor == null)
            {
                MessageBox.Show("User not found.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Cursor = Cursors.Default; // Reset cursor to default
                return;
            }


            // Here you would typically validate the username and password against a database or authentication service
            // For demonstration purposes, let's assume the login is always successful
            //if (username == "admin" && password == "password")
            //if (username == "admin" && password == "password" && dongleKey == "1234567890")


            // Check if the actor is not null and has a password
            if (actor == null || string.IsNullOrEmpty(actor.Password))
            {
                MessageBox.Show("User not found or password is not set.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Cursor = Cursors.Default; // Reset cursor to default
                return;
            }

            PasswordHasher passwordHasher = new PasswordHasher();
            var verifyPassword = passwordHasher.VerifyPassword(password, actor.Password);

            // Check if the password matches and the actor has at least one role
            if (actor.UserName == "System")
            {
                string resxPath = @"Resources.resx";

                ResourceManagerUtil resourceManagerUtil = new ResourceManagerUtil();
                var allResources = resourceManagerUtil.GetAll(resxPath);
                allResources.TryGetValue("root", out string? rootResource);

                if (string.IsNullOrEmpty(rootResource))
                {
                    MessageBox.Show("System resource not found in the resource file.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Cursor = Cursors.Default; // Reset cursor to default
                    return;
                }
                else if (passwordHasher.VerifyPassword(password, rootResource))
                {
                    this.Actor = actor; // Store the authenticated actor
                }
                else
                {
                    MessageBox.Show("Invalid username or password for System user.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Cursor = Cursors.Default; // Reset cursor to default
                    return;
                }



            }
            else if (verifyPassword && actor.Roles.Count > 0)
            {
                this.Actor = actor; // Store the authenticated actor
                // Login successful
                // MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                // Login failed
                MessageBox.Show("Invalid username or password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Cursor = Cursors.Default; // Reset cursor to default
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Cursor = Cursors.Default; // Reset cursor to default

            // Hide the login form
            this.Hide();
            this.Dispose(false);
        }

        private bool IsValidCPUSerialNumber()
        {
            // Implement your logic to validate the CPU serial number here
            CPU cpu = new CPU();
            string cpuSerial = cpu.SerialNumber();
            // get cpu serial number from resources.resx
            ResourceManagerUtil resourceManagerUtil = new ResourceManagerUtil();
            string hostCPUSerialNumber = resourceManagerUtil.GetAll("Resources.resx")["CPUSerialNumber"];

            if (!cpuSerial.Equals(hostCPUSerialNumber))
            {
                //MessageBox.Show("Invalid license for CPU Host.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppLogger.Log(LogLevel.Error, "Invalid license for CPU Host.");
                return false;
            }
            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Perform cancel logic here
            // For example, close the form without logging in
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
        private void txtUsername_TextChanged_1(object sender, EventArgs e)
        {

        }
    }
}
