using EfCoreWinFormsApp.BusinessLogic.Logging;
using EfCoreWinFormsApp.BusinessLogic.ResourceManager;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EfCoreWinFormsApp.Machine
{

    public partial class Resources : Form
    {
        private readonly string _resxFilePath;
        private Dictionary<string, string> _resources;
        ResourceManagerUtil resourceManagerUtil;

        public Resources(string resxFilePath)
        {
            InitializeComponent();
            this.Cursor = Cursors.Default;

            _resxFilePath = resxFilePath;
            LoadResources();
        }
        private void LoadResources()
        {
            resourceManagerUtil = new ResourceManagerUtil();

            _resources = resourceManagerUtil.GetAll(_resxFilePath);
            listBoxKeys.Items.Clear();
            foreach (var key in _resources.Keys)
            {
                listBoxKeys.Items.Add(key);
            }
            txtKey.Clear();
            txtValue.Clear();
        }

        private void listBoxKeys_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxKeys.SelectedItem is string key && _resources.TryGetValue(key, out var value))
            {
                txtKey.Text = key;
                txtValue.Text = value;
            }
        }

        private void btnAddOrUpdate_Click(object sender, EventArgs e)
        {
            var key = txtKey.Text.Trim();
            var value = txtValue.Text;
            if (string.IsNullOrWhiteSpace(key))
            {
                MessageBox.Show("Key cannot be empty.");
                return;
            }
            resourceManagerUtil.AddOrUpdate(_resxFilePath, key, value);
            AppLogger.Log(LogLevel.Info, $"Resource added/updated: {key} = {value}");
            LoadResources();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var key = txtKey.Text.Trim();
            if (string.IsNullOrWhiteSpace(key))
            {
                MessageBox.Show("Select a key to delete.");
                return;
            }
            resourceManagerUtil.Delete(_resxFilePath, key);
            AppLogger.Log(LogLevel.Info, $"Resource deleted: {key}");
            LoadResources();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadResources();
        }

        private void btnCPUSerialNumber_Click(object sender, EventArgs e)
        {
            try
            {
                CPU cpu = new CPU();
                string cpuSerial = cpu.SerialNumber();
                // Use System.Management to query Win32_Processor
                txtCPUSerialNumber.Text = cpuSerial ?? "Not available";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving CPU Serial Number: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppLogger.Log(LogLevel.Error, $"Error retrieving CPU Serial Number: {ex.Message}");
            }
        }        
    }
}
