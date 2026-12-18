@echo off
setlocal
"%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe" -NoLogo -NoProfile -File "%~dp0scripts\Open-Obscura.ps1" -Stage09Tests
set "obscuraExitCode=%ERRORLEVEL%"
pause
exit /b %obscuraExitCode%
