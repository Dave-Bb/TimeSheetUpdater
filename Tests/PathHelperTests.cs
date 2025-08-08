using Microsoft.VisualStudio.TestTools.UnitTesting;
using TimesheetReminder.Utils;

namespace TimesheetReminder.Tests
{
    [TestClass]
    public class PathHelperTests
    {
        [TestMethod]
        public void GetAppDataDirectory_ReturnsValidPath()
        {
            // Act
            var appDataDir = PathHelper.GetAppDataDirectory();

            // Assert
            Assert.IsNotNull(appDataDir);
            Assert.IsTrue(Directory.Exists(appDataDir));
            Assert.IsTrue(appDataDir.Contains("TimesheetReminder"));
        }

        [TestMethod]
        public void GetImagesDirectory_ReturnsValidPath()
        {
            // Act
            var imagesDir = PathHelper.GetImagesDirectory();

            // Assert
            Assert.IsNotNull(imagesDir);
            Assert.IsTrue(Directory.Exists(imagesDir));
            Assert.IsTrue(imagesDir.Contains("images"));
        }

        [TestMethod]
        public void GetSettingsFilePath_ReturnsValidPath()
        {
            // Act
            var settingsPath = PathHelper.GetSettingsFilePath();

            // Assert
            Assert.IsNotNull(settingsPath);
            Assert.IsTrue(settingsPath.EndsWith("settings.json"));
        }

        [TestMethod]
        public void CopyImageToAppDirectory_WithValidImage_CopiesSuccessfully()
        {
            // Arrange
            var tempSourceFile = Path.GetTempFileName();
            File.WriteAllText(tempSourceFile, "test image content");

            try
            {
                // Act
                var copiedPath = PathHelper.CopyImageToAppDirectory(tempSourceFile);

                // Assert
                Assert.IsNotNull(copiedPath);
                Assert.IsTrue(File.Exists(copiedPath));
                Assert.IsTrue(copiedPath.Contains(PathHelper.GetImagesDirectory()));

                // Cleanup
                if (File.Exists(copiedPath))
                {
                    File.Delete(copiedPath);
                }
            }
            finally
            {
                if (File.Exists(tempSourceFile))
                {
                    File.Delete(tempSourceFile);
                }
            }
        }

        [TestMethod]
        [ExpectedException(typeof(FileNotFoundException))]
        public void CopyImageToAppDirectory_WithNonExistentFile_ThrowsException()
        {
            // Arrange
            var nonExistentFile = Path.Combine(Path.GetTempPath(), "nonexistent.png");

            // Act
            PathHelper.CopyImageToAppDirectory(nonExistentFile);
        }

        [TestMethod]
        public void CopyImageToAppDirectory_WithDuplicateFileName_CreatesUniqueFileName()
        {
            // Arrange
            var tempSourceFile1 = Path.GetTempFileName();
            var tempSourceFile2 = Path.GetTempFileName();
            
            // Rename files to have the same name
            var testFileName = "duplicate_test.txt";
            var renamedFile1 = Path.Combine(Path.GetDirectoryName(tempSourceFile1)!, testFileName);
            var renamedFile2 = Path.Combine(Path.GetDirectoryName(tempSourceFile2)!, testFileName + "2");
            
            File.Move(tempSourceFile1, renamedFile1);
            File.Move(tempSourceFile2, renamedFile2);
            File.Copy(renamedFile2, renamedFile1.Replace(".txt", "2.txt"));

            try
            {
                // Act
                var copiedPath1 = PathHelper.CopyImageToAppDirectory(renamedFile1);
                var copiedPath2 = PathHelper.CopyImageToAppDirectory(renamedFile1.Replace(".txt", "2.txt"));

                // Assert
                Assert.IsNotNull(copiedPath1);
                Assert.IsNotNull(copiedPath2);
                Assert.AreNotEqual(copiedPath1, copiedPath2);
                Assert.IsTrue(File.Exists(copiedPath1));
                Assert.IsTrue(File.Exists(copiedPath2));

                // Cleanup
                if (File.Exists(copiedPath1)) File.Delete(copiedPath1);
                if (File.Exists(copiedPath2)) File.Delete(copiedPath2);
            }
            finally
            {
                if (File.Exists(renamedFile1)) File.Delete(renamedFile1);
                if (File.Exists(renamedFile1.Replace(".txt", "2.txt"))) File.Delete(renamedFile1.Replace(".txt", "2.txt"));
            }
        }
    }
}