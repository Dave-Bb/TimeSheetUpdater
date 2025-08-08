using TimesheetReminder.Utils;

namespace TimesheetReminder.Services
{
    public enum LogLevel
    {
        Debug,
        Info,
        Warning,
        Error
    }

    public static class LoggingService
    {
        private static readonly string LogFilePath;
        private static readonly object LogLock = new object();

        static LoggingService()
        {
            LogFilePath = Path.Combine(PathHelper.GetAppDataDirectory(), "application.log");
        }

        /// <summary>
        /// Logs a debug message
        /// </summary>
        public static void LogDebug(string message, Exception? exception = null)
        {
            Log(LogLevel.Debug, message, exception);
        }

        /// <summary>
        /// Logs an info message
        /// </summary>
        public static void LogInfo(string message, Exception? exception = null)
        {
            Log(LogLevel.Info, message, exception);
        }

        /// <summary>
        /// Logs a warning message
        /// </summary>
        public static void LogWarning(string message, Exception? exception = null)
        {
            Log(LogLevel.Warning, message, exception);
        }

        /// <summary>
        /// Logs an error message
        /// </summary>
        public static void LogError(string message, Exception? exception = null)
        {
            Log(LogLevel.Error, message, exception);
        }

        /// <summary>
        /// Logs a message with the specified level
        /// </summary>
        private static void Log(LogLevel level, string message, Exception? exception = null)
        {
            try
            {
                var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                var logEntry = $"[{timestamp}] [{level}] {message}";

                if (exception != null)
                {
                    logEntry += $"\nException: {exception.GetType().Name}: {exception.Message}";
                    if (!string.IsNullOrEmpty(exception.StackTrace))
                    {
                        logEntry += $"\nStack Trace: {exception.StackTrace}";
                    }
                }

                // Write to debug output (visible in Visual Studio)
                System.Diagnostics.Debug.WriteLine(logEntry);

                // Write to log file
                lock (LogLock)
                {
                    File.AppendAllText(LogFilePath, logEntry + Environment.NewLine);
                }

                // Keep log file size manageable
                ManageLogFileSize();
            }
            catch (Exception ex)
            {
                // Fallback to debug output if file logging fails
                System.Diagnostics.Debug.WriteLine($"Logging failed: {ex.Message}");
            }
        }

        /// <summary>
        /// Manages log file size by truncating old entries
        /// </summary>
        private static void ManageLogFileSize()
        {
            try
            {
                const long maxLogFileSize = 5 * 1024 * 1024; // 5 MB
                
                if (File.Exists(LogFilePath))
                {
                    var fileInfo = new FileInfo(LogFilePath);
                    if (fileInfo.Length > maxLogFileSize)
                    {
                        // Keep only the last 50% of the file
                        var lines = File.ReadAllLines(LogFilePath);
                        var keepLines = lines.Skip(lines.Length / 2).ToArray();
                        File.WriteAllLines(LogFilePath, keepLines);
                        
                        Log(LogLevel.Info, "Log file truncated to manage size");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error managing log file size: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets the path to the log file
        /// </summary>
        public static string GetLogFilePath()
        {
            return LogFilePath;
        }

        /// <summary>
        /// Clears the log file
        /// </summary>
        public static void ClearLog()
        {
            try
            {
                lock (LogLock)
                {
                    if (File.Exists(LogFilePath))
                    {
                        File.Delete(LogFilePath);
                    }
                }
                LogInfo("Log file cleared");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error clearing log file: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets recent log entries
        /// </summary>
        public static List<string> GetRecentLogEntries(int maxEntries = 100)
        {
            try
            {
                if (!File.Exists(LogFilePath))
                    return new List<string>();

                lock (LogLock)
                {
                    var lines = File.ReadAllLines(LogFilePath);
                    return lines.TakeLast(maxEntries).ToList();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error reading log entries: {ex.Message}");
                return new List<string>();
            }
        }
    }
}