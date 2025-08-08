namespace TimesheetReminder.Utils
{
    public static class IconHelper
    {
        /// <summary>
        /// Creates a simple system tray icon from text
        /// </summary>
        public static Icon CreateTextIcon(string text, Font font, Color textColor, Color backgroundColor)
        {
            const int iconSize = 16;
            using var bitmap = new Bitmap(iconSize, iconSize);
            using var graphics = Graphics.FromImage(bitmap);
            
            // Fill background
            graphics.Clear(backgroundColor);
            
            // Draw text
            using var brush = new SolidBrush(textColor);
            var stringFormat = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            
            graphics.DrawString(text, font, brush, 
                new RectangleF(0, 0, iconSize, iconSize), stringFormat);
            
            // Convert to icon
            var hIcon = bitmap.GetHicon();
            return Icon.FromHandle(hIcon);
        }

        /// <summary>
        /// Creates the default application icon
        /// </summary>
        public static Icon CreateDefaultIcon()
        {
            try
            {
                using var font = new Font("Segoe UI", 8, FontStyle.Bold);
                return CreateTextIcon("T", font, Color.White, Color.FromArgb(0, 120, 215));
            }
            catch
            {
                // Fallback to system icon if creation fails
                return SystemIcons.Application;
            }
        }

        /// <summary>
        /// Creates an icon indicating the app is active/scheduled
        /// </summary>
        public static Icon CreateActiveIcon()
        {
            try
            {
                using var font = new Font("Segoe UI", 8, FontStyle.Bold);
                return CreateTextIcon("T", font, Color.White, Color.Green);
            }
            catch
            {
                return SystemIcons.Application;
            }
        }

        /// <summary>
        /// Creates an icon indicating the app has an error or is inactive
        /// </summary>
        public static Icon CreateErrorIcon()
        {
            try
            {
                using var font = new Font("Segoe UI", 8, FontStyle.Bold);
                return CreateTextIcon("!", font, Color.White, Color.Red);
            }
            catch
            {
                return SystemIcons.Error;
            }
        }
    }
}