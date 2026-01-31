using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library.Protocol
{
    public static class PanaResponseParser
    {
        public static bool IsAck(string response)
        {
            // Typically, ACK is A0 or similar, check protocol for exact value
            return response.Contains("A0");
        }

        public static bool IsNak(string response)
        {
            // NAK or error, e.g., A1
            return response.Contains("A1");
        }

        // Add more parsing as needed for your protocol
    }
}
