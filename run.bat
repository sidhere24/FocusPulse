@echo off
setlocal
cd /d "%~dp0"

echo Detecting system architecture...
set ARCH=%PROCESSOR_ARCHITECTURE%
if defined PROCESSOR_ARCHITEW6432 set ARCH=%PROCESSOR_ARCHITEW6432%

if "%ARCH%"=="ARM64" (
    echo Launching FocusPulse for ARM64...
    if not exist "bin\FocusPulse-ARM64.exe" (
        echo Error: bin\FocusPulse-ARM64.exe not found. Run build.ps1 first.
        exit /b 1
    )
    start "" "bin\FocusPulse-ARM64.exe"
) else if "%ARCH%"=="AMD64" (
    echo Launching FocusPulse for x64...
    if not exist "bin\FocusPulse-x64.exe" (
        echo Error: bin\FocusPulse-x64.exe not found. Run build.ps1 first.
        exit /b 1
    )
    start "" "bin\FocusPulse-x64.exe"
) else (
    echo Launching FocusPulse for x86...
    if not exist "bin\FocusPulse-x86.exe" (
        echo Error: bin\FocusPulse-x86.exe not found. Run build.ps1 first.
        exit /b 1
    )
    start "" "bin\FocusPulse-x86.exe"
)

exit /b 0
