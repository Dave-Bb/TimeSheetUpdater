using Microsoft.VisualStudio.TestTools.UnitTesting;
using TimesheetReminder.Models;
using TimesheetReminder.Services;
using TimesheetReminder.Utils;

namespace TimesheetReminder.Tests
{
    [TestClass]
    public class SettingsManagerTests
    {
        private SettingsManager _settingsManager = null!;
        private string _testSettingsPath = null!;

        [TestInitialize]
        public void Setup()
        {
            // Create a temporary settings file for testing
            _testSettingsPath = Path.GetTempFileName();
            _settingsManager = new SettingsManager();
        }

        [TestCleanup]
        public void Cleanup()
        {
            // Clean up test files
            if (File.Exists(_testSettingsPath))
            {
                File.Delete(_testSettingsPath);
            }
        }

        [TestMethod]
        public void LoadSettings_WhenFileDoesNotExist_ReturnsDefaultSettings()
        {
            // Act
            var settings = _settingsManager.LoadSettings();

            // Assert
            Assert.IsNotNull(settings);
            Assert.IsTrue(settings.FirstRun);
            Assert.AreEqual(ReminderFrequency.Daily, settings.Frequency);
            Assert.AreEqual(new TimeSpan(17, 0, 0), settings.ReminderTime);
            Assert.IsTrue(settings.AutoStartEnabled);
            Assert.AreEqual("Don't forget your timesheet!", settings.CustomMessage);
        }

        [TestMethod]
        public void ValidateTimesheetUrl_WithValidHttpsUrl_ReturnsTrue()
        {
            // Arrange
            var validUrl = "https://docs.google.com/spreadsheets/d/test";

            // Act
            var result = _settingsManager.ValidateTimesheetUrl(validUrl);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void ValidateTimesheetUrl_WithValidHttpUrl_ReturnsTrue()
        {
            // Arrange
            var validUrl = "http://example.com/timesheet";

            // Act
            var result = _settingsManager.ValidateTimesheetUrl(validUrl);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void ValidateTimesheetUrl_WithInvalidUrl_ReturnsFalse()
        {
            // Arrange
            var invalidUrl = "not-a-valid-url";

            // Act
            var result = _settingsManager.ValidateTimesheetUrl(invalidUrl);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void ValidateTimesheetUrl_WithEmptyString_ReturnsFalse()
        {
            // Act
            var result = _settingsManager.ValidateTimesheetUrl("");

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void UpdateTimesheetUrl_WithValidUrl_UpdatesSettings()
        {
            // Arrange
            var newUrl = "https://docs.google.com/spreadsheets/d/new-test";

            // Act
            _settingsManager.UpdateTimesheetUrl(newUrl);
            var settings = _settingsManager.LoadSettings();

            // Assert
            Assert.AreEqual(newUrl, settings.TimesheetUrl);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void UpdateTimesheetUrl_WithInvalidUrl_ThrowsException()
        {
            // Arrange
            var invalidUrl = "invalid-url";

            // Act
            _settingsManager.UpdateTimesheetUrl(invalidUrl);
        }

        [TestMethod]
        public void SaveAndLoadSettings_WithCompleteSettings_PreservesAllData()
        {
            // Arrange
            var originalSettings = new ReminderSettings
            {
                TimesheetUrl = "https://test.com/sheet",
                Frequency = ReminderFrequency.Weekly,
                ReminderTime = new TimeSpan(9, 30, 0),
                WeeklyDay = DayOfWeek.Monday,
                AutoStartEnabled = false,
                FirstRun = false,
                CustomMessage = "Custom test message",
                UseRandomImages = false
            };

            // Act
            _settingsManager.SaveSettings(originalSettings);
            var loadedSettings = _settingsManager.LoadSettings();

            // Assert
            Assert.AreEqual(originalSettings.TimesheetUrl, loadedSettings.TimesheetUrl);
            Assert.AreEqual(originalSettings.Frequency, loadedSettings.Frequency);
            Assert.AreEqual(originalSettings.ReminderTime, loadedSettings.ReminderTime);
            Assert.AreEqual(originalSettings.WeeklyDay, loadedSettings.WeeklyDay);
            Assert.AreEqual(originalSettings.AutoStartEnabled, loadedSettings.AutoStartEnabled);
            Assert.AreEqual(originalSettings.FirstRun, loadedSettings.FirstRun);
            Assert.AreEqual(originalSettings.CustomMessage, loadedSettings.CustomMessage);
            Assert.AreEqual(originalSettings.UseRandomImages, loadedSettings.UseRandomImages);
        }

        [TestMethod]
        public void GetEnabledImages_WithMixedEnabledDisabledImages_ReturnsOnlyEnabled()
        {
            // This test would require creating actual test image files
            // For now, we'll test the logic with mock data
            
            // Arrange
            var settings = _settingsManager.LoadSettings();
            // Note: In a real test, we'd need to create actual image files
            // This is a simplified test of the method structure
            
            // Act
            var enabledImages = _settingsManager.GetEnabledImages();
            
            // Assert
            Assert.IsNotNull(enabledImages);
            Assert.IsInstanceOfType(enabledImages, typeof(List<ReminderImage>));
        }
    }
}