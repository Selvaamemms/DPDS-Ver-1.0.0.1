using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library.Protocol
{
    public static class PanaMessageBuilder
    {
        public static string BuildMessage(string command, string data = "")
        {
            // Command: 2 chars, Data: up to 253 chars
            string body = command + data;
            string length = body.Length.ToString("D2"); // 2 digits
            string message = length + body;
            string checksum = PanaChecksumUtil.CalculateChecksum(message);
            return $"\x02{message}{checksum}\x03";
        }
    }
}
