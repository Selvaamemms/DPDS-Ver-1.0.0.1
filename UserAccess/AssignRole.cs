using EfCoreWinFormsApp.BusinessLogic.Logging;
using EfCoreWinFormsApp.DB;
using EfCoreWinFormsApp.DB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConnectivityWFApp.UserAccess
{
    public partial class AssignRole : Form
    {
        private readonly ApplicationDbContext _dbContext;
        private bool _isLoading = false;
        public AssignRole(ApplicationDbContext dbContext)
        {
            InitializeComponent();
            _dbContext = dbContext;
            this.Load += AssignRole_Load;
            //checkedListBoxAssignedRoles.CheckOnClick = true;
            checkedListBoxAssignedRoles.ItemCheck += checkedListBoxAssignedRoles_ItemCheck;

        }

        private void AssignRole_Load(object sender, EventArgs e)
        {
            if (_dbContext != null)
            {   
                _isLoading = true;
                //Assign the Aspnetuser to combobox cbUserName
                var users = _dbContext.Aspnetusers.ToList();
                cbUserName.DataSource = users;
                cbUserName.DisplayMember = "UserName"; // Optional: Set display member for better UX
                cbUserName.ValueMember = "Id";         // Optional: Set value member for selection

                // Populate all roles in checkedListBox1
                var roles = _dbContext.Aspnetroles.ToList();
                checkedListBoxAssignedRoles.DataSource = roles;
                checkedListBoxAssignedRoles.DisplayMember = "Name";
                checkedListBoxAssignedRoles.ValueMember = "Id";

                UserRolesLoad();

                // Handle user selection change
                cbUserName.SelectedIndexChanged += cbUserName_SelectedIndexChanged;
                _isLoading = false;
            }
            else
            {
                MessageBox.Show("Database context is not initialized.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppLogger.Log(LogLevel.Error, "Database context is not initialized.");
            }

        }

        //private void cbUserName_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    // Get selected user
        //    var selectedUser = cbUserName.SelectedItem as EfCoreWinFormsApp.DB.Models.Aspnetuser;
        //    if (selectedUser == null)
        //        return;

        //    // Get user's roles (ensure roles are loaded)
        //    var userWithRoles = _dbContext.Aspnetusers
        //        .Where(u => u.Id == selectedUser.Id)
        //        .Include(u => u.Roles)
        //        .FirstOrDefault();

        //    var userRoleIds = userWithRoles?.Roles.Select(r => r.Id).ToHashSet() ?? new HashSet<string>();

        //    // Check roles assigned to the user
        //    for (int i = 0; i < checkedListBoxAssignedRoles.Items.Count; i++)
        //    {
        //        var role = checkedListBoxAssignedRoles.Items[i] as EfCoreWinFormsApp.DB.Models.Aspnetrole;
        //        checkedListBoxAssignedRoles.SetItemChecked(i, role != null && userRoleIds.Contains(role.Id));
        //    }
        //}

        private void cbUserName_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Get selected user
            var selectedUser = cbUserName.SelectedItem as EfCoreWinFormsApp.DB.Models.Aspnetuser;
            if (selectedUser == null)
                return;

            // Get user's roles (ensure roles are loaded)
            var userWithRoles = _dbContext.Aspnetusers
                .Where(u => u.Id == selectedUser.Id)
                .Include(u => u.Roles)
                .FirstOrDefault();

            var userRoleIds = userWithRoles?.Roles.Select(r => r.Id).ToHashSet() ?? new HashSet<string>();

            // Check roles assigned to the user by comparing Ids
            for (int i = 0; i < checkedListBoxAssignedRoles.Items.Count; i++)
            {
                var role = checkedListBoxAssignedRoles.Items[i] as EfCoreWinFormsApp.DB.Models.Aspnetrole;
                checkedListBoxAssignedRoles.SetItemChecked(i, role != null && userRoleIds.Contains(role.Id));
            }
        }

        private void checkedListBoxAssignedRoles_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            var role = checkedListBoxAssignedRoles.Items[e.Index] as EfCoreWinFormsApp.DB.Models.Aspnetrole;
            var selectedUser = cbUserName.SelectedItem as EfCoreWinFormsApp.DB.Models.Aspnetuser;
            if (selectedUser == null)
                return;

            if (role != null && role.Name == "System")
            {
                // Prevent checking/unchecking by resetting the state
                e.NewValue = e.CurrentValue;
            }
        }

        private bool setUserRoles()
        {
            // Get selected user
            var selectedUser = cbUserName.SelectedItem as EfCoreWinFormsApp.DB.Models.Aspnetuser;
            if (selectedUser == null)
                return false;
            // Get user's roles (ensure roles are loaded)
            var userWithRoles = _dbContext.Aspnetusers
                .Where(u => u.Id == selectedUser.Id)
                .Include(u => u.Roles)
                .FirstOrDefault();
            if (userWithRoles != null)
            {
                // Clear existing roles
                userWithRoles.Roles.Clear();
                // Assign new roles based on checked items
                foreach (var item in checkedListBoxAssignedRoles.CheckedItems)
                {
                    var role = item as EfCoreWinFormsApp.DB.Models.Aspnetrole;
                    if (role != null)
                    {
                        userWithRoles.Roles.Add(role);
                    }
                }
                // Save changes to the database
                _dbContext.SaveChanges();
                AppLogger.Log(LogLevel.Info, $"Roles updated for user: {selectedUser.UserName} (ID: {selectedUser.Id})");
                return true;
            }

            return false;
        }

        private void UserRolesLoad()
        {
            // Get selected user
            var selectedUser = cbUserName.SelectedItem as EfCoreWinFormsApp.DB.Models.Aspnetuser;
            if (selectedUser == null)
                return;
            // Get user's roles (ensure roles are loaded)
            var userWithRoles = _dbContext.Aspnetusers
                .Where(u => u.Id == selectedUser.Id)
                .Include(u => u.Roles)
                .FirstOrDefault();
            if (userWithRoles != null)
            {
                // Populate checkedListBox with user's roles
                for (int i = 0; i < checkedListBoxAssignedRoles.Items.Count; i++)
                {
                    var role = checkedListBoxAssignedRoles.Items[i] as EfCoreWinFormsApp.DB.Models.Aspnetrole;
                    checkedListBoxAssignedRoles.SetItemChecked(i, userWithRoles.Roles.Any(r => r.Id == role?.Id));
                }
            }
        }

        private void btnUpdateRoles_Click(object sender, EventArgs e)
        {
            if (setUserRoles())
            {
                MessageBox.Show("Roles updated successfully.");
                AppLogger.Log(LogLevel.Info, "Roles updated successfully for user: " + (cbUserName.SelectedItem as EfCoreWinFormsApp.DB.Models.Aspnetuser)?.UserName);
            }
            else
            {
                MessageBox.Show("Failed to update roles. Please try again.");
                AppLogger.Log(LogLevel.Error, "Failed to update roles for user: " + (cbUserName.SelectedItem as EfCoreWinFormsApp.DB.Models.Aspnetuser)?.UserName);
            }
    
        }

        //private void checkedListBoxAssignedRoles_ItemCheck(object sender, ItemCheckEventArgs e)
        //{
        //    //I want to avoid update when form is loading
        //    if (!_isLoading)
        //    {
        //        setUserRoles();
        //    }
        //}
    }
}
