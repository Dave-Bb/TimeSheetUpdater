using System;
using System.Threading;
using System.Windows.Forms;
using TimesheetReminder.Utils;
using TimesheetReminder.Services;

namespace TimesheetReminder
{
    internal static class Program
    {
        private static Mutex? _mutex;
        private static MainForm? _mainForm;
        
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Ensure only one instance of the application runs
            const string mutexName = "TimesheetReminderApp_SingleInstance";
            _mutex = new Mutex(true, mutexName, out bool createdNew);
            
            if (!createdNew)
            {
                // Another instance is already running
                MessageBox.Show("Timesheet Reminder is already running. Check your system tray.", 
                    "Application Already Running", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Information);
                return;
            }

            try
            {
                // Initialize application
                ApplicationConfiguration.Initialize();
                
                // Initialize logging
                LoggingService.LogInfo("Application starting");
                
                // Validate application health
                if (!ErrorHandler.ValidateApplicationHealth())
                {
                    return;
                }
                
                // Ensure application directories exist
                PathHelper.GetAppDataDirectory();
                PathHelper.GetImagesDirectory();
                
                // Handle application exit events
                Application.ApplicationExit += Application_ApplicationExit;
                
                // Create and run the main form (hidden, runs in system tray)
                _mainForm = new MainForm();
                Application.Run();
            }
            catch (Exception ex)
            {
                ErrorHandler.HandleStartupError(ex);
            }
            finally
            {
                _mutex?.ReleaseMutex();
                _mutex?.Dispose();
            }
        }

        private static void Application_ApplicationExit(object? sender, EventArgs e)
        {
            // Clean up resources
            _mainForm?.Dispose();
        }
    }
}