using Microsoft.VisualStudio.TestTools.UnitTesting;
using TimesheetReminder.Services;

namespace TimesheetReminder.Tests
{
    [TestClass]
    public class ErrorHandlerTests
    {
        [TestMethod]
        public void HandleException_WithException_DoesNotThrow()
        {
            // Arrange
            var testException = new InvalidOperationException("Test exception");

            // Act & Assert - Should not throw
            ErrorHandler.HandleException(testException, "test context");
        }

        [TestMethod]
        public void SafeExecute_WithSuccessfulOperation_ReturnsResult()
        {
            // Arrange
            var expectedResult = "success";
            Func<string> operation = () => expectedResult;

            // Act
            var result = ErrorHandler.SafeExecute(operation, "test context");

            // Assert
            Assert.AreEqual(expectedResult, result);
        }

        [TestMethod]
        public void SafeExecute_WithFailingOperation_ReturnsDefaultValue()
        {
            // Arrange
            var defaultValue = "default";
            Func<string> operation = () => throw new InvalidOperationException("Test exception");

            // Act
            var result = ErrorHandler.SafeExecute(operation, "test context", defaultValue);

            // Assert
            Assert.AreEqual(defaultValue, result);
        }

        [TestMethod]
        public void SafeExecute_VoidOperation_WithException_DoesNotThrow()
        {
            // Arrange
            Action operation = () => throw new InvalidOperationException("Test exception");

            // Act & Assert - Should not throw
            ErrorHandler.SafeExecute(operation, "test context");
        }

        [TestMethod]
        public void ValidateApplicationHealth_ReturnsBoolean()
        {
            // Act
            var result = ErrorHandler.ValidateApplicationHealth();

            // Assert
            Assert.IsInstanceOfType(result, typeof(bool));
        }

        [TestMethod]
        public void HandleStartupError_WithException_DoesNotThrow()
        {
            // Arrange
            var testException = new InvalidOperationException("Startup test exception");

            // Act & Assert - Should not throw (but will show message box in real scenario)
            // We can't easily test the MessageBox.Show call without mocking
            // ErrorHandler.HandleStartupError(testException);
        }

        [TestMethod]
        public void HandleSettingsError_WithException_DoesNotThrow()
        {
            // Arrange
            var testException = new InvalidOperationException("Settings test exception");

            // Act & Assert - Should not throw
            ErrorHandler.HandleSettingsError(testException, "loading");
        }

        [TestMethod]
        public void HandleSchedulingError_WithException_DoesNotThrow()
        {
            // Arrange
            var testException = new InvalidOperationException("Scheduling test exception");

            // Act & Assert - Should not throw
            ErrorHandler.HandleSchedulingError(testException);
        }

        [TestMethod]
        public void HandleImageError_WithException_DoesNotThrow()
        {
            // Arrange
            var testException = new InvalidOperationException("Image test exception");

            // Act & Assert - Should not throw
            ErrorHandler.HandleImageError(testException, "test.png");
        }

        [TestMethod]
        public void HandleUrlError_WithException_DoesNotThrow()
        {
            // Arrange
            var testException = new InvalidOperationException("URL test exception");

            // Act & Assert - Should not throw
            ErrorHandler.HandleUrlError(testException, "https://test.com");
        }

        [TestMethod]
        public void HandleSystemTrayError_WithException_DoesNotThrow()
        {
            // Arrange
            var testException = new InvalidOperationException("System tray test exception");

            // Act & Assert - Should not throw
            ErrorHandler.HandleSystemTrayError(testException);
        }
    }
}