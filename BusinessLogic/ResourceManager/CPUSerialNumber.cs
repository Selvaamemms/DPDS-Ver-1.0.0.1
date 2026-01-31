using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EfCoreWinFormsApp.BusinessLogic.ResourceManager
{
    public class CPU
    {
        public string SerialNumber()
        {
            try
            {
                string cpuSerial = string.Empty;
                // Use System.Management to query Win32_Processor
                using (var searcher = new System.Management.ManagementObjectSearcher("select ProcessorId from Win32_Processor"))
                {
                    foreach (var item in searcher.Get())
                    {
                        var processorIdObj = item["ProcessorId"];
                        cpuSerial = processorIdObj != null ? processorIdObj.ToString() : string.Empty;
                        break; // Only need the first processor
                    }
                }
                if (string.IsNullOrEmpty(cpuSerial))
                {
                    cpuSerial = "CPU Serial Number not found.";
                }
                return cpuSerial; // Return the CPU serial number
            }
            catch (Exception ex)
            {
                return $"Error retrieving CPU Serial Number: {ex.Message}";
            }
        }
    }
}
