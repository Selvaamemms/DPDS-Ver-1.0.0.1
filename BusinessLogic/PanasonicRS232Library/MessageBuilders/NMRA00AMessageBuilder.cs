using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library.Interfaces;

namespace EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library.MessageBuilders
{
    public class NMRA00AMessageBuilder : IMessageBuilder
    {
        public string ConstructCommand(string commandType, string parameter)
        {
            return $"{commandType}:{parameter}";
        }

        public string ConstructQuery(string queryType)
        {
            return $"?{queryType}";
        }

        public string ParseResponse(string response)
        {
            var parts = response.Split(':');
            if (parts.Length == 2)
                return $"Status: {parts[0]}, Data: {parts[1]}";
            return response; // pass-through for simple codes like A0, A2, D0...
        }

        // BuildCommand implementation to match usage in PanasonicRS232Communicator
        public string BuildCommand(string commandType, params object[] parameters)
        {
            string paramString = parameters != null && parameters.Length > 0
                ? string.Join(",", parameters)
                : string.Empty;

            if (string.IsNullOrEmpty(paramString))
                return commandType; // e.g., A0, A2

            return commandType switch
            {
                // Download request: C1 + P + program name (avoid double P if already present)
                "C1" => paramString.StartsWith("P", StringComparison.OrdinalIgnoreCase)
                            ? $"C1{paramString}"
                            : $"C1P{paramString}",
                // Default: concatenate without separators (e.g., D0 + data, C0 + program)
                _ => $"{commandType}{paramString}"
            };
        }
    }
}
