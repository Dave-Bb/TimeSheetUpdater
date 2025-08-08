using TimesheetReminder.Models;
using TimesheetReminder.Services;
using System.Diagnostics;

namespace TimesheetReminder.UI
{
    public partial class ReminderPopup : Form
    {
        private string _timesheetUrl = string.Empty;
        private Button? _openTimesheetButton;
        private Button? _dismissButton;
        private Button? _remindLaterButton;
        private Label? _messageLabel;
        private PictureBox? _imagePictureBox;
        private System.Windows.Forms.Timer? _fadeTimer;
        private double _opacity = 0.0;
        private bool _isClosing = false;

        public ReminderPopup()
        {
            InitializeComponent();
            SetupForm();
            SetupFadeAnimation();
        }

        private void SetupForm()
        {
            // Make the form always on top but not steal focus
            this.TopMost = true;
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Opacity = 0; // Start invisible for fade-in effect
            
            // Handle form activation to prevent stealing focus
            // this.ShowActivated = false; // This property doesn't exist, using ShowWithoutActivation override instead
            
            // Handle escape key to dismiss
            this.KeyPreview = true;
            this.KeyDown += (sender, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                {
                    DismissReminder();
                }
            };
        }

        private void SetupFadeAnimation()
        {
            _fadeTimer = new System.Windows.Forms.Timer
            {
                Interval = 50 // 50ms intervals for smooth animation
            };
            _fadeTimer.Tick += OnFadeTimerTick;
        }

        private void OnFadeTimerTick(object? sender, EventArgs e)
        {
            if (_isClosing)
            {
                // Fade out
                _opacity -= 0.1;
                if (_opacity <= 0)
                {
                    _opacity = 0;
                    _fadeTimer?.Stop();
                    this.Hide();
                    this.Opacity = 0;
                }
                else
                {
                    this.Opacity = _opacity;
                }
            }
            else
            {
                // Fade in
                _opacity += 0.1;
                if (_opacity >= 1.0)
                {
                    _opacity = 1.0;
                    _fadeTimer?.Stop();
                }
                this.Opacity = _opacity;
            }
        }

        public void ShowReminder(string timesheetUrl, string message, ReminderImage? image)
        {
            _timesheetUrl = timesheetUrl;
            
            DisplayCustomMessage(message);
            LoadReminderImage(image?.FilePath);
            
            // Reset animation state
            _isClosing = false;
            _opacity = 0;
            this.Opacity = 0;
            
            this.Show();
            
            // Start fade-in animation
            _fadeTimer?.Start();
            
            // Gentle attention-getting without stealing focus
            this.BringToFront();
            
            // Auto-dismiss after 30 seconds if no interaction
            var autoDismissTimer = new System.Windows.Forms.Timer
            {
                Interval = 30000 // 30 seconds
            };
            autoDismissTimer.Tick += (sender, e) =>
            {
                autoDismissTimer.Stop();
                autoDismissTimer.Dispose();
                if (this.Visible)
                {
                    DismissReminder();
                }
            };
            autoDismissTimer.Start();
        }

        public void OpenTimesheetUrl()
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(_timesheetUrl))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = _timesheetUrl,
                        UseShellExecute = true
                    });
                    DismissReminder();
                }
                else
                {
                    MessageBox.Show("No timesheet URL configured. Please check your settings.", 
                        "No URL", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.HandleUrlError(ex, _timesheetUrl);
            }
        }

        public void DismissReminder()
        {
            if (!_isClosing)
            {
                _isClosing = true;
                _fadeTimer?.Start(); // Start fade-out animation
            }
        }

        public void RemindLater()
        {
            // Dismiss for now - could be enhanced to reschedule for a few minutes later
            DismissReminder();
        }

        public void LoadReminderImage(string? imagePath)
        {
            if (_imagePictureBox == null) return;

            try
            {
                // Dispose previous image
                _imagePictureBox.Image?.Dispose();
                _imagePictureBox.Image = null;

                if (!string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath))
                {
                    // Load and scale image properly
                    using var originalImage = Image.FromFile(imagePath);
                    var scaledImage = ScaleImageToFit(originalImage, _imagePictureBox.Size);
                    _imagePictureBox.Image = scaledImage;
                    _imagePictureBox.SizeMode = PictureBoxSizeMode.CenterImage;
                }
                else
                {
                    // Show a default placeholder if no image
                    _imagePictureBox.Image = CreatePlaceholderImage();
                    _imagePictureBox.SizeMode = PictureBoxSizeMode.CenterImage;
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.HandleImageError(ex, imagePath ?? "unknown");
                _imagePictureBox.Image = CreatePlaceholderImage();
            }
        }

        public void DisplayCustomMessage(string message)
        {
            if (_messageLabel != null)
            {
                _messageLabel.Text = string.IsNullOrWhiteSpace(message) 
                    ? "Don't forget your timesheet!" 
                    : message;
            }
        }

        private Image ScaleImageToFit(Image originalImage, Size targetSize)
        {
            var ratioX = (double)targetSize.Width / originalImage.Width;
            var ratioY = (double)targetSize.Height / originalImage.Height;
            var ratio = Math.Min(ratioX, ratioY);

            var newWidth = (int)(originalImage.Width * ratio);
            var newHeight = (int)(originalImage.Height * ratio);

            var scaledImage = new Bitmap(newWidth, newHeight);
            using var graphics = Graphics.FromImage(scaledImage);
            
            graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
            graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            
            graphics.DrawImage(originalImage, 0, 0, newWidth, newHeight);
            
            return scaledImage;
        }

        private Image CreatePlaceholderImage()
        {
            var placeholder = new Bitmap(200, 100);
            using var graphics = Graphics.FromImage(placeholder);
            
            graphics.Clear(Color.LightGray);
            
            using var font = new Font("Segoe UI", 10);
            using var brush = new SolidBrush(Color.DarkGray);
            
            var text = "📋 Timesheet Reminder";
            var stringFormat = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            
            graphics.DrawString(text, font, brush, 
                new RectangleF(0, 0, placeholder.Width, placeholder.Height), stringFormat);
            
            return placeholder;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form setup
            this.Size = new Size(420, 320);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Text = "Timesheet Reminder";
            this.BackColor = Color.White;

            // Message label
            _messageLabel = new Label
            {
                Text = "Don't forget your timesheet!",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(0, 120, 215),
                Location = new Point(10, 10),
                Size = new Size(380, 50),
                AutoSize = false
            };
            this.Controls.Add(_messageLabel);

            // Image picture box
            _imagePictureBox = new PictureBox
            {
                Size = new Size(350, 150),
                Location = new Point(35, 70),
                SizeMode = PictureBoxSizeMode.CenterImage,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.WhiteSmoke
            };
            this.Controls.Add(_imagePictureBox);

            // Button panel for better layout
            var buttonPanel = new Panel
            {
                Location = new Point(10, 240),
                Size = new Size(380, 50),
                BackColor = Color.Transparent
            };

            // Open timesheet button
            _openTimesheetButton = new Button
            {
                Text = "📊 Open Timesheet",
                Size = new Size(140, 35),
                Location = new Point(20, 10),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            _openTimesheetButton.FlatAppearance.BorderSize = 0;
            _openTimesheetButton.Click += (sender, e) => OpenTimesheetUrl();
            buttonPanel.Controls.Add(_openTimesheetButton);

            // Remind later button
            _remindLaterButton = new Button
            {
                Text = "⏰ Later",
                Size = new Size(80, 35),
                Location = new Point(170, 10),
                Font = new Font("Segoe UI", 9F),
                BackColor = Color.FromArgb(240, 240, 240),
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            _remindLaterButton.FlatAppearance.BorderSize = 1;
            _remindLaterButton.FlatAppearance.BorderColor = Color.LightGray;
            _remindLaterButton.Click += (sender, e) => RemindLater();
            buttonPanel.Controls.Add(_remindLaterButton);

            // Dismiss button
            _dismissButton = new Button
            {
                Text = "✖ Dismiss",
                Size = new Size(80, 35),
                Location = new Point(260, 10),
                Font = new Font("Segoe UI", 9F),
                BackColor = Color.FromArgb(240, 240, 240),
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            _dismissButton.FlatAppearance.BorderSize = 1;
            _dismissButton.FlatAppearance.BorderColor = Color.LightGray;
            _dismissButton.Click += (sender, e) => DismissReminder();
            buttonPanel.Controls.Add(_dismissButton);

            this.Controls.Add(buttonPanel);

            this.ResumeLayout(false);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _fadeTimer?.Stop();
                _fadeTimer?.Dispose();
                _imagePictureBox?.Image?.Dispose();
            }
            base.Dispose(disposing);
        }

        // Override to prevent the form from stealing focus
        protected override bool ShowWithoutActivation => true;
    }
}