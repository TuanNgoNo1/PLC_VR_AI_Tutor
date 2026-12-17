@echo off
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Automation\Unity\PlayApplicationVR.ps1" -Scene StartScene
if errorlevel 1 (
  echo.
  echo VR command failed. Read the error above.
  pause
  exit /b 1
)
