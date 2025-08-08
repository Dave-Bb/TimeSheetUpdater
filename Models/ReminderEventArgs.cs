namespace TimesheetReminder.Models
{
    public class ReminderEventArgs : EventArgs
    {
        public string TimesheetUrl { get; }
        public string CustomMessage { get; }
        public ReminderImage? SelectedImage { get; }
        public DateTime TriggeredAt { get; }

        public ReminderEventArgs(string timesheetUrl, string customMessage, ReminderImage? selectedImage = null)
        {
            TimesheetUrl = timesheetUrl;
            CustomMessage = customMessage;
            SelectedImage = selectedImage;
            TriggeredAt = DateTime.Now;
        }
    }
}