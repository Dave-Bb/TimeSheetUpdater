# Manual Testing Guide for Timesheet Reminder

This guide provides comprehensive manual testing scenarios to verify the application works correctly in real-world usage.

## Pre-Testing Setup

1. **Clean Installation Test**
   - Delete any existing application data: `%APPDATA%\TimesheetReminder`
   - Ensure no previous instances are running
   - Run the application fresh

## 1. First-Run Experience Testing

### Test Case 1.1: Initial Setup Wizard
- **Steps:**
  1. Launch the application for the first time
  2. Verify the first-run wizard appears
  3. Enter a valid timesheet URL (e.g., `https://docs.google.com/spreadsheets/d/test`)
  4. Select "Daily" frequency
  5. Set reminder time to 2 minutes from current time
  6. Check "Start automatically with Windows"
  7. Click "Finish Setup"

- **Expected Results:**
  - Wizard appears automatically
  - All fields accept input correctly
  - Success message appears after completion
  - System tray icon appears
  - Application runs in background

### Test Case 1.2: Setup Cancellation
- **Steps:**
  1. Launch fresh application
  2. Click "Cancel" in the first-run wizard
  3. Confirm cancellation

- **Expected Results:**
  - Confirmation dialog appears
  - Application continues running with default settings
  - System tray icon shows inactive state

## 2. System Tray Integration Testing

### Test Case 2.1: System Tray Icon
- **Steps:**
  1. Verify system tray icon is visible
  2. Hover over icon to see tooltip
  3. Right-click to open context menu

- **Expected Results:**
  - Icon appears in system tray
  - Tooltip shows current status
  - Context menu shows: Settings, Preview Reminder, Next Reminder info, Exit

### Test Case 2.2: Context Menu Functions
- **Steps:**
  1. Right-click system tray icon
  2. Click "Settings" - verify settings window opens
  3. Click "Preview Reminder" - verify popup appears
  4. Check "Next Reminder" shows correct time
  5. Click "Exit" - verify application closes

- **Expected Results:**
  - All menu items work correctly
  - Settings window is properly formatted
  - Preview shows current configuration
  - Exit cleanly closes application

## 3. Settings Configuration Testing

### Test Case 3.1: General Settings Tab
- **Steps:**
  1. Open Settings from system tray
  2. Test URL validation with invalid URLs
  3. Test URL validation with valid URLs
  4. Change frequency between Daily/Weekly
  5. Verify day selector appears/disappears for Weekly
  6. Change reminder time
  7. Toggle auto-start checkbox
  8. Save settings

- **Expected Results:**
  - Invalid URLs show error messages
  - Valid URLs are accepted
  - Weekly frequency shows day selector
  - Daily frequency hides day selector
  - All changes are saved and persist

### Test Case 3.2: Images & Messages Tab
- **Steps:**
  1. Switch to "Images & Messages" tab
  2. Modify custom message text
  3. Toggle "Use random images" checkbox
  4. Add new images using "Add Images" button
  5. Select different image file types (JPG, PNG, GIF, BMP)
  6. Double-click images in list to toggle enabled/disabled
  7. Remove an image using "Remove" button
  8. Click "Preview" to test current settings

- **Expected Results:**
  - Message text updates correctly
  - Random images checkbox affects behavior
  - File dialog accepts supported formats
  - Images appear in list with status indicators
  - Toggle functionality works
  - Remove function works with confirmation
  - Preview shows current configuration

## 4. Reminder Scheduling Testing

### Test Case 4.1: Daily Reminders
- **Steps:**
  1. Set frequency to "Daily"
  2. Set reminder time to 1 minute from now
  3. Save settings
  4. Wait for reminder to appear
  5. Test "Open Timesheet" button
  6. Test "Dismiss" button

- **Expected Results:**
  - Reminder appears at scheduled time
  - Popup is properly formatted with image and message
  - "Open Timesheet" opens correct URL in browser
  - "Dismiss" closes the popup
  - Next reminder is scheduled for next day

### Test Case 4.2: Weekly Reminders
- **Steps:**
  1. Set frequency to "Weekly"
  2. Select current day of week
  3. Set time to 1 minute from now
  4. Save settings
  5. Wait for reminder

- **Expected Results:**
  - Reminder appears at scheduled time
  - Next reminder scheduled for same day next week

### Test Case 4.3: System Time Changes
- **Steps:**
  1. Schedule a reminder for future time
  2. Change system time (forward/backward)
  3. Verify reminder rescheduling

- **Expected Results:**
  - Application handles time changes gracefully
  - Reminders are rescheduled appropriately

## 5. Image Management Testing

### Test Case 5.1: Default Images
- **Steps:**
  1. Fresh installation
  2. Complete first-run setup
  3. Check Images & Messages tab
  4. Verify default images are present

- **Expected Results:**
  - 3 default sample images are created
  - Images are enabled by default
  - Images display correctly in preview

### Test Case 5.2: Custom Images
- **Steps:**
  1. Add various image formats (JPG, PNG, GIF, BMP)
  2. Add images with different sizes
  3. Test with very large images
  4. Test with corrupted image files
  5. Preview reminders with different images

- **Expected Results:**
  - Supported formats are accepted
  - Images are resized appropriately
  - Large images are handled gracefully
  - Corrupted files are rejected with error messages
  - Preview shows images correctly scaled

### Test Case 5.3: Random vs Sequential Mode
- **Steps:**
  1. Add multiple images
  2. Enable "Use random images"
  3. Trigger multiple previews - verify randomness
  4. Disable "Use random images"
  5. Trigger multiple previews - verify sequential order

- **Expected Results:**
  - Random mode shows different images
  - Sequential mode shows images in order
  - Mode description updates correctly

## 6. Error Handling Testing

### Test Case 6.1: Invalid URLs
- **Steps:**
  1. Enter various invalid URLs in settings
  2. Try to save settings
  3. Test reminder with invalid URL

- **Expected Results:**
  - Validation errors appear immediately
  - Settings are not saved with invalid URLs
  - Appropriate error messages are shown

### Test Case 6.2: Missing Images
- **Steps:**
  1. Add images to settings
  2. Manually delete image files from disk
  3. Trigger reminder
  4. Open settings

- **Expected Results:**
  - Missing images are handled gracefully
  - Placeholder image appears in reminder
  - Settings show invalid images clearly
  - No application crashes

### Test Case 6.3: Disk Space/Permissions
- **Steps:**
  1. Test with limited disk space
  2. Test with restricted permissions on AppData folder
  3. Test with read-only settings file

- **Expected Results:**
  - Appropriate error messages appear
  - Application continues running when possible
  - Graceful degradation of functionality

## 7. Auto-Start Testing

### Test Case 7.1: Windows Startup
- **Steps:**
  1. Enable auto-start in settings
  2. Restart computer
  3. Verify application starts automatically
  4. Check system tray icon appears
  5. Verify reminders are active

- **Expected Results:**
  - Application starts with Windows
  - Runs minimized to system tray
  - All functionality works normally

### Test Case 7.2: Auto-Start Disable
- **Steps:**
  1. Disable auto-start in settings
  2. Restart computer
  3. Verify application does not start

- **Expected Results:**
  - Application does not start automatically
  - Registry entry is removed

## 8. Performance Testing

### Test Case 8.1: Resource Usage
- **Steps:**
  1. Monitor CPU usage while running
  2. Monitor memory usage over time
  3. Test with many images loaded
  4. Test long-running sessions (hours)

- **Expected Results:**
  - Minimal CPU usage when idle
  - Stable memory usage
  - No memory leaks over time
  - Responsive UI interactions

### Test Case 8.2: Startup Time
- **Steps:**
  1. Measure application startup time
  2. Test with various numbers of images
  3. Test with large settings files

- **Expected Results:**
  - Fast startup (under 2 seconds)
  - Startup time scales reasonably with data

## 9. Edge Cases Testing

### Test Case 9.1: Multiple Instances
- **Steps:**
  1. Start application
  2. Try to start second instance
  3. Verify single-instance enforcement

- **Expected Results:**
  - Second instance shows message and exits
  - First instance remains running

### Test Case 9.2: System Sleep/Wake
- **Steps:**
  1. Schedule reminder
  2. Put system to sleep
  3. Wake system after scheduled time
  4. Verify reminder behavior

- **Expected Results:**
  - Reminders are rescheduled appropriately after wake
  - No duplicate reminders appear

### Test Case 9.3: Network Connectivity
- **Steps:**
  1. Test reminder with network disconnected
  2. Test URL opening without internet
  3. Test with slow network connections

- **Expected Results:**
  - Reminders still appear
  - Appropriate error messages for URL opening
  - No application hangs

## 10. Accessibility Testing

### Test Case 10.1: Keyboard Navigation
- **Steps:**
  1. Navigate settings using only keyboard
  2. Test Tab order in all dialogs
  3. Test Enter/Escape key handling

- **Expected Results:**
  - All controls are keyboard accessible
  - Logical tab order
  - Standard keyboard shortcuts work

### Test Case 10.2: High Contrast Mode
- **Steps:**
  1. Enable Windows high contrast mode
  2. Test all UI elements
  3. Verify readability

- **Expected Results:**
  - All text remains readable
  - UI elements are clearly visible
  - No functionality is lost

## Test Environment Requirements

- **Operating System:** Windows 10/11
- **Prerequisites:** .NET 6+ Runtime
- **Test Data:** Various image files (JPG, PNG, GIF, BMP)
- **Network:** Internet connection for URL testing
- **Permissions:** Standard user account (no admin required)

## Reporting Issues

When reporting issues found during manual testing:

1. **Environment:** OS version, .NET version
2. **Steps:** Exact steps to reproduce
3. **Expected:** What should happen
4. **Actual:** What actually happened
5. **Logs:** Check `%APPDATA%\TimesheetReminder\application.log`
6. **Screenshots:** If UI-related

## Success Criteria

The application passes manual testing if:

- All core functionality works as designed
- No crashes or unhandled exceptions occur
- Performance is acceptable for typical usage
- Error messages are helpful and appropriate
- User experience is smooth and intuitive