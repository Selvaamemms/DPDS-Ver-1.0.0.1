using EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library.Interfaces;
using EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library.Protocol;
using System;
using System.Collections.Concurrent;
using System.IO.Ports;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library.Models
{
    // Robust RS232 base with async read-loop, STX/ETX or newline framing, and backpressure-safe queue.
    public abstract class RS232DeviceBase : IRS232Device, IDisposable
    {
        protected readonly SerialPort _serialPort;

        private readonly ConcurrentQueue<string> _frames = new();
        private readonly AutoResetEvent _frameEvent = new(false);
        private CancellationTokenSource? _cts;
        private Task? _readerTask;

        // Default timeouts; ReceiveResponse will wait up to this duration.
        private readonly int _readTimeoutMs = 3000;

        protected RS232DeviceBase(string portName, int baudRate = 4800, Parity parity = Parity.Even, int dataBits = 7, StopBits stopBits = StopBits.Two)
        {
            _serialPort = new SerialPort(portName, baudRate, parity, dataBits, stopBits)
            {
                Handshake = Handshake.None,
                DtrEnable = true,      // assert DTR/RTS: many RHS/RS232 devices require them
                RtsEnable = true,
                ReadBufferSize = 8192,
                WriteBufferSize = 2048,
                Encoding = Encoding.ASCII,
                NewLine = "\n",
                ReadTimeout = 500,
                WriteTimeout = 2000
            };
        }

        public virtual void OpenConnection()
        {
            if (!_serialPort.IsOpen)
            {
                _serialPort.Open();
                _serialPort.DiscardInBuffer();
                _serialPort.DiscardOutBuffer();

                _cts = new CancellationTokenSource();
                _readerTask = Task.Run(() => ReadLoopAsync(_cts.Token));
            }
        }

        public virtual void CloseConnection()
        {
            try
            {
                _cts?.Cancel();
                _readerTask?.Wait(2000);
            }
            catch { /* ignore */ }
            finally
            {
                if (_serialPort.IsOpen)
                    _serialPort.Close();

                _cts?.Dispose();
                _cts = null;
                _readerTask = null;

                // Clear pending data
                while (_frames.TryDequeue(out _)) { }
            }
        }

        public virtual void SendCommand(string command)
        {
            if (!_serialPort.IsOpen)
                throw new InvalidOperationException("Serial port is not open.");

            // Write raw (do not implicitly append newline to framed messages)
            _serialPort.Write(command);
            _serialPort.BaseStream.Flush();
        }

        // Waits for a framed message (STX/ETX payload or line ended by CR/LF)
        public virtual string ReceiveResponse()
        {
            if (!_serialPort.IsOpen)
                throw new InvalidOperationException("Serial port is not open.");

            if (_frames.TryDequeue(out var msg))
                return msg;

            if (_frameEvent.WaitOne(_readTimeoutMs))
            {
                if (_frames.TryDequeue(out msg))
                    return msg;
            }

            throw new TimeoutException("Timed out waiting for serial response.");
        }

        private async Task ReadLoopAsync(CancellationToken token)
        {
            var buffer = new byte[4096];
            var sb = new StringBuilder();
            bool inFrame = false;

            var stx = RS232ProtocolConfig.STX;
            var etx = RS232ProtocolConfig.ETX;

            while (!token.IsCancellationRequested)
            {
                try
                {
                    int read = await _serialPort.BaseStream.ReadAsync(buffer, 0, buffer.Length, token).ConfigureAwait(false);
                    if (read <= 0) continue;

                    for (int i = 0; i < read; i++)
                    {
                        char ch = (char)buffer[i];

                        if (ch == stx)
                        {
                            inFrame = true;
                            sb.Clear();
                            continue;
                        }

                        if (ch == etx && inFrame)
                        {
                            Enqueue(sb.ToString());
                            sb.Clear();
                            inFrame = false;
                            continue;
                        }

                        if (inFrame)
                        {
                            sb.Append(ch);
                        }
                        else
                        {
                            // Fallback to newline framing when STX/ETX is not used
                            if (ch == '\r')
                                continue;
                            if (ch == '\n')
                            {
                                if (sb.Length > 0)
                                {
                                    Enqueue(sb.ToString());
                                    sb.Clear();
                                }
                            }
                            else
                            {
                                sb.Append(ch);
                            }
                        }
                    }
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (TimeoutException)
                {
                    // ignore; loop continues
                }
                catch
                {
                    // transient read error; small back-off
                    await Task.Delay(50, token).ConfigureAwait(false);
                }
            }
        }

        private void Enqueue(string msg)
        {
            _frames.Enqueue(msg);
            _frameEvent.Set();
        }

        public void Dispose()
        {
            CloseConnection();
            _serialPort.Dispose();
            _frameEvent.Dispose();
        }
    }
}