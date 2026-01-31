using System.IO.Ports;

namespace EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library.Models
{
    public class NMRA00A : RS232DeviceBase
    {
        public NMRA00A(string portName, int baudRate = 4800, Parity parity = Parity.Even, int dataBits = 7, StopBits stopBits = StopBits.Two)
            : base(portName, baudRate, parity, dataBits, stopBits) { }
    }
}