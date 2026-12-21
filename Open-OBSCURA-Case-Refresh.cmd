@echo off
setlocal
"%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe" -NoLogo -NoProfile -File "%~dp0scripts\Open-Obscura.ps1" -RefreshCasePresentation
set "obscuraExitCode=%ERRORLEVEL%"
if not "%obscuraExitCode%"=="0" pause
exit /b %obscuraExitCode%
