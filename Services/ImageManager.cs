using TimesheetReminder.Models;
using TimesheetReminder.Utils;

namespace TimesheetReminder.Services
{
    public class ImageManager
    {
        private readonly Random _random;

        public ImageManager()
        {
            _random = new Random();
        }

        /// <summary>
        /// Gets a random image from the provided list of enabled images
        /// </summary>
        public ReminderImage? GetRandomImage(List<ReminderImage> images)
        {
            if (images == null || images.Count == 0)
                return null;

            var enabledImages = images.Where(img => img.IsEnabled && img.IsValid()).ToList();
            
            if (enabledImages.Count == 0)
                return null;

            var randomIndex = _random.Next(enabledImages.Count);
            return enabledImages[randomIndex];
        }

        /// <summary>
        /// Gets the next image in sequence (for non-random mode)
        /// </summary>
        public ReminderImage? GetNextSequentialImage(List<ReminderImage> images, string? lastUsedImagePath = null)
        {
            if (images == null || images.Count == 0)
                return null;

            var enabledImages = images.Where(img => img.IsEnabled && img.IsValid()).ToList();
            
            if (enabledImages.Count == 0)
                return null;

            if (enabledImages.Count == 1)
                return enabledImages[0];

            // If no last used image, return the first one
            if (string.IsNullOrWhiteSpace(lastUsedImagePath))
                return enabledImages[0];

            // Find the last used image and return the next one
            var lastUsedIndex = enabledImages.FindIndex(img => img.FilePath == lastUsedImagePath);
            if (lastUsedIndex >= 0)
            {
                var nextIndex = (lastUsedIndex + 1) % enabledImages.Count;
                return enabledImages[nextIndex];
            }

            // If last used image not found, return the first one
            return enabledImages[0];
        }

        /// <summary>
        /// Gets an image based on the selection mode (random or sequential)
        /// </summary>
        public ReminderImage? GetImageByMode(List<ReminderImage> images, bool useRandom, string? lastUsedImagePath = null)
        {
            return useRandom 
                ? GetRandomImage(images) 
                : GetNextSequentialImage(images, lastUsedImagePath);
        }

        /// <summary>
        /// Validates if the provided file is a valid image file
        /// </summary>
        public bool ValidateImageFile(string filePath)
        {
            return ValidationHelper.IsValidImageFile(filePath);
        }

        /// <summary>
        /// Copies an image file to the application directory
        /// </summary>
        public string CopyImageToAppDirectory(string sourcePath)
        {
            return PathHelper.CopyImageToAppDirectory(sourcePath);
        }

        /// <summary>
        /// Gets the list of supported image file formats
        /// </summary>
        public List<string> GetSupportedImageFormats()
        {
            return ValidationHelper.GetSupportedImageFormats();
        }

        /// <summary>
        /// Gets a file filter string for image files (for use in file dialogs)
        /// </summary>
        public string GetImageFileFilter()
        {
            return ValidationHelper.GetImageFileFilter();
        }

        /// <summary>
        /// Validates if an image can be loaded and displayed
        /// </summary>
        public bool CanLoadImage(string imagePath)
        {
            if (!File.Exists(imagePath))
                return false;

            try
            {
                using var image = Image.FromFile(imagePath);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Gets image dimensions without fully loading the image
        /// </summary>
        public Size GetImageDimensions(string imagePath)
        {
            if (!File.Exists(imagePath))
                return Size.Empty;

            try
            {
                using var image = Image.FromFile(imagePath);
                return new Size(image.Width, image.Height);
            }
            catch
            {
                return Size.Empty;
            }
        }

        /// <summary>
        /// Creates a thumbnail of the image for display in settings
        /// </summary>
        public Image? CreateThumbnail(string imagePath, int maxWidth, int maxHeight)
        {
            if (!File.Exists(imagePath))
                return null;

            try
            {
                using var originalImage = Image.FromFile(imagePath);
                
                // Calculate thumbnail size maintaining aspect ratio
                var ratioX = (double)maxWidth / originalImage.Width;
                var ratioY = (double)maxHeight / originalImage.Height;
                var ratio = Math.Min(ratioX, ratioY);

                var newWidth = (int)(originalImage.Width * ratio);
                var newHeight = (int)(originalImage.Height * ratio);

                var thumbnail = new Bitmap(newWidth, newHeight);
                using var graphics = Graphics.FromImage(thumbnail);
                
                graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                
                graphics.DrawImage(originalImage, 0, 0, newWidth, newHeight);
                
                return thumbnail;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Cleans up orphaned image files that are no longer referenced in settings
        /// </summary>
        public void CleanupOrphanedImages(List<ReminderImage> currentImages)
        {
            try
            {
                var imagesDirectory = PathHelper.GetImagesDirectory();
                var imageFiles = Directory.GetFiles(imagesDirectory);
                var referencedFiles = currentImages.Select(img => img.FilePath).ToHashSet();

                foreach (var file in imageFiles)
                {
                    if (!referencedFiles.Contains(file))
                    {
                        try
                        {
                            File.Delete(file);
                            System.Diagnostics.Debug.WriteLine($"Deleted orphaned image: {file}");
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"Could not delete orphaned image {file}: {ex.Message}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error during image cleanup: {ex.Message}");
            }
        }

        /// <summary>
        /// Creates default sample images for first-time users
        /// </summary>
        public void CreateDefaultSampleImages()
        {
            try
            {
                var imagesDirectory = PathHelper.GetImagesDirectory();
                
                // Create a simple reminder image programmatically
                CreateSampleImage(Path.Combine(imagesDirectory, "default_reminder.png"), 
                    "Don't forget!", Color.LightBlue, Color.DarkBlue);
                
                CreateSampleImage(Path.Combine(imagesDirectory, "urgent_reminder.png"), 
                    "TIMESHEET!", Color.LightCoral, Color.DarkRed);
                
                CreateSampleImage(Path.Combine(imagesDirectory, "friendly_reminder.png"), 
                    "Time to log hours :)", Color.LightGreen, Color.DarkGreen);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error creating sample images: {ex.Message}");
            }
        }

        /// <summary>
        /// Creates a simple text-based reminder image
        /// </summary>
        private void CreateSampleImage(string filePath, string text, Color backgroundColor, Color textColor)
        {
            if (File.Exists(filePath)) return; // Don't overwrite existing files

            try
            {
                const int width = 300;
                const int height = 200;
                
                using var bitmap = new Bitmap(width, height);
                using var graphics = Graphics.FromImage(bitmap);
                
                // Fill background
                graphics.Clear(backgroundColor);
                
                // Draw border
                using var borderPen = new Pen(textColor, 3);
                graphics.DrawRectangle(borderPen, 5, 5, width - 10, height - 10);
                
                // Draw text
                using var font = new Font("Arial", 16, FontStyle.Bold);
                using var brush = new SolidBrush(textColor);
                
                var stringFormat = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                
                graphics.DrawString(text, font, brush, 
                    new RectangleF(0, 0, width, height), stringFormat);
                
                // Save as PNG
                bitmap.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error creating sample image {filePath}: {ex.Message}");
            }
        }

        /// <summary>
        /// Validates and repairs the image collection, removing invalid entries
        /// </summary>
        public List<ReminderImage> ValidateAndRepairImageCollection(List<ReminderImage> images)
        {
            var validImages = new List<ReminderImage>();
            
            foreach (var image in images)
            {
                if (image.IsValid())
                {
                    validImages.Add(image);
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"Removing invalid image: {image.FilePath}");
                }
            }
            
            return validImages;
        }

        /// <summary>
        /// Gets statistics about the image collection
        /// </summary>
        public (int total, int enabled, int valid) GetImageStats(List<ReminderImage> images)
        {
            var total = images.Count;
            var enabled = images.Count(img => img.IsEnabled);
            var valid = images.Count(img => img.IsValid());
            
            return (total, enabled, valid);
        }
    }
}