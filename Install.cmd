@echo off
setlocal EnableExtensions EnableDelayedExpansion
title Zach Free Orbs - Installer
color 0F

set "SRC=%~dp0"
if "%SRC:~-1%"=="\" set "SRC=%SRC:~0,-1%"
set "TARGET=%LOCALAPPDATA%\ZachFreeOrbs"

echo.
echo   Zach Free Orbs (private)
echo   ------------------------
echo   Discord quests, without installing the games.
echo.
echo   Installing to: %TARGET%
echo.

if not exist "%LOCALAPPDATA%" (
  echo   [X] %%LOCALAPPDATA%% introuvable / not found.
  pause
  exit /b 1
)

set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" goto nocsc

echo   [1/6] Preparing folders...
if exist "%TARGET%\ZachFreeOrbs.exe" (
  taskkill /IM ZachFreeOrbs.exe /F >nul 2>&1
  timeout /t 1 >nul
)
if not exist "%TARGET%" mkdir "%TARGET%"
if not exist "%TARGET%\data" mkdir "%TARGET%\data"
if not exist "%TARGET%\data\icons" mkdir "%TARGET%\data\icons"
if not exist "%TARGET%\games" mkdir "%TARGET%\games"

echo   [2/6] Building the application...
set "FILES="
for /r "%SRC%\src\app" %%F in (*.cs) do set "FILES=!FILES! "%%F""
"%CSC%" /nologo /target:winexe /optimize+ /platform:anycpu /out:"%TARGET%\ZachFreeOrbs.exe" /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.Web.Extensions.dll %FILES%
if errorlevel 1 goto buildfail

echo   [3/6] Building the stand-in runner...
"%CSC%" /nologo /target:winexe /optimize+ /platform:anycpu /out:"%TARGET%\runner.exe" /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll "%SRC%\src\runner\Runner.cs"
if errorlevel 1 goto buildfail

echo   [4/6] Fetching the Discord game catalogue...
powershell -NoProfile -ExecutionPolicy Bypass -Command ^
  "try { [Net.ServicePointManager]::SecurityProtocol=[Net.SecurityProtocolType]::Tls12; $c=New-Object Net.WebClient; $c.Headers.Add('user-agent','Mozilla/5.0'); $c.Headers.Add('accept','application/json'); $j=$c.DownloadString('https://discord.com/api/v9/applications/detectable'); if ($j.Length -gt 100) { $j | Set-Content -Encoding UTF8 '%TARGET%\data\games.seed.json' } } catch { }" >nul 2>&1

echo   [5/6] Creating shortcuts...
powershell -NoProfile -ExecutionPolicy Bypass -Command ^
  "$s=New-Object -ComObject WScript.Shell;" ^
  "$d=$s.CreateShortcut([Environment]::GetFolderPath('Desktop')+'\Zach Free Orbs.lnk');" ^
  "$d.TargetPath='%TARGET%\ZachFreeOrbs.exe'; $d.WorkingDirectory='%TARGET%'; $d.Save();" ^
  "$m=Join-Path ([Environment]::GetFolderPath('StartMenu')) 'Programs';" ^
  "$p=$s.CreateShortcut((Join-Path $m 'Zach Free Orbs.lnk'));" ^
  "$p.TargetPath='%TARGET%\ZachFreeOrbs.exe'; $p.WorkingDirectory='%TARGET%'; $p.Save()" >nul 2>&1

copy /y "%SRC%\Uninstall.cmd" "%TARGET%\Uninstall.cmd" >nul
copy /y "%SRC%\LICENSE" "%TARGET%\LICENSE.txt" >nul 2>&1

echo   [6/6] Registering the uninstaller...
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Uninstall\ZachFreeOrbs" /v DisplayName /t REG_SZ /d "Zach Free Orbs (private)" /f >nul
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Uninstall\ZachFreeOrbs" /v DisplayVersion /t REG_SZ /d "1.0.0" /f >nul
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Uninstall\ZachFreeOrbs" /v Publisher /t REG_SZ /d "Zach Free Orbs" /f >nul
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Uninstall\ZachFreeOrbs" /v InstallLocation /t REG_SZ /d "%TARGET%" /f >nul
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Uninstall\ZachFreeOrbs" /v DisplayIcon /t REG_SZ /d "%TARGET%\ZachFreeOrbs.exe" /f >nul
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Uninstall\ZachFreeOrbs" /v UninstallString /t REG_SZ /d "\"%TARGET%\Uninstall.cmd\"" /f >nul
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Uninstall\ZachFreeOrbs" /v NoModify /t REG_DWORD /d 1 /f >nul
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Uninstall\ZachFreeOrbs" /v NoRepair /t REG_DWORD /d 1 /f >nul

echo.
echo   Done. Launching Zach Free Orbs...
start "" "%TARGET%\ZachFreeOrbs.exe"
timeout /t 2 >nul
exit /b 0

:nocsc
echo   [X] The .NET Framework compiler was not found.
echo       Windows 10 and 11 ship it by default. Reinstall .NET Framework 4.8:
echo       https://dotnet.microsoft.com/download/dotnet-framework/net48
pause
exit /b 1

:buildfail
echo.
echo   [X] Compilation failed. Nothing was installed.
echo       Copy the messages above into an issue.
pause
exit /b 1
