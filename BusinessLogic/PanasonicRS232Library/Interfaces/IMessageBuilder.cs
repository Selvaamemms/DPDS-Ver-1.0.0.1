using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library.Interfaces
{
    public interface IMessageBuilder
    {
        string ConstructCommand(string commandType, string parameter);
        string ConstructQuery(string queryType);
        string ParseResponse(string response);
        string BuildCommand(string commandType, params object[] parameter);
    }
}