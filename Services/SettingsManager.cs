using Newtonsoft.Json;
using TimesheetReminder.Models;
using TimesheetReminder.Utils;

namespace TimesheetReminder.Services
{
    public class SettingsManager
    {
        private readonly string _settingsFilePath;
        private ReminderSettings? _cachedSettings;

        public SettingsManager()
        {
            _settingsFilePath = PathHelper.GetSettingsFilePath();
        }

        /// <summary>
        /// Loads settings from file or creates default settings if file doesn't exist
        /// </summary>
        public ReminderSettings LoadSettings()
        {
            if (_cachedSettings != null)
                return _cachedSettings;

            try
            {
                if (File.Exists(_settingsFilePath))
                {
                    var json = File.ReadAllText(_settingsFilePath);
                    var settings = JsonConvert.DeserializeObject<ReminderSettings>(json);
                    
                    if (settings != null)
                    {
                        // Validate loaded settings and fix any issues
                        ValidateAndFixSettings(settings);
                        _cachedSettings = settings;
                        return settings;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.HandleSettingsError(ex, "loading");
            }

            // Return default settings if loading failed
            _cachedSettings = CreateDefaultSettings();
            
            // Create sample images for first-time users
            if (_cachedSettings.FirstRun)
            {
                CreateDefaultImages();
            }
            
            return _cachedSettings;
        }

        /// <summary>
        /// Saves settings to file
        /// </summary>
        public void SaveSettings(ReminderSettings settings)
        {
            try
            {
                ValidateAndFixSettings(settings);
                
                var json = JsonConvert.SerializeObject(settings, Formatting.Indented);
                File.WriteAllText(_settingsFilePath, json);
                
                _cachedSettings = settings;
            }
            catch (Exception ex)
            {
                ErrorHandler.HandleSettingsError(ex, "saving");
                throw new InvalidOperationException($"Failed to save settings: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Validates if the provided timesheet URL is properly formatted
        /// </summary>
        public bool ValidateTimesheetUrl(string url)
        {
            return ValidationHelper.IsValidUrl(url);
        }

        /// <summary>
        /// Updates the timesheet URL in settings
        /// </summary>
        public void UpdateTimesheetUrl(string newUrl)
        {
            if (!ValidateTimesheetUrl(newUrl))
                throw new ArgumentException("Invalid URL format", nameof(newUrl));

            var settings = LoadSettings();
            settings.TimesheetUrl = newUrl;
            SaveSettings(settings);
        }

        /// <summary>
        /// Adds a new reminder image to the settings
        /// </summary>
        public void AddReminderImage(string imagePath, string description)
        {
            if (!ValidationHelper.IsValidImageFile(imagePath))
                throw new ArgumentException("Invalid image file", nameof(imagePath));

            var settings = LoadSettings();
            
            // Copy image to app directory
            var copiedImagePath = PathHelper.CopyImageToAppDirectory(imagePath);
            
            var reminderImage = new ReminderImage
            {
                FilePath = copiedImagePath,
                Description = description,
                IsEnabled = true
            };

            settings.ReminderImages.Add(reminderImage);
            SaveSettings(settings);
        }

        /// <summary>
        /// Removes a reminder image from settings and deletes the file
        /// </summary>
        public void RemoveReminderImage(ReminderImage image)
        {
            var settings = LoadSettings();
            
            // Remove from settings
            settings.ReminderImages.Remove(image);
            
            // Delete the file if it exists
            try
            {
                if (File.Exists(image.FilePath))
                {
                    File.Delete(image.FilePath);
                }
            }
            catch (Exception ex)
            {
                LoggingService.LogWarning($"Could not delete image file {image.FilePath}", ex);
            }

            SaveSettings(settings);
        }

        /// <summary>
        /// Updates an existing reminder image
        /// </summary>
        public void UpdateReminderImage(ReminderImage originalImage, string newDescription, bool isEnabled)
        {
            var settings = LoadSettings();
            var existingImage = settings.ReminderImages.FirstOrDefault(img => img.FilePath == originalImage.FilePath);
            
            if (existingImage != null)
            {
                existingImage.Description = newDescription;
                existingImage.IsEnabled = isEnabled;
                SaveSettings(settings);
            }
        }

        /// <summary>
        /// Gets all enabled reminder images
        /// </summary>
        public List<ReminderImage> GetEnabledImages()
        {
            var settings = LoadSettings();
            return settings.ReminderImages.Where(img => img.IsEnabled && img.IsValid()).ToList();
        }

        /// <summary>
        /// Resets settings to default values
        /// </summary>
        public void ResetToDefaults()
        {
            _cachedSettings = CreateDefaultSettings();
            SaveSettings(_cachedSettings);
        }

        /// <summary>
        /// Creates default settings for first-time users
        /// </summary>
        private ReminderSettings CreateDefaultSettings()
        {
            return new ReminderSettings
            {
                TimesheetUrl = string.Empty,
                Frequency = ReminderFrequency.Daily,
                ReminderTime = new TimeSpan(17, 0, 0), // 5:00 PM
                WeeklyDay = null,
                AutoStartEnabled = true,
                FirstRun = true,
                CustomMessage = "Don't forget your timesheet!",
                UseRandomImages = true,
                ReminderImages = new List<ReminderImage>()
            };
        }

        /// <summary>
        /// Validates settings and fixes common issues
        /// </summary>
        private void ValidateAndFixSettings(ReminderSettings settings)
        {
            // Fix null collections
            settings.ReminderImages ??= new List<ReminderImage>();

            // Fix invalid time
            if (!ValidationHelper.IsValidTimeOfDay(settings.ReminderTime))
            {
                settings.ReminderTime = new TimeSpan(17, 0, 0);
            }

            // Fix weekly frequency without day
            if (settings.Frequency == ReminderFrequency.Weekly && !settings.WeeklyDay.HasValue)
            {
                settings.WeeklyDay = DayOfWeek.Friday;
            }

            // Fix empty custom message
            if (string.IsNullOrWhiteSpace(settings.CustomMessage))
            {
                settings.CustomMessage = "Don't forget your timesheet!";
            }

            // Validate and repair image collection
            var imageManager = new ImageManager();
            settings.ReminderImages = imageManager.ValidateAndRepairImageCollection(settings.ReminderImages);
            
            // Clean up orphaned image files
            imageManager.CleanupOrphanedImages(settings.ReminderImages);
        }

        /// <summary>
        /// Creates default sample images for first-time users
        /// </summary>
        private void CreateDefaultImages()
        {
            try
            {
                var imageManager = new ImageManager();
                imageManager.CreateDefaultSampleImages();
                
                // Add the default images to settings
                var imagesDirectory = PathHelper.GetImagesDirectory();
                var defaultImages = new[]
                {
                    new ReminderImage 
                    { 
                        FilePath = Path.Combine(imagesDirectory, "default_reminder.png"),
                        Description = "Default Reminder",
                        IsEnabled = true
                    },
                    new ReminderImage 
                    { 
                        FilePath = Path.Combine(imagesDirectory, "urgent_reminder.png"),
                        Description = "Urgent Reminder",
                        IsEnabled = true
                    },
                    new ReminderImage 
                    { 
                        FilePath = Path.Combine(imagesDirectory, "friendly_reminder.png"),
                        Description = "Friendly Reminder",
                        IsEnabled = true
                    }
                };

                if (_cachedSettings != null)
                {
                    // Only add images that were successfully created
                    foreach (var image in defaultImages)
                    {
                        if (image.IsValid())
                        {
                            _cachedSettings.ReminderImages.Add(image);
                        }
                    }
                    
                    System.Diagnostics.Debug.WriteLine($"Created {_cachedSettings.ReminderImages.Count} default images");
                }
            }
            catch (Exception ex)
            {
                LoggingService.LogError("Failed to create default images", ex);
            }
        }

        /// <summary>
        /// Ensures default images are available for first-time users
        /// </summary>
        public void EnsureDefaultImagesExist()
        {
            var settings = LoadSettings();
            if (settings.ReminderImages.Count == 0)
            {
                CreateDefaultImages();
                SaveSettings(settings);
            }
        }

        /// <summary>
        /// Checks if settings file exists
        /// </summary>
        public bool SettingsFileExists()
        {
            return File.Exists(_settingsFilePath);
        }

        /// <summary>
        /// Gets the path to the settings file
        /// </summary>
        public string GetSettingsFilePath()
        {
            return _settingsFilePath;
        }
    }
}