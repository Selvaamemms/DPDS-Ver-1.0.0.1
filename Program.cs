using ConnectivityWFApp;
using ConnectivityWFApp.UserAccess;
using EfCoreWinFormsApp.BusinessLogic.Logging;
using EfCoreWinFormsApp.BusinessLogic.PanasonicRS232Library.Protocol;
using EfCoreWinFormsApp.DB;
using EfCoreWinFormsApp.DB.Models;
using EfCoreWinFormsApp.Machine;
using EfCoreWinFormsApp.UserAccess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Numerics;

namespace EfCoreWinFormsApp
{
    internal static class Program
    {
        public static Actor _actor;
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Configure RS232 STX / ETX from resources (falls back to defaults if parsing fails)
            RS232ProtocolConfig.ConfigureFromStrings(Resources.STX, Resources.ETX);

            var services = new ServiceCollection();

            var connStr = Resources.DbConnectionString;
            if (string.IsNullOrWhiteSpace(connStr))
            {
                // Fallback to a safe default using local IP
                connStr = "server=127.0.0.1;port=3306;database=connectivity;user=root;password=groot";
            }

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseMySql(connStr, Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.41-mysql"), x => x.EnableRetryOnFailure())
            );

            services.AddTransient<Connectivity>(provider =>
            {
                try
                {
                    var dbContext = provider.GetRequiredService<ApplicationDbContext>();
                    return new Connectivity(dbContext, _actor); // Ensure `_actor` is set before this point
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error initializing Connectivity: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    AppLogger.Log(LogLevel.Error, $"Error initializing Connectivity: {ex.Message}");
                    throw; // Re-throw to ensure the application doesn't continue in an invalid state
                }

            });


            using (ServiceProvider serviceProvider = services.BuildServiceProvider())
            {
                Actor? actor = null;
                using (var loginForm = new Login())
                {
                    if (loginForm.ShowDialog() == DialogResult.OK)
                    {
                        actor = loginForm.Actor; // Expose Actor as a property in Login
                        _actor = actor;
                    }
                    else
                    {
                        return;
                    }
                }

                var mainForm = serviceProvider.GetRequiredService<Connectivity>();
                Application.Run(mainForm);
                
            }

        }
    }
}