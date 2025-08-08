using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace TimesheetReminder.Models
{
    public class ReminderSettings
    {
        public string TimesheetUrl { get; set; } = string.Empty;
        
        [JsonConverter(typeof(StringEnumConverter))]
        public ReminderFrequency Frequency { get; set; } = ReminderFrequency.Daily;
        
        public TimeSpan ReminderTime { get; set; } = new TimeSpan(17, 0, 0); // 5:00 PM default
        
        [JsonConverter(typeof(StringEnumConverter))]
        public DayOfWeek? WeeklyDay { get; set; }
        
        public bool AutoStartEnabled { get; set; } = true;
        
        public bool FirstRun { get; set; } = true;
        
        public List<ReminderImage> ReminderImages { get; set; } = new();
        
        public string CustomMessage { get; set; } = "Don't forget your timesheet!";
        
        public bool UseRandomImages { get; set; } = true;

        /// <summary>
        /// Validates the current settings configuration
        /// </summary>
        public bool IsValid()
        {
            // URL validation
            if (string.IsNullOrWhiteSpace(TimesheetUrl) || !IsValidUrl(TimesheetUrl))
                return false;

            // Time validation
            if (ReminderTime < TimeSpan.Zero || ReminderTime >= TimeSpan.FromDays(1))
                return false;

            // Weekly frequency requires a day to be set
            if (Frequency == ReminderFrequency.Weekly && !WeeklyDay.HasValue)
                return false;

            return true;
        }

        /// <summary>
        /// Validates if the provided URL is properly formatted
        /// </summary>
        private bool IsValidUrl(string url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out Uri? result) 
                   && (result.Scheme == Uri.UriSchemeHttp || result.Scheme == Uri.UriSchemeHttps);
        }
    }

    public enum ReminderFrequency
    {
        Daily,
        Weekly
    }
}