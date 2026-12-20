@echo off
setlocal
pushd "%~dp0" || exit /b 1

echo This removes the built-in Stage 07-10 test cases from the configured local OBSCURA development database.
echo Official cases and cases you created separately are outside the cleanup.
echo Stop OBSCURA before continuing.
choice /C YN /N /M "Remove the built-in test cases now [Y/N]? "
if errorlevel 2 goto canceled
if not errorlevel 1 goto canceled

set "obscuraCleanupProject=.\src\Obscura.Web\Obscura.Web.csproj"
dotnet build "%obscuraCleanupProject%" --configuration Release
if errorlevel 1 goto failed

for %%S in (07 08 09 10) do (
    dotnet run --project "%obscuraCleanupProject%" --configuration Release --launch-profile http --no-build -- --remove-stage%%S-tests
    if errorlevel 1 goto failed
)

echo Test case cleanup completed. Open Open-OBSCURA.cmd to continue.
pause
popd
exit /b 0

:canceled
popd
exit /b 0

:failed
echo Cleanup stopped. Review the error above before running the file again.
pause
popd
exit /b 1
