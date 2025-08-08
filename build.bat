@echo off
echo Building Timesheet Reminder...

REM Clean previous builds
if exist "bin\Release" rmdir /s /q "bin\Release"
if exist "publish" rmdir /s /q "publish"

REM Restore dependencies
echo Restoring dependencies...
dotnet restore

REM Build the application
echo Building application...
dotnet build -c Release

REM Run tests
echo Running tests...
dotnet test --no-build -c Release

if %ERRORLEVEL% neq 0 (
    echo Tests failed! Build aborted.
    pause
    exit /b 1
)

REM Publish single-file executable
echo Publishing single-file executable...
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish

if %ERRORLEVEL% neq 0 (
    echo Publish failed!
    pause
    exit /b 1
)

echo.
echo Build completed successfully!
echo Executable location: publish\TimesheetReminder.exe
echo File size: 
for %%A in (publish\TimesheetReminder.exe) do echo %%~zA bytes

echo.
echo You can now distribute the single file: publish\TimesheetReminder.exe
pause