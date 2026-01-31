using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library.Protocol
{
    public static class PanaCommandBuilder
    {
        public static string BuildControl(string subCommand, string data = "")
            => PanaMessageBuilder.BuildMessage($"C{subCommand}", data);

        public static string BuildData(string subCommand, string data = "")
            => PanaMessageBuilder.BuildMessage($"D{subCommand}", data);

        public static string BuildAcknowledge(string subCommand, string data = "")
            => PanaMessageBuilder.BuildMessage($"A{subCommand}", data);

        public static string BuildRealTime(string subCommand, string data = "")
            => PanaMessageBuilder.BuildMessage($"R{subCommand}", data);
    }
}
