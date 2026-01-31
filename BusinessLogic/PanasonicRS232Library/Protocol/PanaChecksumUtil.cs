using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library.Protocol
{
    public static class PanaChecksumUtil
    {
        public static string CalculateChecksum(string message)
        {
            int sum = 0;
            foreach (char c in message)
                sum += c;
            // Return as 2 ASCII hex digits (uppercase)
            return (sum % 256).ToString("X2");
        }
    }
}
