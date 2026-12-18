@echo off
setlocal
"%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe" -NoLogo -NoProfile -File "%~dp0scripts\Test-ObscuraStage02.ps1"
set "obscuraExitCode=%ERRORLEVEL%"
pause
exit /b %obscuraExitCode%
