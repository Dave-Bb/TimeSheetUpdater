# Timesheet Reminder

A simple, lightweight Windows application that helps you never forget to fill out your timesheet again! 📋✨

## Features

- **Customizable Reminders**: Set daily or weekly reminders at your preferred time
- **Fun Images**: Add funny images to make reminders more engaging and less annoying
- **System Tray Integration**: Runs quietly in the background without cluttering your taskbar
- **Easy Setup**: Simple first-run wizard gets you started in minutes
- **Auto-Start**: Optionally start with Windows so you never miss a reminder
- **Flexible Scheduling**: Daily reminders or weekly reminders on your chosen day
- **One-Click Access**: Click the reminder to instantly open your timesheet URL

## Screenshots

*Coming soon - the app creates its own fun reminder images!*

## Installation

### Requirements
- Windows 10 or Windows 11
- .NET 6.0 Runtime (included in single-file deployment)

### Quick Install
1. Download `TimesheetReminder.exe` from the releases page
2. Run the executable - no installation required!
3. Complete the simple setup wizard
4. That's it! The app will run in your system tray

## Usage

### First Time Setup
1. **Launch the app** - A setup wizard will guide you through configuration
2. **Enter your timesheet URL** - Usually a Google Sheets link or company portal
3. **Choose your schedule** - Daily at 5 PM or weekly on Fridays (customizable)
4. **Enable auto-start** - So you never have to think about it again

### Adding Fun Images
1. Right-click the system tray icon and select "Settings"
2. Go to the "Images & Messages" tab
3. Click "Add Images" to browse for funny pictures
4. Toggle images on/off and preview your reminders
5. Choose between random images or sequential display

### Managing Reminders
- **Preview**: Right-click tray icon → "Preview Reminder" to test your setup
- **Settings**: Right-click tray icon → "Settings" to modify configuration
- **Status**: The tray icon shows when your next reminder is scheduled

## Configuration

### Reminder Frequency
- **Daily**: Get reminded every day at your chosen time
- **Weekly**: Get reminded once per week on your selected day

### Image Modes
- **Random**: Show a different image each time for variety
- **Sequential**: Cycle through images in order

### Auto-Start
- Enable to start automatically when Windows boots
- Runs minimized to system tray
- Uses Windows registry for startup management

## File Locations

The app stores its data in your user profile:
- **Settings**: `%APPDATA%\TimesheetReminder\settings.json`
- **Images**: `%APPDATA%\TimesheetReminder\images\`
- **Logs**: `%APPDATA%\TimesheetReminder\application.log`

## Troubleshooting

### Common Issues

**App won't start**
- Ensure .NET 6.0 is installed (included in single-file version)
- Check Windows Event Viewer for error details
- Try running as administrator

**Reminders not appearing**
- Check system tray icon status (green = active, red = error)
- Verify timesheet URL is valid in settings
- Check that Windows notifications are enabled

**Images not loading**
- Supported formats: JPG, PNG, GIF, BMP
- Images are copied to app directory when added
- Check that image files haven't been moved or deleted

**Auto-start not working**
- Verify the setting is enabled in the app
- Check Windows Task Manager → Startup tab
- May require administrator privileges to modify registry

### Getting Help

1. **Check the logs**: `%APPDATA%\TimesheetReminder\application.log`
2. **Try safe mode**: Delete settings file to reset to defaults
3. **Reinstall**: Download fresh copy and run setup wizard again

## Privacy & Security

- **No data collection**: The app doesn't send any data anywhere
- **Local storage only**: All settings and images stored on your computer
- **Minimal permissions**: Runs with standard user privileges
- **Open source**: You can review the code to see exactly what it does

## Technical Details

- **Framework**: .NET 6.0 Windows Forms
- **Architecture**: Single-file self-contained executable
- **Size**: ~15 MB (includes all dependencies)
- **Memory usage**: ~20-30 MB typical
- **CPU usage**: Minimal when idle

## Development

### Building from Source
```bash
git clone <repository-url>
cd timesheet-reminder
dotnet restore
dotnet build
```

### Publishing Single-File
```bash
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

### Running Tests
```bash
dotnet test
```

## Contributing

Contributions are welcome! Please feel free to submit issues, feature requests, or pull requests.

### Development Setup
1. Clone the repository
2. Open in Visual Studio 2022 or VS Code
3. Ensure .NET 6.0 SDK is installed
4. Build and run

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Changelog

### Version 1.0.0
- Initial release
- Daily and weekly reminder scheduling
- Custom image support with random/sequential modes
- System tray integration
- Auto-start functionality
- First-run setup wizard
- Comprehensive error handling and logging

## Support

If you find this app helpful, consider:
- ⭐ Starring the repository
- 🐛 Reporting bugs or issues
- 💡 Suggesting new features
- 📢 Sharing with colleagues who also forget their timesheets!

---

**Never forget your timesheet again!** 🎉