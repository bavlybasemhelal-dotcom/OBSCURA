@echo off
setlocal
"%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe" -NoLogo -NoProfile -File "%~dp0scripts\Reset-PostgreSqlPassword.ps1"
set "obscuraExitCode=%ERRORLEVEL%"
pause
exit /b %obscuraExitCode%
