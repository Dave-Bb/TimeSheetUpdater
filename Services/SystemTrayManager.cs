using TimesheetReminder.Models;
using TimesheetReminder.UI;
using TimesheetReminder.Utils;

namespace TimesheetReminder.Services
{
    public class SystemTrayManager : IDisposable
    {
        private readonly NotifyIcon _trayIcon;
        private readonly ContextMenuStrip _contextMenu;
        private readonly SettingsManager _settingsManager;
        private readonly ReminderScheduler _reminderScheduler;
        private SettingsForm? _settingsForm;
        private bool _disposed = false;

        public NotifyIcon TrayIcon => _trayIcon;

        public SystemTrayManager(SettingsManager settingsManager, ReminderScheduler reminderScheduler)
        {
            _settingsManager = settingsManager ?? throw new ArgumentNullException(nameof(settingsManager));
            _reminderScheduler = reminderScheduler ?? throw new ArgumentNullException(nameof(reminderScheduler));
            
            _contextMenu = CreateContextMenu();
            _trayIcon = CreateTrayIcon();
        }

        private NotifyIcon CreateTrayIcon()
        {
            var trayIcon = new NotifyIcon
            {
                Text = "Timesheet Reminder - Click to configure",
                Visible = true,
                ContextMenuStrip = _contextMenu
            };

            // Set custom application icon
            trayIcon.Icon = IconHelper.CreateDefaultIcon();

            // Handle double-click to show settings
            trayIcon.DoubleClick += (sender, e) => ShowSettings();

            return trayIcon;
        }

        private ContextMenuStrip CreateContextMenu()
        {
            var contextMenu = new ContextMenuStrip();

            // Settings menu item
            var settingsItem = new ToolStripMenuItem("Settings")
            {
                Font = new Font(contextMenu.Font, FontStyle.Bold)
            };
            settingsItem.Click += (sender, e) => ShowSettings();
            contextMenu.Items.Add(settingsItem);

            // Preview reminder menu item
            var previewItem = new ToolStripMenuItem("Preview Reminder");
            previewItem.Click += (sender, e) => PreviewReminder();
            contextMenu.Items.Add(previewItem);

            // Status menu item (shows next reminder time)
            var statusItem = new ToolStripMenuItem("Next Reminder: Not scheduled")
            {
                Enabled = false
            };
            contextMenu.Items.Add(statusItem);

            // Separator
            contextMenu.Items.Add(new ToolStripSeparator());

            // Exit menu item
            var exitItem = new ToolStripMenuItem("Exit");
            exitItem.Click += (sender, e) => ExitApplication();
            contextMenu.Items.Add(exitItem);

            // Update status when menu opens
            contextMenu.Opening += (sender, e) => UpdateContextMenuStatus();

            return contextMenu;
        }

        public void ShowSettings()
        {
            try
            {
                // Only show one settings window at a time
                if (_settingsForm == null || _settingsForm.IsDisposed)
                {
                    _settingsForm = new SettingsForm(_settingsManager);
                    _settingsForm.FormClosed += OnSettingsFormClosed;
                }

                if (!_settingsForm.Visible)
                {
                    _settingsForm.Show();
                    _settingsForm.BringToFront();
                    _settingsForm.Activate();
                }
                else
                {
                    _settingsForm.BringToFront();
                    _settingsForm.Activate();
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error opening settings: {ex.Message}");
            }
        }

        private void OnSettingsFormClosed(object? sender, FormClosedEventArgs e)
        {
            // Reload settings and reschedule reminders when settings form is closed
            try
            {
                var settings = _settingsManager.LoadSettings();
                if (_reminderScheduler.ValidateSchedulingSettings(settings))
                {
                    _reminderScheduler.ScheduleReminder(settings);
                    UpdateTrayIconStatus(true);
                }
                else
                {
                    _reminderScheduler.CancelScheduledReminders();
                    UpdateTrayIconStatus(false, !string.IsNullOrWhiteSpace(settings.TimesheetUrl));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error reloading settings: {ex.Message}");
                UpdateTrayIconStatus(false, true);
            }
        }

        public void PreviewReminder()
        {
            try
            {
                var settings = _settingsManager.LoadSettings();
                _reminderScheduler.TriggerTestReminder(settings);
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error showing preview: {ex.Message}");
            }
        }

        private void UpdateContextMenuStatus()
        {
            try
            {
                var statusItem = _contextMenu.Items.OfType<ToolStripMenuItem>()
                    .FirstOrDefault(item => item.Text.StartsWith("Next Reminder:"));

                if (statusItem != null)
                {
                    var nextReminderTime = _reminderScheduler.GetNextReminderTime();
                    if (nextReminderTime.HasValue)
                    {
                        statusItem.Text = $"Next Reminder: {nextReminderTime.Value:MMM dd, h:mm tt}";
                    }
                    else
                    {
                        statusItem.Text = "Next Reminder: Not scheduled";
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating context menu status: {ex.Message}");
            }
        }

        public void ExitApplication()
        {
            try
            {
                // Clean up and exit
                _trayIcon.Visible = false;
                Application.Exit();
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error during exit: {ex.Message}");
                Environment.Exit(1);
            }
        }

        public void ShowNotification(string title, string message, ToolTipIcon icon = ToolTipIcon.Info)
        {
            try
            {
                _trayIcon.ShowBalloonTip(3000, title, message, icon);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error showing notification: {ex.Message}");
            }
        }

        public void UpdateTrayIconStatus(bool isActive, bool hasError = false)
        {
            try
            {
                if (hasError)
                {
                    _trayIcon.Icon = IconHelper.CreateErrorIcon();
                    _trayIcon.Text = "Timesheet Reminder - Error (click for details)";
                }
                else if (isActive)
                {
                    _trayIcon.Icon = IconHelper.CreateActiveIcon();
                    _trayIcon.Text = "Timesheet Reminder - Active";
                }
                else
                {
                    _trayIcon.Icon = IconHelper.CreateDefaultIcon();
                    _trayIcon.Text = "Timesheet Reminder - Click to configure";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating tray icon: {ex.Message}");
            }
        }

        private void ShowErrorMessage(string message)
        {
            MessageBox.Show(message, "Timesheet Reminder Error", 
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed && disposing)
            {
                _settingsForm?.Dispose();
                _contextMenu?.Dispose();
                _trayIcon?.Dispose();
                _disposed = true;
            }
        }

        ~SystemTrayManager()
        {
            Dispose(false);
        }
    }
}