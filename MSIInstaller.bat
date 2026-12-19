@echo off
set MSI=%~1

if "%MSI%"=="" (
  if exist "%~dp0MSIInstaller.exe" start "" "%~dp0MSIInstaller.exe"
  exit /b
)

powershell -Command "Start-Process msiexec -ArgumentList '/i \"%MSI%\"' -Verb RunAs"