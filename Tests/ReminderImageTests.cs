using Microsoft.VisualStudio.TestTools.UnitTesting;
using TimesheetReminder.Models;

namespace TimesheetReminder.Tests
{
    [TestClass]
    public class ReminderImageTests
    {
        private string _testImageDirectory = null!;

        [TestInitialize]
        public void Setup()
        {
            _testImageDirectory = Path.Combine(Path.GetTempPath(), "TimesheetReminderTest_ReminderImage_" + Guid.NewGuid().ToString("N")[..8]);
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
        public void IsValid_WithValidImageFile_ReturnsTrue()
        {
            // Arrange
            var testImagePath = CreateTestImageFile("test.png");
            var reminderImage = new ReminderImage
            {
                FilePath = testImagePath,
                Description = "Test Image",
                IsEnabled = true
            };

            // Act
            var result = reminderImage.IsValid();

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void IsValid_WithNonExistentFile_ReturnsFalse()
        {
            // Arrange
            var reminderImage = new ReminderImage
            {
                FilePath = Path.Combine(_testImageDirectory, "nonexistent.png"),
                Description = "Test Image",
                IsEnabled = true
            };

            // Act
            var result = reminderImage.IsValid();

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void IsValid_WithInvalidExtension_ReturnsFalse()
        {
            // Arrange
            var testFilePath = Path.Combine(_testImageDirectory, "test.txt");
            File.WriteAllText(testFilePath, "not an image");
            
            var reminderImage = new ReminderImage
            {
                FilePath = testFilePath,
                Description = "Test File",
                IsEnabled = true
            };

            // Act
            var result = reminderImage.IsValid();

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void IsValid_WithEmptyFilePath_ReturnsFalse()
        {
            // Arrange
            var reminderImage = new ReminderImage
            {
                FilePath = "",
                Description = "Test Image",
                IsEnabled = true
            };

            // Act
            var result = reminderImage.IsValid();

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void DisplayName_WithDescription_ReturnsDescription()
        {
            // Arrange
            var reminderImage = new ReminderImage
            {
                FilePath = "C:\\test\\image.png",
                Description = "My Custom Description",
                IsEnabled = true
            };

            // Act
            var displayName = reminderImage.DisplayName;

            // Assert
            Assert.AreEqual("My Custom Description", displayName);
        }

        [TestMethod]
        public void DisplayName_WithoutDescription_ReturnsFileName()
        {
            // Arrange
            var reminderImage = new ReminderImage
            {
                FilePath = "C:\\test\\my_image.png",
                Description = "",
                IsEnabled = true
            };

            // Act
            var displayName = reminderImage.DisplayName;

            // Assert
            Assert.AreEqual("my_image", displayName);
        }

        [TestMethod]
        public void DisplayName_WithNullDescription_ReturnsFileName()
        {
            // Arrange
            var reminderImage = new ReminderImage
            {
                FilePath = "C:\\test\\another_image.jpg",
                Description = null!,
                IsEnabled = true
            };

            // Act
            var displayName = reminderImage.DisplayName;

            // Assert
            Assert.AreEqual("another_image", displayName);
        }

        [TestMethod]
        public void Constructor_SetsDefaultValues()
        {
            // Act
            var reminderImage = new ReminderImage();

            // Assert
            Assert.AreEqual(string.Empty, reminderImage.FilePath);
            Assert.AreEqual(string.Empty, reminderImage.Description);
            Assert.IsTrue(reminderImage.IsEnabled);
        }

        private string CreateTestImageFile(string fileName)
        {
            var filePath = Path.Combine(_testImageDirectory, fileName);
            
            // Create a simple test image file
            using var bitmap = new Bitmap(50, 50);
            using var graphics = Graphics.FromImage(bitmap);
            graphics.Clear(Color.Red);
            bitmap.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);
            
            return filePath;
        }
    }
}