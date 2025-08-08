using TimesheetReminder.Models;
using TimesheetReminder.Services;
using TimesheetReminder.Utils;

namespace TimesheetReminder.UI
{
    public partial class FirstRunWizard : Form
    {
        private readonly SettingsManager _settingsManager;
        private ReminderSettings _settings;
        
        // UI Controls
        private Label? _welcomeLabel;
        private Label? _descriptionLabel;
        private Label? _urlLabel;
        private TextBox? _urlTextBox;
        private Label? _frequencyLabel;
        private ComboBox? _frequencyComboBox;
        private Label? _timeLabel;
        private DateTimePicker? _timeTimePicker;
        private Label? _dayLabel;
        private ComboBox? _dayComboBox;
        private CheckBox? _autoStartCheckBox;
        private Button? _finishButton;
        private Button? _cancelButton;

        public FirstRunWizard(SettingsManager settingsManager)
        {
            _settingsManager = settingsManager ?? throw new ArgumentNullException(nameof(settingsManager));
            _settings = _settingsManager.LoadSettings();
            
            InitializeComponent();
            LoadDefaultValues();
        }

        private void LoadDefaultValues()
        {
            if (_urlTextBox != null)
                _urlTextBox.Text = _settings.TimesheetUrl;

            if (_frequencyComboBox != null)
            {
                _frequencyComboBox.SelectedItem = _settings.Frequency.ToString();
                UpdateFrequencyControls();
            }

            if (_timeTimePicker != null)
                _timeTimePicker.Value = DateTime.Today.Add(_settings.ReminderTime);

            if (_dayComboBox != null && _settings.WeeklyDay.HasValue)
                _dayComboBox.SelectedItem = _settings.WeeklyDay.Value.ToString();

            if (_autoStartCheckBox != null)
                _autoStartCheckBox.Checked = _settings.AutoStartEnabled;
        }

        private void UpdateFrequencyControls()
        {
            var isWeekly = _frequencyComboBox?.SelectedItem?.ToString() == "Weekly";
            
            if (_dayLabel != null)
                _dayLabel.Visible = isWeekly;
            
            if (_dayComboBox != null)
            {
                _dayComboBox.Visible = isWeekly;
                _dayComboBox.Enabled = isWeekly;
                
                if (isWeekly && _dayComboBox.SelectedIndex < 0)
                    _dayComboBox.SelectedItem = "Friday";
            }
        }

        private bool ValidateInputs()
        {
            // Validate URL
            if (_urlTextBox != null && !_settingsManager.ValidateTimesheetUrl(_urlTextBox.Text.Trim()))
            {
                MessageBox.Show("Please enter a valid timesheet URL (must start with http:// or https://)", 
                    "Invalid URL", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _urlTextBox.Focus();
                return false;
            }

            // Validate weekly day selection
            if (_frequencyComboBox?.SelectedItem?.ToString() == "Weekly" && 
                _dayComboBox?.SelectedItem == null)
            {
                MessageBox.Show("Please select a day of the week for weekly reminders.", 
                    "Missing Day Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _dayComboBox?.Focus();
                return false;
            }

            return true;
        }

        private void SaveSettings()
        {
            if (_urlTextBox != null)
                _settings.TimesheetUrl = _urlTextBox.Text.Trim();

            if (_frequencyComboBox != null && Enum.TryParse<ReminderFrequency>(_frequencyComboBox.SelectedItem?.ToString(), out var frequency))
                _settings.Frequency = frequency;

            if (_timeTimePicker != null)
                _settings.ReminderTime = _timeTimePicker.Value.TimeOfDay;

            if (_dayComboBox != null && Enum.TryParse<DayOfWeek>(_dayComboBox.SelectedItem?.ToString(), out var weeklyDay))
                _settings.WeeklyDay = weeklyDay;

            if (_autoStartCheckBox != null)
                _settings.AutoStartEnabled = _autoStartCheckBox.Checked;

            _settings.FirstRun = false;

            _settingsManager.SaveSettings(_settings);
        }

        private void OnFinishClick(object? sender, EventArgs e)
        {
            if (ValidateInputs())
            {
                try
                {
                    SaveSettings();
                    
                    MessageBox.Show("Welcome to Timesheet Reminder!\n\n" +
                        "Your reminders are now configured and active. " +
                        "You can access settings anytime by right-clicking the system tray icon.",
                        "Setup Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error saving settings: {ex.Message}", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void OnCancelClick(object? sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to cancel setup?\n\n" +
                "You can configure reminders later by right-clicking the system tray icon.",
                "Cancel Setup", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form setup
            this.Size = new Size(500, 450);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Timesheet Reminder - First Time Setup";
            this.BackColor = Color.White;

            // Welcome label
            _welcomeLabel = new Label
            {
                Text = "Welcome to Timesheet Reminder! 🎉",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 120, 215),
                Location = new Point(20, 20),
                Size = new Size(450, 35),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(_welcomeLabel);

            // Description label
            _descriptionLabel = new Label
            {
                Text = "Let's set up your timesheet reminders so you never forget to log your hours again!",
                Font = new Font("Segoe UI", 10F),
                Location = new Point(20, 65),
                Size = new Size(450, 40),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.Gray
            };
            this.Controls.Add(_descriptionLabel);

            // URL section
            _urlLabel = new Label
            {
                Text = "Timesheet URL (Google Sheets, etc.):",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(30, 120),
                Size = new Size(250, 20)
            };
            this.Controls.Add(_urlLabel);

            _urlTextBox = new TextBox
            {
                Location = new Point(30, 145),
                Size = new Size(430, 25),
                Font = new Font("Segoe UI", 9F),
                PlaceholderText = "https://docs.google.com/spreadsheets/d/your-sheet-id"
            };
            this.Controls.Add(_urlTextBox);

            // Frequency section
            _frequencyLabel = new Label
            {
                Text = "Reminder Frequency:",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(30, 185),
                Size = new Size(150, 20)
            };
            this.Controls.Add(_frequencyLabel);

            _frequencyComboBox = new ComboBox
            {
                Location = new Point(30, 210),
                Size = new Size(120, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9F)
            };
            _frequencyComboBox.Items.AddRange(new[] { "Daily", "Weekly" });
            _frequencyComboBox.SelectedIndex = 0;
            _frequencyComboBox.SelectedIndexChanged += (s, e) => UpdateFrequencyControls();
            this.Controls.Add(_frequencyComboBox);

            // Time section
            _timeLabel = new Label
            {
                Text = "Reminder Time:",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(170, 185),
                Size = new Size(100, 20)
            };
            this.Controls.Add(_timeLabel);

            _timeTimePicker = new DateTimePicker
            {
                Location = new Point(170, 210),
                Size = new Size(100, 25),
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true,
                Font = new Font("Segoe UI", 9F)
            };
            this.Controls.Add(_timeTimePicker);

            // Day section (for weekly)
            _dayLabel = new Label
            {
                Text = "Day of Week:",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(290, 185),
                Size = new Size(100, 20),
                Visible = false
            };
            this.Controls.Add(_dayLabel);

            _dayComboBox = new ComboBox
            {
                Location = new Point(290, 210),
                Size = new Size(100, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9F),
                Visible = false
            };
            _dayComboBox.Items.AddRange(Enum.GetNames(typeof(DayOfWeek)));
            this.Controls.Add(_dayComboBox);

            // Auto-start checkbox
            _autoStartCheckBox = new CheckBox
            {
                Text = "Start automatically with Windows (recommended)",
                Location = new Point(30, 260),
                Size = new Size(350, 25),
                Font = new Font("Segoe UI", 9F),
                Checked = true
            };
            this.Controls.Add(_autoStartCheckBox);

            // Info panel
            var infoPanel = new Panel
            {
                Location = new Point(30, 300),
                Size = new Size(430, 80),
                BackColor = Color.FromArgb(240, 248, 255),
                BorderStyle = BorderStyle.FixedSingle
            };

            var infoLabel = new Label
            {
                Text = "💡 Tip: You can add funny images to your reminders later to make them more engaging!\n\n" +
                       "The app will run quietly in your system tray and show friendly popups at your chosen times.",
                Location = new Point(10, 10),
                Size = new Size(410, 60),
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(0, 100, 180)
            };
            infoPanel.Controls.Add(infoLabel);
            this.Controls.Add(infoPanel);

            // Buttons
            _finishButton = new Button
            {
                Text = "✓ Finish Setup",
                Size = new Size(120, 35),
                Location = new Point(250, 395),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            _finishButton.FlatAppearance.BorderSize = 0;
            _finishButton.Click += OnFinishClick;
            this.Controls.Add(_finishButton);

            _cancelButton = new Button
            {
                Text = "Cancel",
                Size = new Size(80, 35),
                Location = new Point(380, 395),
                Font = new Font("Segoe UI", 9F),
                BackColor = Color.FromArgb(240, 240, 240),
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            _cancelButton.FlatAppearance.BorderSize = 1;
            _cancelButton.FlatAppearance.BorderColor = Color.LightGray;
            _cancelButton.Click += OnCancelClick;
            this.Controls.Add(_cancelButton);

            this.ResumeLayout(false);
        }
    }
}