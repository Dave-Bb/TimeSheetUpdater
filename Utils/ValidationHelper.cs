namespace TimesheetReminder.Utils
{
    public static class ValidationHelper
    {
        /// <summary>
        /// Validates if a URL is properly formatted and uses HTTP/HTTPS
        /// </summary>
        public static bool IsValidUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return false;

            return Uri.TryCreate(url, UriKind.Absolute, out Uri? result) 
                   && (result.Scheme == Uri.UriSchemeHttp || result.Scheme == Uri.UriSchemeHttps);
        }

        /// <summary>
        /// Validates if a file path points to a valid image file
        /// </summary>
        public static bool IsValidImageFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                return false;

            var supportedExtensions = GetSupportedImageFormats();
            var extension = Path.GetExtension(filePath).ToLowerInvariant();
            return supportedExtensions.Contains(extension);
        }

        /// <summary>
        /// Gets the list of supported image file extensions
        /// </summary>
        public static List<string> GetSupportedImageFormats()
        {
            return new List<string> { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };
        }

        /// <summary>
        /// Creates a file filter string for image files (for use in OpenFileDialog)
        /// </summary>
        public static string GetImageFileFilter()
        {
            return "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp|All Files|*.*";
        }

        /// <summary>
        /// Validates if a time span represents a valid time of day (0-24 hours)
        /// </summary>
        public static bool IsValidTimeOfDay(TimeSpan time)
        {
            return time >= TimeSpan.Zero && time < TimeSpan.FromDays(1);
        }
    }
}