using System;
using System.Collections.Generic;
using System.IO;
using System.Resources;
using System.Collections;

namespace EfCoreWinFormsApp.BusinessLogic.ResourceManager
{
    public class ResourceManagerUtil
    {
        /// <summary>
        /// Get all resources as a dictionary from a .resx file.
        /// </summary>
        public Dictionary<string, string> GetAll(string resxFilePath)
        {
            var dict = new Dictionary<string, string>();
            using (var reader = new ResXResourceReader(resxFilePath))
            {
                foreach (DictionaryEntry entry in reader)
                {
                    dict[entry.Key.ToString()!] = entry.Value?.ToString() ?? string.Empty;
                }
            }
            return dict;
        }

        /// <summary>
        /// Add or update a resource entry in the .resx file.
        /// </summary>
        public void AddOrUpdate(string resxFilePath, string key, string value)
        {
            var resources = GetAll(resxFilePath);
            resources[key] = value;
            WriteAll(resxFilePath, resources);
        }

        /// <summary>
        /// Delete a resource entry from the .resx file.
        /// </summary>
        public void Delete(string resxFilePath, string key)
        {
            var resources = GetAll(resxFilePath);
            if (resources.Remove(key))
            {
                WriteAll(resxFilePath, resources);
            }
        }

        /// <summary>
        /// Write all resources to the .resx file.
        /// </summary>
        private void WriteAll(string resxFilePath, Dictionary<string, string> resources)
        {
            using (var writer = new ResXResourceWriter(resxFilePath))
            {
                foreach (var kvp in resources)
                {
                    writer.AddResource(kvp.Key, kvp.Value);
                }
                writer.Generate();
            }
        }
    }
}
