using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using EfCoreWinFormsApp.BusinessLogic.Hash;
using EfCoreWinFormsApp.BusinessLogic.Logging;
using EfCoreWinFormsApp.DB;
using EfCoreWinFormsApp.DB.Models;
using Microsoft.EntityFrameworkCore;

namespace EfCoreWinFormsApp.UserAccess
{
    public class UserRoleManagement : Form
    {
        private readonly ApplicationDbContext _dbContext;

        private DataGridView dgvUsers;
        private TextBox txtUserName;
        private TextBox txtEmployeeId;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;
        private CheckedListBox clbRoles;
        private Button btnCreate;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Label lblUserName;
        private Label lblEmployeeId;
        private Label lblPassword;
        private Label lblConfirmPassword;
        private Label lblRoles;

        private PictureBox picUserPhoto;
        private Button btnUploadPhoto;
        private Button btnRemovePhoto;

        private string? _selectedUserId;

        public UserRoleManagement(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            InitializeUi();
            WireEvents();
        }

        private void InitializeUi()
        {
            Text = "User & Role Management";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1100, 650);
            FormBorderStyle = FormBorderStyle.None;
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;

            dgvUsers = new DataGridView
            {
                Dock = DockStyle.Top,
                Height = 320,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            // Inputs panel arranged in 6 columns: Label, Text, Label, Text, Photo, PhotoButtons
            var inputPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 6,
                RowCount = 3,
                Padding = new Padding(16)
            };

            inputPanel.ColumnStyles.Clear();
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F)); // photo
            inputPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F)); // photo buttons

            inputPanel.RowStyles.Clear();
            inputPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            inputPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            inputPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 160F));

            lblUserName = new Label { Text = "Username", AutoSize = true, Margin = new Padding(0, 6, 8, 6) };
            txtUserName = new TextBox { Font = new Font("Segoe UI", 10F), Dock = DockStyle.Fill, Margin = new Padding(0, 0, 16, 0) };

            lblEmployeeId = new Label { Text = "Employee ID", AutoSize = true, Margin = new Padding(0, 6, 8, 6) };
            txtEmployeeId = new TextBox { Font = new Font("Segoe UI", 10F), Dock = DockStyle.Fill };

            lblPassword = new Label { Text = "Password", AutoSize = true, Margin = new Padding(0, 6, 8, 6) };
            txtPassword = new TextBox { Font = new Font("Segoe UI", 10F), Dock = DockStyle.Fill, UseSystemPasswordChar = true, Margin = new Padding(0, 0, 16, 0) };

            lblConfirmPassword = new Label { Text = "Confirm", AutoSize = true, Margin = new Padding(0, 6, 8, 6) };
            txtConfirmPassword = new TextBox { Font = new Font("Segoe UI", 10F), Dock = DockStyle.Fill, UseSystemPasswordChar = true };

            lblRoles = new Label { Text = "Roles", AutoSize = true, Margin = new Padding(0, 6, 8, 6) };
            clbRoles = new CheckedListBox { Dock = DockStyle.Fill, CheckOnClick = true, Font = new Font("Segoe UI", 11F) };

            picUserPhoto = new PictureBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                SizeMode = PictureBoxSizeMode.Zoom
            };

            btnUploadPhoto = new Button { Text = "Upload Photo", AutoSize = true, Font = new Font("Segoe UI", 10F) };
            btnRemovePhoto = new Button { Text = "Remove", AutoSize = true, Font = new Font("Segoe UI", 10F) };

            var photoButtonsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(0)
            };
            photoButtonsPanel.Controls.Add(btnUploadPhoto);
            photoButtonsPanel.Controls.Add(btnRemovePhoto);

            inputPanel.Controls.Add(lblUserName, 0, 0);
            inputPanel.Controls.Add(txtUserName, 1, 0);
            inputPanel.Controls.Add(lblEmployeeId, 2, 0);
            inputPanel.Controls.Add(txtEmployeeId, 3, 0);

            inputPanel.Controls.Add(lblPassword, 0, 1);
            inputPanel.Controls.Add(txtPassword, 1, 1);
            inputPanel.Controls.Add(lblConfirmPassword, 2, 1);
            inputPanel.Controls.Add(txtConfirmPassword, 3, 1);

            inputPanel.Controls.Add(lblRoles, 0, 2);
            inputPanel.Controls.Add(clbRoles, 1, 2);
            inputPanel.SetColumnSpan(clbRoles, 3);

            inputPanel.Controls.Add(picUserPhoto, 4, 0);
            inputPanel.SetRowSpan(picUserPhoto, 3);

            inputPanel.Controls.Add(photoButtonsPanel, 5, 0);
            inputPanel.SetRowSpan(photoButtonsPanel, 3);

            // Buttons panel left-aligned
            btnCreate = new Button { Text = "Create", AutoSize = true, Font = new Font("Segoe UI", 10F) };
            btnUpdate = new Button { Text = "Update", AutoSize = true, Font = new Font("Segoe UI", 10F) };
            btnDelete = new Button { Text = "Delete", AutoSize = true, Font = new Font("Segoe UI", 10F) };
            btnClear = new Button { Text = "Clear", AutoSize = true, Font = new Font("Segoe UI", 10F) };

            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(16, 8, 16, 8)
            };
            buttonPanel.Controls.Add(btnCreate);
            buttonPanel.Controls.Add(btnUpdate);
            buttonPanel.Controls.Add(btnDelete);
            buttonPanel.Controls.Add(btnClear);

            Controls.Add(buttonPanel);
            Controls.Add(inputPanel);
            Controls.Add(dgvUsers);

            Load += (s, e) =>
            {
                LoadRoles();
                LoadUsers();
                ClearPhotoPreview();
            };
        }

        private void WireEvents()
        {
            dgvUsers.SelectionChanged += DgvUsers_SelectionChanged;
            btnCreate.Click += BtnCreate_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += BtnClear_Click;

            btnUploadPhoto.Click += BtnUploadPhoto_Click;
            btnRemovePhoto.Click += BtnRemovePhoto_Click;
        }

        private void BtnUploadPhoto_Click(object? sender, EventArgs e)
        {
            if (_selectedUserId == null)
            {
                MessageBox.Show("Select a user before uploading a photo.");
                return;
            }

            using var ofd = new OpenFileDialog
            {
                Title = "Select user photo",
                Filter = "Images (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp|All files (*.*)|*.*",
                Multiselect = false
            };

            if (ofd.ShowDialog(this) != DialogResult.OK) return;

            byte[] bytes;
            try
            {
                bytes = File.ReadAllBytes(ofd.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to read file. {ex.Message}");
                return;
            }

            Image img;
            try
            {
                img = BytesToImage(bytes);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Selected file is not a valid image. {ex.Message}");
                return;
            }

            var user = _dbContext.Aspnetusers.FirstOrDefault(u => u.Id == _selectedUserId);
            if (user == null)
            {
                MessageBox.Show("User not found.");
                return;
            }

            user.Photo = bytes;

            try
            {
                _dbContext.SaveChanges();
                SetPhotoPreview(img);
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show($"Failed to save photo. {ex.GetBaseException().Message}");
            }
        }

        private void BtnRemovePhoto_Click(object? sender, EventArgs e)
        {
            if (_selectedUserId == null)
            {
                MessageBox.Show("Select a user.");
                return;
            }

            var user = _dbContext.Aspnetusers.FirstOrDefault(u => u.Id == _selectedUserId);
            if (user == null) return;

            user.Photo = null;

            try
            {
                _dbContext.SaveChanges();
                ClearPhotoPreview();
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show($"Failed to remove photo. {ex.GetBaseException().Message}");
            }
        }

        private void DgvUsers_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null || dgvUsers.CurrentRow.Index < 0) return;
            var row = dgvUsers.CurrentRow;
            if (row?.Cells["Id"]?.Value == null) return;

            _selectedUserId = Convert.ToString(row.Cells["Id"].Value);
            txtUserName.Text = Convert.ToString(row.Cells["UserName"].Value) ?? string.Empty;
            txtEmployeeId.Text = Convert.ToString(row.Cells["EmployeeId"].Value) ?? string.Empty;
            txtPassword.Clear();
            txtConfirmPassword.Clear();

            var user = _dbContext.Aspnetusers
                .Where(u => u.Id == _selectedUserId)
                .Include(u => u.Roles)
                .FirstOrDefault();
            if (user == null) return;

            for (int i = 0; i < clbRoles.Items.Count; i++)
            {
                var role = clbRoles.Items[i] as Aspnetrole;
                bool assigned = role != null && user.Roles.Any(r => r.Id == role.Id);
                clbRoles.SetItemChecked(i, assigned);
            }

            if (user.Photo is { Length: > 0 })
            {
                try
                {
                    SetPhotoPreview(BytesToImage(user.Photo));
                }
                catch
                {
                    ClearPhotoPreview();
                }
            }
            else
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

        private void LoadRoles()
        {
            var roles = _dbContext.Aspnetroles.Where(r => r.Name != "System").OrderBy(r => r.Name).ToList();
            clbRoles.DataSource = roles;
            clbRoles.DisplayMember = nameof(Aspnetrole.Name);
            clbRoles.ValueMember = nameof(Aspnetrole.Id);
        }

        private void LoadUsers()
        {
            var users = _dbContext.Aspnetusers
                .Include(u => u.Roles)
                .OrderBy(u => u.UserName)
                .Select(u => new
                {
                    u.Id,
                    u.UserName,
                    u.EmployeeId,
                    Roles = string.Join(", ", u.Roles.Select(r => r.Name))
                })
                .ToList();

            dgvUsers.DataSource = users;
            dgvUsers.ClearSelection();
            _selectedUserId = null;
            ClearPhotoPreview();
        }

        private void BtnCreate_Click(object? sender, EventArgs e)
        {
            string username = txtUserName.Text.Trim();
            string employeeId = txtEmployeeId.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(employeeId) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Username, Employee ID and Password are required.");
                return;
            }
            if (password != confirm)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }
            if (_dbContext.Aspnetusers.Any(u => u.UserName == username))
            {
                MessageBox.Show("Username already exists.");
                return;
            }
            if (_dbContext.Aspnetusers.Any(u => u.EmployeeId == employeeId))
            {
                MessageBox.Show("Employee ID already exists.");
                return;
            }

            var hasher = new PasswordHasher();
            var user = new Aspnetuser
            {
                Id = Guid.NewGuid().ToString(),
                UserName = username,
                EmailConfirmed = false,
                PasswordHash = hasher.HashPassword(password),
                EmployeeId = employeeId
            };

            foreach (var item in clbRoles.CheckedItems)
            {
                if (item is Aspnetrole role)
                    user.Roles.Add(role);
            }

            try
            {
                _dbContext.Aspnetusers.Add(user);
                _dbContext.SaveChanges();
                AppLogger.Log(LogLevel.Info, $"User created: {user.UserName} (ID: {user.Id})");
                LoadUsers();
                ClearInputs();
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show($"Failed to create user. {ex.GetBaseException().Message}");
                AppLogger.Log(LogLevel.Error, "Failed to create user: " + ex.Message);
            }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedUserId == null)
            {
                MessageBox.Show("Select a user to update.");
                return;
            }

            string username = txtUserName.Text.Trim();
            string employeeId = txtEmployeeId.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(employeeId))
            {
                MessageBox.Show("Username and Employee ID are required.");
                return;
            }
            if (!string.IsNullOrEmpty(password) && password != confirm)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }
            if (_dbContext.Aspnetusers.Any(u => u.UserName == username && u.Id != _selectedUserId))
            {
                MessageBox.Show("Username already exists.");
                return;
            }
            if (_dbContext.Aspnetusers.Any(u => u.EmployeeId == employeeId && u.Id != _selectedUserId))
            {
                MessageBox.Show("Employee ID already exists.");
                return;
            }

            var user = _dbContext.Aspnetusers
                .Include(u => u.Roles)
                .FirstOrDefault(u => u.Id == _selectedUserId);
            if (user == null)
            {
                MessageBox.Show("User not found.");
                return;
            }

            user.UserName = username;
            user.EmployeeId = employeeId;
            if (!string.IsNullOrEmpty(password))
            {
                var hasher = new PasswordHasher();
                user.PasswordHash = hasher.HashPassword(password);
            }

            user.Roles.Clear();
            foreach (var item in clbRoles.CheckedItems)
            {
                if (item is Aspnetrole role)
                    user.Roles.Add(role);
            }

            try
            {
                _dbContext.SaveChanges();
                AppLogger.Log(LogLevel.Info, $"User updated: {user.UserName} (ID: {user.Id})");
                LoadUsers();
                ClearInputs();
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show($"Failed to update user. {ex.GetBaseException().Message}");
                AppLogger.Log(LogLevel.Error, "Failed to update user: " + ex.Message);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedUserId == null)
            {
                MessageBox.Show("Select a user to delete.");
                return;
            }

            var confirm = MessageBox.Show("Delete selected user? This cannot be undone.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            var user = _dbContext.Aspnetusers
                .Include(u => u.Roles)
                .FirstOrDefault(u => u.Id == _selectedUserId);
            if (user == null) return;

            try
            {
                _dbContext.Aspnetusers.Remove(user);
                _dbContext.SaveChanges();
                AppLogger.Log(LogLevel.Info, $"User deleted: {user.UserName} (ID: {user.Id})");
                LoadUsers();
                ClearInputs();
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show($"Failed to delete user. {ex.GetBaseException().Message}");
                AppLogger.Log(LogLevel.Error, "Failed to delete user: " + ex.Message);
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            ClearInputs();
            dgvUsers.ClearSelection();
            _selectedUserId = null;
            ClearPhotoPreview();
        }

        private void ClearInputs()
        {
            txtUserName.Clear();
            txtEmployeeId.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            for (int i = 0; i < clbRoles.Items.Count; i++)
            {
                clbRoles.SetItemChecked(i, false);
            }
        }
    }
}
