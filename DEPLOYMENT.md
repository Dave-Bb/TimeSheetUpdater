# Deployment Guide for Timesheet Reminder

This guide covers how to build, package, and distribute the Timesheet Reminder application.

## Build Requirements

- **Visual Studio 2022** or **Visual Studio Code** with C# extension
- **.NET 6.0 SDK** or later
- **Windows 10/11** for testing
- **Git** for source control

## Building the Application

### Option 1: Using the Build Script (Recommended)

1. Open Command Prompt in the project directory
2. Run the build script:
   ```cmd
   build.bat
   ```

This script will:
- Clean previous builds
- Restore NuGet packages
- Build the application in Release mode
- Run all unit tests
- Create a single-file executable in the `publish` folder

### Option 2: Manual Build Commands

```cmd
# Restore dependencies
dotnet restore

# Build in Release mode
dotnet build -c Release

# Run tests
dotnet test -c Release

# Publish single-file executable
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish
```

## Deployment Package Contents

The deployment consists of a single file:
- **TimesheetReminder.exe** (~15 MB) - Self-contained executable with all dependencies

### What's Included
- .NET 6.0 runtime
- Windows Forms libraries
- All application dependencies
- Embedded resources

### What's NOT Included
- Source code
- Development tools
- Debug symbols (stripped for size)

## Distribution Options

### Option 1: Direct Download
- Host the `TimesheetReminder.exe` file on a web server
- Users download and run directly
- No installation required

### Option 2: Network Share
- Place executable on company network share
- Users can run directly from network location
- Useful for corporate environments

### Option 3: Email Distribution
- Attach the executable to email (if size permits)
- Include README.md as instructions
- Consider security policies

### Option 4: USB/Portable
- Copy to USB drive or portable storage
- Runs without installation
- Good for offline distribution

## Installation Instructions for End Users

### Simple Installation
1. Download `TimesheetReminder.exe`
2. Save to desired location (e.g., `C:\Tools\` or Desktop)
3. Double-click to run
4. Complete the first-run setup wizard
5. The app will run in the system tray

### No Administrator Rights Required
- Application runs with standard user privileges
- Settings stored in user's AppData folder
- Auto-start uses user registry (not system-wide)

## Configuration Management

### Default Settings Location
```
%APPDATA%\TimesheetReminder\
├── settings.json          # User configuration
├── images\                # Custom reminder images
│   ├── default_reminder.png
│   ├── urgent_reminder.png
│   └── friendly_reminder.png
└── application.log        # Application logs
```

### Corporate Deployment Considerations

#### Pre-configured Settings
You can pre-configure settings by:
1. Run the app once to generate default settings
2. Modify `settings.json` with corporate defaults
3. Package the settings file with deployment
4. Use deployment scripts to copy to user AppData

#### Group Policy Integration
- Auto-start can be managed via Group Policy
- Registry entries are in `HKEY_CURRENT_USER\SOFTWARE\Microsoft\Windows\CurrentVersion\Run`
- No system-wide registry modifications required

#### Network Security
- Application makes outbound HTTPS connections to timesheet URLs
- No inbound network connections
- No data transmission to external servers
- All data stored locally

## Testing the Deployment

### Pre-Deployment Testing
1. **Clean Machine Test**
   - Test on machine without development tools
   - Verify .NET runtime is not required separately
   - Test all functionality works

2. **User Account Test**
   - Test with standard user account (non-admin)
   - Verify auto-start functionality
   - Test settings persistence

3. **Network Environment Test**
   - Test with corporate firewall
   - Verify timesheet URL access
   - Test with proxy servers if applicable

### Deployment Verification Checklist
- [ ] Application starts without errors
- [ ] First-run wizard appears for new users
- [ ] System tray icon appears and functions
- [ ] Settings can be configured and saved
- [ ] Reminders trigger at scheduled times
- [ ] Timesheet URLs open correctly
- [ ] Auto-start works after reboot
- [ ] Application logs are created
- [ ] No administrator privileges required

## Troubleshooting Deployment Issues

### Common Issues

**"Application failed to start"**
- Ensure target machine has Windows 10/11
- Check Windows Event Viewer for detailed errors
- Verify executable is not corrupted

**"Settings not saving"**
- Check AppData folder permissions
- Verify disk space availability
- Check for antivirus interference

**"Auto-start not working"**
- Verify user has permission to modify registry
- Check Windows Task Manager → Startup tab
- Some corporate policies may block startup programs

**"Reminders not appearing"**
- Check Windows notification settings
- Verify system tray is not hidden
- Check application logs for errors

### Support Information

For deployment support:
1. Check application logs: `%APPDATA%\TimesheetReminder\application.log`
2. Review Windows Event Viewer
3. Test with fresh user profile
4. Verify system requirements

## Version Management

### Version Information
- Version numbers are set in `TimesheetReminder.csproj`
- Assembly version: `1.0.0.0`
- File version: `1.0.0.0`
- Product version displayed in file properties

### Update Strategy
- Currently manual update process
- Users download new version and replace executable
- Settings are preserved (stored separately)
- Future versions may include auto-update capability

## Security Considerations

### Code Signing (Optional)
For corporate environments, consider code signing:
```cmd
# Example with signtool (requires certificate)
signtool sign /f certificate.pfx /p password /t http://timestamp.server TimesheetReminder.exe
```

### Antivirus Considerations
- Some antivirus software may flag self-contained executables
- Consider submitting to antivirus vendors for whitelisting
- Provide hash checksums for verification

### File Integrity
Generate checksums for distribution verification:
```cmd
# Generate SHA256 hash
certutil -hashfile TimesheetReminder.exe SHA256
```

## Performance Optimization

### Build Optimizations
The current build configuration includes:
- `PublishReadyToRun=true` - Faster startup
- `PublishTrimmed=false` - Compatibility over size
- `SelfContained=true` - No runtime dependencies

### Runtime Performance
- Typical memory usage: 20-30 MB
- Minimal CPU usage when idle
- Fast startup time (~1-2 seconds)

## Maintenance

### Log Management
- Application logs rotate automatically at 5 MB
- Logs are stored in user AppData
- No manual cleanup required

### Update Notifications
- Currently no automatic update checking
- Users must manually download new versions
- Consider implementing update notifications in future versions

## Support Documentation

Include these files with deployment:
- `README.md` - User instructions
- `DEPLOYMENT.md` - This file for IT administrators
- `LICENSE` - Software license
- `CHANGELOG.md` - Version history

## Contact Information

For deployment assistance or questions:
- Check the application logs first
- Review the troubleshooting section
- Submit issues via the project repository