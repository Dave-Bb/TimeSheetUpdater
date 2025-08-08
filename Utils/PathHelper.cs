namespace TimesheetReminder.Utils
{
    public static class PathHelper
    {
        /// <summary>
        /// Gets the application data directory for storing settings and images
        /// </summary>
        public static string GetAppDataDirectory()
        {
            var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var appDirectory = Path.Combine(appDataPath, "TimesheetReminder");
            
            // Ensure directory exists
            if (!Directory.Exists(appDirectory))
            {
                Directory.CreateDirectory(appDirectory);
            }
            
            return appDirectory;
        }

        /// <summary>
        /// Gets the images directory for storing reminder images
        /// </summary>
        public static string GetImagesDirectory()
        {
            var imagesPath = Path.Combine(GetAppDataDirectory(), "images");
            
            // Ensure directory exists
            if (!Directory.Exists(imagesPath))
            {
                Directory.CreateDirectory(imagesPath);
            }
            
            return imagesPath;
        }

        /// <summary>
        /// Gets the full path to the settings file
        /// </summary>
        public static string GetSettingsFilePath()
        {
            return Path.Combine(GetAppDataDirectory(), "settings.json");
        }

        /// <summary>
        /// Copies an image file to the application images directory
        /// </summary>
        public static string CopyImageToAppDirectory(string sourceImagePath)
        {
            if (!File.Exists(sourceImagePath))
                throw new FileNotFoundException("Source image file not found", sourceImagePath);

            var fileName = Path.GetFileName(sourceImagePath);
            var destinationPath = Path.Combine(GetImagesDirectory(), fileName);
            
            // Handle duplicate filenames by adding a number suffix
            var counter = 1;
            var originalDestination = destinationPath;
            while (File.Exists(destinationPath))
            {
                var nameWithoutExtension = Path.GetFileNameWithoutExtension(originalDestination);
                var extension = Path.GetExtension(originalDestination);
                var newFileName = $"{nameWithoutExtension}_{counter}{extension}";
                destinationPath = Path.Combine(GetImagesDirectory(), newFileName);
                counter++;
            }
            
            File.Copy(sourceImagePath, destinationPath);
            return destinationPath;
        }
    }
}