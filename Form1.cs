using EfCoreWinFormsApp.DB;
using Microsoft.EntityFrameworkCore;

namespace EfCoreWinFormsApp
{
    public partial class Form1 : Form
    {
        private readonly ApplicationDbContext _dbContext;

        public Form1(ApplicationDbContext dbContext)
        {
            InitializeComponent();
            _dbContext = dbContext;
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //// Example: Load data from the database and display it in a DataGridView
            //var users = _dbContext.Aspnetroles.ToList();
            //dataGridView.DataSource = users;


            string username = "admin";

            // Query the user and include their roles
            var userWithRoles = _dbContext.Aspnetusers
                .Include(u => u.Roles)
                .FirstOrDefault(u => u.UserName == username);

            if (userWithRoles != null)
            {
                // Get the list of roles
                var roles = userWithRoles.Roles.ToList();

                // Example: Display role names in a MessageBox
                string roleNames = string.Join(", ", roles.Select(r => r.Name));
                //MessageBox.Show($"Roles for {username}: {roleNames}");

                // Or bind to a DataGridView
                dataGridView.DataSource = roles;
            }
            else
            {
                MessageBox.Show("User not found.");
            }
        }
    }
}
