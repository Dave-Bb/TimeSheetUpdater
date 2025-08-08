using Microsoft.VisualStudio.TestTools.UnitTesting;
using TimesheetReminder.Models;
using TimesheetReminder.Services;

namespace TimesheetReminder.Tests
{
    [TestClass]
    public class ImageManagerTests
    {
        private ImageManager _imageManager = null!;
        private string _testImageDirectory = null!;

        [TestInitialize]
        public void Setup()
        {
            _imageManager = new ImageManager();
            _testImageDirectory = Path.Combine(Path.GetTempPath(), "TimesheetReminderTest_Images_" + Guid.NewGuid().ToString("N")[..8]);
            Directory.CreateDirectory(_testImageDirectory);
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (Directory.Exists(_testImageDirectory))
            {
                Directory.Delete(_testImageDirectory, true);
            }
        }

        [TestMethod]
        public void GetRandomImage_WithEnabledImages_ReturnsRandomImage()
        {
            // Arrange
            var images = new List<ReminderImage>
            {
                CreateTestImage("image1.png", "Image 1", true),
                CreateTestImage("image2.png", "Image 2", true),
                CreateTestImage("image3.png", "Image 3", false) // Disabled
            };

            // Act
            var selectedImage = _imageManager.GetRandomImage(images);

            // Assert
            Assert.IsNotNull(selectedImage);
            Assert.IsTrue(selectedImage.IsEnabled);
            Assert.IsTrue(selectedImage.Description == "Image 1" || selectedImage.Description == "Image 2");
        }

        [TestMethod]
        public void GetRandomImage_WithNoEnabledImages_ReturnsNull()
        {
            // Arrange
            var images = new List<ReminderImage>
            {
                CreateTestImage("image1.png", "Image 1", false),
                CreateTestImage("image2.png", "Image 2", false)
            };

            // Act
            var selectedImage = _imageManager.GetRandomImage(images);

            // Assert
            Assert.IsNull(selectedImage);
        }

        [TestMethod]
        public void GetRandomImage_WithEmptyList_ReturnsNull()
        {
            // Arrange
            var images = new List<ReminderImage>();

            // Act
            var selectedImage = _imageManager.GetRandomImage(images);

            // Assert
            Assert.IsNull(selectedImage);
        }

        [TestMethod]
        public void GetNextSequentialImage_WithMultipleImages_ReturnsNextInSequence()
        {
            // Arrange
            var images = new List<ReminderImage>
            {
                CreateTestImage("image1.png", "Image 1", true),
                CreateTestImage("image2.png", "Image 2", true),
                CreateTestImage("image3.png", "Image 3", true)
            };

            // Act - First call should return first image
            var firstImage = _imageManager.GetNextSequentialImage(images);
            
            // Act - Second call with last used should return second image
            var secondImage = _imageManager.GetNextSequentialImage(images, firstImage?.FilePath);

            // Assert
            Assert.IsNotNull(firstImage);
            Assert.IsNotNull(secondImage);
            Assert.AreEqual("Image 1", firstImage.Description);
            Assert.AreEqual("Image 2", secondImage.Description);
        }

        [TestMethod]
        public void GetNextSequentialImage_WithLastImageInList_WrapsToFirst()
        {
            // Arrange
            var images = new List<ReminderImage>
            {
                CreateTestImage("image1.png", "Image 1", true),
                CreateTestImage("image2.png", "Image 2", true)
            };

            // Act - Get next after last image
            var wrappedImage = _imageManager.GetNextSequentialImage(images, images[1].FilePath);

            // Assert
            Assert.IsNotNull(wrappedImage);
            Assert.AreEqual("Image 1", wrappedImage.Description);
        }

        [TestMethod]
        public void ValidateImageFile_WithValidImagePath_ReturnsTrue()
        {
            // Arrange
            var testImagePath = CreateTestImageFile("test.png");

            // Act
            var result = _imageManager.ValidateImageFile(testImagePath);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void ValidateImageFile_WithNonExistentFile_ReturnsFalse()
        {
            // Arrange
            var nonExistentPath = Path.Combine(_testImageDirectory, "nonexistent.png");

            // Act
            var result = _imageManager.ValidateImageFile(nonExistentPath);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void GetSupportedImageFormats_ReturnsExpectedFormats()
        {
            // Act
            var formats = _imageManager.GetSupportedImageFormats();

            // Assert
            Assert.IsNotNull(formats);
            Assert.IsTrue(formats.Contains(".jpg"));
            Assert.IsTrue(formats.Contains(".png"));
            Assert.IsTrue(formats.Contains(".gif"));
            Assert.IsTrue(formats.Contains(".bmp"));
        }

        [TestMethod]
        public void GetImageStats_WithMixedImages_ReturnsCorrectStats()
        {
            // Arrange
            var images = new List<ReminderImage>
            {
                CreateTestImage("image1.png", "Image 1", true),   // Valid and enabled
                CreateTestImage("image2.png", "Image 2", false),  // Valid but disabled
                new ReminderImage { FilePath = "nonexistent.png", Description = "Invalid", IsEnabled = true } // Invalid
            };

            // Act
            var (total, enabled, valid) = _imageManager.GetImageStats(images);

            // Assert
            Assert.AreEqual(3, total);
            Assert.AreEqual(2, enabled); // Two images are enabled
            Assert.AreEqual(2, valid);   // Two images are valid (files exist)
        }

        [TestMethod]
        public void ValidateAndRepairImageCollection_RemovesInvalidImages()
        {
            // Arrange
            var images = new List<ReminderImage>
            {
                CreateTestImage("image1.png", "Valid Image", true),
                new ReminderImage { FilePath = "nonexistent.png", Description = "Invalid", IsEnabled = true }
            };

            // Act
            var repairedImages = _imageManager.ValidateAndRepairImageCollection(images);

            // Assert
            Assert.AreEqual(1, repairedImages.Count);
            Assert.AreEqual("Valid Image", repairedImages[0].Description);
        }

        private ReminderImage CreateTestImage(string fileName, string description, bool isEnabled)
        {
            var filePath = CreateTestImageFile(fileName);
            return new ReminderImage
            {
                FilePath = filePath,
                Description = description,
                IsEnabled = isEnabled
            };
        }

        private string CreateTestImageFile(string fileName)
        {
            var filePath = Path.Combine(_testImageDirectory, fileName);
            
            // Create a simple test image file
            using var bitmap = new Bitmap(100, 100);
            using var graphics = Graphics.FromImage(bitmap);
            graphics.Clear(Color.Blue);
            bitmap.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);
            
            return filePath;
        }
    }
}