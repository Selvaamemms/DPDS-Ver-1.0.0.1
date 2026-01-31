using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library.Protocol
{
    /// <summary>
    /// Reads a file, constructs protocol-compliant messages for each row, and prepares data for sending to a Panasonic device.
    /// </summary>
    public class PanaFileDataSender
    {
        /// <summary>
        /// Reads the file, constructs protocol messages, and prepares command/parameter arrays for SendPanaCommandsAndData.
        /// </summary>
        /// <param name="filePath">Path to the data file (one row per line).</param>
        /// <param name="commandType">The command type to use for each row (e.g., "D0" for Data Command).</param>
        /// <returns>
        /// Tuple of string[] commandTypes and object[][] parametersList, ready for SendPanaCommandsAndData.
        /// </returns>
        public static (string[] commandTypes, object[][] parametersList) PrepareCommandsFromFile(string filePath, string commandType)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("File not found.", filePath);

            var lines = File.ReadAllLines(filePath)
                            .Where(line => !string.IsNullOrWhiteSpace(line))
                            .ToArray();

            var commandTypes = new string[lines.Length];
            var parametersList = new object[lines.Length][];

            for (int i = 0; i < lines.Length; i++)
            {
                commandTypes[i] = commandType;
                // Each row is sent as a single parameter (the data)
                parametersList[i] = new object[] { lines[i] };
            }

            return (commandTypes, parametersList);
        }

        public static string[] PrepareCommandsFromFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("File not found.", filePath);

            var lines = File.ReadAllLines(filePath)
                            .Where(line => !string.IsNullOrWhiteSpace(line))
                            .ToArray();

            return (lines);
        }

        public static void PrepareCommandsToFile(string filePath, string[] parametersList)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be null or empty.", nameof(filePath));
            if (parametersList == null || parametersList.Length == 0)
                throw new ArgumentException("Parameters list cannot be null or empty.", nameof(parametersList));

            // Normalize, trim and filter empties
            var lines = parametersList
                .Select(p => (p ?? string.Empty).Trim())
                .Where(p => !string.IsNullOrEmpty(p))
                .ToList();

            // If the last two lines are something like "<anything>*" and then "*",
            // drop the second-to-last line so only the final "*" remains.
            if (lines.Count >= 2 && string.Equals(lines[^1], "*", StringComparison.Ordinal))
            {
                var secondLast = lines[^2];
                if (!string.Equals(secondLast, "*", StringComparison.Ordinal) && secondLast.EndsWith("*", StringComparison.Ordinal))
                {
                    lines.RemoveAt(lines.Count - 2);
                }
            }

            // Write each parameter to a new line in the file
            File.WriteAllLines(filePath, lines);
        }
    }
}
