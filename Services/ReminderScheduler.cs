using System.Timers;
using TimesheetReminder.Models;
using TimesheetReminder.Utils;

namespace TimesheetReminder.Services
{
    public class ReminderScheduler : IDisposable
    {
        private System.Timers.Timer? _reminderTimer;
        private ReminderSettings? _currentSettings;
        private readonly ImageManager _imageManager;
        private string? _lastUsedImagePath;
        private bool _disposed = false;

        public event EventHandler<ReminderEventArgs>? ReminderTriggered;

        public ReminderScheduler()
        {
            _imageManager = new ImageManager();
        }

        /// <summary>
        /// Schedules reminders based on the provided settings
        /// </summary>
        public void ScheduleReminder(ReminderSettings settings)
        {
            if (settings == null)
                throw new ArgumentNullException(nameof(settings));

            _currentSettings = settings;
            CancelScheduledReminders();

            if (string.IsNullOrWhiteSpace(settings.TimesheetUrl))
            {
                LoggingService.LogWarning("No timesheet URL configured, skipping reminder scheduling");
                return;
            }

            var nextReminderTime = CalculateNextReminderTime(settings);
            if (nextReminderTime.HasValue)
            {
                ScheduleNextReminder(nextReminderTime.Value);
                LoggingService.LogInfo($"Next reminder scheduled for: {nextReminderTime.Value}");
            }
            else
            {
                LoggingService.LogWarning("Could not calculate next reminder time");
            }
        }

        /// <summary>
        /// Cancels all scheduled reminders
        /// </summary>
        public void CancelScheduledReminders()
        {
            if (_reminderTimer != null)
            {
                _reminderTimer.Stop();
                _reminderTimer.Dispose();
                _reminderTimer = null;
                LoggingService.LogInfo("Cancelled scheduled reminders");
            }
        }

        /// <summary>
        /// Calculates the next reminder time based on settings
        /// </summary>
        private DateTime? CalculateNextReminderTime(ReminderSettings settings)
        {
            var now = DateTime.Now;
            var today = now.Date;
            var reminderTimeToday = today.Add(settings.ReminderTime);

            switch (settings.Frequency)
            {
                case ReminderFrequency.Daily:
                    // If today's reminder time has passed, schedule for tomorrow
                    if (reminderTimeToday <= now)
                    {
                        return reminderTimeToday.AddDays(1);
                    }
                    return reminderTimeToday;

                case ReminderFrequency.Weekly:
                    if (!settings.WeeklyDay.HasValue)
                        return null;

                    var targetDay = settings.WeeklyDay.Value;
                    var daysUntilTarget = ((int)targetDay - (int)now.DayOfWeek + 7) % 7;
                    
                    var nextWeeklyDate = today.AddDays(daysUntilTarget).Add(settings.ReminderTime);
                    
                    // If it's the target day but the time has passed, schedule for next week
                    if (daysUntilTarget == 0 && nextWeeklyDate <= now)
                    {
                        nextWeeklyDate = nextWeeklyDate.AddDays(7);
                    }
                    
                    return nextWeeklyDate;

                default:
                    return null;
            }
        }

        /// <summary>
        /// Schedules the next reminder at the specified time
        /// </summary>
        private void ScheduleNextReminder(DateTime reminderTime)
        {
            var timeUntilReminder = reminderTime - DateTime.Now;
            
            if (timeUntilReminder.TotalMilliseconds <= 0)
            {
                LoggingService.LogWarning("Reminder time is in the past, rescheduling");
                // Reschedule for the next occurrence
                if (_currentSettings != null)
                {
                    ScheduleReminder(_currentSettings);
                }
                return;
            }

            _reminderTimer = new System.Timers.Timer(timeUntilReminder.TotalMilliseconds)
            {
                AutoReset = false // Only fire once
            };

            _reminderTimer.Elapsed += OnReminderTimerElapsed;
            _reminderTimer.Start();
        }

        /// <summary>
        /// Handles the reminder timer elapsed event
        /// </summary>
        private void OnReminderTimerElapsed(object? sender, ElapsedEventArgs e)
        {
            try
            {
                if (_currentSettings != null)
                {
                    TriggerReminder(_currentSettings);
                    
                    // Schedule the next reminder
                    ScheduleReminder(_currentSettings);
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.HandleSchedulingError(ex);
            }
        }

        /// <summary>
        /// Triggers a reminder event
        /// </summary>
        private void TriggerReminder(ReminderSettings settings)
        {
            try
            {
                var selectedImage = _imageManager.GetImageByMode(
                    settings.ReminderImages, 
                    settings.UseRandomImages, 
                    GetLastUsedImagePath());

                // Store the selected image path for sequential mode
                if (selectedImage != null)
                {
                    SetLastUsedImagePath(selectedImage.FilePath);
                }

                var eventArgs = new ReminderEventArgs(
                    settings.TimesheetUrl,
                    settings.CustomMessage,
                    selectedImage
                );

                ReminderTriggered?.Invoke(this, eventArgs);
                
                var imageInfo = selectedImage != null ? selectedImage.DisplayName : "No image";
                var modeInfo = settings.UseRandomImages ? "random" : "sequential";
                LoggingService.LogInfo($"Reminder triggered at {DateTime.Now} with {imageInfo} ({modeInfo} mode)");
            }
            catch (Exception ex)
            {
                LoggingService.LogError("Failed to trigger reminder", ex);
            }
        }

        /// <summary>
        /// Gets the time until the next scheduled reminder
        /// </summary>
        public TimeSpan? GetTimeUntilNextReminder()
        {
            if (_currentSettings == null)
                return null;

            var nextReminderTime = CalculateNextReminderTime(_currentSettings);
            if (nextReminderTime.HasValue)
            {
                var timeUntil = nextReminderTime.Value - DateTime.Now;
                return timeUntil.TotalMilliseconds > 0 ? timeUntil : null;
            }

            return null;
        }

        /// <summary>
        /// Gets the next scheduled reminder time
        /// </summary>
        public DateTime? GetNextReminderTime()
        {
            if (_currentSettings == null)
                return null;

            return CalculateNextReminderTime(_currentSettings);
        }

        /// <summary>
        /// Checks if reminders are currently scheduled
        /// </summary>
        public bool IsScheduled => _reminderTimer != null && _reminderTimer.Enabled;

        /// <summary>
        /// Manually triggers a test reminder (for preview purposes)
        /// </summary>
        public void TriggerTestReminder(ReminderSettings settings)
        {
            TriggerReminder(settings);
        }

        /// <summary>
        /// Handles system time changes (like daylight saving time)
        /// </summary>
        public void HandleSystemTimeChange()
        {
            if (_currentSettings != null)
            {
                LoggingService.LogInfo("System time change detected, rescheduling reminders");
                ScheduleReminder(_currentSettings);
            }
        }

        /// <summary>
        /// Validates that the reminder settings are valid for scheduling
        /// </summary>
        public bool ValidateSchedulingSettings(ReminderSettings settings)
        {
            if (settings == null)
                return false;

            if (string.IsNullOrWhiteSpace(settings.TimesheetUrl))
                return false;

            if (!ValidationHelper.IsValidTimeOfDay(settings.ReminderTime))
                return false;

            if (settings.Frequency == ReminderFrequency.Weekly && !settings.WeeklyDay.HasValue)
                return false;

            return true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed && disposing)
            {
                CancelScheduledReminders();
                _disposed = true;
            }
        }

        /// <summary>
        /// Gets the last used image path for sequential mode
        /// </summary>
        private string? GetLastUsedImagePath()
        {
            return _lastUsedImagePath;
        }

        /// <summary>
        /// Sets the last used image path for sequential mode
        /// </summary>
        private void SetLastUsedImagePath(string? imagePath)
        {
            _lastUsedImagePath = imagePath;
        }

        /// <summary>
        /// Resets the image selection state (useful when settings change)
        /// </summary>
        public void ResetImageSelection()
        {
            _lastUsedImagePath = null;
        }

        ~ReminderScheduler()
        {
            Dispose(false);
        }
    }
}