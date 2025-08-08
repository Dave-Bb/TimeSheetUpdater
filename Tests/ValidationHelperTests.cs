using Microsoft.VisualStudio.TestTools.UnitTesting;
using TimesheetReminder.Utils;

namespace TimesheetReminder.Tests
{
    [TestClass]
    public class ValidationHelperTests
    {
        [TestMethod]
        public void IsValidUrl_WithValidHttpsUrl_ReturnsTrue()
        {
            // Arrange
            var validUrl = "https://docs.google.com/spreadsheets/d/test123";

            // Act
            var result = ValidationHelper.IsValidUrl(validUrl);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void IsValidUrl_WithValidHttpUrl_ReturnsTrue()
        {
            // Arrange
            var validUrl = "http://example.com/timesheet";

            // Act
            var result = ValidationHelper.IsValidUrl(validUrl);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void IsValidUrl_WithInvalidUrl_ReturnsFalse()
        {
            // Arrange
            var invalidUrl = "not-a-url";

            // Act
            var result = ValidationHelper.IsValidUrl(invalidUrl);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void IsValidUrl_WithEmptyString_ReturnsFalse()
        {
            // Act
            var result = ValidationHelper.IsValidUrl("");

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void IsValidUrl_WithNull_ReturnsFalse()
        {
            // Act
            var result = ValidationHelper.IsValidUrl(null!);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void IsValidUrl_WithFtpUrl_ReturnsFalse()
        {
            // Arrange
            var ftpUrl = "ftp://example.com/file";

            // Act
            var result = ValidationHelper.IsValidUrl(ftpUrl);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void GetSupportedImageFormats_ReturnsExpectedFormats()
        {
            // Act
            var formats = ValidationHelper.GetSupportedImageFormats();

            // Assert
            Assert.IsNotNull(formats);
            Assert.IsTrue(formats.Contains(".jpg"));
            Assert.IsTrue(formats.Contains(".jpeg"));
            Assert.IsTrue(formats.Contains(".png"));
            Assert.IsTrue(formats.Contains(".gif"));
            Assert.IsTrue(formats.Contains(".bmp"));
        }

        [TestMethod]
        public void GetImageFileFilter_ReturnsValidFilterString()
        {
            // Act
            var filter = ValidationHelper.GetImageFileFilter();

            // Assert
            Assert.IsNotNull(filter);
            Assert.IsTrue(filter.Contains("Image Files"));
            Assert.IsTrue(filter.Contains("*.jpg"));
            Assert.IsTrue(filter.Contains("*.png"));
        }

        [TestMethod]
        public void IsValidTimeOfDay_WithValidTime_ReturnsTrue()
        {
            // Arrange
            var validTime = new TimeSpan(14, 30, 0); // 2:30 PM

            // Act
            var result = ValidationHelper.IsValidTimeOfDay(validTime);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void IsValidTimeOfDay_WithMidnight_ReturnsTrue()
        {
            // Arrange
            var midnight = new TimeSpan(0, 0, 0);

            // Act
            var result = ValidationHelper.IsValidTimeOfDay(midnight);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void IsValidTimeOfDay_WithEndOfDay_ReturnsTrue()
        {
            // Arrange
            var endOfDay = new TimeSpan(23, 59, 59);

            // Act
            var result = ValidationHelper.IsValidTimeOfDay(endOfDay);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void IsValidTimeOfDay_WithNegativeTime_ReturnsFalse()
        {
            // Arrange
            var negativeTime = new TimeSpan(-1, 0, 0);

            // Act
            var result = ValidationHelper.IsValidTimeOfDay(negativeTime);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void IsValidTimeOfDay_WithTimeGreaterThan24Hours_ReturnsFalse()
        {
            // Arrange
            var invalidTime = new TimeSpan(25, 0, 0);

            // Act
            var result = ValidationHelper.IsValidTimeOfDay(invalidTime);

            // Assert
            Assert.IsFalse(result);
        }
    }
}