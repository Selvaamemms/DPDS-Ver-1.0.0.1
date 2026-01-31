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
    public partial class Model : Form
    {
        private readonly ApplicationDbContext _dbContext;
        public Model(ApplicationDbContext dbContext)
        {
            InitializeComponent();
            _dbContext = dbContext;

            //btnCreateModel.Click += btnCreateModel_Click;
            btnDeleteModel.Click += btnDeleteModel_Click;
            this.Load += Model_Load;
        }

        private void Model_Load(object sender, EventArgs e)
        {
            LoadModels();
        }

        private void LoadModels()
        {
            var models = _dbContext.Models
                .Select(m => new { m.ModelId, m.Model1, m.CreateDateTime })
                .ToList();
            dataGridViewModels.DataSource = models;
            dataGridViewModels.ClearSelection();
        }

        private void btnCreateModel_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor; // Change cursor to wait state
            string modelName = txtModelName.Text.Trim();
            if (string.IsNullOrWhiteSpace(modelName))
            {
                MessageBox.Show("Model name is required.");
                this.Cursor = Cursors.Default; // Reset cursor to default
                return;
            }

            var model = new DB.Models.Model
            {
                Model1 = modelName,
                CreateDateTime = DateTime.Now
            };

            _dbContext.Models.Add(model);
            _dbContext.SaveChanges();

            MessageBox.Show("Model created successfully.");
            AppLogger.Log(LogLevel.Info, $"Model created: {modelName} (ID: {model.ModelId})");
            txtModelName.Clear();
            LoadModels();
            this.Cursor = Cursors.Default; // Reset cursor to default
        }

        private void btnDeleteModel_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor; // Change cursor to wait state
            if (dataGridViewModels.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a model to delete.");
                this.Cursor = Cursors.Default; // Reset cursor to default
                return;
            }

            int modelId = (int)dataGridViewModels.SelectedRows[0].Cells["ModelId"].Value;
            var model = _dbContext.Models.FirstOrDefault(m => m.ModelId == modelId);
            if (model != null)
            {
                _dbContext.Models.Remove(model);
                _dbContext.SaveChanges();
                MessageBox.Show("Model deleted successfully.");
                AppLogger.Log(LogLevel.Info, $"Model deleted: {model.Model1} (ID: {model.ModelId})");
                LoadModels();
            }
            else
            {
                MessageBox.Show("Model not found.");
            }
            this.Cursor = Cursors.Default; // Reset cursor to default
        }

    }
}
