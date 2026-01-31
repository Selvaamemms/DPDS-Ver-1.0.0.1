using System;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library;
using EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library.Protocol;
using EfCoreWinFormsApp.BusinessLogic.Formatting; // ADD
using EfCoreWinFormsApp.DB; // ADD
using Microsoft.EntityFrameworkCore; // ADD

namespace EfCoreWinFormsApp.Machine
{
    public partial class RhsRg131Manager : Form
    {
        private readonly ApplicationDbContext? _db; // NEW

        public RhsRg131Manager()
        {
            InitializeComponent();
        }

        public RhsRg131Manager(ApplicationDbContext db)
        {
            InitializeComponent();
            _db = db;
        }

        private void RhsRg131Manager_Load(object sender, EventArgs e)
        {
            cbComPort.Items.Clear();
            cbComPort.Items.AddRange(SerialPort.GetPortNames().OrderBy(p => p).ToArray());
            if (cbComPort.Items.Count > 0) cbComPort.SelectedIndex = 0;

            cbBaud.Items.AddRange(new object[] {1200,2400,4800,9600,19200,38400,57600,115200}); cbBaud.SelectedItem = 4800;
            cbParity.Items.AddRange(new object[] {"None","Odd","Even","Mark","Space"}); cbParity.SelectedItem = "Even";
            cbDataBits.Items.AddRange(new object[] {5,6,7,8}); cbDataBits.SelectedItem = 7;
            cbStopBits.Items.AddRange(new object[] {"One","OnePointFive","Two"}); cbStopBits.SelectedItem = "Two";

            PopulateLines();
            TryApplyDbSerialDefaults();
            UpdateActionButtonsEnabled();
        }

        // === NEW: helpers/handlers added ===
        private (string port, int baud, Parity parity, int dataBits, StopBits stopBits) ReadSerial()
        {
            string port = cbComPort.SelectedItem?.ToString() ?? "COM2";
            int baud = (cbBaud.SelectedItem is int b) ? b : 4800;
            var parity = Enum.TryParse<Parity>(cbParity.SelectedItem?.ToString(), true, out var p) ? p : Parity.Even;
            int dataBits = (cbDataBits.SelectedItem is int db) ? db : 7;
            var stopBits = Enum.TryParse<StopBits>(cbStopBits.SelectedItem?.ToString(), true, out var sb) ? sb : StopBits.Two;
            return (port, baud, parity, dataBits, stopBits);
        }

        private void btnBrowseNcd_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog { Filter = "NCD files (*.ncd)|*.ncd|All files (*.*)|*.*" };
            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                txtNcdPath.Text = ofd.FileName;
            }
        }

        private void InquireProgramCore(string mode)
        {
            var (port, baud, parity, dataBits, stopBits) = ReadSerial();
            try
            {
                using var sp = new SerialPort(port, baud, parity, dataBits, stopBits) { NewLine = "\n", ReadTimeout = 500, WriteTimeout = 2000, Encoding = Encoding.ASCII };
                sp.Open();
                var frame = PanasonicFrameBuilder.Build("C3P");
                sp.WriteLine(frame);
                var payload = ReceivePayload(sp, 1500);
                if (payload != null && payload.StartsWith("D1", StringComparison.OrdinalIgnoreCase))
                {
                    var name = ExtractProgramName(payload);
                    Log($"{mode} Program: {name}");
                }
                else if (payload != null && payload.StartsWith("A4", StringComparison.OrdinalIgnoreCase))
                {
                    Log($"{mode} Program not available (A4)");
                }
                else Log("Unexpected reply: " + (payload ?? "<timeout>"));
                sp.Close();
            }
            catch (Exception ex) { Log("Inquire failed: " + ex.Message); }
        }
        // === END new additions ===

        private void PopulateLines()
        {
            if (_db == null) return;
            try
            {
                var lines = _db.Lines.OrderBy(l => l.LineName).ToList();
                cbLineName.DisplayMember = "LineName";
                cbLineName.ValueMember = "LineId";
                cbLineName.DataSource = lines;
                cbLineName.SelectedIndex = lines.Count > 0 ? 0 : -1;
            }
            catch { }
        }

        private void PopulateMachinesForLine()
        {
            if (_db == null) return;
            try
            {
                cbMachineName.DataSource = null;
                if (cbLineName.SelectedValue is uint lineId)
                {
                    var machines = _db.Machines.Where(m => m.LineId == lineId).OrderBy(m => m.MachineName).ToList();
                    cbMachineName.DisplayMember = "MachineName";
                    cbMachineName.ValueMember = "MachineId";
                    cbMachineName.DataSource = machines;
                    cbMachineName.SelectedIndex = machines.Count > 0 ? 0 : -1;

                    // Apply serial defaults for the first machine (mirrors Upload behavior)
                    TryApplyDbSerialDefaults();
                }
            }
            catch { }
        }

        private void cbLineName_SelectedIndexChanged(object? sender, EventArgs e)
        {
            PopulateMachinesForLine();
            UpdateActionButtonsEnabled();
        }

        private void cbMachineName_SelectedIndexChanged(object? sender, EventArgs e)
        {
            TryApplyDbSerialDefaults();
            UpdateActionButtonsEnabled();
        }

        private void UpdateActionButtonsEnabled()
        {
            bool ok = cbLineName.SelectedItem != null && cbMachineName.SelectedItem != null;
            btnRg131Download.Enabled = ok;
            btnRg131Upload.Enabled = ok;
            btnInquireProgramRhs.Enabled = ok;
            btnInquireProgramRg131.Enabled = ok;
            btnInquireParts.Enabled = ok;
            btnInsert.Enabled = ok;
            btnDelete.Enabled = ok;
            btnEnsureAndDownload.Enabled = ok;
        }

        private void TryApplyDbSerialDefaults()
        {
            if (_db == null) return;
            try
            {
                EfCoreWinFormsApp.DB.Models.Configuration? cfg = null;
                if (cbMachineName.SelectedItem is EfCoreWinFormsApp.DB.Models.Machine m)
                {
                    cfg = _db.Configurations.Include(c => c.Machine).Where(c => c.MachineId == m.MachineId).OrderBy(c => c.ConfigName).FirstOrDefault();
                }
                cfg ??= _db.Configurations.Include(c => c.Machine).OrderBy(c => c.ConfigName).FirstOrDefault();
                if (cfg == null) return;

                if (!string.IsNullOrWhiteSpace(cfg.Com))
                {
                    var com = cfg.Com.Trim();
                    if (cbComPort.Items.Cast<object>().All(x => !string.Equals(x?.ToString(), com, StringComparison.OrdinalIgnoreCase)))
                        cbComPort.Items.Add(com);
                    cbComPort.SelectedItem = com;
                }
                if (cfg.BaudRate.HasValue)
                {
                    var baud = cfg.BaudRate.Value;
                    if (cbBaud.Items.Cast<object>().All(x => !string.Equals(x?.ToString(), baud.ToString(), StringComparison.OrdinalIgnoreCase)))
                        cbBaud.Items.Add(baud);
                    cbBaud.SelectedItem = baud;
                }
                if (!string.IsNullOrWhiteSpace(cfg.Parity))
                {
                    var par = cfg.Parity.Trim();
                    if (cbParity.Items.Cast<object>().All(x => !string.Equals(x?.ToString(), par, StringComparison.OrdinalIgnoreCase)))
                        cbParity.Items.Add(par);
                    cbParity.SelectedItem = par;
                }
                if (cfg.DataBits.HasValue)
                {
                    var dbits = cfg.DataBits.Value;
                    if (cbDataBits.Items.Cast<object>().All(x => !string.Equals(x?.ToString(), dbits.ToString(), StringComparison.OrdinalIgnoreCase)))
                        cbDataBits.Items.Add(dbits);
                    cbDataBits.SelectedItem = dbits;
                }
                if (!string.IsNullOrWhiteSpace(cfg.StopBits))
                {
                    var sbits = cfg.StopBits.Trim();
                    if (cbStopBits.Items.Cast<object>().All(x => !string.Equals(x?.ToString(), sbits, StringComparison.OrdinalIgnoreCase)))
                        cbStopBits.Items.Add(sbits);
                    cbStopBits.SelectedItem = sbits;
                }

                if (cfg.Machine != null && string.IsNullOrWhiteSpace(txtProgram.Text))
                {
                    txtProgram.Text = "PTEST";
                }
            }
            catch { }
        }

        // Guard to enforce selection before actions
        private bool EnsureSelections()
        {
            if (cbLineName.SelectedItem == null || cbMachineName.SelectedItem == null)
            {
                Log("Please select Line Name and Machine Name first.");
                return false;
            }
            return true;
        }

        // ==== action handlers (add EnsureSelections at start) ====
        private void btnRg131Download_Click(object sender, EventArgs e)
        {
            if (!EnsureSelections()) return;
            var (port, baud, parity, dataBits, stopBits) = ReadSerial();
            var program = NormalizeProgram(txtProgram.Text);
            var path = txtNcdPath.Text.Trim();
            if (string.IsNullOrWhiteSpace(program) || !File.Exists(path)) { Log("Program or file missing."); return; }

            try
            {
                var raw = PanaFileDataSender.PrepareCommandsFromFile(path);
                var lines = raw.Select(l => string.IsNullOrWhiteSpace(l) ? l : NcDataLineFormatter.Condense(l.Trim())).ToList();
                if (lines.Count == 0 || lines[^1].Trim() != "*") lines.Add("*");

                using var comm = new PanasonicRS232Communicator(port, baud, parity, dataBits, stopBits, "NM-RA00A");
                comm.Open();
                var tx = new NcDataTransmitter(comm, program, lines, Log);
                tx.Transmit();
                comm.Close();
            }
            catch (Exception ex) { Log("Download failed: " + ex.Message); }
        }

        private void btnRg131Upload_Click(object sender, EventArgs e)
        {
            if (!EnsureSelections()) return;
            var (port, baud, parity, dataBits, stopBits) = ReadSerial();
            var program = NormalizeProgram(txtProgram.Text);
            try
            {
                using var comm = new PanasonicRS232Communicator(port, baud, parity, dataBits, stopBits, "NM-RA00A");
                comm.Open();
                var tx = new NcDataTransmitter(comm, program, new System.Collections.Generic.List<string>{"*"}, Log);
                var compact = tx.DownloadTransmit();
                var saveTo = Path.Combine(AppContext.BaseDirectory, $"RG131_{DateTime.Now:yyyyMMdd_HHmmss}.NCD");
                PanaFileDataSender.PrepareCommandsToFile(saveTo, compact);
                Log("Saved: " + saveTo);
                comm.Close();
            }
            catch (Exception ex) { Log("Upload failed: " + ex.Message); }
        }

        private void btnInquireProgramRg131_Click(object sender, EventArgs e)
        {
            if (!EnsureSelections()) return;
            InquireProgramCore("RG131");
        }
        private void btnInquireProgramRhs_Click(object sender, EventArgs e)
        {
            if (!EnsureSelections()) return;
            InquireProgramCore("RHS");
        }

        private void btnInquireParts_Click(object sender, EventArgs e)
        {
            if (!EnsureSelections()) return;
            var (port, baud, parity, dataBits, stopBits) = ReadSerial();
            try
            {
                using var sp = new SerialPort(port, baud, parity, dataBits, stopBits) { NewLine = "\n", ReadTimeout = 500, WriteTimeout = 2000, Encoding = Encoding.ASCII };
                sp.Open();
                sp.WriteLine(PanasonicFrameBuilder.Build("C3D"));
                var payload = ReceivePayload(sp, 1500);
                if (payload != null && payload.StartsWith("D1", StringComparison.OrdinalIgnoreCase))
                {
                    var parts = ExtractPTokens(payload);
                    foreach (var p in parts) Log("Part: " + p);
                }
                else if (payload != null && payload.StartsWith("A4", StringComparison.OrdinalIgnoreCase)) Log("Parts not available (A4)");
                else Log("Unexpected reply: " + (payload ?? "<timeout>"));
                sp.Close();
            }
            catch (Exception ex) { Log("Inquire parts failed: " + ex.Message); }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (!EnsureSelections()) return;
            var (port, baud, parity, dataBits, stopBits) = ReadSerial();
            var items = txtInsertItems.Lines.Select(l => l.Trim()).Where(l => l.Length > 0).Take(10).ToArray();
            if (items.Length == 0) { Log("No items to insert."); return; }

            using var sp = new SerialPort(port, baud, parity, dataBits, stopBits) { NewLine = "\n", ReadTimeout = 500, WriteTimeout = 2000, Encoding = Encoding.ASCII };
            try
            {
                sp.Open();
                if (!SendAndAwaitA0(sp, "C4IN")) { Log("Handshake C4IN failed"); return; }
                for (int i = 0; i < items.Length; i++)
                {
                    var core = $"D1N00{i}{items[i]}";
                    while (true)
                    {
                        sp.WriteLine(PanasonicFrameBuilder.Build(core));
                        var p = ReceivePayload(sp, 1500);
                        if (p == null) { Log("Timeout on D1"); return; }
                        var code = Leading(p);
                        if (code == "D1")
                        {
                            var rest = p.Length > 2 ? p.Substring(2) : string.Empty;
                            var norm = rest.Replace(" ", string.Empty);
                            if (string.Equals(norm, $"N00{i}{items[i]}", StringComparison.OrdinalIgnoreCase)) { Log($"ACK N00{i}"); break; }
                            Log("Unexpected D1: " + p); return;
                        }
                        if (code == "A1") { Thread.Sleep(500); continue; }
                        Log("Unexpected: " + code); return;
                    }
                }
                sp.WriteLine(PanasonicFrameBuilder.Build("A2"));
                _ = ReceivePayload(sp, 1000);
            }
            catch (Exception ex) { Log("Insert failed: " + ex.Message); }
            finally { try { sp.Close(); } catch { } }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!EnsureSelections()) return;
            var (port, baud, parity, dataBits, stopBits) = ReadSerial();
            var specs = txtDeleteSpecs.Lines.Select(l => l.Trim()).Where(l => l.Length > 0).ToArray();
            if (specs.Length == 0) { Log("No delete specs."); return; }
            var rx = new Regex("^N\\d{3}(-N\\d{3})?$", RegexOptions.IgnoreCase);

            using var sp = new SerialPort(port, baud, parity, dataBits, stopBits) { NewLine = "\n", ReadTimeout = 500, WriteTimeout = 2000, Encoding = Encoding.ASCII };
            try
            {
                sp.Open();
                if (!SendAndAwaitA0(sp, "C4DL")) { Log("Handshake C4DL failed"); return; }
                foreach (var spec in specs)
                {
                    var norm = spec.Replace(" ", string.Empty);
                    if (!rx.IsMatch(norm)) { Log("Skip invalid: " + spec); continue; }
                    var core = "D1" + norm;
                    while (true)
                    {
                        sp.WriteLine(PanasonicFrameBuilder.Build(core));
                        var p = ReceivePayload(sp, 1500);
                        if (p == null) { Log("Timeout on delete"); return; }
                        var code = Leading(p);
                        if (code == "D1") { var rest = p.Length > 2 ? p.Substring(2) : string.Empty; Log("Next line: " + rest); break; }
                        if (code == "A1") { Thread.Sleep(500); continue; }
                        if (code == "A2" || code == "A3") { Log("Termination by device"); goto END; }
                        Log("Unexpected: " + code); return;
                    }
                }
            END:
                sp.WriteLine(PanasonicFrameBuilder.Build("A2"));
                _ = ReceivePayload(sp, 1000);
            }
            catch (Exception ex) { Log("Delete failed: " + ex.Message); }
            finally { try { sp.Close(); } catch { } }
        }

        private void btnEnsureAndDownload_Click(object sender, EventArgs e)
        {
            if (!EnsureSelections()) return;
            var (port, baud, parity, dataBits, stopBits) = ReadSerial();
            var program = NormalizeProgram(txtProgram.Text);
            var path = txtNcdPath.Text.Trim();
            if (string.IsNullOrWhiteSpace(program) || !File.Exists(path)) { Log("Program or file missing."); return; }

            try
            {
                using (var sp = new SerialPort(port, baud, parity, dataBits, stopBits) { NewLine = "\n", ReadTimeout = 200, WriteTimeout = 2000, Encoding = Encoding.ASCII })
                {
                    sp.Open();
                    sp.WriteLine(PanasonicFrameBuilder.Build("C3P"));
                    var p = ReceivePayload(sp, 1500);
                    bool haveName = p != null && Leading(p) == "D1";
                    if (!haveName)
                    {
                        if (!SendAndAwaitA0(sp, "C4IN")) { Log("C4IN failed"); return; }
                        var coreIns = "D1N000" + program;
                        while (true)
                        {
                            sp.WriteLine(PanasonicFrameBuilder.Build(coreIns));
                            var a = ReceivePayload(sp, 1500);
                            if (a == null) { Log("Timeout on insert"); return; }
                            var c = Leading(a);
                            if (c == "D1")
                            {
                                var rest = a.Length > 2 ? a.Substring(2) : string.Empty;
                                var norm = rest.Replace(" ", string.Empty);
                                if (string.Equals(norm, "N000" + program, StringComparison.OrdinalIgnoreCase)) break;
                                Log("Unexpected D1: " + a); return;
                            }
                            if (c == "A1") { Thread.Sleep(500); continue; }
                            Log("Unexpected: " + c); return;
                        }
                        sp.WriteLine(PanasonicFrameBuilder.Build("A2"));
                        _ = ReceivePayload(sp, 1000);
                    }
                    sp.Close();
                }

                var raw = PanaFileDataSender.PrepareCommandsFromFile(path);
                var lines = raw.Select(l => string.IsNullOrWhiteSpace(l) ? l : NcDataLineFormatter.Condense(l.Trim())).ToList();
                if (lines.Count == 0 || lines[^1].Trim() != "*") lines.Add("*");
                using var comm = new PanasonicRS232Communicator(port, baud, parity, dataBits, stopBits, "NM-RA00A");
                comm.Open();
                var tx = new NcDataTransmitter(comm, program, lines, Log);
                tx.Transmit();
                comm.Close();
            }
            catch (Exception ex) { Log("Ensure+Download failed: " + ex.Message); }
        }

        // ===== util =====
        private static string? ReceivePayload(SerialPort sp, int timeoutMs)
        {
            var sb = new StringBuilder();
            var sw = System.Diagnostics.Stopwatch.StartNew();
            var buffer = new byte[1024];
            while (sw.ElapsedMilliseconds < timeoutMs)
            {
                try
                {
                    int r = sp.Read(buffer, 0, buffer.Length);
                    if (r > 0)
                    {
                        var s = Encoding.ASCII.GetString(buffer, 0, r);
                        sb.Append(s);
                        var all = sb.ToString();
                        int etx = all.LastIndexOf('\x03');
                        if (etx >= 0)
                        {
                            int stx = all.LastIndexOf('\x02', etx);
                            var inner = (stx >= 0 && etx > stx) ? all.Substring(stx + 1, etx - stx - 1) : all.Trim();
                            return ExtractCore(inner);
                        }
                        if (all.IndexOf('\n') >= 0)
                        {
                            var line = all.Trim();
                            int stx = line.IndexOf('\x02');
                            int etx2 = line.LastIndexOf('\x03');
                            var inner = (stx >= 0 && etx2 > stx) ? line.Substring(stx + 1, etx2 - stx - 1) : line;
                            return ExtractCore(inner);
                        }
                    }
                }
                catch (TimeoutException) { }
                Thread.Sleep(10);
            }
            return null;
        }

        private static string ExtractCore(string inner)
        {
            inner = inner.Trim();
            if (inner.Length >= 4 && IsHex2(inner.AsSpan(0, 2)))
            {
                int len = Convert.ToInt32(inner.Substring(0, 2), 16);
                if (inner.Length >= 2 + len + 2) return inner.Substring(2, len);
            }
            return inner;
        }

        private static bool SendAndAwaitA0(SerialPort sp, string core)
        {
            while (true)
            {
                sp.WriteLine(PanasonicFrameBuilder.Build(core));
                var p = ReceivePayload(sp, 1500);
                if (p == null) return false;
                var code = Leading(p);
                if (code == "A0") return true;
                if (code == "A1") { Thread.Sleep(500); continue; }
                return false;
            }
        }

        private static string Leading(string payload)
        {
            var t = (payload ?? string.Empty).Trim();
            return t.Length >= 2 ? t.Substring(0, 2).ToUpperInvariant() : t.ToUpperInvariant();
        }

        private static string NormalizeProgram(string p)
        {
            if (string.IsNullOrWhiteSpace(p)) return "PTEST";
            p = p.Trim();
            return p.StartsWith("P", StringComparison.OrdinalIgnoreCase) ? p.ToUpperInvariant() : ("P" + p).ToUpperInvariant();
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

        private void Log(string msg)
        {
            if (txtLog.InvokeRequired) { txtLog.Invoke(new Action(() => txtLog.AppendText(msg + Environment.NewLine))); }
            else txtLog.AppendText(msg + Environment.NewLine);
        }

        private static string ExtractProgramName(string payload)
        {
            if (string.IsNullOrWhiteSpace(payload)) return string.Empty;
            var tokens = payload.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length == 1 && tokens[0].StartsWith("D1", StringComparison.OrdinalIgnoreCase))
            {
                var rest = tokens[0].Substring(2);
                if (rest.StartsWith("P", StringComparison.OrdinalIgnoreCase) && rest.Length > 1)
                    return rest.Substring(1);
            }
            var firstP = tokens.FirstOrDefault(t => t.StartsWith("P", StringComparison.OrdinalIgnoreCase) && t.Length > 1);
            if (!string.IsNullOrEmpty(firstP)) return firstP.Substring(1);
            var pIndex = Array.IndexOf(tokens, "P");
            if (pIndex >= 0 && pIndex + 1 < tokens.Length) return tokens[pIndex + 1];
            return string.Empty;
        }

        private static System.Collections.Generic.List<string> ExtractPTokens(string payload)
        {
            var result = new System.Collections.Generic.List<string>();
            if (string.IsNullOrWhiteSpace(payload)) return result;
            var tokens = payload.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var t in tokens)
            {
                if (t.StartsWith("D1", StringComparison.OrdinalIgnoreCase))
                {
                    var rest = t.Substring(2);
                    if (rest.StartsWith("P", StringComparison.OrdinalIgnoreCase) && rest.Length > 1)
                    {
                        var candidate = rest.Substring(1);
                        if (!string.IsNullOrWhiteSpace(candidate)) result.Add(candidate);
                    }
                    continue;
                }
                if (t.StartsWith("P", StringComparison.OrdinalIgnoreCase) && t.Length > 1)
                {
                    var candidate = t.Substring(1);
                    if (!string.IsNullOrWhiteSpace(candidate)) result.Add(candidate);
                }
            }
            return result;
        }
    }
}
