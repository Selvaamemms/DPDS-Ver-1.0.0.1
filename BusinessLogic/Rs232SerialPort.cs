using System;
using System.IO.Ports;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EfCoreWinFormsApp.Communication
{
    /// <summary>
    /// Provides RS232 serial communication functionality for machine models like RHS/RHS2/RHS2B/RHSG.
    /// </summary>
    public class Rs232SerialPort : IDisposable
    {
        private SerialPort _serialPort;
        private readonly object _lock = new object();

        public bool IsOpen => _serialPort?.IsOpen ?? false;

        public Rs232SerialPort(
            string portName,
            int baudRate = 4800,
            Parity parity = Parity.Even,
            int dataBits = 7,
            StopBits stopBits = StopBits.One,
            int readTimeout = 2000,
            int writeTimeout = 2000)
        {
            _serialPort = new SerialPort(portName, baudRate, parity, dataBits, stopBits)
            {
                Encoding = Encoding.ASCII,
                ReadTimeout = readTimeout,
                WriteTimeout = writeTimeout
            };
        }

        public void Open()
        {
            if (_serialPort == null)
                throw new ObjectDisposedException(nameof(Rs232SerialPort));
            if (!_serialPort.IsOpen)
                _serialPort.Open();
        }

        public void Close()
        {
            if (_serialPort != null && _serialPort.IsOpen)
                _serialPort.Close();
        }

        public void Dispose()
        {
            if (_serialPort != null)
            {
                if (_serialPort.IsOpen)
                    _serialPort.Close();
                _serialPort.Dispose();
                _serialPort = null;
            }
        }

        /// <summary>
        /// Send a command to the machine and optionally wait for a response.
        /// </summary>
        public string SendCommand(string command, int responseTimeoutMs = 2000)
        {
            if (_serialPort == null)
                throw new ObjectDisposedException(nameof(Rs232SerialPort));
            if (!_serialPort.IsOpen)
                throw new InvalidOperationException("Serial port is not open.");

            lock (_lock)
            {
                _serialPort.DiscardInBuffer();
                _serialPort.DiscardOutBuffer();
                _serialPort.WriteLine(command);

                var response = new StringBuilder();
                var start = DateTime.Now;
                try
                {
                    while ((DateTime.Now - start).TotalMilliseconds < responseTimeoutMs)
                    {
                        string line = _serialPort.ReadLine();
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            response.AppendLine(line);
                            break; // Remove this break if you expect multi-line responses
                        }
                    }
                }
                catch (TimeoutException)
                {
                    // No response within timeout
                }
                return response.ToString().Trim();
            }
        }

        /// <summary>
        /// Asynchronously send a command and get the response.
        /// </summary>
        public async Task<string> SendCommandAsync(string command, int responseTimeoutMs = 2000, CancellationToken cancellationToken = default)
        {
            return await Task.Run(() => SendCommand(command, responseTimeoutMs), cancellationToken);
        }

        /// <summary>
        /// Send raw bytes to the machine.
        /// </summary>
        public void SendBytes(byte[] data)
        {
            if (_serialPort == null)
                throw new ObjectDisposedException(nameof(Rs232SerialPort));
            if (!_serialPort.IsOpen)
                throw new InvalidOperationException("Serial port is not open.");

            lock (_lock)
            {
                _serialPort.DiscardOutBuffer();
                _serialPort.Write(data, 0, data.Length);
            }
        }

        /// <summary>
        /// Read raw bytes from the machine.
        /// </summary>
        public byte[] ReadBytes(int count)
        {
            if (_serialPort == null)
                throw new ObjectDisposedException(nameof(Rs232SerialPort));
            if (!_serialPort.IsOpen)
                throw new InvalidOperationException("Serial port is not open.");

            var buffer = new byte[count];
            int bytesRead = 0;
            lock (_lock)
            {
                while (bytesRead < count)
                {
                    int read = _serialPort.Read(buffer, bytesRead, count - bytesRead);
                    if (read == 0)
                        break;
                    bytesRead += read;
                }
            }
            if (bytesRead < count)
            {
                Array.Resize(ref buffer, bytesRead);
            }
            return buffer;
        }
    }
}