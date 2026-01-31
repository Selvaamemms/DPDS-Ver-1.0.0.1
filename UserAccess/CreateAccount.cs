using EfCoreWinFormsApp.Common;
using EfCoreWinFormsApp.DB;
using EfCoreWinFormsApp.DB.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using EfCoreWinFormsApp.BusinessLogic.Hash;
using EfCoreWinFormsApp.BusinessLogic.Logging;

namespace EfCoreWinFormsApp.UserAccess
{
    public partial class CreateAccount : ThemedForm
    {
        private readonly ApplicationDbContext _dbContext;
        
        private Button btnCreate;

        public CreateAccount(Button btnCancel)
        {
            this.btnCancel = btnCancel;
        }

        public CreateAccount(ApplicationDbContext dbContext)
        {
            InitializeComponent();
            _dbContext = dbContext;
            
            // Enable proper DPI scaling
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            
            InitializeResponsiveUI();
            ApplyThemedStyling();
        }

        private void InitializeResponsiveUI()
        {
            // Set form properties for responsiveness
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(700, 550);
            MinimumSize = new Size(500, 400);
            
            // Create labels
            var lblUserName = new Label 
            { 
                Text = "Username", 
                AutoSize = true, 
                Font = new Font("Segoe UI", 11F),
                Margin = new Padding(0, 6, 8, 6)
            };
            
            var lblEmployeeId = new Label 
            { 
                Text = "Employee ID", 
                AutoSize = true, 
                Font = new Font("Segoe UI", 11F),
                Margin = new Padding(0, 6, 8, 6)
            };
            
            var lblPassword = new Label 
            { 
                Text = "Password", 
                AutoSize = true, 
                Font = new Font("Segoe UI", 11F),
                Margin = new Padding(0, 6, 8, 6)
            };
            
            var lblConfirmPassword = new Label 
            { 
                Text = "Confirm Password", 
                AutoSize = true, 
                Font = new Font("Segoe UI", 11F),
                Margin = new Padding(0, 6, 8, 6)
            };

            // Create textboxes with responsive sizing
            txtUserName = new TextBox 
            { 
                Font = new Font("Segoe UI", 11F), 
                Dock = DockStyle.Fill,
                Name = "txtUserName"
            };
            
            txtEmployeeId = new TextBox 
            { 
                Font = new Font("Segoe UI", 11F), 
                Dock = DockStyle.Fill,
                Name = "txtEmployeeId"
            };
            
            txtPassword = new TextBox 
            { 
                Font = new Font("Segoe UI", 11F), 
                Dock = DockStyle.Fill,
                UseSystemPasswordChar = true,
                Name = "txtPassword"
            };
            
            txtConfirmPassword = new TextBox 
            { 
                Font = new Font("Segoe UI", 11F), 
                Dock = DockStyle.Fill,
                UseSystemPasswordChar = true,
                Name = "txtConfirmPassword"
            };

            // Create a card panel for centered content
            var cardPanel = new Panel
            {
                BackColor = Color.White,
                Padding = new Padding(30),
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MaximumSize = new Size(600, 0),
                MinimumSize = new Size(400, 0)
            };

            // Create input grid with 2 columns (Label, Input)
            var formGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2,
                Padding = new Padding(0)
            };
            
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // Labels
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F)); // Inputs fill remaining space
            
            formGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // Add controls to grid
            formGrid.Controls.Add(lblUserName, 0, 0);
            formGrid.Controls.Add(txtUserName, 1, 0);
            formGrid.Controls.Add(lblEmployeeId, 0, 1);
            formGrid.Controls.Add(txtEmployeeId, 1, 1);
            formGrid.Controls.Add(lblPassword, 0, 2);
            formGrid.Controls.Add(txtPassword, 1, 2);
            formGrid.Controls.Add(lblConfirmPassword, 0, 3);
            formGrid.Controls.Add(txtConfirmPassword, 1, 3);

            // Create buttons
            btnCreate = new Button 
            { 
                Text = "Create Account", 
                AutoSize = true, 
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Padding = new Padding(20, 10, 20, 10),
                Name = "btnCreate"
            };
            
            btnCancel = new Button 
            { 
                Text = "Cancel", 
                AutoSize = true, 
                Font = new Font("Segoe UI", 11F),
                Padding = new Padding(20, 10, 20, 10),
                Name = "btnCancel"
            };

            // Buttons panel (centered)
            var buttonsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 20, 0, 0),
                Anchor = AnchorStyles.Top
            };
            
            buttonsPanel.Controls.Add(btnCreate);
            buttonsPanel.Controls.Add(btnCancel);

            // Add controls to card
            cardPanel.Controls.Add(buttonsPanel);
            cardPanel.Controls.Add(formGrid);

            // Center the card panel
            var containerPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                AutoScroll = true
            };
            
            cardPanel.Dock = DockStyle.None;
            cardPanel.Anchor = AnchorStyles.Top;
            cardPanel.Left = (containerPanel.Width - cardPanel.Width) / 2;
            
            containerPanel.Controls.Add(cardPanel);
            containerPanel.Resize += (s, e) =>
            {
                cardPanel.Left = Math.Max(20, (containerPanel.Width - cardPanel.Width) / 2);
            };

            // Add to form
            Controls.Add(containerPanel);

            // Wire events
            btnCreate.Click += btnCreateAccount_Click;
            btnCancel.Click += (s, e) => this.Close();
        }

        private void ApplyThemedStyling()
        {
            if (btnCreate != null) StylePrimaryButton(btnCreate);
            if (btnCancel != null) StyleSecondaryButton(btnCancel);
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text.Trim();
            string employeeId = txtEmployeeId.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            // Basic validation
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(employeeId) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Username, Employee ID and Password are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (password != confirmPassword)
            {
                MessageBox.Show("Password does not match.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Uniqueness checks
            if (_dbContext.Aspnetusers.Any(u => u.UserName == username))
            {
                MessageBox.Show("Username already exists.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_dbContext.Aspnetusers.Any(u => u.EmployeeId == employeeId))
            {
                MessageBox.Show("Employee ID already exists.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var passwordHasher = new PasswordHasher();
            var hashed = passwordHasher.HashPassword(password);

            var user = new Aspnetuser
            {
                Id = Guid.NewGuid().ToString(),
                UserName = username,
                EmailConfirmed = false,
                PasswordHash = hashed,
                EmployeeId = employeeId
            };

            _dbContext.Aspnetusers.Add(user);
            _dbContext.SaveChanges();

            MessageBox.Show("Account created successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            AppLogger.Log(LogLevel.Info, $"Account created: {username} (ID: {user.Id}, EmpID: {employeeId})");
            this.Close();
        }

        private void StylePrimaryButton(Button button)
        {
            button.BackColor = Color.FromArgb(0, 120, 215);
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
        }

        private void StyleSecondaryButton(Button button)
        {
            button.BackColor = Color.LightGray;
            button.ForeColor = Color.Black;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = Color.Gray;
            button.Cursor = Cursors.Hand;
        }
    }
}
