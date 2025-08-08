using TimesheetReminder.Services;

namespace TimesheetReminder
{
    public partial class MainForm : Form
    {
        private SystemTrayManager? _systemTrayManager;
        private SettingsManager? _settingsManager;
        private ReminderScheduler? _reminderScheduler;

        public MainForm()
        {
            InitializeComponent();
            InitializeApplication();
        }

        private void InitializeApplication()
        {
            // Hide the form immediately - we'll run in system tray
            this.WindowState = FormWindowState.Minimized;
            this.ShowInTaskbar = false;
            this.Visible = false;

            // Initialize services
            _settingsManager = new SettingsManager();
            _reminderScheduler = new ReminderScheduler();
            _systemTrayManager = new SystemTrayManager(_settingsManager, _reminderScheduler);

            // Set up reminder event handling
            _reminderScheduler.ReminderTriggered += OnReminderTriggered;

            // Load settings and start scheduling
            StartReminderScheduling();

            // Handle form closing to minimize to tray instead of closing
            this.FormClosing += MainForm_FormClosing;

            // Handle system events
            Microsoft.Win32.SystemEvents.TimeChanged += OnSystemTimeChanged;
        }

        private void StartReminderScheduling()
        {
            try
            {
                var settings = _settingsManager?.LoadSettings();
                if (settings != null && _reminderScheduler != null)
                {
                    // Show first-run wizard if this is the first time
                    if (settings.FirstRun)
                    {
                        ShowFirstRunWizard();
                        // Reload settings after wizard
                        settings = _settingsManager.LoadSettings();
                    }

                    if (_reminderScheduler.ValidateSchedulingSettings(settings))
                    {
                        _reminderScheduler.ScheduleReminder(settings);
                        _systemTrayManager?.UpdateTrayIconStatus(true);
                        
                        if (!settings.FirstRun) // Don't show notification if we just finished first run
                        {
                            _systemTrayManager?.ShowNotification("Timesheet Reminder", 
                                "Reminders are now active!", ToolTipIcon.Info);
                        }
                    }
                    else
                    {
                        _systemTrayManager?.UpdateTrayIconStatus(false, true);
                        if (!settings.FirstRun)
                        {
                            _systemTrayManager?.ShowNotification("Timesheet Reminder", 
                                "Please configure your timesheet URL to start receiving reminders.", 
                                ToolTipIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.HandleSchedulingError(ex);
                _systemTrayManager?.UpdateTrayIconStatus(false, true);
            }
        }

        private void ShowFirstRunWizard()
        {
            try
            {
                this.Invoke(new Action(() =>
                {
                    using var wizard = new UI.FirstRunWizard(_settingsManager!);
                    var result = wizard.ShowDialog();
                    
                    if (result == DialogResult.OK)
                    {
                        _systemTrayManager?.ShowNotification("Timesheet Reminder", 
                            "Setup complete! Your reminders are now active.", ToolTipIcon.Info);
                    }
                    else
                    {
                        _systemTrayManager?.ShowNotification("Timesheet Reminder", 
                            "Setup was cancelled. You can configure reminders anytime by right-clicking the tray icon.", 
                            ToolTipIcon.Info);
                    }
                }));
            }
            catch (Exception ex)
            {
                LoggingService.LogError("Failed to show first-run wizard", ex);
            }
        }

        private void OnReminderTriggered(object? sender, Models.ReminderEventArgs e)
        {
            try
            {
                // Show the reminder popup on the UI thread
                this.Invoke(new Action(() =>
                {
                    using var reminderPopup = new UI.ReminderPopup();
                    reminderPopup.ShowReminder(e.TimesheetUrl, e.CustomMessage, e.SelectedImage);
                }));
            }
            catch (Exception ex)
            {
                LoggingService.LogError("Failed to show reminder popup", ex);
            }
        }

        private void OnSystemTimeChanged(object? sender, EventArgs e)
        {
            // Handle system time changes (like daylight saving time)
            _reminderScheduler?.HandleSystemTimeChange();
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            // Prevent the form from closing, minimize to tray instead
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                this.Hide();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Microsoft.Win32.SystemEvents.TimeChanged -= OnSystemTimeChanged;
                _systemTrayManager?.Dispose();
                _reminderScheduler?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(284, 261);
            this.Name = "MainForm";
            this.Text = "Timesheet Reminder";
            this.ResumeLayout(false);
        }
    }
}