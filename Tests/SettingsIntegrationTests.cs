using Microsoft.VisualStudio.TestTools.UnitTesting;
using TimesheetReminder.Models;
using TimesheetReminder.Services;
using TimesheetReminder.Utils;

namespace TimesheetReminder.Tests
{
    [TestClass]
    public class SettingsIntegrationTests
    {
        private string _testDirectory;
        private string _originalAppDataPath;

        [TestInitialize]
        public void Setup()
        {
            // Create a temporary directory for testing
            _testDirectory = Path.Combine(Path.GetTempPath(), "TimesheetReminderTest_" + Guid.NewGuid().ToString("N")[..8]);
            Directory.CreateDirectory(_testDirectory);
        }

        [TestCleanup]
        public void Cleanup()
        {
            // Clean up test directory
            if (Directory.Exists(_testDirectory))
            {
                Directory.Delete(_testDirectory, true);
            }
        }

        [TestMethod]
        public void SettingsManager_SaveAndLoad_PersistsDataCorrectly()
        {
            // Arrange
            var settingsManager = new SettingsManager();
            var originalSettings = new ReminderSettings
            {
                TimesheetUrl = "https://docs.google.com/spreadsheets/d/test123",
                Frequency = ReminderFrequency.Weekly,
                ReminderTime = new TimeSpan(16, 45, 0),
                WeeklyDay = DayOfWeek.Friday,
                AutoStartEnabled = false,
                FirstRun = false,
                CustomMessage = "Test reminder message",
                UseRandomImages = false
            };

            // Act
            settingsManager.SaveSettings(originalSettings);
            
            // Create a new settings manager instance to simulate app restart
            var newSettingsManager = new SettingsManager();
            var loadedSettings = newSettingsManager.LoadSettings();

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
        public void SettingsManager_LoadCorruptedFile_ReturnsDefaultSettings()
        {
            // Arrange
            var settingsManager = new SettingsManager();
            var settingsPath = settingsManager.GetSettingsFilePath();
            
            // Create a corrupted settings file
            File.WriteAllText(settingsPath, "{ invalid json content }");

            // Act
            var settings = settingsManager.LoadSettings();

            // Assert - Should return default settings when file is corrupted
            Assert.IsNotNull(settings);
            Assert.IsTrue(settings.FirstRun);
            Assert.AreEqual(ReminderFrequency.Daily, settings.Frequency);
            Assert.AreEqual("Don't forget your timesheet!", settings.CustomMessage);
        }

        [TestMethod]
        public void SettingsManager_FixInvalidSettings_CorrectsBadValues()
        {
            // Arrange
            var settingsManager = new SettingsManager();
            var invalidSettings = new ReminderSettings
            {
                TimesheetUrl = "https://valid-url.com",
                Frequency = ReminderFrequency.Weekly,
                ReminderTime = new TimeSpan(25, 0, 0), // Invalid time > 24 hours
                WeeklyDay = null, // Missing required day for weekly frequency
                CustomMessage = "", // Empty message
                ReminderImages = null // Null collection
            };

            // Act
            settingsManager.SaveSettings(invalidSettings);
            var fixedSettings = settingsManager.LoadSettings();

            // Assert
            Assert.AreEqual(new TimeSpan(17, 0, 0), fixedSettings.ReminderTime); // Should be fixed to default
            Assert.AreEqual(DayOfWeek.Friday, fixedSettings.WeeklyDay); // Should be set to Friday
            Assert.AreEqual("Don't forget your timesheet!", fixedSettings.CustomMessage); // Should be default message
            Assert.IsNotNull(fixedSettings.ReminderImages); // Should not be null
        }

        [TestMethod]
        public void PathHelper_CreateDirectories_CreatesRequiredFolders()
        {
            // Act
            var appDataDir = PathHelper.GetAppDataDirectory();
            var imagesDir = PathHelper.GetImagesDirectory();

            // Assert
            Assert.IsTrue(Directory.Exists(appDataDir));
            Assert.IsTrue(Directory.Exists(imagesDir));
            Assert.IsTrue(imagesDir.Contains("images"));
        }
    }
}