using EfCoreWinFormsApp.BusinessLogic.Logging;
using EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library.Interfaces;
using EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library.MessageBuilders;
using EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library.Models;
using EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library.Protocol;
using System;
using System.IO.Ports;
using System.Threading;


namespace EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library
{
    public class PanasonicRS232Communicator : IDisposable
    {
        private readonly IRS232Device _device;
        private readonly IMessageBuilder _messageBuilder;

        // New: events to observe raw frames (including STX/ETX)
        public event Action<string>? FrameSent;
        public event Action<string>? FrameReceived;

        public PanasonicRS232Communicator(
            string portName,
            int baudRate,
            Parity parity,
            int dataBits,
            StopBits stopBits,
            string model)
        {
            // Select the correct device and message builder based on model
            switch (model)
            {
                case "NM-RA00A":
                case "NM-8205":
                    _device = new NMRA00A(portName, baudRate, parity, dataBits, stopBits);
                    _messageBuilder = new NMRA00AMessageBuilder();
                    break;
                case "NM-2057A":
                    _device = new NMRA00A(portName, baudRate, parity, dataBits, stopBits);
                    _messageBuilder = new NMRA00AMessageBuilder();
                    break;
                case "NM-RA10A":
                    _device = new NMRA00A(portName, baudRate, parity, dataBits, stopBits);
                    _messageBuilder = new NMRA00AMessageBuilder();
                    break;
                case "NM-RA20A":
                case "NM-RB00A":
                    _device = new NMRA00A(portName, baudRate, parity, dataBits, stopBits);
                    _messageBuilder = new NMRA00AMessageBuilder();
                    break;
                case "NMEJR3A":
                    _device = new NMEJR3A(portName, baudRate, parity, dataBits, stopBits);
                    _messageBuilder = new NMEJR3AMessageBuilder();
                    break;
                case "NM-EJR4A":
                    _device = new NMEJR3A(portName, baudRate, parity, dataBits, stopBits);
                    _messageBuilder = new NMEJR3AMessageBuilder();
                    break;
                default:
                    throw new NotSupportedException($"Model {model} is not supported.");
            }
        }

        public void Open()
        {
            _device.OpenConnection();
        }

        public void Close()
        {
            _device.CloseConnection();
        }

        public string SendPanaCommand(string commandType, params object[] parameters)
        {
            // Build the core command using the message builder (e.g., "C0Pxxxx", "D0...", "A0")
            string coreCommand = _messageBuilder.BuildCommand(commandType, parameters);

            // RS131 frame with STX + LL + core + LRC + ETX
            string framedCommand = PanasonicFrameBuilder.Build(coreCommand, ChecksumMode.RS131);
            AppLogger.Log(LogLevel.Info, $"Sending command: {EscapeVisible(framedCommand)}");

            // Raise event for observers (e.g., console logging)
            FrameSent?.Invoke(framedCommand);

            // Send the framed command
            _device.SendCommand(framedCommand);
            return string.Empty; // Response (if any) is expected via an explicit Receive call
        }

        public string ReceivePanaResponse()
        {
            // RS232DeviceBase enqueues inner data between STX/ETX (LL+CORE+CC) or raw line
            string inner = _device.ReceiveResponse();

            int retry =0;
            while (inner is null && retry <10)
            {
                Thread.Sleep(100); // Wait a bit before retrying
                inner = _device.ReceiveResponse();
                retry++;
            }
            if (inner is null)
            {
                AppLogger.Log(LogLevel.Error, $"No response received after retries.");
                throw new InvalidOperationException($"No response received");
            }

            // Raise event for observers with synthesized framed response for visibility
            var synthesizedRaw = string.Concat(RS232ProtocolConfig.STX, inner, RS232ProtocolConfig.ETX);
            FrameReceived?.Invoke(synthesizedRaw);

            // Parse inner according to Panasonic framing (LL + CORE + CC)
            string core;
            if (PanasonicFrameBuilder.TryExtractCore(inner, ChecksumMode.RS131, out var payload))
            {
                core = payload;
            }
            else
            {
                // If extraction fails (e.g., device sent unframed), try to trim STX/ETX and pass-through
                core = TrimFraming(inner);
            }

            AppLogger.Log(LogLevel.Info, $"Received raw response: {EscapeVisible(synthesizedRaw)} Parsed: {EscapeVisible(core)}");
            return _messageBuilder.ParseResponse(core);
        }

        private static string TrimFraming(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            int start =0;
            int end = input.Length -1;
            if (input[0] == RS232ProtocolConfig.STX) start++;
            if (end >= start && input[end] == RS232ProtocolConfig.ETX) end--;
            return input.Substring(start, end - start +1);
        }

        private static string EscapeVisible(string data)
        {
            return data
                .Replace("\x02", "<STX>")
                .Replace("\x03", "<ETX>");
        }

        //===================================================================
        public string SendPanaCommandsAndData(string[] commandTypes, object[][] parametersList)
        {
            var overall_response = string.Empty;
            if (commandTypes.Length != parametersList.Length)
                throw new ArgumentException("Command types and parameters list must have the same length.");

            string response = string.Empty;
            for (int i =0; i < commandTypes.Length; i++)
            {
                overall_response += response = SendPanaCommand(commandTypes[i], parametersList[i]);
                if (!string.IsNullOrEmpty(response) && response.Contains("NAK"))
                {
                    int retryCount =0;
                    while (response.Contains("NAK") && retryCount <2)
                    {
                        System.Threading.Thread.Sleep(1000); // Wait for1 second before retrying
                        overall_response += response = SendPanaCommand(commandTypes[i], parametersList[i]);
                        retryCount++;
                    }
                    if (response.Contains("NAK"))
                    {
                        throw new Exception($"Command '{commandTypes[i]}' failed after retries with NAK response. Data in row: '{i}'");
                    }
                }
            }
            return overall_response;
        }
        //===================================================================

        public void Dispose()
        {
            Close();
        }
    }
}
