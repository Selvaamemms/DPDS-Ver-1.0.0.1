using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using EfCoreWinFormsApp.BusinessLogic.Logging;
using EfCoreWinFormsApp.DB;
using EfCoreWinFormsApp.DB.Models;
using Microsoft.EntityFrameworkCore;
using DbMachine = EfCoreWinFormsApp.DB.Models.Machine;
using DbModel = EfCoreWinFormsApp.DB.Models.Model;
using DbType = EfCoreWinFormsApp.DB.Models.Type;
using DbLine = EfCoreWinFormsApp.DB.Models.Line;
using System.IO.Ports;
using EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library.Models;
using EfCoreWinFormsApp.BusinessLogic.RHS;

namespace EfCoreWinFormsApp.Machine
{
    public class MachineManagement : Form
    {
        private readonly ApplicationDbContext _dbContext;

        private DataGridView dgvMachines;
        private TextBox txtMachineName;
        private ComboBox cbModel;
        private ComboBox cbType;
        private ComboBox cbLine;
        private ComboBox cbProtocol; // Protocol dropdown
        private TextBox txtXloc;
        private TextBox txtYloc;
        private Button btnCreate;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;

        // RHS inquiry UI
        private Label lblRhsProgramName;
        private TextBox txtRhsProgramName;
        private Button btnInquireProgram;

        private Label lblMachineName;
        private Label lblModel;
        private Label lblType;
        private Label lblLine;
        private Label lblProtocol; // Protocol label
        private Label lblXloc;
        private Label lblYloc;

        // RHS parts data inquiry UI
        private Label lblRhsPartsDataName;
        private TextBox txtRhsPartsDataName;
        private Button btnInquirePartsData;

        // Configuration-like fields on Machine form
        private TextBox txtDownloadLocation;
        private TextBox txtBackUpLocation;
        private ComboBox cbComPort;
        private ComboBox cbBaudRate;
        private ComboBox cbParity;
        private ComboBox cbDataBits;
        private ComboBox cbStopBits;

        private int? _selectedMachineId;

        public MachineManagement(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            InitializeUi();
            WireEvents();
        }

        private void InitializeUi()
        {
            Text = "Machine Management";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1100, 800);
            FormBorderStyle = FormBorderStyle.None;
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;

            dgvMachines = new DataGridView
            {
                Dock = DockStyle.Top,
                Height = 320,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            // Create all controls (no absolute positioning)
            lblMachineName = new Label { Text = "Machine Name", AutoSize = true, Font = new Font("Segoe UI", 10F) };
            txtMachineName = new TextBox { Font = new Font("Segoe UI", 10F) };

            lblModel = new Label { Text = "Model", AutoSize = true, Font = new Font("Segoe UI", 10F) };
            cbModel = new ComboBox { Font = new Font("Segoe UI", 10F), DropDownStyle = ComboBoxStyle.DropDownList };

            lblType = new Label { Text = "Type", AutoSize = true, Font = new Font("Segoe UI", 10F) };
            cbType = new ComboBox { Font = new Font("Segoe UI", 10F), DropDownStyle = ComboBoxStyle.DropDownList };

            lblLine = new Label { Text = "Line", AutoSize = true, Font = new Font("Segoe UI", 10F) };
            cbLine = new ComboBox { Font = new Font("Segoe UI", 10F), DropDownStyle = ComboBoxStyle.DropDownList };

            lblProtocol = new Label { Text = "Protocol", AutoSize = true, Font = new Font("Segoe UI", 10F) };
            cbProtocol = new ComboBox { Font = new Font("Segoe UI", 10F), DropDownStyle = ComboBoxStyle.DropDownList };

            lblXloc = new Label { Text = "Xloc", AutoSize = true, Font = new Font("Segoe UI", 10F) };
            txtXloc = new TextBox { Font = new Font("Segoe UI", 10F) };

            lblYloc = new Label { Text = "Yloc", AutoSize = true, Font = new Font("Segoe UI", 10F) };
            txtYloc = new TextBox { Font = new Font("Segoe UI", 10F) };

            btnCreate = new Button { Text = "Create", AutoSize = true, Font = new Font("Segoe UI", 10F) };
            btnUpdate = new Button { Text = "Update", AutoSize = true, Font = new Font("Segoe UI", 10F) };
            btnDelete = new Button { Text = "Delete", AutoSize = true, Font = new Font("Segoe UI", 10F) };
            btnClear = new Button { Text = "Clear", AutoSize = true, Font = new Font("Segoe UI", 10F) };

            // RHS UI
            lblRhsProgramName = new Label { Text = "RHS Program", AutoSize = true, Font = new Font("Segoe UI", 10F), Visible = false };
            txtRhsProgramName = new TextBox { Font = new Font("Segoe UI", 10F), ReadOnly = true, Visible = false };
            btnInquireProgram = new Button { Text = "Inquire RHS Program", AutoSize = true, Font = new Font("Segoe UI", 10F), Visible = false };

            lblRhsPartsDataName = new Label { Text = "RHS Parts Data", AutoSize = true, Font = new Font("Segoe UI", 10F), Visible = false };
            txtRhsPartsDataName = new TextBox { Font = new Font("Segoe UI", 10F), ReadOnly = true, Visible = false };
            btnInquirePartsData = new Button { Text = "Inquire RHS Parts", AutoSize = true, Font = new Font("Segoe UI", 10F), Visible = false };

            // Grid layout for basic machine fields
            var formGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 6,
                Padding = new Padding(16, 12, 16, 8)
            };
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // L1
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F)); // I1
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // L2
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F)); // I2
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // L3
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F)); // I3
            formGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // Row 0: Machine Name | Model | Type
            formGrid.Controls.Add(lblMachineName, 0, 0);
            formGrid.Controls.Add(txtMachineName, 1, 0);
            formGrid.Controls.Add(lblModel, 2, 0);
            formGrid.Controls.Add(cbModel, 3, 0);
            formGrid.Controls.Add(lblType, 4, 0);
            formGrid.Controls.Add(cbType, 5, 0);

            // Row 1: Line | Protocol
            formGrid.Controls.Add(lblLine, 0, 1);
            formGrid.Controls.Add(cbLine, 1, 1);
            formGrid.Controls.Add(lblProtocol, 2, 1);
            formGrid.Controls.Add(cbProtocol, 3, 1);

            // Hide X/Y controls
            lblXloc.Visible = false; txtXloc.Visible = false; lblYloc.Visible = false; txtYloc.Visible = false;

            // Download/Backup locations grid with browse buttons
            var pathsGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 3,
                Padding = new Padding(16, 0, 16, 8)
            };
            pathsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // label
            pathsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F)); // textbox stretches
            pathsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // browse button

            var lblDownloadLocation = new Label { Text = "Download Location", AutoSize = true, Font = new Font("Segoe UI", 10F) };
            // Make textbox fill its cell, no fixed width to avoid overlap when resizing
            txtDownloadLocation = new TextBox { Font = new Font("Segoe UI", 10F), Dock = DockStyle.Fill }; 
            var btnBrowseDownload = new Button { Text = "...", AutoSize = true, Font = new Font("Segoe UI", 10F), Anchor = AnchorStyles.Left };

            var lblBackUpLocation = new Label { Text = "Back Up Location", AutoSize = true, Font = new Font("Segoe UI", 10F) };
            txtBackUpLocation = new TextBox { Font = new Font("Segoe UI", 10F), Dock = DockStyle.Fill }; 
            var btnBrowseBackup = new Button { Text = "...", AutoSize = true, Font = new Font("Segoe UI", 10F), Anchor = AnchorStyles.Left };

            pathsGrid.Controls.Add(lblDownloadLocation, 0, 0);
            pathsGrid.Controls.Add(txtDownloadLocation, 1, 0);
            pathsGrid.Controls.Add(btnBrowseDownload, 2, 0);
            pathsGrid.Controls.Add(lblBackUpLocation, 0, 1);
            pathsGrid.Controls.Add(txtBackUpLocation, 1, 1);
            pathsGrid.Controls.Add(btnBrowseBackup, 2, 1);

            btnBrowseDownload.Click += (s, e) =>
            {
                using var dlg = new FolderBrowserDialog();
                dlg.Description = "Select download location";
                dlg.SelectedPath = txtDownloadLocation.Text;
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    txtDownloadLocation.Text = dlg.SelectedPath;
                }
            };
            btnBrowseBackup.Click += (s, e) =>
            {
                using var dlg = new FolderBrowserDialog();
                dlg.Description = "Select backup location";
                dlg.SelectedPath = txtBackUpLocation.Text;
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    txtBackUpLocation.Text = dlg.SelectedPath;
                }
            };

            // Serial settings grid similar to Configuration
            var serialGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 4,
                Padding = new Padding(16, 0, 16, 8)
            };
            serialGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            serialGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            serialGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            serialGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            var lblCOM = new Label { Text = "Port Name", AutoSize = true, Font = new Font("Segoe UI", 10F) };
            cbComPort = new ComboBox { Font = new Font("Segoe UI", 10F), DropDownStyle = ComboBoxStyle.DropDownList };
            var lblBaud = new Label { Text = "Baud Rate", AutoSize = true, Font = new Font("Segoe UI", 10F) };
            cbBaudRate = new ComboBox { Font = new Font("Segoe UI", 10F), DropDownStyle = ComboBoxStyle.DropDownList };
            var lblParity = new Label { Text = "Parity", AutoSize = true, Font = new Font("Segoe UI", 10F) };
            cbParity = new ComboBox { Font = new Font("Segoe UI", 10F), DropDownStyle = ComboBoxStyle.DropDownList };
            var lblDataBits = new Label { Text = "DataBits", AutoSize = true, Font = new Font("Segoe UI", 10F) };
            cbDataBits = new ComboBox { Font = new Font("Segoe UI", 10F), DropDownStyle = ComboBoxStyle.DropDownList };
            var lblStopBits = new Label { Text = "Stop Bits", AutoSize = true, Font = new Font("Segoe UI", 10F) };
            cbStopBits = new ComboBox { Font = new Font("Segoe UI", 10F), DropDownStyle = ComboBoxStyle.DropDownList };

            serialGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            serialGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            serialGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // Row 0: COM | Baud
            serialGrid.Controls.Add(lblCOM, 0, 0);
            serialGrid.Controls.Add(cbComPort, 1, 0);
            serialGrid.Controls.Add(lblBaud, 2, 0);
            serialGrid.Controls.Add(cbBaudRate, 3, 0);
            // Row 1: Parity | DataBits
            serialGrid.Controls.Add(lblParity, 0, 1);
            serialGrid.Controls.Add(cbParity, 1, 1);
            serialGrid.Controls.Add(lblDataBits, 2, 1);
            serialGrid.Controls.Add(cbDataBits, 3, 1);
            // Row 2: StopBits (left)
            serialGrid.Controls.Add(lblStopBits, 0, 2);
            serialGrid.Controls.Add(cbStopBits, 1, 2);

            // Buttons panel (left-aligned)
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

            // RHS sections grid
            var rhsGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 3,
                Padding = new Padding(16, 12, 16, 16)
            };
            rhsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            rhsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rhsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            rhsGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            rhsGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            rhsGrid.Controls.Add(lblRhsProgramName, 0, 0);
            rhsGrid.Controls.Add(txtRhsProgramName, 1, 0);
            rhsGrid.Controls.Add(btnInquireProgram, 2, 0);

            rhsGrid.Controls.Add(lblRhsPartsDataName, 0, 1);
            rhsGrid.Controls.Add(txtRhsPartsDataName, 1, 1);
            rhsGrid.Controls.Add(btnInquirePartsData, 2, 1);

            // Add in order so the top-docked DataGridView is added last and sits at the very top
            Controls.Add(rhsGrid);
            Controls.Add(buttonsPanel);
            Controls.Add(serialGrid);
            Controls.Add(pathsGrid);
            Controls.Add(formGrid);
            Controls.Add(dgvMachines); // add last so it's at the top of the form

            Load += (s, e) =>
            {
                LoadLookups();
                LoadMachines();
            };
        }

        private void WireEvents()
        {
            dgvMachines.SelectionChanged += DgvMachines_SelectionChanged;
            btnCreate.Click += BtnCreate_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += BtnClear_Click;

            // RHS
            btnInquireProgram.Click += BtnInquireProgram_Click;
            btnInquirePartsData.Click += BtnInquirePartsData_Click;
        }

        private void LoadLookups()
        {
            var models = _dbContext.Models.OrderBy(m => m.Model1).ToList();
            cbModel.DataSource = models;
            cbModel.DisplayMember = nameof(DbModel.Model1);
            cbModel.ValueMember = nameof(DbModel.ModelId);

            var types = _dbContext.Types.OrderBy(t => t.Type1).ToList();
            cbType.DataSource = types;
            cbType.DisplayMember = nameof(DB.Models.Type.Type1);
            cbType.ValueMember = nameof(DB.Models.Type.TypeId);

            var lines = _dbContext.Lines.OrderBy(l => l.LineName).ToList();
            cbLine.DataSource = lines;
            cbLine.DisplayMember = nameof(Line.LineName);
            cbLine.ValueMember = nameof(Line.LineId);

            // Protocols with empty option at index 0
            var protocols = _dbContext.Protocols.OrderBy(p => p.ProtocolName).ToList();
            protocols.Insert(0, new Protocol { ProtocolId = 0, ProtocolName = string.Empty });
            cbProtocol.DataSource = protocols;
            cbProtocol.DisplayMember = nameof(Protocol.ProtocolName);
            cbProtocol.ValueMember = nameof(Protocol.ProtocolId);
            cbProtocol.SelectedIndex = 0;

            // Populate serial setting combos similar to Configuration form
            cbComPort.Items.Clear();
            var ports = SerialPort.GetPortNames().OrderBy(p => p).ToArray();
            foreach (var p in ports) cbComPort.Items.Add(p);

            cbBaudRate.Items.Clear();
            foreach (var r in new[] { 1200, 2400, 4800, 9600, 19200, 38400, 57600, 115200 })
                cbBaudRate.Items.Add(r);
            cbBaudRate.SelectedItem = 4800;

            cbParity.Items.Clear();
            cbParity.Items.AddRange(new object[] { "None", "Odd", "Even", "Mark", "Space" });
            cbParity.SelectedItem = "Even";

            cbDataBits.Items.Clear();
            cbDataBits.Items.AddRange(new object[] { 5, 6, 7, 8 });
            cbDataBits.SelectedItem = 7;

            cbStopBits.Items.Clear();
            cbStopBits.Items.AddRange(new object[] { "One", "OnePointFive", "Two" });
            cbStopBits.SelectedItem = "One";
        }

        private void LoadMachines()
        {
            var list = _dbContext.Machines
                .Include(m => m.Model)
                .Include(m => m.Type)
                .Include(m => m.Line)
                .Include(m => m.Protocol)
                .OrderBy(m => m.MachineName)
                .Select(m => new
                {
                    m.MachineId,
                    m.MachineName,
                    ModelName = m.Model != null ? m.Model.Model1 : null,
                    TypeName = m.Type != null ? m.Type.Type1 : null,
                    LineName = m.Line != null ? m.Line.LineName : null,
                    ProtocolName = m.Protocol != null ? m.Protocol.ProtocolName : null,
                    m.Xloc,
                    m.Yloc,
                    m.CreateDateTime
                })
                .ToList();

            dgvMachines.DataSource = list;
            dgvMachines.ClearSelection();
            _selectedMachineId = null;
        }

        private void DgvMachines_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvMachines.CurrentRow == null || dgvMachines.CurrentRow.Index < 0)
                return;

            var row = dgvMachines.CurrentRow;
            if (row?.Cells["MachineId"]?.Value == null) return;

            _selectedMachineId = Convert.ToInt32(row.Cells["MachineId"].Value);
            txtMachineName.Text = Convert.ToString(row.Cells["MachineName"].Value) ?? string.Empty;
            txtXloc.Text = row.Cells["Xloc"].Value == null ? string.Empty : Convert.ToString(row.Cells["Xloc"].Value);
            txtYloc.Text = row.Cells["Yloc"].Value == null ? string.Empty : Convert.ToString(row.Cells["Yloc"].Value);

            // Set combo selections by joining back to DB to get FK ids and configuration
            var m = _dbContext.Machines.AsNoTracking()
                                        .Include(mm => mm.Configurations)
                                        .FirstOrDefault(mm => mm.MachineId == _selectedMachineId.Value);
            if (m != null)
            {
                if (m.ModelId != 0) cbModel.SelectedValue = m.ModelId;
                if (m.TypeId != 0) cbType.SelectedValue = m.TypeId;
                cbLine.SelectedValue = m.LineId; // uint

                // Protocol selection (0 = empty)
                if (m.ProtocolId.HasValue)
                    cbProtocol.SelectedValue = m.ProtocolId.Value;
                else
                    cbProtocol.SelectedValue = 0;

                // Load first configuration for this machine (if any)
                var cfg = m.Configurations?.OrderBy(c => c.ConfigName).FirstOrDefault();
                if (cfg != null)
                {
                    txtDownloadLocation.Text = cfg.DownloadLocation ?? string.Empty;
                    txtBackUpLocation.Text = cfg.BackUpLocation ?? string.Empty;

                    if (!string.IsNullOrWhiteSpace(cfg.Com))
                    {
                        int idx = cbComPort.FindStringExact(cfg.Com);
                        if (idx >= 0) cbComPort.SelectedIndex = idx; else { cbComPort.Items.Add(cfg.Com); cbComPort.SelectedItem = cfg.Com; }
                    }
                    if (cfg.BaudRate.HasValue && cbBaudRate.Items.Contains(cfg.BaudRate.Value)) cbBaudRate.SelectedItem = cfg.BaudRate.Value;
                    if (!string.IsNullOrWhiteSpace(cfg.Parity) && cbParity.Items.Contains(cfg.Parity)) cbParity.SelectedItem = cfg.Parity;
                    if (cfg.DataBits.HasValue && cbDataBits.Items.Contains(cfg.DataBits.Value)) cbDataBits.SelectedItem = cfg.DataBits.Value;
                    if (!string.IsNullOrWhiteSpace(cfg.StopBits) && cbStopBits.Items.Contains(cfg.StopBits)) cbStopBits.SelectedItem = cfg.StopBits;
                }
                else
                {
                    // No config found; clear fields to defaults
                    txtDownloadLocation.Text = string.Empty;
                    txtBackUpLocation.Text = string.Empty;
                    cbComPort.SelectedIndex = -1; cbBaudRate.SelectedItem = 4800; cbParity.SelectedItem = "Even"; cbDataBits.SelectedItem = 7; cbStopBits.SelectedItem = "One";
                }
            }

            // Clear previously displayed RHS inquiry values when selecting new machine
            txtRhsProgramName.Text = string.Empty;
            txtRhsPartsDataName.Text = string.Empty;
        }

        private void BtnCreate_Click(object? sender, EventArgs e)
        {
            var name = txtMachineName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Machine Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbModel.SelectedValue == null || cbType.SelectedValue == null || cbLine.SelectedValue == null)
            {
                MessageBox.Show("Select Model, Type, and Line.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int modelId = Convert.ToInt32(cbModel.SelectedValue);
            int typeId = Convert.ToInt32(cbType.SelectedValue);
            uint lineId = Convert.ToUInt32(cbLine.SelectedValue);
            int? x = TryParseInt(txtXloc.Text);
            int? y = TryParseInt(txtYloc.Text);

            // Protocol selection (0 => null)
            int selectedProtocolId = cbProtocol.SelectedValue != null ? Convert.ToInt32(cbProtocol.SelectedValue) : 0;
            int? protocolId = selectedProtocolId == 0 ? (int?)null : selectedProtocolId;

            var entity = new DB.Models.Machine
            {
                MachineName = name,
                ModelId = modelId,
                TypeId = typeId,
                LineId = lineId,
                ProtocolId = protocolId,
                Xloc = x,
                Yloc = y,
                CreateDateTime = DateTime.Now
            };

            try
            {
                _dbContext.Machines.Add(entity);
                _dbContext.SaveChanges();
                AppLogger.Log(LogLevel.Info, $"Machine created: {entity.MachineName} (ID: {entity.MachineId})");

                // Create associated configuration using machine name as ConfigName
                var cfg = new DB.Models.Configuration
                {
                    ConfigName = entity.MachineName,
                    MachineId = entity.MachineId,
                    DownloadLocation = txtDownloadLocation.Text.Trim(),
                    BackUpLocation = txtBackUpLocation.Text.Trim(),
                    Com = cbComPort.SelectedItem?.ToString(),
                    BaudRate = (cbBaudRate.SelectedItem is int br) ? br : null,
                    Parity = cbParity.SelectedItem?.ToString(),
                    DataBits = (cbDataBits.SelectedItem is int db) ? db : null,
                    StopBits = cbStopBits.SelectedItem?.ToString()
                };
                _dbContext.Configurations.Add(cfg);
                _dbContext.SaveChanges();
                AppLogger.Log(LogLevel.Info, $"Configuration created for machine {entity.MachineName} (Config: {cfg.ConfigName})");

                LoadMachines();
                ClearInputs();
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show($"Failed to create machine/configuration. {ex.GetBaseException().Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppLogger.Log(LogLevel.Error, $"Failed to create machine/configuration: {ex.Message}");
            }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedMachineId == null)
            {
                MessageBox.Show("Select a machine to update.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var name = txtMachineName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Machine Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbModel.SelectedValue == null || cbType.SelectedValue == null || cbLine.SelectedValue == null)
            {
                MessageBox.Show("Select Model, Type, and Line.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var entity = _dbContext.Machines.Include(m => m.Configurations).FirstOrDefault(m => m.MachineId == _selectedMachineId.Value);
            if (entity == null)
            {
                MessageBox.Show("Selected machine not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            entity.MachineName = name;
            entity.ModelId = Convert.ToInt32(cbModel.SelectedValue);
            entity.TypeId = Convert.ToInt32(cbType.SelectedValue);
            entity.LineId = Convert.ToUInt32(cbLine.SelectedValue);
            entity.Xloc = TryParseInt(txtXloc.Text);
            entity.Yloc = TryParseInt(txtYloc.Text);

            // Protocol (0 => null)
            int selectedProtocolId = cbProtocol.SelectedValue != null ? Convert.ToInt32(cbProtocol.SelectedValue) : 0;
            entity.ProtocolId = selectedProtocolId == 0 ? (int?)null : selectedProtocolId;

            // Upsert configuration for this machine using MachineName as ConfigName
            var cfg = entity.Configurations?.OrderBy(c => c.ConfigName).FirstOrDefault();
            if (cfg == null)
            {
                cfg = new DB.Models.Configuration { MachineId = entity.MachineId };
                _dbContext.Configurations.Add(cfg);
            }
            cfg.ConfigName = entity.MachineName;
            cfg.DownloadLocation = txtDownloadLocation.Text.Trim();
            cfg.BackUpLocation = txtBackUpLocation.Text.Trim();
            cfg.Com = cbComPort.SelectedItem?.ToString();
            cfg.BaudRate = (cbBaudRate.SelectedItem is int br2) ? br2 : null;
            cfg.Parity = cbParity.SelectedItem?.ToString();
            cfg.DataBits = (cbDataBits.SelectedItem is int db2) ? db2 : null;
            cfg.StopBits = cbStopBits.SelectedItem?.ToString();

            try
            {
                _dbContext.SaveChanges();
                AppLogger.Log(LogLevel.Info, $"Machine and configuration updated: {entity.MachineName} (ID: {entity.MachineId})");
                LoadMachines();
                ClearInputs();
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show($"Failed to update machine/configuration. {ex.GetBaseException().Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppLogger.Log(LogLevel.Error, $"Failed to update machine/configuration: {ex.Message}");
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedMachineId == null)
            {
                MessageBox.Show("Select a machine to delete.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show("Delete selected machine? This cannot be undone.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            var entity = _dbContext.Machines
                .Include(m => m.Configurations)
                .Include(m => m.Offsets)
                .FirstOrDefault(m => m.MachineId == _selectedMachineId.Value);

            if (entity == null) return;

            if ((entity.Configurations?.Any() ?? false) || (entity.Offsets?.Any() ?? false))
            {
                MessageBox.Show("Cannot delete machine with related configurations or offsets.", "Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _dbContext.Machines.Remove(entity);
                _dbContext.SaveChanges();
                AppLogger.Log(LogLevel.Info, $"Machine deleted: {entity.MachineName} (ID: {entity.MachineId})");
                LoadMachines();
                ClearInputs();
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show($"Failed to delete machine. {ex.GetBaseException().Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppLogger.Log(LogLevel.Error, $"Failed to delete machine: {ex.Message}");
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            ClearInputs();
            dgvMachines.ClearSelection();
            _selectedMachineId = null;
            txtRhsProgramName.Text = string.Empty;
            txtRhsPartsDataName.Text = string.Empty;
        }

        // Inquire RHS program name and populate textbox
        private void BtnInquireProgram_Click(object? sender, EventArgs e)
        {
            if (_selectedMachineId == null)
            {
                MessageBox.Show("Select a machine first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var machine = _dbContext.Machines
                                    .Include(m => m.Configurations)
                                    .Include(m => m.Model)
                                    .FirstOrDefault(m => m.MachineId == _selectedMachineId.Value);

            if (machine == null)
            {
                MessageBox.Show("Selected machine not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var cfg = machine.Configurations?.FirstOrDefault();
            if (cfg == null)
            {
                MessageBox.Show("No configuration found for the selected machine (COM settings required).", "Missing Configuration", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(cfg.Com))
            {
                MessageBox.Show("COM port not set in configuration.", "Missing COM", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var portName = cfg.Com!.Trim();
            var baud = cfg.BaudRate ?? 4800;
            var parity = ParseParityOrDefault(cfg.Parity);
            var dataBits = cfg.DataBits ?? 8;
            var stopBits = ParseStopBitsOrDefault(cfg.StopBits);

            // Use NMRA00A device by default (can be extended to switch by model)
            var device = new NMRA00A(portName, baud, parity, dataBits, stopBits);

            try
            {
                device.OpenConnection();
                var inquirer = new RhsProgramNameInquirer(device, TimeSpan.FromSeconds(3));
                var programName = inquirer.InquireProgramName();

                txtRhsProgramName.Text = programName ?? string.Empty;
                AppLogger.Log(LogLevel.Info, $"RHS Program inquiry finished. Result='{programName ?? "<none>"}'");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to inquire program name. {ex.Message}", "RHS Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppLogger.Log(LogLevel.Error, $"RHS inquiry failed: {ex}");
            }
            finally
            {
                try { device.CloseConnection(); } catch { /* ignore */ }
            }
        }

        // Inquire RHS parts data name and populate textbox
        private void BtnInquirePartsData_Click(object? sender, EventArgs e)
        {
            if (_selectedMachineId == null)
            {
                MessageBox.Show("Select a machine first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var machine = _dbContext.Machines
                                    .Include(m => m.Configurations)
                                    .Include(m => m.Model)
                                    .FirstOrDefault(m => m.MachineId == _selectedMachineId.Value);

            if (machine == null)
            {
                MessageBox.Show("Selected machine not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var cfg = machine.Configurations?.FirstOrDefault();
            if (cfg == null)
            {
                MessageBox.Show("No configuration found for the selected machine (COM settings required).", "Missing Configuration", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(cfg.Com))
            {
                MessageBox.Show("COM port not set in configuration.", "Missing COM", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var portName = cfg.Com!.Trim();
            var baud = cfg.BaudRate ?? 4800;
            var parity = ParseParityOrDefault(cfg.Parity);
            var dataBits = cfg.DataBits ?? 8;
            var stopBits = ParseStopBitsOrDefault(cfg.StopBits);

            var device = new NMRA00A(portName, baud, parity, dataBits, stopBits);

            try
            {
                device.OpenConnection();
                var inquirer = new RhsPartsDataNameInquirer(device, TimeSpan.FromSeconds(3));
                var partsName = inquirer.InquirePartsDataName();

                txtRhsPartsDataName.Text = partsName ?? string.Empty;
                AppLogger.Log(LogLevel.Info, $"RHS Parts data inquiry finished. Result='{partsName ?? "<none>"}'");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to inquire parts data name. {ex.Message}", "RHS Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppLogger.Log(LogLevel.Error, $"RHS parts inquiry failed: {ex}");
            }
            finally
            {
                try { device.CloseConnection(); } catch { /* ignore */ }
            }
        }

        private void ClearInputs()
        {
            txtMachineName.Clear();
            txtXloc.Clear();
            txtYloc.Clear();
            txtDownloadLocation.Clear();
            txtBackUpLocation.Clear();
            cbComPort.SelectedIndex = -1;
            cbBaudRate.SelectedItem = 4800;
            cbParity.SelectedItem = "Even";
            cbDataBits.SelectedItem = 7;
            cbStopBits.SelectedItem = "One";
            if (cbModel.Items.Count > 0) cbModel.SelectedIndex = 0;
            if (cbType.Items.Count > 0) cbType.SelectedIndex = 0;
            if (cbLine.Items.Count > 0) cbLine.SelectedIndex = 0;
            if (cbProtocol.Items.Count > 0) cbProtocol.SelectedIndex = 0;
        }

        private static int? TryParseInt(string input)
        {
            if (int.TryParse(input, out var v)) return v;
            return null;
        }

        private static Parity ParseParityOrDefault(string? s)
        {
            return Enum.TryParse<Parity>(s, true, out var p) ? p : Parity.None;
        }

        private static StopBits ParseStopBitsOrDefault(string? s)
        {
            return Enum.TryParse<StopBits>(s, true, out var sb) ? sb : StopBits.One;
        }
    }
}