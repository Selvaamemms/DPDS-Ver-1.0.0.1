using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using EfCoreWinFormsApp.DB;
using EfCoreWinFormsApp.DB.Models;
using EfCoreWinFormsApp.BusinessLogic.Logging;

namespace EfCoreWinFormsApp.Machine
{
    public class ProtocolManagement : Form
    {
        private readonly ApplicationDbContext _dbContext;

        private DataGridView dgvProtocols;
        private TextBox txtProtocolName;
        private Button btnCreate;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Label lblProtocolName;

        private int? _selectedProtocolId;

        public ProtocolManagement(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            InitializeUi();
            WireEvents();
        }

        private void InitializeUi()
        {
            Text = "Protocol Management";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(900, 600);
            FormBorderStyle = FormBorderStyle.None;
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;

            dgvProtocols = new DataGridView
            {
                Dock = DockStyle.Top,
                Height = 300,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            // Labels and inputs
            lblProtocolName = new Label { Text = "Protocol Name", AutoSize = true, Font = new Font("Segoe UI", 10F), Margin = new Padding(0, 6, 8, 6) };
            txtProtocolName = new TextBox { Font = new Font("Segoe UI", 10F), Dock = DockStyle.Fill };

            // Input grid: 2 columns (Label/Input)
            var formGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2,
                Padding = new Padding(16, 12, 16, 8)
            };
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            formGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            formGrid.Controls.Add(lblProtocolName, 0, 0);
            formGrid.Controls.Add(txtProtocolName, 1, 0);

            // Buttons panel (left aligned)
            btnCreate = new Button { Text = "Create", AutoSize = true, Font = new Font("Segoe UI", 10F) };
            btnUpdate = new Button { Text = "Update", AutoSize = true, Font = new Font("Segoe UI", 10F) };
            btnDelete = new Button { Text = "Delete", AutoSize = true, Font = new Font("Segoe UI", 10F) };
            btnClear  = new Button { Text = "Clear",  AutoSize = true, Font = new Font("Segoe UI", 10F) };

            var buttonsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(16, 4, 16, 8)
            };
            buttonsPanel.Controls.Add(btnCreate);
            buttonsPanel.Controls.Add(btnUpdate);
            buttonsPanel.Controls.Add(btnDelete);
            buttonsPanel.Controls.Add(btnClear);

            Controls.Add(buttonsPanel);
            Controls.Add(formGrid);
            Controls.Add(dgvProtocols);

            Load += (s, e) => LoadProtocols();
        }

        private void WireEvents()
        {
            dgvProtocols.SelectionChanged += DgvProtocols_SelectionChanged;
            btnCreate.Click += BtnCreate_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += BtnClear_Click;
        }

        private void LoadProtocols()
        {
            var list = _dbContext.Protocols
                .AsNoTracking()
                .OrderBy(p => p.ProtocolName)
                .Select(p => new
                {
                    p.ProtocolId,
                    p.ProtocolName,
                    p.CreateDateTime
                })
                .ToList();
            dgvProtocols.DataSource = list;
            dgvProtocols.ClearSelection();
            _selectedProtocolId = null;
        }

        private void DgvProtocols_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvProtocols.CurrentRow == null || dgvProtocols.CurrentRow.Index < 0)
                return;

            var row = dgvProtocols.CurrentRow;
            if (row?.Cells["ProtocolId"]?.Value == null) return;

            _selectedProtocolId = Convert.ToInt32(row.Cells["ProtocolId"].Value);
            txtProtocolName.Text = Convert.ToString(row.Cells["ProtocolName"].Value) ?? string.Empty;
        }

        private void BtnCreate_Click(object? sender, EventArgs e)
        {
            var name = txtProtocolName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Protocol Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var entity = new Protocol
            {
                ProtocolName = name,
                CreateDateTime = DateTime.Now
            };

            try
            {
                _dbContext.Protocols.Add(entity);
                _dbContext.SaveChanges();
                AppLogger.Log(LogLevel.Info, $"Protocol created: {entity.ProtocolName} (ID: {entity.ProtocolId})");
                LoadProtocols();
                ClearInputs();
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show($"Failed to create protocol. {ex.GetBaseException().Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppLogger.Log(LogLevel.Error, $"Failed to create protocol: {ex.Message}");
            }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedProtocolId == null)
            {
                MessageBox.Show("Select a protocol to update.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var name = txtProtocolName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Protocol Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var entity = _dbContext.Protocols.FirstOrDefault(p => p.ProtocolId == _selectedProtocolId.Value);
            if (entity == null)
            {
                MessageBox.Show("Selected protocol not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            entity.ProtocolName = name;

            try
            {
                _dbContext.SaveChanges();
                AppLogger.Log(LogLevel.Info, $"Protocol updated: {entity.ProtocolName} (ID: {entity.ProtocolId})");
                LoadProtocols();
                ClearInputs();
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show($"Failed to update protocol. {ex.GetBaseException().Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppLogger.Log(LogLevel.Error, $"Failed to update protocol: {ex.Message}");
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedProtocolId == null)
            {
                MessageBox.Show("Select a protocol to delete.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show("Delete selected protocol? This cannot be undone.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            var inUse = _dbContext.Machines.Any(m => m.ProtocolId == _selectedProtocolId.Value);
            if (inUse)
            {
                MessageBox.Show("Cannot delete a protocol linked to machines.", "Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var entity = _dbContext.Protocols.FirstOrDefault(p => p.ProtocolId == _selectedProtocolId.Value);
            if (entity == null) return;

            try
            {
                _dbContext.Protocols.Remove(entity);
                _dbContext.SaveChanges();
                AppLogger.Log(LogLevel.Info, $"Protocol deleted: {entity.ProtocolName} (ID: {entity.ProtocolId})");
                LoadProtocols();
                ClearInputs();
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show($"Failed to delete protocol. {ex.GetBaseException().Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppLogger.Log(LogLevel.Error, $"Failed to delete protocol: {ex.Message}");
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            ClearInputs();
            dgvProtocols.ClearSelection();
            _selectedProtocolId = null;
        }

        private void ClearInputs()
        {
            txtProtocolName.Clear();
        }
    }
}
