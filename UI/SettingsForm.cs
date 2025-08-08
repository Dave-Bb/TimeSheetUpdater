using TimesheetReminder.Models;
using TimesheetReminder.Services;
using TimesheetReminder.Utils;
using Microsoft.Win32;

namespace TimesheetReminder.UI
{
    public partial class SettingsForm : Form
    {
        private readonly SettingsManager _settingsManager;
        private readonly ImageManager _imageManager;
        private ReminderSettings _currentSettings = null!;

        // UI Controls
        private TabControl? _tabControl;
        private TextBox? _timesheetUrlTextBox;
        private ComboBox? _frequencyComboBox;
        private DateTimePicker? _timeTimePicker;
        private ComboBox? _weeklyDayComboBox;
        private CheckBox? _autoStartCheckBox;
        private TextBox? _customMessageTextBox;
        private CheckBox? _useRandomImagesCheckBox;
        private ListBox? _imagesListBox;
        private Button? _addImageButton;
        private Button? _removeImageButton;
        private Button? _previewButton;
        private Button? _saveButton;
        private Button? _cancelButton;

        public SettingsForm(SettingsManager settingsManager)
        {
            _settingsManager = settingsManager ?? throw new ArgumentNullException(nameof(settingsManager));
            _imageManager = new ImageManager();
            InitializeComponent();
            LoadCurrentSettings();
        }

        public void LoadCurrentSettings()
        {
            try
            {
                _currentSettings = _settingsManager.LoadSettings();
                PopulateUIFromSettings();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading settings: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateUIFromSettings()
        {
            if (_timesheetUrlTextBox != null)
                _timesheetUrlTextBox.Text = _currentSettings.TimesheetUrl;

            if (_frequencyComboBox != null)
                _frequencyComboBox.SelectedItem = _currentSettings.Frequency.ToString();

            if (_timeTimePicker != null)
                _timeTimePicker.Value = DateTime.Today.Add(_currentSettings.ReminderTime);

            if (_weeklyDayComboBox != null && _currentSettings.WeeklyDay.HasValue)
                _weeklyDayComboBox.SelectedItem = _currentSettings.WeeklyDay.Value.ToString();

            if (_autoStartCheckBox != null)
                _autoStartCheckBox.Checked = _currentSettings.AutoStartEnabled;

            if (_customMessageTextBox != null)
                _customMessageTextBox.Text = _currentSettings.CustomMessage;

            if (_useRandomImagesCheckBox != null)
                _useRandomImagesCheckBox.Checked = _currentSettings.UseRandomImages;

            RefreshImagesList();
            UpdateFrequencyControls();
        }

        private void RefreshImagesList()
        {
            if (_imagesListBox == null) return;

            _imagesListBox.Items.Clear();
            for (int i = 0; i < _currentSettings.ReminderImages.Count; i++)
            {
                var image = _currentSettings.ReminderImages[i];
                var status = image.IsEnabled ? "✓" : "✗";
                var valid = image.IsValid() ? "" : " (Invalid)";
                var displayText = $"{status} {image.DisplayName}{valid}";
                _imagesListBox.Items.Add(displayText);
            }

            // Show image statistics
            var stats = _imageManager.GetImageStats(_currentSettings.ReminderImages);
            var statsText = $"Images: {stats.total} total, {stats.enabled} enabled, {stats.valid} valid";
            
            // Update a status label if we have one
            UpdateImageStatsDisplay(statsText);
        }

        private void UpdateImageStatsDisplay(string statsText)
        {
            // This will be used to show image statistics in the UI
            System.Diagnostics.Debug.WriteLine(statsText);
        }

        public void SaveSettings()
        {
            try
            {
                if (!ValidateInputs()) return;

                UpdateSettingsFromUI();
                _settingsManager.SaveSettings(_currentSettings);
                
                // Update auto-start registry if needed
                UpdateAutoStartRegistry();
                
                MessageBox.Show("Settings saved successfully!", "Settings", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving settings: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateSettingsFromUI()
        {
            if (_timesheetUrlTextBox != null)
                _currentSettings.TimesheetUrl = _timesheetUrlTextBox.Text.Trim();

            if (_frequencyComboBox != null && Enum.TryParse<ReminderFrequency>(_frequencyComboBox.SelectedItem?.ToString(), out var frequency))
                _currentSettings.Frequency = frequency;

            if (_timeTimePicker != null)
                _currentSettings.ReminderTime = _timeTimePicker.Value.TimeOfDay;

            if (_weeklyDayComboBox != null && Enum.TryParse<DayOfWeek>(_weeklyDayComboBox.SelectedItem?.ToString(), out var weeklyDay))
                _currentSettings.WeeklyDay = weeklyDay;

            if (_autoStartCheckBox != null)
                _currentSettings.AutoStartEnabled = _autoStartCheckBox.Checked;

            if (_customMessageTextBox != null)
                _currentSettings.CustomMessage = _customMessageTextBox.Text.Trim();

            if (_useRandomImagesCheckBox != null)
                _currentSettings.UseRandomImages = _useRandomImagesCheckBox.Checked;

            _currentSettings.FirstRun = false;
        }

        public bool ValidateInputs()
        {
            // Validate timesheet URL
            if (_timesheetUrlTextBox != null && !_settingsManager.ValidateTimesheetUrl(_timesheetUrlTextBox.Text.Trim()))
            {
                MessageBox.Show("Please enter a valid timesheet URL (must start with http:// or https://)", 
                    "Invalid URL", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _tabControl?.SelectTab(0); // Switch to General tab
                _timesheetUrlTextBox.Focus();
                return false;
            }

            // Validate weekly day selection
            if (_frequencyComboBox?.SelectedItem?.ToString() == "Weekly" && 
                _weeklyDayComboBox?.SelectedItem == null)
            {
                MessageBox.Show("Please select a day of the week for weekly reminders.", 
                    "Missing Day Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _tabControl?.SelectTab(0); // Switch to General tab
                _weeklyDayComboBox?.Focus();
                return false;
            }

            // Validate custom message
            if (_customMessageTextBox != null && string.IsNullOrWhiteSpace(_customMessageTextBox.Text))
            {
                MessageBox.Show("Please enter a custom reminder message.", 
                    "Missing Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _tabControl?.SelectTab(1); // Switch to Images & Messages tab
                _customMessageTextBox.Focus();
                return false;
            }

            return true;
        }

        public void ManageReminderImages()
        {
            if (_imagesListBox?.SelectedIndex >= 0 && _imagesListBox.SelectedIndex < _currentSettings.ReminderImages.Count)
            {
                var selectedImage = _currentSettings.ReminderImages[_imagesListBox.SelectedIndex];
                // Toggle enabled state
                selectedImage.IsEnabled = !selectedImage.IsEnabled;
                RefreshImagesList();
            }
        }

        public void PreviewReminderPopup()
        {
            try
            {
                UpdateSettingsFromUI();
                
                ReminderImage? selectedImage = null;
                
                if (_currentSettings.UseRandomImages)
                {
                    selectedImage = _imageManager.GetRandomImage(_currentSettings.ReminderImages);
                }
                else
                {
                    // Use the first enabled image if not using random selection
                    selectedImage = _currentSettings.ReminderImages.FirstOrDefault(img => img.IsEnabled && img.IsValid());
                }
                
                using var reminderPopup = new ReminderPopup();
                reminderPopup.ShowReminder(_currentSettings.TimesheetUrl, _currentSettings.CustomMessage, selectedImage);
                
                // Show a message about the image selection mode
                var imageInfo = selectedImage != null 
                    ? $"Showing image: {selectedImage.DisplayName}" 
                    : "No images available";
                    
                var modeInfo = _currentSettings.UseRandomImages 
                    ? "Random image mode enabled" 
                    : "Sequential image mode";
                    
                System.Diagnostics.Debug.WriteLine($"Preview: {imageInfo} ({modeInfo})");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error showing preview: {ex.Message}", "Preview Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void BrowseForImages()
        {
            using var openFileDialog = new OpenFileDialog
            {
                Title = "Select Reminder Images",
                Filter = _imageManager.GetImageFileFilter(),
                Multiselect = true
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                foreach (var fileName in openFileDialog.FileNames)
                {
                    try
                    {
                        var description = Path.GetFileNameWithoutExtension(fileName);
                        _settingsManager.AddReminderImage(fileName, description);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error adding image {Path.GetFileName(fileName)}: {ex.Message}", 
                            "Image Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                
                // Reload settings and refresh UI
                LoadCurrentSettings();
            }
        }

        public void UpdateTimesheetUrl()
        {
            // This method is called when the URL textbox changes
            // Real-time validation could be added here
        }

        private void UpdateFrequencyControls()
        {
            if (_frequencyComboBox?.SelectedItem?.ToString() == "Weekly")
            {
                if (_weeklyDayComboBox != null)
                    _weeklyDayComboBox.Enabled = true;
            }
            else
            {
                if (_weeklyDayComboBox != null)
                {
                    _weeklyDayComboBox.Enabled = false;
                    _weeklyDayComboBox.SelectedIndex = -1;
                }
            }
        }

        private void UpdateAutoStartRegistry()
        {
            try
            {
                const string keyName = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
                const string valueName = "TimesheetReminder";
                
                using var key = Registry.CurrentUser.OpenSubKey(keyName, true);
                if (key != null)
                {
                    if (_currentSettings.AutoStartEnabled)
                    {
                        var exePath = Application.ExecutablePath;
                        key.SetValue(valueName, exePath);
                    }
                    else
                    {
                        key.DeleteValue(valueName, false);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating auto-start registry: {ex.Message}");
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form setup
            this.Size = new Size(600, 500);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Timesheet Reminder Settings";

            // Tab control
            _tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(10)
            };

            // General Tab
            var generalTab = new TabPage("General");
            CreateGeneralTab(generalTab);
            _tabControl.TabPages.Add(generalTab);

            // Images & Messages Tab
            var imagesTab = new TabPage("Images & Messages");
            CreateImagesTab(imagesTab);
            _tabControl.TabPages.Add(imagesTab);

            // Advanced Tab
            var advancedTab = new TabPage("Advanced");
            CreateAdvancedTab(advancedTab);
            _tabControl.TabPages.Add(advancedTab);

            this.Controls.Add(_tabControl);

            // Bottom buttons panel
            var buttonPanel = new Panel
            {
                Height = 50,
                Dock = DockStyle.Bottom
            };

            _saveButton = new Button
            {
                Text = "Save",
                Size = new Size(80, 30),
                Location = new Point(430, 10),
                DialogResult = DialogResult.OK
            };
            _saveButton.Click += (s, e) => SaveSettings();

            _cancelButton = new Button
            {
                Text = "Cancel",
                Size = new Size(80, 30),
                Location = new Point(520, 10),
                DialogResult = DialogResult.Cancel
            };
            _cancelButton.Click += (s, e) => this.Close();

            buttonPanel.Controls.Add(_saveButton);
            buttonPanel.Controls.Add(_cancelButton);
            this.Controls.Add(buttonPanel);

            this.ResumeLayout(false);
        }

        private void CreateGeneralTab(TabPage tab)
        {
            // Timesheet URL
            var urlLabel = new Label { Text = "Timesheet URL:", Location = new Point(20, 20), Size = new Size(100, 23) };
            _timesheetUrlTextBox = new TextBox { Location = new Point(130, 20), Size = new Size(400, 23) };
            _timesheetUrlTextBox.TextChanged += (s, e) => UpdateTimesheetUrl();

            // Frequency
            var frequencyLabel = new Label { Text = "Frequency:", Location = new Point(20, 60), Size = new Size(100, 23) };
            _frequencyComboBox = new ComboBox 
            { 
                Location = new Point(130, 60), 
                Size = new Size(150, 23),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _frequencyComboBox.Items.AddRange(new[] { "Daily", "Weekly" });
            _frequencyComboBox.SelectedIndexChanged += (s, e) => UpdateFrequencyControls();

            // Time
            var timeLabel = new Label { Text = "Reminder Time:", Location = new Point(20, 100), Size = new Size(100, 23) };
            _timeTimePicker = new DateTimePicker 
            { 
                Location = new Point(130, 100), 
                Size = new Size(150, 23),
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true
            };

            // Weekly day
            var dayLabel = new Label { Text = "Day of Week:", Location = new Point(20, 140), Size = new Size(100, 23) };
            _weeklyDayComboBox = new ComboBox 
            { 
                Location = new Point(130, 140), 
                Size = new Size(150, 23),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _weeklyDayComboBox.Items.AddRange(Enum.GetNames(typeof(DayOfWeek)));

            // Auto-start
            _autoStartCheckBox = new CheckBox 
            { 
                Text = "Start automatically with Windows", 
                Location = new Point(20, 180), 
                Size = new Size(250, 23) 
            };

            tab.Controls.AddRange(new Control[] 
            { 
                urlLabel, _timesheetUrlTextBox, 
                frequencyLabel, _frequencyComboBox,
                timeLabel, _timeTimePicker,
                dayLabel, _weeklyDayComboBox,
                _autoStartCheckBox
            });
        }

        private void CreateImagesTab(TabPage tab)
        {
            // Custom message
            var messageLabel = new Label { Text = "Custom Message:", Location = new Point(20, 20), Size = new Size(100, 23) };
            _customMessageTextBox = new TextBox 
            { 
                Location = new Point(20, 50), 
                Size = new Size(500, 60),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };

            // Random images checkbox
            _useRandomImagesCheckBox = new CheckBox 
            { 
                Text = "Use random images for variety", 
                Location = new Point(20, 130), 
                Size = new Size(200, 23) 
            };
            _useRandomImagesCheckBox.CheckedChanged += (s, e) => UpdateImageModeDescription();

            // Images list
            var imagesLabel = new Label { Text = "Reminder Images (double-click to toggle):", Location = new Point(20, 160), Size = new Size(250, 23) };
            _imagesListBox = new ListBox 
            { 
                Location = new Point(20, 190), 
                Size = new Size(400, 120) 
            };
            _imagesListBox.DoubleClick += (s, e) => ManageReminderImages();

            // Image statistics label
            var statsLabel = new Label 
            { 
                Text = "Images: 0 total, 0 enabled", 
                Location = new Point(20, 320), 
                Size = new Size(300, 23),
                ForeColor = Color.Gray
            };

            // Image buttons
            _addImageButton = new Button 
            { 
                Text = "Add Images", 
                Location = new Point(440, 190), 
                Size = new Size(100, 30) 
            };
            _addImageButton.Click += (s, e) => BrowseForImages();

            _removeImageButton = new Button 
            { 
                Text = "Remove", 
                Location = new Point(440, 230), 
                Size = new Size(100, 30) 
            };
            _removeImageButton.Click += (s, e) => RemoveSelectedImage();

            var toggleButton = new Button 
            { 
                Text = "Toggle", 
                Location = new Point(440, 270), 
                Size = new Size(100, 30) 
            };
            toggleButton.Click += (s, e) => ManageReminderImages();

            _previewButton = new Button 
            { 
                Text = "Preview", 
                Location = new Point(440, 310), 
                Size = new Size(100, 30) 
            };
            _previewButton.Click += (s, e) => PreviewReminderPopup();

            // Image mode description
            var modeDescriptionLabel = new Label 
            { 
                Text = "Random mode: A different image will be shown each time",
                Location = new Point(230, 130),
                Size = new Size(300, 23),
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 8F, FontStyle.Italic)
            };

            // Help text
            var helpLabel = new Label 
            { 
                Text = "Tip: Add funny images to make reminders more engaging!\nSupported formats: JPG, PNG, GIF, BMP",
                Location = new Point(20, 350),
                Size = new Size(500, 40),
                ForeColor = Color.Gray
            };

            tab.Controls.AddRange(new Control[] 
            { 
                messageLabel, _customMessageTextBox,
                _useRandomImagesCheckBox, modeDescriptionLabel,
                imagesLabel, _imagesListBox, statsLabel,
                _addImageButton, _removeImageButton, toggleButton, _previewButton,
                helpLabel
            });
        }

        private void CreateAdvancedTab(TabPage tab)
        {
            var infoLabel = new Label 
            { 
                Text = "Advanced settings and debugging options will be added here in future versions.",
                Location = new Point(20, 20),
                Size = new Size(500, 60),
                AutoSize = false
            };

            tab.Controls.Add(infoLabel);
        }

        private void RemoveSelectedImage()
        {
            if (_imagesListBox?.SelectedIndex >= 0 && _imagesListBox.SelectedIndex < _currentSettings.ReminderImages.Count)
            {
                var selectedImage = _currentSettings.ReminderImages[_imagesListBox.SelectedIndex];
                
                var result = MessageBox.Show($"Remove image '{selectedImage.DisplayName}'?", 
                    "Confirm Removal", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                
                if (result == DialogResult.Yes)
                {
                    _settingsManager.RemoveReminderImage(selectedImage);
                    LoadCurrentSettings();
                }
            }
        }

        private void UpdateImageModeDescription()
        {
            // Find the mode description label and update its text
            var modeLabel = this.Controls.OfType<TabControl>().FirstOrDefault()
                ?.TabPages[1]?.Controls.OfType<Label>()
                .FirstOrDefault(l => l.Font.Italic);

            if (modeLabel != null && _useRandomImagesCheckBox != null)
            {
                if (_useRandomImagesCheckBox.Checked)
                {
                    modeLabel.Text = "Random mode: A different image will be shown each time";
                    modeLabel.ForeColor = Color.Green;
                }
                else
                {
                    modeLabel.Text = "Sequential mode: Images will be shown in order";
                    modeLabel.ForeColor = Color.Blue;
                }
            }
        }
    }
}