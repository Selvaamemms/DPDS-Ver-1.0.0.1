using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq.Expressions;
using System.Threading;
using EfCoreWinFormsApp.BusinessLogic.Logging;

namespace EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library
{
    /// <summary>
    /// Implements NC program data transmission sequence for Panasonic RS232.
    /// </summary>
    public class NcDataTransmitter
    {
        private readonly PanasonicRS232Communicator _communicator;
        private readonly string _programName;
        private readonly IList<string> _ncDataLines;
        private readonly Action<string>? _progressReporter;

        /// <summary>
        /// Initializes a new instance of the NcDataTransmitter class.
        /// </summary>
        /// <param name="communicator">An open PanasonicRS232Communicator instance.</param>
        /// <param name="programName">The NC program name to send (C0 command). Can be with or without leading 'P'.</param>
        /// <param name="ncDataLines">The NC data lines to send (D0 commands, last line should be "*").</param>
        public NcDataTransmitter(PanasonicRS232Communicator communicator, string programName, IList<string> ncDataLines, Action<string>? progressReporter)
        {
            _communicator = communicator ?? throw new ArgumentNullException(nameof(communicator));
            _programName = programName ?? throw new ArgumentNullException(nameof(programName));
            _ncDataLines = ncDataLines ?? throw new ArgumentNullException(nameof(ncDataLines));
            _progressReporter = progressReporter;
        }

        /// <summary>
        /// Executes the NC data transmission sequence (Host -> Machine).
        /// </summary>
        public void Transmit()
        {
            try
            {
                // Ensure program name has leading 'P' as per protocol
                var prog = _programName.StartsWith("P", StringComparison.OrdinalIgnoreCase) ? _programName : $"P{_programName}";

                //1. Host -> C0 Program name -> RHS
                _progressReporter?.Invoke($"[SEND] C0 {prog}");
                _communicator.SendPanaCommand("C0", prog);

                //2. Wait for A0 from RHS (ready for next data)
                var responseReceived = _communicator.ReceivePanaResponse();
                _progressReporter?.Invoke($"[RECV] {responseReceived}");

                if (!VerifyResponse(responseReceived, "A0"))
                {
                    AppLogger.Log(LogLevel.Error, $"Expected response 'A0' after sending C0, but received '{responseReceived}'.");
                    _progressReporter?.Invoke($"[ERROR] Expected response 'A0' after sending C0, but received '{responseReceived}'.");
                    throw new InvalidOperationException($"Expected response 'A0', but received '{responseReceived}'.");
                }

                //3. Send all NC data lines except last (EOP)
                for (int i =0; i < _ncDataLines.Count -1; i++)
                {
                    _progressReporter?.Invoke($"[SEND] D0 {_ncDataLines[i]}");
                    _communicator.SendPanaCommand("D0", _ncDataLines[i]);
                    responseReceived = _communicator.ReceivePanaResponse();
                    _progressReporter?.Invoke($"[RECV] {responseReceived}");
                    if (!VerifyResponse(responseReceived, "A0"))
                    {
                        AppLogger.Log(LogLevel.Error, $"Expected response 'A0' after sending D0, but received '{responseReceived}'.");
                        _progressReporter?.Invoke($"[ERROR] Expected response 'A0' after sending D0, but received '{responseReceived}'.");
                        throw new InvalidOperationException($"Expected response 'A0', but received '{responseReceived}'.");
                    }
                }

                //8. Host -> D0 * (EOP) -> RHS
                _progressReporter?.Invoke($"[SEND] D0 {_ncDataLines[^1]} (EOP)");
                _communicator.SendPanaCommand("D0", _ncDataLines[^1]);

                //9. Wait for A0 from RHS
                responseReceived = _communicator.ReceivePanaResponse();
                _progressReporter?.Invoke($"[RECV] {responseReceived}");
                if (!VerifyResponse(responseReceived, "A0"))
                {
                    AppLogger.Log(LogLevel.Info, $"EOP received successfully for program '{prog}'.");
                    _progressReporter?.Invoke($"EOP received successfully for program '{prog}'.");
                    throw new InvalidOperationException($"Expected response 'A0' after EOP, but received '{responseReceived}'.");
                }

                //10. Host -> A2 (End of transmission) -> RHS
                _progressReporter?.Invoke("[SEND] A2 (End of transmission)");
                _communicator.SendPanaCommand("A2", string.Empty);

                AppLogger.Log(LogLevel.Info, $"NC data transmission completed for program '{prog}'.");
                _progressReporter?.Invoke($"NC data transmission completed for program '{prog}'.");
            }
            catch (Exception ex)
            {
                _progressReporter?.Invoke($"[ERROR] NC data transmission failed for program '{_programName}': {ex.Message}");
                AppLogger.Log(LogLevel.Error, $"NC data transmission failed for program '{_programName}': {ex.Message}");
                throw;
            }
        }

        private bool VerifyResponse(string responseReceived, string expectedResponse)
        {
            if (responseReceived != expectedResponse)
            {
                throw new InvalidOperationException($"Expected response '{expectedResponse}', but received '{responseReceived}'.");
            }
            return true;
        }

        /// <summary>
        /// Executes the NC data download sequence (Machine -> Host).
        /// If an unexpected response occurs AFTER at least one A0 (ready) has been sent, a partial result is returned
        /// with a '*' appended as the last line instead of throwing, per requirement.
        /// </summary>
        public string[] DownloadTransmit()
        {
            var receivedLines = new List<string>();
            int a0SentCount = 0; // number of times we have sent A0 (ready for next data)
            try
            {
                var prog = _programName.StartsWith("P", StringComparison.OrdinalIgnoreCase) ? _programName : $"P{_programName}";

                _progressReporter?.Invoke($"[SEND] C1 {prog}");
                _communicator.SendPanaCommand("C1", prog);

                var responseReceived = _communicator.ReceivePanaResponse();
                _progressReporter?.Invoke($"[RECV] {responseReceived}");

                if (responseReceived == "A3")
                {
                    AppLogger.Log(LogLevel.Error, $"RHS did not agree to transmit program '{prog}'.");
                    _progressReporter?.Invoke($"[ERROR] RHS did not agree to transmit program '{prog}'.");
                    throw new InvalidOperationException($"RHS did not agree to transmit program '{prog}'.");
                }

                // Loop over data blocks
                while (responseReceived.StartsWith("D0"))
                {
                    var data = responseReceived.Length > 3 ? responseReceived.Substring(3) : string.Empty;
                    receivedLines.Add(data);

                    // Host signals ready for next block
                    _progressReporter?.Invoke("[SEND] A0 (ready for next data)");
                    _communicator.SendPanaCommand("A0", string.Empty);
                    a0SentCount++;

                    responseReceived = _communicator.ReceivePanaResponse();
                    _progressReporter?.Invoke($"[RECV] {responseReceived}");

                    // EOP detection
                    if (responseReceived == "D0 *" || responseReceived == "D0*")
                    {
                        receivedLines.Add("*");
                        _progressReporter?.Invoke("[SEND] A0 (EOP received)");
                        _communicator.SendPanaCommand("A0", string.Empty);
                        a0SentCount++; // count this send as well

                        responseReceived = _communicator.ReceivePanaResponse();
                        _progressReporter?.Invoke($"[RECV] {responseReceived}");
                        if (responseReceived != "A2")
                        {
                            // Unexpected end response after EOP; requirement: append * and return partial
                            AppLogger.Log(LogLevel.Error, $"Expected 'A2' after EOP, but received '{responseReceived}'. Returning partial with '*'.");                            _progressReporter?.Invoke($"[WARN] Expected 'A2' after EOP, received '{responseReceived}'. Partial data kept.");
                            EnsureEop(receivedLines);
                            return receivedLines.ToArray();
                        }

                        AppLogger.Log(LogLevel.Info, $"NC data download completed for program '{prog}'.");
                        _progressReporter?.Invoke($"NC data download completed for program '{prog}'.");
                        EnsureEop(receivedLines);
                        return receivedLines.ToArray();
                    }

                    // If next is another D0 loop continues; else break to error handling
                    if (!responseReceived.StartsWith("D0"))
                        break;
                }

                // If we exit loop without proper EOP / A2
                if (a0SentCount > 0)
                {
                    // Partial data scenario after having sent A0 at least once; append '*' and return
                    AppLogger.Log(LogLevel.Error, "Unexpected response after A0 during download; returning partial data with '*'.");                    _progressReporter?.Invoke("[WARN] Unexpected response; partial data returned.");
                    EnsureEop(receivedLines);
                    return receivedLines.ToArray();
                }

                // No data blocks processed – treat as error
                AppLogger.Log(LogLevel.Error, $"Unexpected response during initial download phase: '{(receivedLines.Count == 0 ? "<none>" : string.Join(",", receivedLines))}'.");                _progressReporter?.Invoke("[ERROR] Unexpected response during download transmit.");
                throw new InvalidOperationException("Unexpected response during download transmit.");
            }
            catch (Exception ex)
            {
                if (a0SentCount > 0)
                {
                    // Requirement: on error after A0 was sent, append '*' and return partial
                    _progressReporter?.Invoke($"[WARN] Download error after A0: {ex.Message}. Returning partial with '*'.");                    AppLogger.Log(LogLevel.Warning, $"Download error after A0: {ex.Message}. Returning partial with '*'.");                    EnsureEop(receivedLines);
                    return receivedLines.ToArray();
                }
                _progressReporter?.Invoke($"[ERROR] NC data download failed for program '{_programName}': {ex.Message}");
                AppLogger.Log(LogLevel.Error, $"NC data download failed for program '{_programName}': {ex.Message}");
                throw; // rethrow when no partial data to salvage
            }
        }

        private static void EnsureEop(List<string> lines)
        {
            if (lines.Count == 0 || lines[^1] != "*")
                lines.Add("*");
        }

        /// <summary>
        /// Executes the NC data upload sequence (Host -> Machine).
        /// </summary>
        public void OffsetTransmit()
        {
            // Offset program data upload sequence to RHS from Host
            // 1. Host -> C2 Program name -> RHS
            _progressReporter?.Invoke($"[SEND] C0{_programName}");
            _communicator.SendPanaCommand("C0", _programName);
            // 2. Wait for either A3 (not agree) or D0 (first data block) from RHS
            var responseReceived = _communicator.ReceivePanaResponse();
            _progressReporter?.Invoke($"[RECV] {responseReceived}");
            //if (responseReceived == "A3")
            //{
            //    AppLogger.Log(LogLevel.Error, $"RHS did not agree to transmit program '{_programName}'.");
            //    _progressReporter?.Invoke($"[ERROR] RHS did not agree to transmit program '{_programName}'.");
            //    throw new InvalidOperationException($"RHS did not agree to transmit program '{_programName}'.");
            //}

            if (!VerifyResponse(responseReceived, "A0"))
            {
                AppLogger.Log(LogLevel.Error, $"Expected response 'A0' after sending C0, but received '{responseReceived}'.");
                _progressReporter?.Invoke($"[ERROR] Expected response 'A0' after sending C0, but received '{responseReceived}'.");
                throw new InvalidOperationException($"Expected response 'A0', but received '{responseReceived}'.");
            }

            // 3. Send all offset data lines except last (EOP)
            for (int i = 0; i < _ncDataLines.Count - 1; i++)
            {
                // 3. Host -> D0 1 block of data -> RHS
                _progressReporter?.Invoke($"[SEND] D0{_ncDataLines[i]}");
                _communicator.SendPanaCommand("D0", _ncDataLines[i]);
                // 4. Wait for A0 from RHS
                //WaitForResponse("A0");
                responseReceived = _communicator.ReceivePanaResponse();
                _progressReporter?.Invoke($"[RECV] {responseReceived}");
                if (!VerifyResponse(responseReceived, "A0"))
                {
                    AppLogger.Log(LogLevel.Error, $"Expected response 'A0' after sending D0, but received '{responseReceived}'.");
                    _progressReporter?.Invoke($"[ERROR] Expected response 'A0' after sending D0, but received '{responseReceived}'.");
                    throw new InvalidOperationException($"Expected response 'A0', but received '{responseReceived}'.");
                }
            }

            // 8. Host -> D0 * (EOP) -> RHS
            _progressReporter?.Invoke($"[SEND] D0{_ncDataLines[^1]} (EOP)");
            _communicator.SendPanaCommand("D0", _ncDataLines[^1]);

            // 9. Wait for A0 from RHS
            responseReceived = _communicator.ReceivePanaResponse();
            _progressReporter?.Invoke($"[RECV] {responseReceived}");
            if (!VerifyResponse(responseReceived, "A0"))
            {
                AppLogger.Log(LogLevel.Info, $"EOP received successfully for program '{_programName}'.");
                _progressReporter?.Invoke($"EOP received successfully for program '{_programName}'.");
                throw new InvalidOperationException($"Expected response 'A0' after EOP, but received '{responseReceived}'.");
            }

            // 10. Host -> A2 (End of transmission) -> RHS
            _progressReporter?.Invoke("[SEND] A2 (End of transmission)");
            _communicator.SendPanaCommand("A2", string.Empty);

            AppLogger.Log(LogLevel.Info, $"Offset data transmission completed for program '{_programName}'.");
            _progressReporter?.Invoke($"Offset data transmission completed for program '{_programName}'.");
        }

        /// <summary>
        /// Executes the offset NC data download sequence (Machine -> Host).
        /// </summary>
        public string[] DownloadOffsetTransmit()
        {
            try
            {
                // Offset program data read from sequence from RHS to Host
                // 1. Host -> C3 Program name -> RHS
                _progressReporter?.Invoke($"[SEND] C1{_programName}");
                _communicator.SendPanaCommand("C1", _programName);
                // 2. Wait for either A3 (not agree) or D0 (first data block) from RHS
                var responseReceived = _communicator.ReceivePanaResponse();
                _progressReporter?.Invoke($"[RECV] {responseReceived}");
                if (responseReceived == "A3")
                {
                    AppLogger.Log(LogLevel.Error, $"RHS did not agree to transmit program '{_programName}'.");
                    _progressReporter?.Invoke($"[ERROR] RHS did not agree to transmit program '{_programName}'.");
                    throw new InvalidOperationException($"RHS did not agree to transmit program '{_programName}'.");
                }
                var receivedLines = new List<string>();
                // 2b. If D0, parse and store the first block of data
                while (responseReceived.Contains("D0"))
                {
                    var data = responseReceived.Length > 3 ? responseReceived.Substring(3) : string.Empty;
                    receivedLines.Add(data);
                    // 3. Host -> A0 (ready for next data) -> RHS
                    _progressReporter?.Invoke("[SEND] A0 (ready for next data)");
                    _communicator.SendPanaCommand("A0", string.Empty);
                    // 4. RHS -> D0 next block of data -> Host (N number of times)
                    responseReceived = _communicator.ReceivePanaResponse();
                    AppLogger.Log(LogLevel.Info, $"[RECV] {responseReceived}.");
                    _progressReporter?.Invoke($"[RECV] {responseReceived}");
                    // 6. RHS -> D0 * (EOP) -> Host
                    if (responseReceived == "D0 *" || responseReceived == "D0*")
                    {
                        receivedLines.Add("*");
                        // 7. Host -> A0 (EOP received) -> RHS
                        _progressReporter?.Invoke("[SEND] A0 (EOP received)");
                        AppLogger.Log(LogLevel.Info, "[SEND] A0 (EOP received)");
                        _communicator.SendPanaCommand("A0", string.Empty);
                        // 8. RHS -> A2 (End of transmission) -> Host
                        responseReceived = _communicator.ReceivePanaResponse();
                        _progressReporter?.Invoke($"[RECV] {responseReceived}");
                        AppLogger.Log(LogLevel.Info, $"[RECV] {responseReceived}");

                    }
                }
                if (responseReceived != "A2")
                {
                    AppLogger.Log(LogLevel.Error, $"Expected response 'A2' after EOP, but received '{responseReceived}'.");
                    _progressReporter?.Invoke($"[ERROR] Expected response 'A2' after EOP, but received '{responseReceived}'.");
                    throw new InvalidOperationException($"Expected response 'A2', but received '{responseReceived}'.");
                }
                else 
                {                     
                    AppLogger.Log(LogLevel.Info, $"Offset data download completed for program '{_programName}'.");
                    _progressReporter?.Invoke($"Offset data download completed for program '{_programName}'.");
                    return receivedLines.ToArray();
                }
            }
            catch (Exception ex)
            {
                _progressReporter?.Invoke($"[ERROR] Offset data download failed for program '{_programName}': {ex.Message}");
                AppLogger.Log(LogLevel.Error, $"Offset data download failed for program '{_programName}': {ex.Message}");
                throw new InvalidOperationException($"Unexpected response during download offset transmit: '{ex.Message}'.");
            }
        }
    }
}
