using System;

namespace EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library.Protocol
{
    /// <summary>
    /// Global configurable RS232 protocol framing characters (STX/ETX).
    /// Defaults: STX = 0x02, ETX = 0x03.
    /// Call Configure at application start (e.g., after reading from config / resources) to override.
    /// </summary>
    public static class RS232ProtocolConfig
    {
        public static char STX { get; private set; } = '\x02';
        public static char ETX { get; private set; } = '\x03';

        /// <summary>
        /// Configure the STX / ETX characters. Pass null to keep existing value.
        /// </summary>
        public static void Configure(char? stx = null, char? etx = null)
        {
            if (stx.HasValue) STX = stx.Value;
            if (etx.HasValue) ETX = etx.Value;
        }

        /// <summary>
        /// Helper to configure via string representations (first char used if not empty). Useful when read from .resx or UI.
        /// Accepts escape sequences like "0x02" or decimal numbers.
        /// </summary>
        public static void ConfigureFromStrings(string? stxValue, string? etxValue)
        {
            if (!string.IsNullOrWhiteSpace(stxValue))
            {
                if (TryParseChar(stxValue, out var c)) STX = c;
            }
            if (!string.IsNullOrWhiteSpace(etxValue))
            {
                if (TryParseChar(etxValue, out var c)) ETX = c;
            }
        }

        private static bool TryParseChar(string input, out char c)
        {
            input = input.Trim();
            if (input.Length == 1)
            {
                c = input[0];
                return true;
            }
            if (input.StartsWith("0x", StringComparison.OrdinalIgnoreCase) &&
                int.TryParse(input.Substring(2), System.Globalization.NumberStyles.HexNumber, null, out var hexVal) && hexVal >= 0 && hexVal <= 255)
            {
                c = (char)hexVal; return true;
            }
            if (int.TryParse(input, out var decVal) && decVal >= 0 && decVal <= 255)
            {
                c = (char)decVal; return true;
            }
            c = '\0';
            return false;
        }
    }
}
