using Microsoft.VisualStudio.TestTools.UnitTesting;
using TimesheetReminder.Services;

namespace TimesheetReminder.Tests
{
    [TestClass]
    public class LoggingServiceTests
    {
        private string _originalLogPath;
        private string _testLogPath;

        [TestInitialize]
        public void Setup()
        {
            // Create a temporary log file for testing
            _testLogPath = Path.GetTempFileName();
            
            // We can't easily redirect the static LoggingService to use a test file,
            // so these tests will verify the logging functionality works
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (File.Exists(_testLogPath))
            {
                File.Delete(_testLogPath);
            }
        }

        [TestMethod]
        public void LogInfo_WithMessage_DoesNotThrow()
        {
            // Act & Assert - Should not throw
            LoggingService.LogInfo("Test info message");
        }

        [TestMethod]
        public void LogError_WithException_DoesNotThrow()
        {
            // Arrange
            var testException = new InvalidOperationException("Test exception");

            // Act & Assert - Should not throw
            LoggingService.LogError("Test error message", testException);
        }

        [TestMethod]
        public void LogWarning_WithMessage_DoesNotThrow()
        {
            // Act & Assert - Should not throw
            LoggingService.LogWarning("Test warning message");
        }

        [TestMethod]
        public void LogDebug_WithMessage_DoesNotThrow()
        {
            // Act & Assert - Should not throw
            LoggingService.LogDebug("Test debug message");
        }

        [TestMethod]
        public void GetLogFilePath_ReturnsValidPath()
        {
            // Act
            var logPath = LoggingService.GetLogFilePath();

            // Assert
            Assert.IsNotNull(logPath);
            Assert.IsTrue(logPath.EndsWith("application.log"));
        }

        [TestMethod]
        public void GetRecentLogEntries_ReturnsListOfStrings()
        {
            // Arrange - Add some log entries
            LoggingService.LogInfo("Test entry 1");
            LoggingService.LogInfo("Test entry 2");

            // Act
            var entries = LoggingService.GetRecentLogEntries(10);

            // Assert
            Assert.IsNotNull(entries);
            Assert.IsInstanceOfType(entries, typeof(List<string>));
        }

        [TestMethod]
        public void ClearLog_DoesNotThrow()
        {
            // Act & Assert - Should not throw
            LoggingService.ClearLog();
        }
    }
}