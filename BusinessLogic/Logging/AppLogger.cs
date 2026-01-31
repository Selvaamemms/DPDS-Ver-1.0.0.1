using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace EfCoreWinFormsApp.BusinessLogic.Logging
{
    public enum LogLevel
    {
        Info,
        Warning,
        Error
    }

    public static class AppLogger
    {
        private static readonly object _lock = new object();

        /// <summary>
        /// Writes a log entry to a daily log file in the Logs directory.
        /// The file name format is logs_yyyyMMdd.log.
        /// </summary>
        /// <param name="level">The log level (Info, Warning, Error).</param>
        /// <param name="message">The message to log.</param>
        public static void Log(LogLevel level, string message)
        {
            try
            {
                string logsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
                Directory.CreateDirectory(logsDir);

                string datePart = DateTime.Now.ToString("yyyyMMdd");
                string logFileName = $"logs_{datePart}.log";
                string logPath = Path.Combine(logsDir, logFileName);

                string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}\t[{level.ToString().ToUpper()}]\t{message}";
                lock (_lock)
                {
                    File.AppendAllText(logPath, logEntry + Environment.NewLine);
                }
            }
            catch
            {
                // Optionally handle logging errors (e.g., ignore or show a message)
            }
        }
    }
}
