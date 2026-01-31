using EfCoreWinFormsApp.BusinessLogic.Logging;
using EfCoreWinFormsApp.DB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EfCoreWinFormsApp.Machine
{
    public partial class Type : Form
    {
        private readonly ApplicationDbContext _dbContext;
        public Type(ApplicationDbContext dbContext)
        {
            InitializeComponent();
            _dbContext = dbContext;

            //btnCreateType.Click += btnCreateType_Click;
            //btnDeleteType.Click += btnDeleteType_Click;
            this.Load += Type_Load;
        }

        private void Type_Load(object sender, EventArgs e)
        {
            LoadTypes();
        }

        private void LoadTypes()
        {
            var types = _dbContext.Types
                .Select(m => new { m.TypeId, m.Type1, m.CreateDateTime })
                .ToList();
            dataGridViewTypes.DataSource = types;
            dataGridViewTypes.ClearSelection();
        }

        private void btnCreateType_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor; // Change cursor to wait state
            string typeName = txtTypeName.Text.Trim();
            if (string.IsNullOrWhiteSpace(typeName))
            {
                MessageBox.Show("Type name is required.");
                this.Cursor = Cursors.Default; // Reset cursor to default
                return;
            }

            var type = new DB.Models.Type
            {
                Type1 = typeName,
                CreateDateTime = DateTime.Now
            };

            _dbContext.Types.Add(type);
            _dbContext.SaveChanges();

            MessageBox.Show("Type created successfully.");
            AppLogger.Log(LogLevel.Info, $"Type created: {typeName} (ID: {type.TypeId})");
            txtTypeName.Clear();
            LoadTypes();
            this.Cursor = Cursors.Default; // Reset cursor to default
        }

        private void btnDeleteType_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor; // Change cursor to wait state
            if (dataGridViewTypes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a model to delete.");
                this.Cursor = Cursors.Default; // Reset cursor to default
                return;
            }

            int typeId = (int)dataGridViewTypes.SelectedRows[0].Cells["TypeId"].Value;
            var type = _dbContext.Types.FirstOrDefault(m => m.TypeId == typeId);
            if (type != null)
            {
                _dbContext.Types.Remove(type);
                _dbContext.SaveChanges();
                MessageBox.Show("Type deleted successfully.");
                AppLogger.Log(LogLevel.Info, $"Type deleted: {type.Type1} (ID: {type.TypeId})");
                LoadTypes();
            }
            else
            {
                MessageBox.Show("Type not found.");
            }
            this.Cursor = Cursors.Default; // Reset cursor to default
        }
    }
}
