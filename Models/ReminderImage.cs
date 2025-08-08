namespace TimesheetReminder.Models
{
    public class ReminderImage
    {
        public string FilePath { get; set; } = string.Empty;
        
        public string Description { get; set; } = string.Empty;
        
        public bool IsEnabled { get; set; } = true;

        /// <summary>
        /// Validates if the image file exists and is accessible
        /// </summary>
        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(FilePath) 
                   && File.Exists(FilePath) 
                   && IsValidImageFile(FilePath);
        }

        /// <summary>
        /// Checks if the file has a valid image extension
        /// </summary>
        private bool IsValidImageFile(string filePath)
        {
            var supportedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };
            var extension = Path.GetExtension(filePath).ToLowerInvariant();
            return supportedExtensions.Contains(extension);
        }

        /// <summary>
        /// Gets the display name for the image (filename if no description)
        /// </summary>
        public string DisplayName => !string.IsNullOrWhiteSpace(Description) 
            ? Description 
            : Path.GetFileNameWithoutExtension(FilePath);
    }
}