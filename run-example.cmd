@echo off
rem Builds the examples and starts them in Godot; double-click it.
rem The logic, including how Godot is found, is in cmd\Run-Example.ps1.
setlocal
pwsh -NoProfile -File "%~dp0cmd\Run-Example.ps1" %*
set "EXIT_CODE=%ERRORLEVEL%"
rem Keep the window open when the script ends with an error, so the message stays readable.
if not "%EXIT_CODE%"=="0" pause
exit /b %EXIT_CODE%
