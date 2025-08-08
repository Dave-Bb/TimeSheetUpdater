# Implementation Plan

- [x] 1. Set up project structure and core data models



  - Create .NET Windows Forms project with proper folder structure
  - Implement ReminderSettings and ReminderImage data models with JSON serialization
  - Create basic validation methods for URLs and image file paths

  - _Requirements: 3.1, 3.2, 3.3_

- [x] 2. Implement settings persistence and management


  - Create SettingsManager class with JSON file read/write operations
  - Implement settings validation and default value handling
  - Add methods for updating timesheet URL and managing reminder images
  - Create unit tests for settings serialization and validation
  - _Requirements: 2.2, 2.3, 3.2, 3.3_

- [x] 3. Create basic Windows Forms application structure



  - Implement main Program.cs with single-instance enforcement
  - Create basic system tray integration with NotifyIcon
  - Add context menu with Settings and Exit options
  - Implement application lifecycle management (minimize to tray, proper exit)
  - _Requirements: 4.1, 4.3, 5.3, 5.4_

- [x] 4. Build settings configuration window


  - Create SettingsForm with tabbed interface (General, Images & Messages, Advanced)
  - Implement timesheet URL input with real-time validation
  - Add frequency selection controls (Daily/Weekly) with time picker
  - Create auto-start checkbox with Windows registry integration
  - _Requirements: 2.1, 2.2, 2.3, 3.1, 3.3, 4.2_

- [x] 5. Implement image management functionality


  - Create ImageManager class for handling image operations
  - Add image file browser and validation for supported formats
  - Implement image gallery display in settings window
  - Add functionality to add, remove, and toggle reminder images
  - Create image copying to application directory structure
  - _Requirements: 3.3_

- [x] 6. Build reminder scheduling system


  - Create ReminderScheduler class using System.Timers
  - Implement daily and weekly reminder calculation logic
  - Add timer management for starting, stopping, and rescheduling reminders
  - Handle system time changes and sleep/wake cycles
  - Create unit tests for reminder timing calculations
  - _Requirements: 1.1, 2.1, 2.2_


- [x] 7. Create reminder popup window

  - Build ReminderPopup form with image display and custom message
  - Implement proper image scaling and display within popup bounds
  - Add "Open Timesheet" button with URL launching functionality
  - Create dismiss and "remind later" options
  - Add fade-in animation and always-on-top behavior
  - _Requirements: 1.1, 1.2, 1.3, 1.4_

- [x] 8. Integrate random image selection


  - Implement random image picker from enabled images list
  - Add fallback handling when no images are available
  - Create preview functionality in settings window
  - Add custom message display with proper text formatting
  - _Requirements: 1.1, 1.4_



- [ ] 9. Implement first-run experience
  - Create initial setup flow for new users
  - Add timesheet URL configuration prompt on first launch
  - Create default images directory and copy sample images
  - Implement settings initialization with sensible defaults

  - _Requirements: 3.1, 4.2_

- [x] 10. Add error handling and logging

  - Implement comprehensive error handling for file operations
  - Add graceful handling of invalid URLs and missing images
  - Create logging system for debugging timer and scheduling issues
  - Add user-friendly error messages for common failure scenarios
  - _Requirements: 1.3, 3.2, 5.1_

- [x] 11. Create comprehensive testing suite


  - Write unit tests for all core business logic components
  - Create integration tests for settings persistence and timer scheduling
  - Add manual testing scenarios for UI interactions and system tray behavior
  - Test auto-start functionality and system reboot scenarios
  - _Requirements: 1.1, 1.2, 1.3, 1.4, 2.1, 2.2, 2.3, 3.1, 3.2, 3.3, 4.1, 4.2, 4.3, 5.1, 5.2, 5.3, 5.4_

- [x] 12. Finalize deployment and packaging



  - Configure single-file deployment with all dependencies
  - Create application icon and system tray icons
  - Package sample reminder images with deployment
  - Test deployment package on clean Windows system
  - Create simple user documentation for setup and usage
  - _Requirements: 4.1, 4.2, 5.2_