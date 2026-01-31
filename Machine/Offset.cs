using EfCoreWinFormsApp.Common;
using EfCoreWinFormsApp.BusinessLogic.Logging;
using EfCoreWinFormsApp.DB;
using EfCoreWinFormsApp.DB.Models;
using Microsoft.EntityFrameworkCore;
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
    public partial class Offset : ThemedForm
    {
        private readonly ApplicationDbContext _dbContext;

        public Offset(ApplicationDbContext dbContext)
        {
            InitializeComponent();
            _dbContext = dbContext;

            // Customize for Offset form
            SetFormSize(900, 600);
            SetCardSize(800, 500);

            btnCreateOffset.Click += btnCreateOffset_Click;
            btnDeleteOffset.Click += btnDeleteOffset_Click;
            this.Load += Offset_Load;
            comboBoxMachineName.SelectedIndexChanged += comboBoxMachineName_SelectedIndexChanged;

            ApplyThemedStyling();
        }

        private void ApplyThemedStyling()
        {
            // Apply styling to buttons and other controls
            // Find and style your buttons here
        }

        private void Offset_Load(object sender, EventArgs e)
        {
            LoadOffsets();
        }

        private void LoadOffsets()
        {
            var offsets = _dbContext.Offsets
                .Select(o => new { o.OffsetId, o.OffsetX, o.OffsetY, o.OffsetZ, o.MachineId })
                .ToList();
            dataGridViewOffsets.DataSource = offsets;
            dataGridViewOffsets.ClearSelection();

            var machines = _dbContext.Machines.ToList();
            comboBoxMachineName.DataSource = machines;
            comboBoxMachineName.DisplayMember = "MachineName"; // Show the machine name
            comboBoxMachineName.ValueMember = "MachineId";     // Use MachineId as the value
            //comboBoxMachineName.SelectedValue = "MachineId";     // Use MachineId as the value
        }

        private void comboBoxMachineName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxMachineName.SelectedValue is int selectedMachineId)
            {
                // Fetch offsets for the selected machine
                var offsets = _dbContext.Offsets
                    .Where(o => o.MachineId == selectedMachineId)
                    .Select(o => new { o.OffsetId, o.OffsetX, o.OffsetY, o.OffsetZ, o.MachineId })
                    .ToList();

                var firstOffset = offsets.FirstOrDefault();
                if (firstOffset != null)
                {
                    txtOffsetX.Text = firstOffset.OffsetX?.ToString() ?? "";
                    txtOffsetY.Text = firstOffset.OffsetY?.ToString() ?? "";
                    txtOffsetZ.Text = firstOffset.OffsetZ?.ToString() ?? "";
                }
                else
                {
                    txtOffsetX.Clear();
                    txtOffsetY.Clear();
                    txtOffsetZ.Clear();
                }


                //dataGridViewOffsets.DataSource = offsets;
                //dataGridViewOffsets.ClearSelection();
            }
            //else
            //{
            //    // If nothing is selected, clear the grid
            //    dataGridViewOffsets.DataSource = null;
            //}
        }

        private void btnCreateOffset_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor; // Change cursor to wait state
            if (!double.TryParse(txtOffsetX.Text, out double offsetX))
            {
                MessageBox.Show("Offset X must be a number.");
                this.Cursor = Cursors.Default; // Reset cursor to default
                return;
            }
            if (!double.TryParse(txtOffsetY.Text, out double offsetY))
            {
                MessageBox.Show("Offset Y must be a number.");
                this.Cursor = Cursors.Default; // Reset cursor to default
                return;
            }
            if (!double.TryParse(txtOffsetZ.Text, out double offsetZ))
            {
                MessageBox.Show("Offset Z must be a number.");
                this.Cursor = Cursors.Default; // Reset cursor to default
                return;
            }

            if (comboBoxMachineName.SelectedValue is int selectedMachineId)
            {
                // Check if an offset already exists for this machine
                var existingOffset = _dbContext.Offsets.FirstOrDefault(o => o.MachineId == selectedMachineId);

                if (existingOffset != null)
                {
                    // Update existing offset
                    existingOffset.OffsetX = offsetX;
                    existingOffset.OffsetY = offsetY;
                    existingOffset.OffsetZ = offsetZ;
                    _dbContext.Offsets.Update(existingOffset);
                    _dbContext.SaveChanges();
                    MessageBox.Show("Offset updated successfully.");
                    AppLogger.Log(LogLevel.Info, $"Offset updated for Machine ID: {selectedMachineId} (X: {offsetX}, Y: {offsetY}, Z: {offsetZ})");
                }
                else
                {
                    // Create new offset
                    var offset = new DB.Models.Offset
                    {
                        OffsetX = offsetX,
                        OffsetY = offsetY,
                        OffsetZ = offsetZ,
                        MachineId = selectedMachineId
                    };

                    _dbContext.Offsets.Add(offset);
                    _dbContext.SaveChanges();
                    MessageBox.Show("Offset created successfully.");
                    AppLogger.Log(LogLevel.Info, $"Offset created for Machine ID: {selectedMachineId} (X: {offsetX}, Y: {offsetY}, Z: {offsetZ})");
                }

                txtOffsetX.Clear();
                txtOffsetY.Clear();
                txtOffsetZ.Clear();
                LoadOffsets();
            }
            else
            {
                MessageBox.Show("Please select a valid machine.");
                this.Cursor = Cursors.Default; // Reset cursor to default
                return;
            }
            this.Cursor = Cursors.Default; // Reset cursor to default
        }

        private void btnDeleteOffset_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor; // Change cursor to wait state
            if (dataGridViewOffsets.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an offset to delete.");
                this.Cursor = Cursors.Default; // Reset cursor to default
                return;
            }

            int offsetId = (int)dataGridViewOffsets.SelectedRows[0].Cells["OffsetId"].Value;
            var offset = _dbContext.Offsets.FirstOrDefault(o => o.OffsetId == offsetId);
            if (offset != null)
            {
                _dbContext.Offsets.Remove(offset);
                _dbContext.SaveChanges();
                MessageBox.Show("Offset deleted successfully.");
                AppLogger.Log(LogLevel.Info, $"Offset deleted: ID {offsetId}");
                LoadOffsets();
            }
            else
            {
                MessageBox.Show("Offset not found.");
            }
            this.Cursor = Cursors.Default; // Reset cursor to default
        }

        // Add this method to your Offset class
        private void SetFormSize(int width, int height)
        {
            this.Size = new Size(width, height);
        }

        // Add this method to your Offset class if it does not already exist
        private void SetCardSize(int width, int height)
        {
            // Implement logic to set the size of the card or panel you want to resize.
            // For example, if you have a Panel named panelCard:
            // panelCard.Size = new Size(width, height);

            // If you don't have such a control, you may need to add it or adjust this method accordingly.
        }
    }
}
