using EfCoreWinFormsApp.BusinessLogic.Logging;
using EfCoreWinFormsApp.DB;
using EfCoreWinFormsApp.DB.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows.Forms;
using System.IO.Ports;
using System.IO;

namespace EfCoreWinFormsApp.Machine
{
    public partial class Configuration : Form
    {
        private readonly ApplicationDbContext _dbContext;
        private int? _selectedConfigId;
        private int? _selectedOffsetId;

        public Configuration(ApplicationDbContext dbContext)
        {
            InitializeComponent();
            _dbContext = dbContext;

            Load += Configuration_Load;
            comboBoxMachineName.SelectedIndexChanged += comboBoxMachineName_SelectedIndexChanged;

            // Wire CRUD
            btnCreate.Click += BtnCreate_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += BtnClear_Click;

            dgvConfigs.SelectionChanged += DgvConfigs_SelectionChanged;
            btnDownloadLocation.Click += btnDownloadLocation_Click;
            btnBackUpLocation.Click += btnBackUpLocation_Click;
        }

        private void Configuration_Load(object? sender, EventArgs e)
        {
            // Populate combos
            var machines = _dbContext.Machines
                .OrderBy(m => m.MachineName)
                .ToList();
            comboBoxMachineName.DataSource = machines;
            comboBoxMachineName.DisplayMember = nameof(DB.Models.Machine.MachineName);
            comboBoxMachineName.ValueMember = nameof(DB.Models.Machine.MachineId);
            comboBoxMachineName.SelectedIndex = machines.Count > 0 ? 0 : -1;

            // COM ports
            comboBoxCOM.Items.Clear();
            var ports = SerialPort.GetPortNames().OrderBy(p => p).ToArray();
            comboBoxCOM.Items.AddRange(ports);

            // Standard baud rates
            comboBoxBaudRate.Items.Clear();
            foreach (var r in new[] { 1200, 2400, 4800, 9600, 19200, 38400, 57600, 115200 })
                comboBoxBaudRate.Items.Add(r);
            comboBoxBaudRate.SelectedItem = 4800;

            comboBoxParity.Items.Clear();
            comboBoxParity.Items.AddRange(new object[] { "None", "Odd", "Even", "Mark", "Space" });
            comboBoxParity.SelectedItem = "Even";

            comboBoxDataBits.Items.Clear();
            comboBoxDataBits.Items.AddRange(new object[] { 5, 6, 7, 8 });
            comboBoxDataBits.SelectedItem = 7;

            comboBoxStopBits.Items.Clear();
            comboBoxStopBits.Items.AddRange(new object[] { "One", "OnePointFive", "Two" });
            comboBoxStopBits.SelectedItem = "One";

            LoadConfigs();
        }

        private void LoadConfigs()
        {
            var list = _dbContext.Configurations
                .Include(c => c.Machine)
                .Include(c => c.Offset)
                .OrderBy(c => c.ConfigName)
                .Select(c => new
                {
                    c.ConfigId,
                    c.ConfigName,
                    MachineName = c.Machine != null ? c.Machine.MachineName : null,
                    c.MachineId,
                    c.OffsetId,
                    c.DownloadLocation,
                    c.BackUpLocation,
                    c.Com,
                    c.BaudRate,
                    c.Parity,
                    c.DataBits,
                    c.StopBits
                })
                .ToList();
            dgvConfigs.DataSource = list;
            dgvConfigs.ClearSelection();
            _selectedConfigId = null;
        }

        private void DgvConfigs_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvConfigs.CurrentRow == null || dgvConfigs.CurrentRow.Index < 0) return;
            var row = dgvConfigs.CurrentRow;
            if (row?.Cells["ConfigId"]?.Value == null) return;

            _selectedConfigId = Convert.ToInt32(row.Cells["ConfigId"].Value);

            txtConfigName.Text = Convert.ToString(row.Cells["ConfigName"].Value) ?? string.Empty;
            txtDownloadLocation.Text = Convert.ToString(row.Cells["DownloadLocation"].Value) ?? string.Empty;
            txtBackUpLocation.Text = Convert.ToString(row.Cells["BackUpLocation"].Value) ?? string.Empty;

            var machineId = row.Cells["MachineId"].Value as int?;
            if (machineId.HasValue)
                comboBoxMachineName.SelectedValue = machineId.Value;

            var com = Convert.ToString(row.Cells["Com"].Value);
            if (!string.IsNullOrWhiteSpace(com))
            {
                int idx = comboBoxCOM.FindStringExact(com);
                if (idx >= 0) comboBoxCOM.SelectedIndex = idx; else { comboBoxCOM.Items.Add(com); comboBoxCOM.SelectedItem = com; }
            }

            if (int.TryParse(Convert.ToString(row.Cells["BaudRate"].Value), out var baud) && comboBoxBaudRate.Items.Contains(baud)) comboBoxBaudRate.SelectedItem = baud;
            var parity = Convert.ToString(row.Cells["Parity"].Value);
            if (!string.IsNullOrWhiteSpace(parity) && comboBoxParity.Items.Contains(parity)) comboBoxParity.SelectedItem = parity;
            if (int.TryParse(Convert.ToString(row.Cells["DataBits"].Value), out var dataBits) && comboBoxDataBits.Items.Contains(dataBits)) comboBoxDataBits.SelectedItem = dataBits;
            var stopBits = Convert.ToString(row.Cells["StopBits"].Value);
            if (!string.IsNullOrWhiteSpace(stopBits) && comboBoxStopBits.Items.Contains(stopBits)) comboBoxStopBits.SelectedItem = stopBits;

            // Offsets for selected machine
            if (machineId.HasValue)
            {
                var off = _dbContext.Offsets.FirstOrDefault(o => o.MachineId == machineId.Value);
                _selectedOffsetId = off?.OffsetId;
                txtOffsetX.Text = off?.OffsetX?.ToString() ?? string.Empty;
                txtOffsetY.Text = off?.OffsetY?.ToString() ?? string.Empty;
                txtOffsetZ.Text = off?.OffsetZ?.ToString() ?? string.Empty;

                var m = _dbContext.Machines.Include(mm => mm.Model).Include(mm => mm.Type).FirstOrDefault(mm => mm.MachineId == machineId.Value);
                txtModel.Text = m?.Model?.Model1 ?? string.Empty;
                txtType.Text = m?.Type?.Type1 ?? string.Empty;
            }
        }

        private void comboBoxMachineName_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (comboBoxMachineName.SelectedValue is int machineId)
            {
                var off = _dbContext.Offsets.FirstOrDefault(o => o.MachineId == machineId);
                _selectedOffsetId = off?.OffsetId;
                txtOffsetX.Text = off?.OffsetX?.ToString() ?? string.Empty;
                txtOffsetY.Text = off?.OffsetY?.ToString() ?? string.Empty;
                txtOffsetZ.Text = off?.OffsetZ?.ToString() ?? string.Empty;

                var m = _dbContext.Machines.Include(mm => mm.Model).Include(mm => mm.Type).FirstOrDefault(mm => mm.MachineId == machineId);
                txtModel.Text = m?.Model?.Model1 ?? string.Empty;
                txtType.Text = m?.Type?.Type1 ?? string.Empty;
            }
        }

        private void BtnCreate_Click(object? sender, EventArgs e)
        {
            if (!TryReadInputs(out var entity)) return;
            try
            {
                _dbContext.Configurations.Add(entity);
                _dbContext.SaveChanges();
                AppLogger.Log(LogLevel.Info, $"Configuration created: {entity.ConfigName} (ID: {entity.ConfigId})");
                LoadConfigs();
                ClearInputs();
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show($"Failed to create configuration. {ex.GetBaseException().Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppLogger.Log(LogLevel.Error, $"Failed to create configuration: {ex.Message}");
            }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedConfigId == null)
            {
                MessageBox.Show("Select a configuration to update.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!TryReadInputs(out var updated)) return;

            var entity = _dbContext.Configurations.FirstOrDefault(c => c.ConfigId == _selectedConfigId.Value);
            if (entity == null)
            {
                MessageBox.Show("Selected configuration not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            entity.ConfigName = updated.ConfigName;
            entity.MachineId = updated.MachineId;
            entity.OffsetId = updated.OffsetId;
            entity.DownloadLocation = updated.DownloadLocation;
            entity.BackUpLocation = updated.BackUpLocation;
            entity.Com = updated.Com;
            entity.BaudRate = updated.BaudRate;
            entity.Parity = updated.Parity;
            entity.DataBits = updated.DataBits;
            entity.StopBits = updated.StopBits;

            try
            {
                _dbContext.SaveChanges();
                AppLogger.Log(LogLevel.Info, $"Configuration updated: {entity.ConfigName} (ID: {entity.ConfigId})");
                LoadConfigs();
                ClearInputs();
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show($"Failed to update configuration. {ex.GetBaseException().Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppLogger.Log(LogLevel.Error, $"Failed to update configuration: {ex.Message}");
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedConfigId == null)
            {
                MessageBox.Show("Select a configuration to delete.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var confirm = MessageBox.Show("Delete selected configuration? This cannot be undone.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            var entity = _dbContext.Configurations
                .Include(c => c.Uploads)
                .FirstOrDefault(c => c.ConfigId == _selectedConfigId.Value);
            if (entity == null) return;

            if (entity.Uploads != null && entity.Uploads.Any())
            {
                MessageBox.Show("Cannot delete a configuration with related uploads.", "Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _dbContext.Configurations.Remove(entity);
                _dbContext.SaveChanges();
                AppLogger.Log(LogLevel.Info, $"Configuration deleted: {entity.ConfigName} (ID: {entity.ConfigId})");
                LoadConfigs();
                ClearInputs();
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show($"Failed to delete configuration. {ex.GetBaseException().Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppLogger.Log(LogLevel.Error, $"Failed to delete configuration: {ex.Message}");
            }
        }


        private void BtnClear_Click(object? sender, EventArgs e)
        {
            ClearInputs();
            dgvConfigs.ClearSelection();
            _selectedConfigId = null;
        }

        private void ClearInputs()
        {
            txtConfigName.Clear();
            txtDownloadLocation.Clear();
            txtBackUpLocation.Clear();
            txtModel.Clear();
            txtType.Clear();
            txtOffsetX.Clear();
            txtOffsetY.Clear();
            txtOffsetZ.Clear();
            if (comboBoxMachineName.Items.Count > 0) comboBoxMachineName.SelectedIndex = 0;
            comboBoxCOM.SelectedIndex = -1; comboBoxBaudRate.SelectedItem = 4800; comboBoxParity.SelectedItem = "Even"; comboBoxDataBits.SelectedItem = 7; comboBoxStopBits.SelectedItem = "One";
        }

        private void btnDownloadLocation_Click(object? sender, EventArgs e)
        {
            using var dlg = new FolderBrowserDialog
            {
                Description = "Select Download Location",
                ShowNewFolderButton = true
            };
            if (Directory.Exists(txtDownloadLocation.Text))
                dlg.SelectedPath = txtDownloadLocation.Text;
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                txtDownloadLocation.Text = dlg.SelectedPath;
            }
        }

        private void btnBackUpLocation_Click(object? sender, EventArgs e)
        {
            using var dlg = new FolderBrowserDialog
            {
                Description = "Select Backup Location",
                ShowNewFolderButton = true
            };
            if (Directory.Exists(txtBackUpLocation.Text))
                dlg.SelectedPath = txtBackUpLocation.Text;
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                txtBackUpLocation.Text = dlg.SelectedPath;
            }
        }

        private bool TryReadInputs(out DB.Models.Configuration entity)
        {
            entity = new DB.Models.Configuration();
            string name = txtConfigName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name)) { MessageBox.Show("Configuration Name is required."); return false; }
            if (comboBoxMachineName.SelectedValue is not int machineId) { MessageBox.Show("Select a machine."); return false; }
            if (comboBoxCOM.SelectedItem == null) { MessageBox.Show("Select a COM port."); return false; }
            if (comboBoxBaudRate.SelectedItem == null || !int.TryParse(comboBoxBaudRate.SelectedItem.ToString(), out var baud)) { MessageBox.Show("Select a valid baud rate."); return false; }
            if (comboBoxParity.SelectedItem == null) { MessageBox.Show("Select parity."); return false; }
            if (comboBoxDataBits.SelectedItem == null || !int.TryParse(comboBoxDataBits.SelectedItem.ToString(), out var dataBits)) { MessageBox.Show("Select data bits."); return false; }
            if (comboBoxStopBits.SelectedItem == null) { MessageBox.Show("Select stop bits."); return false; }

            entity.ConfigName = name;
            entity.MachineId = machineId;
            entity.OffsetId = _selectedOffsetId;
            entity.DownloadLocation = txtDownloadLocation.Text.Trim();
            entity.BackUpLocation = txtBackUpLocation.Text.Trim();
            entity.Com = comboBoxCOM.SelectedItem.ToString();
            entity.BaudRate = baud;
            entity.Parity = comboBoxParity.SelectedItem.ToString();
            entity.DataBits = dataBits;
            entity.StopBits = comboBoxStopBits.SelectedItem.ToString();
            return true;
        }
    }
}
