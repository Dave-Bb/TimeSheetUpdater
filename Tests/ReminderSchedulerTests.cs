using Microsoft.VisualStudio.TestTools.UnitTesting;
using TimesheetReminder.Models;
using TimesheetReminder.Services;

namespace TimesheetReminder.Tests
{
    [TestClass]
    public class ReminderSchedulerTests
    {
        private ReminderScheduler _scheduler = null!;

        [TestInitialize]
        public void Setup()
        {
            _scheduler = new ReminderScheduler();
        }

        [TestCleanup]
        public void Cleanup()
        {
            _scheduler?.Dispose();
        }

        [TestMethod]
        public void ValidateSchedulingSettings_WithValidDailySettings_ReturnsTrue()
        {
            // Arrange
            var settings = new ReminderSettings
            {
                TimesheetUrl = "https://docs.google.com/spreadsheets/d/test",
                Frequency = ReminderFrequency.Daily,
                ReminderTime = new TimeSpan(17, 0, 0)
            };

            // Act
            var result = _scheduler.ValidateSchedulingSettings(settings);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void ValidateSchedulingSettings_WithValidWeeklySettings_ReturnsTrue()
        {
            // Arrange
            var settings = new ReminderSettings
            {
                TimesheetUrl = "https://docs.google.com/spreadsheets/d/test",
                Frequency = ReminderFrequency.Weekly,
                ReminderTime = new TimeSpan(17, 0, 0),
                WeeklyDay = DayOfWeek.Friday
            };

            // Act
            var result = _scheduler.ValidateSchedulingSettings(settings);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void ValidateSchedulingSettings_WithEmptyUrl_ReturnsFalse()
        {
            // Arrange
            var settings = new ReminderSettings
            {
                TimesheetUrl = "",
                Frequency = ReminderFrequency.Daily,
                ReminderTime = new TimeSpan(17, 0, 0)
            };

            // Act
            var result = _scheduler.ValidateSchedulingSettings(settings);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void ValidateSchedulingSettings_WithWeeklyFrequencyButNoDay_ReturnsFalse()
        {
            // Arrange
            var settings = new ReminderSettings
            {
                TimesheetUrl = "https://docs.google.com/spreadsheets/d/test",
                Frequency = ReminderFrequency.Weekly,
                ReminderTime = new TimeSpan(17, 0, 0),
                WeeklyDay = null
            };

            // Act
            var result = _scheduler.ValidateSchedulingSettings(settings);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void ValidateSchedulingSettings_WithInvalidTime_ReturnsFalse()
        {
            // Arrange
            var settings = new ReminderSettings
            {
                TimesheetUrl = "https://docs.google.com/spreadsheets/d/test",
                Frequency = ReminderFrequency.Daily,
                ReminderTime = new TimeSpan(25, 0, 0) // Invalid time > 24 hours
            };

            // Act
            var result = _scheduler.ValidateSchedulingSettings(settings);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void ScheduleReminder_WithValidSettings_SetsScheduledState()
        {
            // Arrange
            var settings = new ReminderSettings
            {
                TimesheetUrl = "https://docs.google.com/spreadsheets/d/test",
                Frequency = ReminderFrequency.Daily,
                ReminderTime = DateTime.Now.AddMinutes(1).TimeOfDay // 1 minute from now
            };

            // Act
            _scheduler.ScheduleReminder(settings);

            // Assert
            Assert.IsTrue(_scheduler.IsScheduled);
        }

        [TestMethod]
        public void CancelScheduledReminders_WhenScheduled_ClearsScheduledState()
        {
            // Arrange
            var settings = new ReminderSettings
            {
                TimesheetUrl = "https://docs.google.com/spreadsheets/d/test",
                Frequency = ReminderFrequency.Daily,
                ReminderTime = DateTime.Now.AddMinutes(1).TimeOfDay
            };
            _scheduler.ScheduleReminder(settings);

            // Act
            _scheduler.CancelScheduledReminders();

            // Assert
            Assert.IsFalse(_scheduler.IsScheduled);
        }

        [TestMethod]
        public void GetNextReminderTime_WithDailyFrequency_ReturnsCorrectTime()
        {
            // Arrange
            var reminderTime = new TimeSpan(17, 0, 0); // 5:00 PM
            var settings = new ReminderSettings
            {
                TimesheetUrl = "https://docs.google.com/spreadsheets/d/test",
                Frequency = ReminderFrequency.Daily,
                ReminderTime = reminderTime
            };

            _scheduler.ScheduleReminder(settings);

            // Act
            var nextReminderTime = _scheduler.GetNextReminderTime();

            // Assert
            Assert.IsNotNull(nextReminderTime);
            Assert.AreEqual(reminderTime, nextReminderTime.Value.TimeOfDay);
        }

        [TestMethod]
        public void GetTimeUntilNextReminder_WithScheduledReminder_ReturnsPositiveTimeSpan()
        {
            // Arrange
            var settings = new ReminderSettings
            {
                TimesheetUrl = "https://docs.google.com/spreadsheets/d/test",
                Frequency = ReminderFrequency.Daily,
                ReminderTime = DateTime.Now.AddMinutes(5).TimeOfDay // 5 minutes from now
            };

            _scheduler.ScheduleReminder(settings);

            // Act
            var timeUntil = _scheduler.GetTimeUntilNextReminder();

            // Assert
            Assert.IsNotNull(timeUntil);
            Assert.IsTrue(timeUntil.Value.TotalMinutes > 0);
            Assert.IsTrue(timeUntil.Value.TotalMinutes <= 5);
        }

        [TestMethod]
        public void TriggerTestReminder_WithValidSettings_FiresReminderTriggeredEvent()
        {
            // Arrange
            var settings = new ReminderSettings
            {
                TimesheetUrl = "https://docs.google.com/spreadsheets/d/test",
                Frequency = ReminderFrequency.Daily,
                ReminderTime = new TimeSpan(17, 0, 0),
                CustomMessage = "Test message"
            };

            var eventFired = false;
            ReminderEventArgs? capturedArgs = null;

            _scheduler.ReminderTriggered += (sender, args) =>
            {
                eventFired = true;
                capturedArgs = args;
            };

            // Act
            _scheduler.TriggerTestReminder(settings);

            // Assert
            Assert.IsTrue(eventFired);
            Assert.IsNotNull(capturedArgs);
            Assert.AreEqual(settings.TimesheetUrl, capturedArgs.TimesheetUrl);
            Assert.AreEqual(settings.CustomMessage, capturedArgs.CustomMessage);
        }
    }
}