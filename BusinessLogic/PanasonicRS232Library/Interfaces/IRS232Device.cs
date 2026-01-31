using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library.Interfaces
{
    public interface IRS232Device
    {
        void OpenConnection();
        void CloseConnection();
        void SendCommand(string command);
        string ReceiveResponse();
    }
}

