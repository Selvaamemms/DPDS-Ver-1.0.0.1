using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library.Interfaces;

namespace EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library.MessageBuilders
{
    public class NMEJR3AMessageBuilder : IMessageBuilder
    {
        public string ConstructCommand(string commandType, string parameter)
        {
            return $"{commandType}{parameter}";
        }

        public string ConstructQuery(string queryType)
        {
            return $"{queryType}?";
        }

        public string ParseResponse(string response)
        {
            return response; // pass-through for now
        }

        // BuildCommand implementation to match usage in PanasonicRS232Communicator
        public string BuildCommand(string commandType, params object[] parameters)
        {
            string paramString = parameters != null && parameters.Length > 0
                ? string.Join(",", parameters)
                : string.Empty;

            if (string.IsNullOrEmpty(paramString))
                return commandType;

            return commandType switch
            {
                "C1" => paramString.StartsWith("P", StringComparison.OrdinalIgnoreCase)
                            ? $"C1{paramString}"
                            : $"C1P{paramString}",
                _    => $"{commandType}{paramString}"
            };
        }
    }
}
