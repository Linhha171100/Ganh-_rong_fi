@echo off
echo Fixing Fusion NetworkProjectConfig...

REM Navigate to the project directory
cd /d "D:\Linhha\D\Unity\Project-GanhRong\Ganh-_rong_fi"

REM Force Unity to reimport the .fusion file
echo Forcing reimport of NetworkProjectConfig.fusion...
powershell -Command "(Get-Item 'Assets\Photon\Fusion\Resources\NetworkProjectConfig.fusion').LastWriteTime = Get-Date"

REM Check if Unity is running and if not, provide instructions
echo.
echo If Unity is not running, please:
echo 1. Open Unity
echo 2. Open this project
echo 3. Wait for the import to complete
echo 4. Check the Console for any errors
echo.
echo If Unity is running, the file should be reimported automatically.
echo.
pause
