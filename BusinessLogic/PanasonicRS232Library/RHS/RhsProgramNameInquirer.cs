using System;
using System.Linq;
using System.Text;
using System.Threading;
using EfCoreWinFormsApp.BusinessLogic.Logging;
using EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library.Interfaces;
using EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library.Protocol;

namespace EfCoreWinFormsApp.BusinessLogic.RHS
{
    /// <summary>
    /// Implements the RHS sequence to inquire the current NC program name (C3P).
    ///
    /// Sequence (per manual):
    /// 1) Host -> RHS:  C3P
    /// 2) RHS  -> Host:  D1 Pxxxx...    (program name) OR A4 E01 (no program)
    /// 3) Host -> RHS:  A2              (end of transmission)
    /// 4) RHS  -> Host:  A2              (end of transmission) [may be returned depending on model]
    ///
    /// Frames: STX + Len(2 hex) + Core + LRC(2 hex) + ETX
    /// </summary>
    public sealed class RhsProgramNameInquirer
    {
        private readonly IRS232Device _device;
        private readonly TimeSpan _receiveTimeout;

        public RhsProgramNameInquirer(IRS232Device device, TimeSpan? receiveTimeout = null)
        {
            _device = device ?? throw new ArgumentNullException(nameof(device));
            _receiveTimeout = receiveTimeout ?? TimeSpan.FromSeconds(3);
        }

        /// <summary>
        /// Performs a C3P inquiry. Returns the program name if available; otherwise null when RHS replies with A4 E01.
        /// Throws on I/O failures or unexpected frames.
        /// </summary>
        public string? InquireProgramName()
        {
            // 1) Send C3P
            SendFramed("C3P");

            // 2) Wait for either D1 (data) or A4 (no data / error)
            var first = ReceiveFramedOrNull(_receiveTimeout);
            if (first is null)
            {
                AppLogger.Log(LogLevel.Error, "RHS C3P: No response.");
                throw new TimeoutException("No response from RHS for C3P.");
            }

            var payload = first;

            if (payload.StartsWith("A4", StringComparison.OrdinalIgnoreCase))
            {
                // Example: "A4E01" or "A4 E01"
                var code = ExtractCode(payload);
                AppLogger.Log(LogLevel.Info, $"RHS C3P: No program available. Code={code}");
                // 3) Always send A2 to finalize the link
                SendFramed("A2");
                // 4) Best-effort read terminal A2 (ignore content/timeout)
                _ = ReceiveFramedOrNull(TimeSpan.FromMilliseconds(500));
                return null;
            }

            if (payload.StartsWith("D1", StringComparison.OrdinalIgnoreCase))
            {
                // Expect "D1Pxxxx..." or "D1 Pxxxx..."
                var programName = ParseProgramName(payload);
                AppLogger.Log(LogLevel.Info, $"RHS C3P: Program='{programName}'");

                // 3) Send A2 (end)
                SendFramed("A2");

                // 4) Optional RHS A2 (end) — consume if present
                _ = ReceiveFramedOrNull(TimeSpan.FromMilliseconds(500));

                return programName;
            }

            AppLogger.Log(LogLevel.Error, $"RHS C3P: Unexpected response '{payload}'.");
            throw new InvalidOperationException($"Unexpected RHS response to C3P: '{payload}'.");
        }

        private void SendFramed(string core)
        {
            var msg = PanasonicFrameBuilder.Build(core);
            AppLogger.Log(LogLevel.Info, $"TX: {EscapeVisible(msg)}");
            _device.SendCommand(msg);
        }

        private string? ReceiveFramedOrNull(TimeSpan timeout)
        {
            var deadline = DateTime.UtcNow + timeout;
            while (DateTime.UtcNow < deadline)
            {
                try
                {
                    var line = _device.ReceiveResponse(); // expects framed line with STX/ETX
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    AppLogger.Log(LogLevel.Info, $"RX: {EscapeVisible(line)}");

                    // Strip newline(s)
                    line = line.TrimEnd('\r', '\n');

                    // Extract between STX/ETX if present
                    var stxIndex = line.IndexOf(RS232ProtocolConfig.STX);
                    var etxIndex = line.LastIndexOf(RS232ProtocolConfig.ETX);

                    if (stxIndex >= 0 && etxIndex > stxIndex)
                    {
                        var inner = line.Substring(stxIndex + 1, etxIndex - stxIndex - 1);
                        if (PanasonicFrameBuilder.TryExtractCore(inner, out var payload))
                            return NormalizeSpaces(payload);
                        // If checksum/length invalid, still return raw body for visibility
                        return NormalizeSpaces(payload);
                    }

                    // If not framed, treat whole line as payload
                    return NormalizeSpaces(line);
                }
                catch (TimeoutException)
                {
                    // keep looping until deadline
                }
                catch (Exception ex)
                {
                    AppLogger.Log(LogLevel.Error, $"RX error: {ex.Message}");
                    throw;
                }

                Thread.Sleep(50);
            }
            return null;
        }

        private static string NormalizeSpaces(string s)
        {
            // Collapse multiple spaces and remove surrounding spaces for robust parsing.
            var parts = s.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            return string.Join(" ", parts);
        }

        private static string EscapeVisible(string s)
        {
            var sb = new StringBuilder(s.Length * 4);
            foreach (var ch in s)
            {
                if (ch == RS232ProtocolConfig.STX) sb.Append("<STX>");
                else if (ch == RS232ProtocolConfig.ETX) sb.Append("<ETX>");
                else if (ch == '\r') sb.Append("\\r");
                else if (ch == '\n') sb.Append("\\n");
                else sb.Append(ch);
            }
            return sb.ToString();
        }

        private static string? ExtractCode(string payload)
        {
            // Accept "A4E01" or "A4 E01"
            var p = payload.Replace(" ", string.Empty, StringComparison.Ordinal);
            return p.Length > 2 ? p.Substring(2) : null;
        }

        private static string ParseProgramName(string payload)
        {
            // Accept formats like:
            //  - "D1P12345"
            //  - "D1 P12345"
            //  - "D1 P 12345"
            // Extract first token that starts with 'P' and return the remainder as the program name.
            var tokens = payload.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            // If compact like "D1Pabc", split manually.
            if (tokens.Length == 1 && tokens[0].StartsWith("D1", StringComparison.OrdinalIgnoreCase))
            {
                var rest = tokens[0].Substring(2); // remove D1
                if (rest.StartsWith("P", StringComparison.OrdinalIgnoreCase))
                    return rest.Substring(1);
            }

            var pToken = tokens.FirstOrDefault(t => t.StartsWith("P", StringComparison.OrdinalIgnoreCase));
            if (pToken != null && pToken.Length > 1)
                return pToken.Substring(1);

            // If P and name are separated: ["D1","P","ABC"]
            var pIndex = Array.IndexOf(tokens, "P");
            if (pIndex >= 0 && pIndex + 1 < tokens.Length)
                return tokens[pIndex + 1];

            throw new FormatException($"Unable to parse program name from payload '{payload}'.");
        }
    }
}