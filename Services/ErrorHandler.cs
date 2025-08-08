using TimesheetReminder.UI;
using TimesheetReminder.Utils;

namespace TimesheetReminder.Services
{
    public static class ErrorHandler
    {
        /// <summary>
        /// Handles and logs an exception, optionally showing a user-friendly message
        /// </summary>
        public static void HandleException(Exception exception, string context, bool showToUser = false, string? userMessage = null)
        {
            var message = $"Error in {context}: {exception.Message}";
            LoggingService.LogError(message, exception);

            if (showToUser)
            {
                var displayMessage = userMessage ?? $"An error occurred: {exception.Message}";
                ShowErrorToUser(displayMessage, context);
            }
        }

        /// <summary>
        /// Handles application startup errors
        /// </summary>
        public static void HandleStartupError(Exception exception)
        {
            LoggingService.LogError("Application startup failed", exception);
            
            var message = "Timesheet Reminder failed to start properly.\n\n" +
                         $"Error: {exception.Message}\n\n" +
                         "Please check the log file for more details or restart the application.";
            
            MessageBox.Show(message, "Startup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>
        /// Handles settings-related errors
        /// </summary>
        public static void HandleSettingsError(Exception exception, string operation)
        {
            var message = $"Settings {operation} failed";
            LoggingService.LogError(message, exception);
            
            var userMessage = $"There was a problem {operation} your settings.\n\n" +
                             "Your previous settings may be restored, or you may need to reconfigure them.";
            
            ShowErrorToUser(userMessage, "Settings Error");
        }

        /// <summary>
        /// Handles reminder scheduling errors
        /// </summary>
        public static void HandleSchedulingError(Exception exception)
        {
            LoggingService.LogError("Reminder scheduling failed", exception);
            
            var userMessage = "There was a problem scheduling your reminders.\n\n" +
                             "Please check your settings and try again. " +
                             "You can access settings by right-clicking the system tray icon.";
            
            ShowErrorToUser(userMessage, "Scheduling Error");
        }

        /// <summary>
        /// Handles image-related errors
        /// </summary>
        public static void HandleImageError(Exception exception, string imagePath)
        {
            var message = $"Image processing failed for: {imagePath}";
            LoggingService.LogError(message, exception);
            
            // Don't show image errors to user unless it's critical
            // They're usually handled gracefully with fallbacks
        }

        /// <summary>
        /// Handles URL opening errors
        /// </summary>
        public static void HandleUrlError(Exception exception, string url)
        {
            var message = $"Failed to open URL: {url}";
            LoggingService.LogError(message, exception);
            
            var userMessage = "Could not open your timesheet URL.\n\n" +
                             "Please check that the URL is correct and try again. " +
                             "You can update the URL in settings.";
            
            ShowErrorToUser(userMessage, "URL Error");
        }

        /// <summary>
        /// Handles system tray errors
        /// </summary>
        public static void HandleSystemTrayError(Exception exception)
        {
            LoggingService.LogError("System tray operation failed", exception);
            
            var userMessage = "There was a problem with the system tray.\n\n" +
                             "The application may not appear in your system tray. " +
                             "Try restarting the application.";
            
            ShowErrorToUser(userMessage, "System Tray Error");
        }

        /// <summary>
        /// Shows an error message to the user
        /// </summary>
        private static void ShowErrorToUser(string message, string title)
        {
            try
            {
                MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                LoggingService.LogError("Failed to show error message to user", ex);
            }
        }

        /// <summary>
        /// Creates a safe wrapper for operations that might fail
        /// </summary>
        public static T? SafeExecute<T>(Func<T> operation, string context, T? defaultValue = default)
        {
            try
            {
                return operation();
            }
            catch (Exception ex)
            {
                HandleException(ex, context);
                return defaultValue;
            }
        }

        /// <summary>
        /// Creates a safe wrapper for void operations that might fail
        /// </summary>
        public static void SafeExecute(Action operation, string context, bool showToUser = false)
        {
            try
            {
                operation();
            }
            catch (Exception ex)
            {
                HandleException(ex, context, showToUser);
            }
        }

        /// <summary>
        /// Validates that critical application components are working
        /// </summary>
        public static bool ValidateApplicationHealth()
        {
            var issues = new List<string>();

            try
            {
                // Check if app data directory is accessible
                var appDataDir = PathHelper.GetAppDataDirectory();
                if (!Directory.Exists(appDataDir))
                {
                    issues.Add("Application data directory is not accessible");
                }

                // Check if we can write to the app data directory
                var testFile = Path.Combine(appDataDir, "health_check.tmp");
                File.WriteAllText(testFile, "test");
                File.Delete(testFile);
            }
            catch (Exception ex)
            {
                issues.Add($"File system access error: {ex.Message}");
            }

            if (issues.Count > 0)
            {
                var message = "Application health check failed:\n\n" + string.Join("\n", issues);
                LoggingService.LogError(message);
                return false;
            }

            LoggingService.LogInfo("Application health check passed");
            return true;
        }
    }
}