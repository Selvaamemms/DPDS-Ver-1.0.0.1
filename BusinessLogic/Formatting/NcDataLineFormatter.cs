using System;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;

namespace EfCoreWinFormsApp.BusinessLogic.Formatting
{
    public sealed class NcFormatSettings
    {
        public int PadN { get; init; } = 4;
        public int PadM { get; init; } = 3;
        public int PadT { get; init; } = 3;
        public int PadX { get; init; } = 6;
        public int PadY { get; init; } = 6;
        public int PadZ { get; init; } = 5;
        public int PadV { get; init; } = 6;
        public int PadW { get; init; } = 6;
        public string AppendSuffix { get; init; } = "+00000D";
        public int SpacePad { get; init; } = 15;

        public static NcFormatSettings FromConfiguration(IConfiguration? section)
        {
            if (section == null) return new NcFormatSettings();
            var pads = section.GetSection("Pad");
            return new NcFormatSettings
            {
                PadN = pads?.GetValue<int?>("N") ?? 4,
                PadM = pads?.GetValue<int?>("M") ?? 3,
                PadT = pads?.GetValue<int?>("T") ?? 3,
                PadX = pads?.GetValue<int?>("X") ?? 6,
                PadY = pads?.GetValue<int?>("Y") ?? 6,
                PadZ = pads?.GetValue<int?>("Z") ?? 5,
                PadV = pads?.GetValue<int?>("V") ?? 6,
                PadW = pads?.GetValue<int?>("W") ?? 6,
                AppendSuffix = section.GetValue<string>("AppendSuffix") ?? "+00000D",
                SpacePad = section.GetValue<int?>("SpacePad") ?? 15
            };
        }
    }

    public static class NcDataLineFormatter
    {
        private static readonly Regex RxTrailingSuffix = new(@"\s*\+0+D$", RegexOptions.Compiled);

        public static string Condense(string line)
        {
            if (string.IsNullOrWhiteSpace(line)) return string.Empty;
            var s = line.Trim();
            if (s == "*") return s;

            // Remove known suffix and trailing spaces
            var idx = s.IndexOf("+00000D", StringComparison.Ordinal);
            if (idx >= 0)
                s = s.Substring(0, idx);
            s = RxTrailingSuffix.Replace(s, string.Empty).TrimEnd();

            // Remove all spaces
            s = Regex.Replace(s, @"\s+", string.Empty);

            // N block number -> 3 digits
            s = Regex.Replace(s, @"N(\d+)", m =>
            {
                var n = int.TryParse(m.Groups[1].Value, out var v) ? v : 0;
                return $"N{n:000}"; // 3 digits
            });

            // G/M/T -> remove leading zeros
            s = Regex.Replace(s, @"G(\d+)", m => $"G{TrimLeadingZerosToInt(m.Groups[1].Value)}");
            s = Regex.Replace(s, @"M(\d+)", m => $"M{TrimLeadingZerosToInt(m.Groups[1].Value)}");
            s = Regex.Replace(s, @"T(\d+)", m => $"T{TrimLeadingZerosToInt(m.Groups[1].Value)}");

            // Axes -> drop '+' and leading zeros; keep '-' if negative; use 0 if empty
            foreach (var axis in new[] { 'X', 'Y', 'Z', 'V', 'W' })
            {
                s = Regex.Replace(s, $@"{axis}([+\-]?)(\d+)", m =>
                {
                    var sign = m.Groups[1].Value == "-" ? "-" : string.Empty;
                    var num = m.Groups[2].Value.TrimStart('0');
                    if (num.Length == 0) num = "0";
                    return $"{axis}{sign}{num}";
                });
            }

            return s;
        }

        public static string Expand(string compactLine, NcFormatSettings settings)
        {
            if (string.IsNullOrWhiteSpace(compactLine)) return string.Empty;
            var s = compactLine.Trim();
            if (s == "*") return s;

            int GetInt(string pattern)
            {
                var m = System.Text.RegularExpressions.Regex.Match(s, pattern);
                return m.Success && int.TryParse(m.Groups[1].Value, out var v) ? v : 0;
            }

            int n = GetInt(@"N(\d+)");
            int g = GetInt(@"G(\d+)");
            int mVal = GetInt(@"M(\d+)");
            int t = GetInt(@"T(\d+)");

            int ReadAxis(char axis)
            {
                var m = System.Text.RegularExpressions.Regex.Match(s, $@"{axis}([+\-]?)(\d+)");
                if (!m.Success) return 0;
                var sign = m.Groups[1].Value == "-" ? -1 : 1;
                var num = int.TryParse(m.Groups[2].Value, out var v) ? v : 0;
                return sign * num;
            }

            int x = ReadAxis('X');
            int y = ReadAxis('Y');
            int z = ReadAxis('Z');
            int v = ReadAxis('V');
            int w = ReadAxis('W');

            static string Axis(int value, int pad)
            {
                var sign = value >= 0 ? "+" : "-";
                var mag = Math.Abs(value).ToString(new string('0', pad));
                return sign + mag;
            }

            var core = $"N{n.ToString(new string('0', settings.PadN))}/0G{g}M{mVal.ToString(new string('0', settings.PadM))}T{t.ToString(new string('0', settings.PadT))}" +
                       $"X{Axis(x, settings.PadX)}Y{Axis(y, settings.PadY)}Z{Axis(z, settings.PadZ)}V{Axis(v, settings.PadV)}W{Axis(w, settings.PadW)}";

            var spaces = new string(' ', settings.SpacePad);
            return core + spaces + settings.AppendSuffix;
        }

        private static int TrimLeadingZerosToInt(string s)
        {
            if (string.IsNullOrEmpty(s)) return 0;
            if (int.TryParse(s, out var v)) return v;
            // Fallback: manually trim
            s = s.TrimStart('0');
            return s.Length == 0 ? 0 : int.Parse(s);
        }
    }
}
