using System;
using System.Globalization;
using System.Text;

namespace EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library.Protocol
{
    /// <summary>
    /// Checksum modes for Panasonic frames.
    /// </summary>
    public enum ChecksumMode
    {
        RS131,
        RHS
    }

    /// <summary>
    /// Builds and parses Panasonic frames of the form:
    /// STX + LL + PAYLOAD + CC + ETX
    /// where LL is the ASCII hexadecimal number of PAYLOAD length (2 chars),
    /// and CC is a2-digit ASCII hex checksum.
    ///
    /// RS131 and RHS can use different checksum formulas; this class supports both via ChecksumMode.
    /// </summary>
    public static class PanasonicFrameBuilder
    {
        // Backwards-compatible overloads default to RS131
        public static string Build(string corePayload) => Build(corePayload, ChecksumMode.RS131);

        public static string Build(string corePayload, ChecksumMode mode)
        {
            if (corePayload == null) throw new ArgumentNullException(nameof(corePayload));
            var ll = corePayload.Length; // number of characters in payload
            var llStr = ll.ToString("X2", CultureInfo.InvariantCulture); //2 hex uppercase

            // Compute checksum according to mode
            var csStr = ComputeChecksumAsciiHex(llStr, corePayload, mode);

            var inner = new StringBuilder(2 + corePayload.Length +2)
                .Append(llStr)
                .Append(corePayload)
                .Append(csStr)
                .ToString();

            return string.Concat(RS232ProtocolConfig.STX, inner, RS232ProtocolConfig.ETX);
        }

        /// <summary>
        /// Given the substring between STX and ETX (inclusive not provided), try to parse and validate.
        /// Returns true and sets corePayload if the inner follows LL + PAYLOAD + CC and checksum validates for the given mode.
        /// </summary>
        public static bool TryExtractCore(string inner, out string corePayload) => TryExtractCore(inner, ChecksumMode.RS131, out corePayload);

        public static bool TryExtractCore(string inner, ChecksumMode mode, out string corePayload)
        {
            corePayload = inner;
            if (string.IsNullOrEmpty(inner) || inner.Length <4)
            {
                return false;
            }

            // LL (2), PAYLOAD (n), CC(2)
            var llStr = inner.Substring(0,2);
            if (!IsHex2(llStr)) return false;
            if (inner.Length <4) return false;
            var csStr = inner.Substring(inner.Length -2,2);
            if (!IsHex2(csStr)) return false;

            var body = inner.Substring(2, inner.Length -4);
            int declaredLen = int.Parse(llStr, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            if (declaredLen != body.Length)
            {
                // length mismatch; still return body but indicate false
                corePayload = body;
                return false;
            }

            var expect = ComputeChecksumAsciiHex(llStr, body, mode);
            corePayload = body;
            return string.Equals(expect, csStr, StringComparison.OrdinalIgnoreCase);
        }

        private static string ComputeChecksumAsciiHex(string llStr, string body, ChecksumMode mode)
        {
            // For now both modes use LRC over ASCII bytes of LL + BODY (two's complement of sum).
            // If RHS diverges later, implement the new logic in rhs branch.
            int sum =0;

            switch (mode)
            {
                case ChecksumMode.RS131:
                    // LRC over ASCII(LL + BODY)
                    foreach (var ch in llStr) sum += (byte)ch;
                    foreach (var ch in body) sum += (byte)ch;
                    break;
                case ChecksumMode.RHS:
                    // Currently same as RS131. Replace with RHS-specific computation if required.
                    foreach (var ch in llStr) sum += (byte)ch;
                    foreach (var ch in body) sum += (byte)ch;
                    break;
                default:
                    foreach (var ch in llStr) sum += (byte)ch;
                    foreach (var ch in body) sum += (byte)ch;
                    break;
            }

            int lrc = (-sum) &0xFF; // two's complement low byte
            return lrc.ToString("X2", CultureInfo.InvariantCulture);
        }

        private static bool IsHex2(string s)
        {
            if (s == null || s.Length !=2) return false;
            for (int i =0; i <2; i++)
            {
                char c = s[i];
                bool hex = (c >= '0' && c <= '9') || (c >= 'A' && c <= 'F') || (c >= 'a' && c <= 'f');
                if (!hex) return false;
            }
            return true;
        }
    }
}
