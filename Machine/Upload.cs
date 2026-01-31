using System.IO;
using EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library;
using EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library.Protocol;
using EfCoreWinFormsApp.DB;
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
using System.IO.Ports;
using EfCoreWinFormsApp.BusinessLogic.Logging;
using System.Text.RegularExpressions;
using System.Diagnostics; // NEW
using System.Threading; // NEW for Thread.Sleep

namespace EfCoreWinFormsApp.Machine
{
    public partial class Upload : Form
    {
        private readonly ApplicationDbContext _dbContext;
        // Map full NCD file path -> program name from UDR
        private readonly Dictionary<string, string> _ncdProgramMap = new(StringComparer.OrdinalIgnoreCase);
        private string? _selectedProgramName;
        public Upload(ApplicationDbContext dbContext)
        {
            InitializeComponent();
            _dbContext = dbContext;

            this.Load += Configuration_Load;
            this.Shown += (s, e) => ScrollToTop();
            this.Activated += (s, e) => ScrollToTop();

            comboBoxLineName.SelectedIndexChanged += comboBoxLineName_SelectedIndexChanged;
            comboBoxMachineName.SelectedIndexChanged += comboBoxMachineName_SelectedIndexChanged;
            comboBoxConfigName.SelectedIndexChanged += comboBoxConfigName_SelectedIndexChanged;
            txtDownloadLocation.TextChanged += txtDownloadLocation_TextChanged;
            // NEW: listen to backup location changes to allow uploading from backup
            txtBackUpLocation.TextChanged += txtBackUpLocation_TextChanged;
            // NEW: source selector
            comboBoxSource.SelectedIndexChanged += comboBoxSource_SelectedIndexChanged;
            checkedListBoxUDR.ItemCheck += checkedListBoxUDR_ItemCheck;
            // NEW: enforce single NCD selection
            checkedListBoxUploadFiles.ItemCheck += checkedListBoxUploadFiles_ItemCheck;
            checkedListBoxUploadFiles.SelectedIndexChanged += checkedListBoxUploadFiles_SelectedIndexChanged;
            // NEW: track user edits to register/program name
            txtBoxRegisterName.TextChanged += txtBoxRegisterName_TextChanged;

            btnUpload.Enabled = false;
            btnDownload.Enabled = false; // enable only when an .NCD file is checked
        }

        public void ScrollToTop()
        {
            try
            {
                // Reset form scroll to top-left
                this.AutoScrollPosition = new Point(0, 0);
                this.PerformLayout();
            }
            catch { /* ignore */ }
        }

        private void Configuration_Load(object sender, EventArgs e)
        {
            // Populate available COM ports
            comboBoxCOMPort.Items.Clear();
            var ports = SerialPort.GetPortNames().OrderBy(p => p, StringComparer.OrdinalIgnoreCase).ToArray();
            comboBoxCOMPort.Items.AddRange(ports);
            if (comboBoxCOMPort.Items.Count > 0)
                comboBoxCOMPort.SelectedIndex = 0;

            // Populate defaults for serial params
            comboBoxBaudRate.Items.Clear();
            comboBoxBaudRate.Items.AddRange(new object[] { 1200, 2400, 4800, 9600, 19200, 38400, 57600, 115200 });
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

            //0. Bind LineName to comboBoxLineName
            var lines = _dbContext.Lines
                .OrderBy(l => l.LineName)
                .ToList();
            comboBoxLineName.DataSource = lines;
            comboBoxLineName.DisplayMember = "LineName";
            comboBoxLineName.ValueMember = "LineId";
            comboBoxLineName.SelectedIndex = -1;

            // 1. Bind Protocols to comboBoxProtocol similar to COM port population
            comboBoxProtocol.Items.Clear();
            var protocols = _dbContext.Protocols
                .OrderBy(p => p.ProtocolName)
                .Select(p => p.ProtocolName)
                .ToArray();
            comboBoxProtocol.Items.AddRange(protocols);
            comboBoxProtocol.SelectedIndex = protocols.Length > 0 ? 0 : -1;

            // Clear machine and config combos and fields on load
            comboBoxMachineName.DataSource = null;
            comboBoxConfigName.DataSource = null;
            ClearConfigFields();

            // Initialize program name label
            UpdateProgramNameLabel();

            // Ensure scrolled to top on first load
            ScrollToTop();
        }

        private void UpdateProgramNameLabel()
        {
            // Show only the original program name from the file selection, not user edits
            //lblProgramName.Text = "Program Name: " + (_selectedProgramName ?? string.Empty);
            lblProgramNameinNCR.Text = (_selectedProgramName ?? string.Empty);
        }

        private string GetCurrentProgramName()
        {
            // Prefer user-entered value; fallback to derived; then default
            if (!string.IsNullOrWhiteSpace(txtBoxRegisterName.Text))
                return txtBoxRegisterName.Text.Trim();
            if (!string.IsNullOrWhiteSpace(_selectedProgramName))
                return _selectedProgramName!;
            return "TESTPROG";
        }

        private void comboBoxLineName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxLineName.SelectedValue is uint selectedLineId)
            {
                // Populate machines for the selected Line
                var machines = _dbContext.Machines
                    .Where(m => m.LineId == selectedLineId)
                    .OrderBy(m => m.MachineName)
                    .ToList();

                comboBoxMachineName.DataSource = machines;
                comboBoxMachineName.DisplayMember = "MachineName";
                comboBoxMachineName.ValueMember = "MachineId";
                comboBoxMachineName.SelectedIndex = -1;

                // Reset config and fields
                comboBoxConfigName.DataSource = null;
                ClearConfigFields();
            }
            else
            {
                comboBoxMachineName.DataSource = null;
                comboBoxConfigName.DataSource = null;
                ClearConfigFields();
            }
        }

        private void comboBoxMachineName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxMachineName.SelectedValue is int selectedMachineId)
            {
                //2. Populate comboBoxConfigName with relevant ConfigName for the MachineId
                var configs = _dbContext.Configurations
                    .Where(c => c.MachineId == selectedMachineId)
                    .OrderBy(c => c.ConfigName)
                    .ToList();

                comboBoxConfigName.DataSource = configs;
                comboBoxConfigName.DisplayMember = "ConfigName";
                comboBoxConfigName.ValueMember = "ConfigName";

                if (configs.Count > 0)
                {
                    comboBoxConfigName.SelectedIndex = 0; // select first config by default
                }
                else
                {
                    comboBoxConfigName.DataSource = null;
                    ClearConfigFields();
                }
            }
            else
            {
                comboBoxConfigName.DataSource = null;
                ClearConfigFields();
            }
        }

        private void comboBoxConfigName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxConfigName.SelectedItem is EfCoreWinFormsApp.DB.Models.Configuration selectedConfig)
            {
                //3. Populate fields based on selected configuration
                txtDownloadLocation.Text = selectedConfig.DownloadLocation ?? string.Empty;
                txtBackUpLocation.Text = selectedConfig.BackUpLocation ?? string.Empty;

                // NEW: refresh UDR list for this location
                RefreshUdrList();

                // Load Offset values
                if (selectedConfig.OffsetId.HasValue)
                {
                    var offset = _dbContext.Offsets.FirstOrDefault(o => o.OffsetId == selectedConfig.OffsetId.Value);
                    if (offset != null)
                    {
                        txtOffsetX.Text = offset.OffsetX?.ToString() ?? string.Empty;
                        txtOffsetY.Text = offset.OffsetY?.ToString() ?? string.Empty;
                        txtOffsetZ.Text = offset.OffsetZ?.ToString() ?? string.Empty;
                    }
                    else
                    {
                        txtOffsetX.Text = txtOffsetY.Text = txtOffsetZ.Text = string.Empty;
                    }

                    // Serial settings from DB -> dropdowns
                    var comDb = selectedConfig.Com ?? string.Empty;
                    if (!string.IsNullOrWhiteSpace(comDb))
                    {
                        var idx = -1;
                        for (int i = 0; i < comboBoxCOMPort.Items.Count; i++)
                            if (string.Equals(comboBoxCOMPort.Items[i]?.ToString(), comDb, StringComparison.OrdinalIgnoreCase)) { idx = i; break; }
                        if (idx >= 0) comboBoxCOMPort.SelectedIndex = idx; else { comboBoxCOMPort.Items.Add(comDb); comboBoxCOMPort.SelectedItem = comDb; }
                    }

                    if (selectedConfig.BaudRate.HasValue && comboBoxBaudRate.Items.Contains(selectedConfig.BaudRate.Value))
                        comboBoxBaudRate.SelectedItem = selectedConfig.BaudRate.Value;

                    if (!string.IsNullOrWhiteSpace(selectedConfig.Parity) && comboBoxParity.Items.Contains(selectedConfig.Parity))
                        comboBoxParity.SelectedItem = selectedConfig.Parity;

                    if (selectedConfig.DataBits.HasValue && comboBoxDataBits.Items.Contains(selectedConfig.DataBits.Value))
                        comboBoxDataBits.SelectedItem = selectedConfig.DataBits.Value;

                    if (!string.IsNullOrWhiteSpace(selectedConfig.StopBits) && comboBoxStopBits.Items.Contains(selectedConfig.StopBits))
                        comboBoxStopBits.SelectedItem = selectedConfig.StopBits;
                }
                else
                {
                    txtOffsetX.Text = txtOffsetY.Text = txtOffsetZ.Text = string.Empty;
                }

                // Load Machine's Model and Type
                if (selectedConfig?.MachineId.HasValue == true)
                {
                    var machine = _dbContext.Machines
                        .Include(m => m.Model)
                        .Include(m => m.Type)
                        .FirstOrDefault(m => m.MachineId == selectedConfig.MachineId.Value);

                    txtModel.Text = machine?.Model?.Model1 ?? string.Empty;
                    txtType.Text = machine?.Type?.Type1 ?? string.Empty;
                }
                else
                {
                    txtModel.Text = txtType.Text = string.Empty;
                }
            }
            else
            {
                ClearConfigFields();
                checkedListBoxUDR.Items.Clear();
            }
        }

        private void RefreshUdrList()
        {
            checkedListBoxUDR.Items.Clear();
            string folderPath = txtDownloadLocation.Text.Trim();
            if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath)) return;

            try
            {
                var di = new DirectoryInfo(folderPath);
                // Use a single pattern; on Windows this is case-insensitive
                var udrFiles = di.EnumerateFiles("*.udr")
                                  .OrderByDescending(f => f.LastWriteTime)
                                  .ToArray();
                foreach (var f in udrFiles)
                {
                    checkedListBoxUDR.Items.Add(f.FullName, false);
                }
            }
            catch (Exception ex)
            {
                txtUploadLogs.AppendText($"Failed to list UDR files: {ex.Message}{Environment.NewLine}");
            }
        }

        private void checkedListBoxUDR_ItemCheck(object? sender, ItemCheckEventArgs e)
        {
            // Enforce single selection: when checking an item, uncheck all others
            if (e.NewValue == CheckState.Checked)
            {
                BeginInvoke(new Action(() =>
                {
                    for (int i = 0; i < checkedListBoxUDR.Items.Count; i++)
                    {
                        if (i != e.Index) checkedListBoxUDR.SetItemChecked(i, false);
                    }

                    // After selection, parse UDR and list NCD files
                    var selectedPath = checkedListBoxUDR.Items[e.Index]?.ToString();
                    if (!string.IsNullOrWhiteSpace(selectedPath) && File.Exists(selectedPath))
                    {
                        ListNcdFilesFromUdr(selectedPath!);
                    }
                }));
            }
            else if (e.NewValue == CheckState.Unchecked)
            {
                // If nothing is selected after uncheck, clear the upload files list
                BeginInvoke(new Action(() =>
                {
                    if (checkedListBoxUDR.CheckedItems.Count == 0)
                    {
                        checkedListBoxUploadFiles.Items.Clear();
                        _selectedProgramName = null;
                        txtBoxRegisterName.Text = string.Empty; // sync textbox
                        UpdateProgramNameLabel();
                        btnUpload.Enabled = false;
                        btnDownload.Enabled = false;
                    }
                }));
            }
        }

        private void ListNcdFilesFromUdr(string udrPath)
        {
            checkedListBoxUploadFiles.Items.Clear();
            _ncdProgramMap.Clear();
            _selectedProgramName = null;
            txtBoxRegisterName.Text = string.Empty; // reset to no selection
            UpdateProgramNameLabel();

            string folderPath = txtDownloadLocation.Text.Trim();
            if (!Directory.Exists(folderPath)) return;

            string content;
            try { content = File.ReadAllText(udrPath); }
            catch (Exception ex)
            {
                txtUploadLogs.AppendText($"Failed to read UDR: {ex.Message}{Environment.NewLine}");
                return;
            }

            if (string.IsNullOrWhiteSpace(content) || content.Length < 4) return;

            // Skip first 4 chars (count)
            var body = content.Substring(4);

            // Tokenize on whitespace preserving order
            var tokens = Regex.Split(body, "\\s+").Where(t => !string.IsNullOrWhiteSpace(t)).ToList();

            // Accept program names like P100, F200, and alphanumeric like P0003471V
            var rxProg = new Regex(@"^[PF][A-Za-z0-9]+$", RegexOptions.IgnoreCase);
            var rxNcd = new Regex(@"^[A-Za-z0-9_]+\.NCD(?:\.NCD)?$", RegexOptions.IgnoreCase);
            string? currentProgram = null;

            // Walk tokens in order, mapping each NCD to nearest preceding program
            foreach (var t in tokens)
            {
                if (rxProg.IsMatch(t))
                {
                    currentProgram = t.ToUpperInvariant();
                    continue;
                }

                if (currentProgram != null && rxNcd.IsMatch(t))
                {
                    var token = t;
                    var candidate1 = Path.Combine(folderPath, token);
                    var candidate2 = token.EndsWith(".NCD", StringComparison.OrdinalIgnoreCase)
                        ? Path.Combine(folderPath, Path.GetFileNameWithoutExtension(token))
                        : Path.Combine(folderPath, token);

                    if (!_ncdProgramMap.ContainsKey(candidate1)) _ncdProgramMap[candidate1] = currentProgram;
                    if (!_ncdProgramMap.ContainsKey(candidate2)) _ncdProgramMap[candidate2] = currentProgram;

                    // Add existing files to UI in the order encountered
                    if (File.Exists(candidate1))
                    {
                        checkedListBoxUploadFiles.Items.Add(candidate1, false);
                    }
                    else if (File.Exists(candidate2))
                    {
                        checkedListBoxUploadFiles.Items.Add(candidate2, false);
                    }
                }
            }

            checkedListBoxUploadFiles.ClearSelected();
            btnUpload.Enabled = false; // require user to choose
            btnDownload.Enabled = false;
        }

        private void ClearConfigFields()
        {
            txtDownloadLocation.Text = string.Empty;
            txtBackUpLocation.Text = string.Empty;
            txtOffsetX.Text = string.Empty;
            txtOffsetY.Text = string.Empty;
            txtOffsetZ.Text = string.Empty;
            txtModel.Text = string.Empty;
            txtType.Text = string.Empty;
            _selectedProgramName = null;
            txtBoxRegisterName.Text = string.Empty; // clear textbox too
            UpdateProgramNameLabel();
            btnUpload.Enabled = false;
            btnDownload.Enabled = false;
        }

        //private void btnUpload_Click(object sender, EventArgs e)
        private void btnDownload_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor; // Reset cursor to default
            // Check if any files are selected for upload
            if (checkedListBoxUploadFiles.CheckedItems.Count == 0)
            {
                MessageBox.Show("Please select at least one file to upload.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Cursor = Cursors.Default; // Reset cursor to default
                return;
            }

            // Check if any file checkedListBoxUploadFiles is/are selected. Check the file extension for further action.
            foreach (var item in checkedListBoxUploadFiles.CheckedItems)
            {
                string filePath = item.ToString();
                if (!File.Exists(filePath))
                {
                    MessageBox.Show($"File not found: {filePath}", "File Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string fileExtension = Path.GetExtension(filePath).ToLower();
                if (fileExtension != ".udr" && fileExtension != ".ncd" && fileExtension != ".pad" && fileExtension != ".pod")
                {
                    MessageBox.Show($"Unsupported file type: {filePath}. Only .udr, .ncd, .pad, and .pod files are allowed.", "File Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                // You can add more specific checks for each file type if needed
            }

            // When a file is selected , the upload button will be enabled.
            foreach (var item in checkedListBoxUploadFiles.CheckedItems)
            {
                string filePath = item.ToString();
                PanaFileDataSender panaFileDataSender = new PanaFileDataSender();
                try
                {
                    // Validate inputs
                    if (comboBoxLineName.SelectedValue == null)
                    {
                        MessageBox.Show("Please select a line.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (comboBoxMachineName.SelectedValue == null || comboBoxConfigName.SelectedItem == null)
                    {
                        MessageBox.Show("Please select a machine and configuration.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    // Get selected configuration
                    var selectedConfig = (EfCoreWinFormsApp.DB.Models.Configuration)comboBoxConfigName.SelectedItem;
                    var parametersList = PanaFileDataSender.PrepareCommandsFromFile(filePath);

                    var comToUse = comboBoxCOMPort.SelectedItem?.ToString() ?? selectedConfig.Com;
                    var baudToUse = (comboBoxBaudRate.SelectedItem is int br) ? br : (selectedConfig.BaudRate ?? 4800);
                    var parityToUse = Enum.Parse<Parity>(comboBoxParity.SelectedItem?.ToString() ?? selectedConfig.Parity ?? "Even");
                    var dataBitsToUse = (comboBoxDataBits.SelectedItem is int db) ? db : (selectedConfig.DataBits ?? 7);
                    var stopBitsToUse = Enum.Parse<StopBits>(comboBoxStopBits.SelectedItem?.ToString() ?? selectedConfig.StopBits ?? "One");

                    // Use program name from textbox (user-editable) or UDR if available
                    string programName = GetCurrentProgramName();
                    string desiredP = programName.StartsWith("P", StringComparison.OrdinalIgnoreCase) ? programName.ToUpperInvariant() : ("P" + programName).ToUpperInvariant();

                    // Implement RHS Option 16: ensure program exists (C3P), if not create via C4IN/D1N000, then transmit
                    // Only run this ensure step for RHS-like models (NM-RA**) or RG131 protocol
                    var modelName = selectedConfig?.Machine?.Model?.Model1 ?? string.Empty;
                    var selectedProtocolName = comboBoxProtocol.SelectedItem?.ToString() ?? string.Empty;
                    bool isRhsModel = modelName.Contains("NM-RA", StringComparison.OrdinalIgnoreCase) || modelName.Contains("RHS", StringComparison.OrdinalIgnoreCase);
                    bool isRg131 = selectedProtocolName.IndexOf("RG131", StringComparison.OrdinalIgnoreCase) >= 0;
                    if (isRhsModel || isRg131)
                    {
                        // Do ensure in a separate SerialPort session
                        using (var sp = new SerialPort(comToUse, baudToUse, parityToUse, dataBitsToUse, stopBitsToUse)
                        {
                            Handshake = Handshake.None,
                            DtrEnable = true,
                            RtsEnable = true,
                            Encoding = Encoding.ASCII,
                            NewLine = "\n",
                            ReadTimeout = 200,
                            WriteTimeout = 2000
                        })
                        {
                            try
                            {
                                sp.Open();
                                try { sp.DiscardInBuffer(); } catch { }
                                try { sp.DiscardOutBuffer(); } catch { }

                                // C3P check
                                if (!SendCore(sp, "C3P", appendNewLine: true)) throw new InvalidOperationException("C3P send failed");
                                var payloadC3 = ReceiveCorePayload(sp, 1500);
                                bool nameAvailable = false;
                                if (payloadC3 != null)
                                {
                                    var code = ExtractLeadingCode(payloadC3);
                                    nameAvailable = code.Equals("D1", StringComparison.OrdinalIgnoreCase) ? true : false;
                                }

                                if (!nameAvailable)
                                {
                                    // Insert flow
                                    if (!SendCoreAndAwaitA0(sp, "C4IN", 1500, 500, appendNewLine: true))
                                        throw new InvalidOperationException("C4IN handshake failed");

                                    var coreIns = $"D1N000{desiredP}";
                                    while (true)
                                    {
                                        if (!SendCore(sp, coreIns, appendNewLine: true)) throw new InvalidOperationException("D1N000 send failed");
                                        var ack = ReceiveCorePayload(sp, 1500);
                                        if (ack == null) throw new TimeoutException("Timeout waiting D1 ack for insert");
                                        var c = ExtractLeadingCode(ack);
                                        if (c.Equals("D1", StringComparison.OrdinalIgnoreCase))
                                        {
                                            var rest = ack.Length > 2 ? ack.Substring(2) : string.Empty;
                                            var norm = rest.Replace(" ", string.Empty, StringComparison.Ordinal);
                                            if (string.Equals(norm, $"N000{desiredP}", StringComparison.OrdinalIgnoreCase))
                                                break;
                                            throw new InvalidOperationException($"Unexpected D1 payload: {ack}");
                                        }
                                        if (c.Equals("A1", StringComparison.OrdinalIgnoreCase))
                                        {
                                            Thread.Sleep(500);
                                            continue;
                                        }
                                        throw new InvalidOperationException($"Unexpected code during insert: {c}");
                                    }

                                    // End insert
                                    SendCore(sp, "A2", appendNewLine: true);
                                    _ = ReceiveCorePayload(sp, 1000); // best-effort
                                }
                            }
                            finally
                            {
                                try { sp.Close(); } catch { }
                            }
                        }
                    }

                    using (var communicator = new PanasonicRS232Communicator(
                        comToUse,
                        baudToUse,
                        parityToUse,
                        dataBitsToUse,
                        stopBitsToUse,
                        selectedConfig.Machine.Model.Model1))
                    {
                        communicator.Open();

                        Action<string> progressReporter = msg =>
                        {
                            if (txtUploadLogs.InvokeRequired)
                            {
                                txtUploadLogs.Invoke(new Action(() =>
                                {
                                    txtUploadLogs.AppendText(msg + Environment.NewLine);
                                }));
                            }
                            else
                            {
                                txtUploadLogs.AppendText(msg + Environment.NewLine);
                            }
                        };

                        NcDataTransmitter ncDataTransmitter = new NcDataTransmitter(communicator, desiredP, parametersList, progressReporter);
                        ncDataTransmitter.Transmit();

                        communicator.Close();
                    }
                    MessageBox.Show("Upload completed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    AppLogger.Log(LogLevel.Info, $"Upload completed for Line: {comboBoxLineName.Text}, Machine: {comboBoxMachineName.Text}, Config: {comboBoxConfigName.Text}");
                    this.Cursor = Cursors.Default; // Reset cursor to default
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred during upload: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    AppLogger.Log(LogLevel.Error, $"Upload failed for Line: {comboBoxLineName.Text}, Machine: {comboBoxMachineName.Text}, Config: {comboBoxConfigName.Text}. Error: {ex.Message}");
                    this.Cursor = Cursors.Default; // Reset cursor to default
                }
            }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            PanaFileDataSender panaFileDataDownload = new PanaFileDataSender();
            try
            {
                this.Cursor = Cursors.WaitCursor; // Reset cursor to default

                // Validate inputs
                if (comboBoxMachineName.SelectedValue == null || comboBoxConfigName.SelectedItem == null)
                {
                    this.Cursor = Cursors.Default; // Reset cursor to default
                    MessageBox.Show("Please select a machine and configuration.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                var selectedConfig = (EfCoreWinFormsApp.DB.Models.Configuration)comboBoxConfigName.SelectedItem;

                txtUploadLogs.Text = string.Empty;

                var comToUse = comboBoxCOMPort.SelectedItem?.ToString() ?? selectedConfig.Com;
                var baudToUse = (comboBoxBaudRate.SelectedItem is int br) ? br : (selectedConfig.BaudRate ?? 4800);
                var parityToUse = Enum.Parse<Parity>(comboBoxParity.SelectedItem?.ToString() ?? selectedConfig.Parity ?? "Even");
                var dataBitsToUse = (comboBoxDataBits.SelectedItem is int db) ? db : (selectedConfig.DataBits ?? 8);
                var stopBitsToUse = Enum.Parse<StopBits>(comboBoxStopBits.SelectedItem?.ToString() ?? selectedConfig.StopBits ?? "One");

                using (var communicator = new PanasonicRS232Communicator(
                    comToUse,
                    baudToUse,
                    parityToUse,
                    dataBitsToUse,
                    stopBitsToUse,
                    selectedConfig.Machine.Model.Model1))
                {
                    communicator.Open();

                    Action<string> progressReporter = msg =>
                    {
                        if (txtUploadLogs.InvokeRequired)
                        {
                            txtUploadLogs.Invoke(new Action(() =>
                            {
                                txtUploadLogs.AppendText(msg + Environment.NewLine);
                            }));
                        }
                        else
                        {
                            txtUploadLogs.AppendText(msg + Environment.NewLine);
                        }
                    };

                    var ToBeDeletedparametersTemp = new List<string>
                    {
                        "DOWNLOAD_COMMAND_PLACEHOLDER" // Placeholder command; replace with actual commands as needed
                    };
                    // Use program name from textbox (user-editable) or UDR if available
                    string programName = GetCurrentProgramName();
                    NcDataTransmitter ncDataTransmitter = new NcDataTransmitter(communicator, programName, ToBeDeletedparametersTemp, progressReporter);
                    var parametersList = ncDataTransmitter.DownloadTransmit();

                    // Build full target file path from directory + filename
                    var targetDir = selectedConfig.BackUpLocation ?? string.Empty;
                    if (string.IsNullOrWhiteSpace(targetDir))
                        throw new InvalidOperationException("Download location is not configured.");

                    // Sanitize and ensure .ncd extension
                    var safeName = string.Join(string.Empty, programName.Where(ch => !Path.GetInvalidFileNameChars().Contains(ch)));
                    if (string.IsNullOrWhiteSpace(safeName)) safeName = "PROGRAM";
                    var fileName = safeName.EndsWith(".ncd", StringComparison.OrdinalIgnoreCase) ? safeName : safeName + ".ncd";
                    Directory.CreateDirectory(targetDir);
                    var fullPath = Path.Combine(targetDir, fileName);

                    PanaFileDataSender.PrepareCommandsToFile(fullPath, parametersList);

                    communicator.Close();
                }
                MessageBox.Show("Download completed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AppLogger.Log(LogLevel.Info, $"Download completed for Machine: {comboBoxMachineName.Text}, Config: {comboBoxConfigName.Text}");
                this.Cursor = Cursors.Default; // Reset cursor to default
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred during Download: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppLogger.Log(LogLevel.Error, $"Download failed for Machine: {comboBoxMachineName.Text}, Config: {comboBoxConfigName.Text}. Error: {ex.Message}");
                this.Cursor = Cursors.Default; // Reset cursor to default
            }
        }

        private void txtDownloadLocation_TextChanged(object sender, EventArgs e)
        {
            checkedListBoxUploadFiles.Items.Clear();
            string folderPath = txtDownloadLocation.Text.Trim();
            if (!Directory.Exists(folderPath))
            {
                btnUpload.Enabled = false;
                btnDownload.Enabled = false;
                _selectedProgramName = null;
                txtBoxRegisterName.Text = string.Empty; // clear textbox too
                UpdateProgramNameLabel();
                return;
            }

            // Define the file extensions in the required order
            string[] extensions = { "*.udr", "*.ncd", "*.pad", "*.pod" };

            // Store the latest file for each extension
            var latestFiles = new List<FileInfo>();

            foreach (var ext in extensions)
            {
                var files = new DirectoryInfo(folderPath).GetFiles(ext);
                if (files.Length > 0)
                {
                    // Get the latest file by LastWriteTime
                    var latest = files.OrderByDescending(f => f.LastWriteTime).First();
                    latestFiles.Add(latest);
                }
            }

            // Bind the latest files to the checkedListBoxUploadFiles
            foreach (var file in latestFiles)
            {
                checkedListBoxUploadFiles.Items.Add(file.FullName, false); // do NOT pre-select
            }
            checkedListBoxUploadFiles.ClearSelected();
            btnUpload.Enabled = false;
            btnDownload.Enabled = false;
            _selectedProgramName = null;
            txtBoxRegisterName.Text = string.Empty; // clear textbox too
            UpdateProgramNameLabel();
        }

        // NEW: populate upload files from backup location so user can upload NCR from backups
        private void txtBackUpLocation_TextChanged(object? sender, EventArgs e)
        {
            checkedListBoxUploadFiles.Items.Clear();
            string folderPath = txtBackUpLocation.Text.Trim();
            if (!Directory.Exists(folderPath))
            {
                btnUpload.Enabled = false;
                btnDownload.Enabled = false;
                _selectedProgramName = null;
                txtBoxRegisterName.Text = string.Empty;
                UpdateProgramNameLabel();
                return;
            }

            // Enumerate ALL NCR-related files from backup (not just latest)
            string[] extensions = { "*.ncd", "*.pad", "*.pod" };
            var filesToList = new List<FileInfo>();
            foreach (var ext in extensions)
            {
                var files = new DirectoryInfo(folderPath).GetFiles(ext);
                if (files.Length > 0)
                {
                    filesToList.AddRange(files);
                }
            }

            // Sort by LastWriteTime descending and list all
            foreach (var file in filesToList.OrderByDescending(f => f.LastWriteTime))
            {
                checkedListBoxUploadFiles.Items.Add(file.FullName, false);
            }

            checkedListBoxUploadFiles.ClearSelected();
            btnUpload.Enabled = false;
            btnDownload.Enabled = false;
            _selectedProgramName = null;
            txtBoxRegisterName.Text = string.Empty;
            UpdateProgramNameLabel();
        }

        private void checkedListBoxUploadFiles_ItemCheck(object? sender, ItemCheckEventArgs e)
        {
            if (e.NewValue == CheckState.Checked)
            {
                // Single selection for .NCD files
                var path = checkedListBoxUploadFiles.Items[e.Index]?.ToString();
                if (!string.IsNullOrWhiteSpace(path) && Path.GetExtension(path).Equals(".ncd", StringComparison.OrdinalIgnoreCase))
                {
                    BeginInvoke(new Action(() =>
                    {
                        for (int i = 0; i < checkedListBoxUploadFiles.Items.Count; i++)
                        {
                            if (i == e.Index) continue;
                            var other = checkedListBoxUploadFiles.Items[i]?.ToString();
                            if (!string.IsNullOrWhiteSpace(other) && Path.GetExtension(other).Equals(".ncd", StringComparison.OrdinalIgnoreCase))
                                checkedListBoxUploadFiles.SetItemChecked(i, false);
                        }
                        // Update selected program based on chosen file
                        var chosen = checkedListBoxUploadFiles.Items[e.Index]?.ToString();
                        if (!string.IsNullOrWhiteSpace(chosen))
                        {
                            if (_ncdProgramMap.TryGetValue(chosen!, out var prog) && !string.IsNullOrWhiteSpace(prog))
                            {
                                _selectedProgramName = prog;
                                txtBoxRegisterName.Text = prog; // reflect in textbox so user can edit
                            }
                            else
                            {
                                // Derive from filename when no UDR mapping exists (backup source)
                                var baseName = Path.GetFileNameWithoutExtension(chosen);
                                var derived = string.IsNullOrWhiteSpace(baseName) ? string.Empty : baseName.Trim();
                                _selectedProgramName = derived;
                                txtBoxRegisterName.Text = derived;
                            }
                        }
                        else
                        {
                            _selectedProgramName = null;
                            txtBoxRegisterName.Text = string.Empty;
                        }
                        UpdateProgramNameLabel();
                    }));
                }
            }
            BeginInvoke(new Action(() =>
            {
                btnUpload.Enabled = checkedListBoxUploadFiles.CheckedItems.Count > 0;
                // Enable Download only if at least one checked item is .NCD
                bool hasNcd = checkedListBoxUploadFiles.CheckedItems.Cast<object>()
                    .Select(it => it?.ToString())
                    .Any(p => !string.IsNullOrWhiteSpace(p) && Path.GetExtension(p!).Equals(".ncd", StringComparison.OrdinalIgnoreCase));
                btnDownload.Enabled = hasNcd;
                if (checkedListBoxUploadFiles.CheckedItems.Count == 0)
                {
                    _selectedProgramName = null;
                    txtBoxRegisterName.Text = string.Empty;
                    UpdateProgramNameLabel();
                }
            }));
        }

        // Preview and enable/disable Upload based on selection change
        private void checkedListBoxUploadFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Enable only if at least one item is checked
            btnUpload.Enabled = checkedListBoxUploadFiles.CheckedItems.Count > 0;
            // Enable Download only if .NCD checked
            bool hasNcd = checkedListBoxUploadFiles.CheckedItems.Cast<object>()
                .Select(it => it?.ToString())
                .Any(p => !string.IsNullOrWhiteSpace(p) && Path.GetExtension(p!).Equals(".ncd", StringComparison.OrdinalIgnoreCase));
            btnDownload.Enabled = hasNcd;

            // Update program label based on current selection
            var selected = checkedListBoxUploadFiles.SelectedItem?.ToString();
            if (!string.IsNullOrWhiteSpace(selected))
            {
                if (_ncdProgramMap.TryGetValue(selected!, out var prog) && !string.IsNullOrWhiteSpace(prog))
                {
                    _selectedProgramName = prog;
                    txtBoxRegisterName.Text = prog; // reflect in textbox
                }
                else
                {
                    var baseName = Path.GetFileNameWithoutExtension(selected);
                    var derived = string.IsNullOrWhiteSpace(baseName) ? string.Empty : baseName.Trim();
                    _selectedProgramName = derived;
                    txtBoxRegisterName.Text = derived;
                }
            }
            else
            {
                _selectedProgramName = null;
                txtBoxRegisterName.Text = string.Empty;
            }
            UpdateProgramNameLabel();

            // Show preview of currently selected items (not necessarily checked)
            txtUploadLogs.Text = string.Empty;
            foreach (var item in checkedListBoxUploadFiles.SelectedItems)
            {
                var filePath = item?.ToString();
                if (string.IsNullOrWhiteSpace(filePath)) continue;
                try
                {
                    if (File.Exists(filePath))
                    {
                        var content = File.ReadAllText(filePath);
                        txtUploadLogs.AppendText(content + Environment.NewLine);
                    }
                }
                catch (Exception ex)
                {
                    txtUploadLogs.AppendText($"Error reading file: {ex.Message}{Environment.NewLine}");
                }
            }
        }

        private void txtType_TextChanged(object sender, EventArgs e)
        {

        }

        // NEW: keep _selectedProgramName in sync with user edits to textbox
        private void txtBoxRegisterName_TextChanged(object? sender, EventArgs e)
        {
            // Do not change _selectedProgramName; user edits only affect upload/download, label stays original
            // No call to UpdateProgramNameLabel so label remains based on file-derived value
        }

        // ==== Minimal helpers (scoped to this form) for RHS ensure-program flow ====]
        private static bool SendCore(SerialPort sp, string core, bool appendNewLine)
        {
            try
            {
                var frame = PanasonicFrameBuilder.Build(core);
                if (appendNewLine) sp.WriteLine(frame); else sp.Write(frame);
                return true;
            }
            catch { return false; }
        }

        private static string? ReceiveCorePayload(SerialPort sp, int timeoutMs)
        {
            var sb = new StringBuilder();
            var sw = Stopwatch.StartNew();
            var buf = new byte[1024];
            while (sw.ElapsedMilliseconds < timeoutMs)
            {
                try
                {
                    int read = sp.Read(buf, 0, buf.Length);
                    if (read > 0)
                    {
                        var chunk = Encoding.ASCII.GetString(buf, 0, read);
                        sb.Append(chunk);
                        var s = sb.ToString();
                        int etx = s.LastIndexOf('\x03');
                        if (etx >= 0)
                        {
                            int stx = s.LastIndexOf('\x02', etx);
                            string inner = (stx >= 0 && etx > stx) ? s.Substring(stx + 1, etx - stx - 1) : s.Trim();
                            return TryExtractCore(inner);
                        }
                        if (s.IndexOf('\n') >= 0)
                        {
                            var line = s.Trim();
                            int stx = line.IndexOf('\x02');
                            int etx2 = line.LastIndexOf('\x03');
                            string inner = (stx >= 0 && etx2 > stx) ? line.Substring(stx + 1, etx2 - stx - 1) : line;
                            return TryExtractCore(inner);
                        }
                    }
                }
                catch (TimeoutException) { }
                Thread.Sleep(10);
            }
            return null;
        }

        private static string? TryExtractCore(string inner)
        {
            if (string.IsNullOrWhiteSpace(inner)) return null;
            inner = inner.Trim();
            if (inner.Length >= 4 && IsHex2(inner.AsSpan(0, 2)))
            {
                int declared = Convert.ToInt32(inner.Substring(0, 2), 16);
                if (inner.Length >= 2 + declared + 2)
                {
                    return inner.Substring(2, declared);
                }
            }
            return inner; // unframed payload
        }

        private static bool SendCoreAndAwaitA0(SerialPort sp, string core, int readTimeoutMs, int resendDelayMs, bool appendNewLine)
        {
            while (true)
            {
                if (!SendCore(sp, core, appendNewLine)) return false;
                var payload = ReceiveCorePayload(sp, readTimeoutMs);
                if (payload == null) return false;
                var code = ExtractLeadingCode(payload);
                if (code.Equals("A0", StringComparison.OrdinalIgnoreCase)) return true;
                if (code.Equals("A1", StringComparison.OrdinalIgnoreCase))
                {
                    Thread.Sleep(resendDelayMs);
                    continue;
                }
                return false;
            }
        }

        private static string ExtractLeadingCode(string payload)
        {
            var p = (payload ?? string.Empty).Trim();
            return p.Length >= 2 ? p.Substring(0, 2).ToUpperInvariant() : p.ToUpperInvariant();
        }

        private static bool IsHex2(ReadOnlySpan<char> s)
        {
            if (s.Length != 2) return false;
            for (int i = 0; i < 2; i++)
            {
                char c = s[i];
                bool hex = (c >= '0' && c <= '9') || (c >= 'A' && c <= 'F') || (c >= 'a' && c <= 'f');
                if (!hex) return false;
            }
            return true;
        }

        private void comboBoxSource_SelectedIndexChanged(object? sender, EventArgs e)
        {
            var choice = comboBoxSource.SelectedItem?.ToString() ?? "Download";
            if (string.Equals(choice, "Backup", StringComparison.OrdinalIgnoreCase))
            {
                // List from backup location (trigger refresh)
                txtBackUpLocation_TextChanged(this, EventArgs.Empty);
            }
            else if (string.Equals(choice, "File", StringComparison.OrdinalIgnoreCase))
            {
                // Let user pick a file manually
                using var ofd = new OpenFileDialog
                {
                    Title = "Select NCR file",
                    Filter = "NCR files (*.ncd;*.pad;*.pod)|*.ncd;*.pad;*.pod|All files (*.*)|*.*",
                    Multiselect = false
                };
                if (ofd.ShowDialog(this) == DialogResult.OK)
                {
                    checkedListBoxUploadFiles.Items.Clear();
                    checkedListBoxUploadFiles.Items.Add(ofd.FileName, true);
                    // derive program name from filename
                    var baseName = Path.GetFileNameWithoutExtension(ofd.FileName);
                    var derived = string.IsNullOrWhiteSpace(baseName) ? string.Empty : baseName.Trim();
                    _selectedProgramName = derived;
                    txtBoxRegisterName.Text = derived;
                    UpdateProgramNameLabel();
                    btnUpload.Enabled = true;
                    btnDownload.Enabled = Path.GetExtension(ofd.FileName).Equals(".ncd", StringComparison.OrdinalIgnoreCase);
                }
            }
            else
            {
                // Default: Download
                txtDownloadLocation_TextChanged(this, EventArgs.Empty);
            }
        }
    }
}
