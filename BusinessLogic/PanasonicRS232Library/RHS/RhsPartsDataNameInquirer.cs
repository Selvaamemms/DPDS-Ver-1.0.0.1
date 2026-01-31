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
    /// Inquires the current Parts Data name from RHS using the C3D flow.
    ///
    /// Sequence:
    /// 1) Host -> RHS: C3D
    /// 2) RHS  -> Host: D1 Pxxxx...   (parts data name)  OR  A4 E01 (no parts data)
    /// 3) Host -> RHS: A2             (end of transmission)
    /// 4) RHS  -> Host: A2 (optional, consume if present)
    ///
    /// Frames: STX + Len(2 hex) + Core + LRC(2 hex) + ETX
    /// </summary>
    public sealed class RhsPartsDataNameInquirer
    {
        private readonly IRS232Device _device;
        private readonly TimeSpan _receiveTimeout;

        public RhsPartsDataNameInquirer(IRS232Device device, TimeSpan? receiveTimeout = null)
        {
            _device = device ?? throw new ArgumentNullException(nameof(device));
            _receiveTimeout = receiveTimeout ?? TimeSpan.FromSeconds(3);
        }

        /// <summary>
        /// Performs a C3D inquiry. Returns the parts data name, or null when RHS replies with A4 E01.
        /// Throws on I/O failures or unexpected frames.
        /// </summary>
        public string? InquirePartsDataName()
        {
            // 1) Send C3D
            SendFramed("C3D");

            // 2) Expect D1 Pxxxx... or A4 E01
            var first = ReceiveFramedOrNull(_receiveTimeout);
            if (first is null)
            {
                AppLogger.Log(LogLevel.Error, "RHS C3D: No response.");
                throw new TimeoutException("No response from RHS for C3D.");
            }

            var payload = first;

            if (payload.StartsWith("A4", StringComparison.OrdinalIgnoreCase))
            {
                var code = ExtractCode(payload);
                AppLogger.Log(LogLevel.Info, $"RHS C3D: No parts data. Code={code}");
                SendFramed("A2"); // finalize
                _ = ReceiveFramedOrNull(TimeSpan.FromMilliseconds(500)); // optional trailing A2
                return null;
            }

            if (payload.StartsWith("D1", StringComparison.OrdinalIgnoreCase))
            {
                var partsDataName = ParsePartsDataName(payload);
                AppLogger.Log(LogLevel.Info, $"RHS C3D: PartsData='{partsDataName}'");

                SendFramed("A2"); // finalize
                _ = ReceiveFramedOrNull(TimeSpan.FromMilliseconds(500)); // optional trailing A2

                return partsDataName;
            }

            AppLogger.Log(LogLevel.Error, $"RHS C3D: Unexpected response '{payload}'.");
            throw new InvalidOperationException($"Unexpected RHS response to C3D: '{payload}'.");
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
                    var line = _device.ReceiveResponse();
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    AppLogger.Log(LogLevel.Info, $"RX: {EscapeVisible(line)}");
                    line = line.TrimEnd('\r', '\n');

                    var stxIndex = line.IndexOf(RS232ProtocolConfig.STX);
                    var etxIndex = line.LastIndexOf(RS232ProtocolConfig.ETX);

                    if (stxIndex >= 0 && etxIndex > stxIndex)
                    {
                        var inner = line.Substring(stxIndex + 1, etxIndex - stxIndex - 1);
                        if (PanasonicFrameBuilder.TryExtractCore(inner, out var payload))
                            return NormalizeSpaces(payload);
                        return NormalizeSpaces(payload);
                    }

                    return NormalizeSpaces(line); // tolerate unframed payloads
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
            var p = payload.Replace(" ", string.Empty, StringComparison.Ordinal);
            return p.Length > 2 ? p.Substring(2) : null;
        }

        private static string ParsePartsDataName(string payload)
        {
            // Accept "D1PABC", "D1 PABC", or "D1 P ABC"
            var tokens = payload.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (tokens.Length == 1 && tokens[0].StartsWith("D1", StringComparison.OrdinalIgnoreCase))
            {
                var rest = tokens[0].Substring(2);
                if (rest.StartsWith("P", StringComparison.OrdinalIgnoreCase))
                    return rest.Substring(1);
            }

            var pToken = tokens.FirstOrDefault(t => t.StartsWith("P", StringComparison.OrdinalIgnoreCase));
            if (pToken != null && pToken.Length > 1)
                return pToken.Substring(1);

            var pIndex = Array.IndexOf(tokens, "P");
            if (pIndex >= 0 && pIndex + 1 < tokens.Length)
                return tokens[pIndex + 1];

            throw new FormatException($"Unable to parse parts data name from payload '{payload}'.");
        }
    }
}