# Design Document

## Overview

The Timesheet Reminder application will be built as a .NET Windows Forms application that runs as a background service with system tray integration. The application uses Windows Task Scheduler integration for reliable timing and provides a simple, lightweight solution for timesheet reminders.

**Technology Stack:**
- .NET 6+ Windows Forms for native Windows integration
- System.Windows.Forms for UI components and system tray
- Windows Registry for auto-start configuration
- JSON file for user settings storage
- System.Timers for reminder scheduling

## Architecture

The application follows a simple layered architecture:

```
┌─────────────────────────────────────┐
│           Presentation Layer        │
│  ┌─────────────────┐ ┌─────────────┐│
│  │  System Tray    │ │   Popup     ││
│  │    Manager      │ │  Reminder   ││
│  └─────────────────┘ └─────────────┘│
└─────────────────────────────────────┘
┌─────────────────────────────────────┐
│            Service Layer            │
│  ┌─────────────────┐ ┌─────────────┐│
│  │   Reminder      │ │  Settings   ││
│  │   Scheduler     │ │   Manager   ││
│  └─────────────────┘ └─────────────┘│
└─────────────────────────────────────┘
┌─────────────────────────────────────┐
│             Data Layer              │
│  ┌─────────────────┐ ┌─────────────┐│
│  │   Settings      │ │   Auto-Start││
│  │   Storage       │ │   Registry  ││
│  └─────────────────┘ └─────────────┘│
└─────────────────────────────────────┘
```

## Components and Interfaces

### 1. Main Application (Program.cs)
- Entry point that ensures single instance
- Initializes system tray and background services
- Handles application lifecycle
- Creates images directory on first run

### 2. System Tray Manager
```csharp
public class SystemTrayManager
{
    public NotifyIcon TrayIcon { get; }
    public void ShowContextMenu();
    public void ShowSettings();
    public void PreviewReminder();
    public void ExitApplication();
}
```

### 3. Reminder Scheduler
```csharp
public class ReminderScheduler
{
    public void ScheduleReminder(ReminderSettings settings);
    public void CancelScheduledReminders();
    public event EventHandler<ReminderEventArgs> ReminderTriggered;
}
```

### 4. Settings Manager
```csharp
public class SettingsManager
{
    public ReminderSettings LoadSettings();
    public void SaveSettings(ReminderSettings settings);
    public bool ValidateTimesheetUrl(string url);
    public void UpdateTimesheetUrl(string newUrl);
    public void AddReminderImage(string imagePath, string description);
    public void RemoveReminderImage(ReminderImage image);
}
```

### 5. Popup Reminder Window
```csharp
public partial class ReminderPopup : Form
{
    public void ShowReminder(string timesheetUrl, string message, ReminderImage image);
    public void OpenTimesheetUrl();
    public void DismissReminder();
    public void LoadReminderImage(string imagePath);
    public void DisplayCustomMessage(string message);
}
```

### 6. Settings Configuration Window
```csharp
public partial class SettingsForm : Form
{
    public void LoadCurrentSettings();
    public void SaveSettings();
    public void ValidateInputs();
    public void ManageReminderImages();
    public void PreviewReminderPopup();
    public void BrowseForImages();
    public void UpdateTimesheetUrl();
}

### 7. Image Manager
```csharp
public class ImageManager
{
    public ReminderImage GetRandomImage(List<ReminderImage> images);
    public bool ValidateImageFile(string filePath);
    public void CopyImageToAppDirectory(string sourcePath);
    public List<string> GetSupportedImageFormats();
}
```

## Data Models

### ReminderSettings
```csharp
public class ReminderSettings
{
    public string TimesheetUrl { get; set; }
    public ReminderFrequency Frequency { get; set; } // Daily, Weekly
    public TimeSpan ReminderTime { get; set; }
    public DayOfWeek? WeeklyDay { get; set; } // Only for weekly reminders
    public bool AutoStartEnabled { get; set; }
    public bool FirstRun { get; set; }
    public List<ReminderImage> ReminderImages { get; set; } = new();
    public string CustomMessage { get; set; } = "Don't forget your timesheet!";
    public bool UseRandomImages { get; set; } = true;
}

public enum ReminderFrequency
{
    Daily,
    Weekly
}

public class ReminderImage
{
    public string FilePath { get; set; }
    public string Description { get; set; }
    public bool IsEnabled { get; set; } = true;
}
```

### Storage Format (JSON)
```json
{
  "timesheetUrl": "https://docs.google.com/spreadsheets/d/...",
  "frequency": "Daily",
  "reminderTime": "17:00:00",
  "weeklyDay": null,
  "autoStartEnabled": true,
  "firstRun": false,
  "customMessage": "Don't forget your timesheet!",
  "useRandomImages": true,
  "reminderImages": [
    {
      "filePath": "images/reminder1.jpg",
      "description": "Funny cat reminder",
      "isEnabled": true
    },
    {
      "filePath": "images/reminder2.png",
      "description": "Office meme",
      "isEnabled": true
    }
  ]
}
```

## Error Handling

### URL Validation
- Validate URLs using Uri.TryCreate()
- Ensure URLs are HTTPS and point to valid domains
- Provide user-friendly error messages for invalid URLs

### Timer and Scheduling Errors
- Handle system time changes gracefully
- Retry failed reminder scheduling with exponential backoff
- Log errors to Windows Event Log for debugging

### Settings Persistence Errors
- Handle file access permissions issues
- Provide fallback to default settings if corruption occurs
- Validate JSON structure before parsing

### System Integration Errors
- Handle registry access failures for auto-start feature
- Gracefully degrade if system tray is unavailable
- Handle browser launch failures with appropriate user feedback

## Testing Strategy

### Unit Tests
- Settings validation logic
- URL validation methods
- Timer calculation logic
- JSON serialization/deserialization

### Integration Tests
- Settings file read/write operations
- Registry auto-start configuration
- System tray icon creation and context menu

### Manual Testing Scenarios
- First-run experience and setup
- Daily and weekly reminder scheduling
- System tray interaction and context menu
- Settings modification and persistence
- Auto-start functionality after system reboot
- Popup reminder display and URL opening
- Application behavior during system sleep/wake cycles

### Performance Testing
- Memory usage monitoring during extended background operation
- CPU usage verification during idle and reminder states
- Application startup time measurement

## User Interface Design

### Enhanced Settings Window
The settings window will include multiple tabs for better organization:

**General Tab:**
- Timesheet URL input field with validation
- Frequency selection (Daily/Weekly)
- Time picker for reminder schedule
- Day of week selector (for weekly reminders)
- Auto-start checkbox

**Images & Messages Tab:**
- Custom message text box
- Image gallery showing current reminder images
- Add/Remove image buttons
- Enable/Disable toggles for each image
- Preview button to test reminder popup
- Support for common image formats (JPG, PNG, GIF, BMP)

**Advanced Tab:**
- Random image selection toggle
- Application startup options
- Debug/logging settings

### Enhanced Reminder Popup
The popup window will feature:
- Larger size to accommodate images (400x300px)
- Image display area with proper scaling
- Custom message text with larger, readable font
- "Open Timesheet" button prominently displayed
- "Dismiss" or "Remind me later" options
- Fade-in animation for smooth appearance
- Always-on-top behavior with gentle attention-getting

## Deployment Considerations

### Single Executable Deployment
- Use .NET single-file deployment for easy distribution
- Include all dependencies in the executable
- Target .NET 6+ for modern Windows compatibility
- Create default "images" folder structure on first run

### Installation Process
- No formal installer required - simple executable copy
- Settings stored in user's AppData folder
- Images stored in AppData/TimesheetReminder/images/
- Auto-start registry entry created on first configuration
- Include sample funny images in initial deployment package

### Security Considerations
- Store settings in user-specific directories
- Validate all user inputs to prevent injection attacks
- Use HTTPS-only URLs for timesheet links
- Minimal permissions required - no admin rights needed