//using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EfCoreWinFormsApp.DB;

namespace EfCoreWinFormsApp
{
    public partial class Main : Form
    {
        bool isLoggedIn = false;
        //public UserManager<User> _userManager;

        public Main()
        {
            InitializeComponent();
        }

        private void Main_Load(object sender, EventArgs e)
        {
            if (Application.OpenForms.Count == 1 && !isLoggedIn)
            {
                // Show the login form
                Login loginForm = new Login();
                loginForm.ShowDialog();
                // Check if the login was successful
                if (loginForm.DialogResult == DialogResult.OK)
                {
                    isLoggedIn = true;
                    // Proceed with the main application logic
                    // For example, load data, initialize components, etc.
                    this.Show();
                }
                else
                {
                    isLoggedIn = false;
                    // Close the application if login was not successful
                    Application.Exit();
                }
            }
            //else
            //{
            //    this.Show();
            //}

        }



        private void Main_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!ValidateBeforeExit())
            {
                // Prevent the form from closing if validation fails
                e.Cancel = true;
            }
            //else
            //{

            //}
            //CloseApplicationIfLast();

        }
        private void Main_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Perform any cleanup or finalization tasks here
            // For example, save settings, close database connections, etc.
            // Show a message box to confirm exit
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Exit Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
            else
            {
                // Cancel the form closing event
                //e.Cancel = true;
            }
        }

        private bool ValidateBeforeExit()
        {
            // Perform your validation checks here
            // For example, check if there are unsaved changes or invalid input

            // Example validation: Check if a TextBox is empty
            if (!CloseApplicationIfLast())
            {
                MessageBox.Show("Please fill in the required fields before exiting.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private bool CloseApplicationIfLast()
        {
            if (Application.OpenForms.Count == 1)
            {
                Application.Exit();
            }
            else
            {
                return false;
            }

            return true;
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
