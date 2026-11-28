@echo off
setlocal EnableExtensions
title Zach Free Orbs - Uninstall
color 0F

set "TARGET=%~dp0"
if "%TARGET:~-1%"=="\" set "TARGET=%TARGET:~0,-1%"

echo.
echo   Removing Zach Free Orbs from %TARGET%
echo.
choice /c YN /m "  Continue"
if errorlevel 2 exit /b 0

taskkill /IM ZachFreeOrbs.exe /F >nul 2>&1
timeout /t 1 >nul

if exist "%USERPROFILE%\Desktop\Zach Free Orbs.lnk" del /q "%USERPROFILE%\Desktop\Zach Free Orbs.lnk"
if exist "%APPDATA%\Microsoft\Windows\Start Menu\Programs\Zach Free Orbs.lnk" del /q "%APPDATA%\Microsoft\Windows\Start Menu\Programs\Zach Free Orbs.lnk"

reg delete "HKCU\Software\Microsoft\Windows\CurrentVersion\Uninstall\ZachFreeOrbs" /f >nul 2>&1

echo   Deleting files...
start "" cmd /c "timeout /t 2 >nul & rmdir /s /q "%TARGET%""
exit /b 0
