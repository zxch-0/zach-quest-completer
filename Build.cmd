@echo off
setlocal EnableExtensions EnableDelayedExpansion
title Zach Free Orbs - Build

set "SRC=%~dp0"
if "%SRC:~-1%"=="\" set "SRC=%SRC:~0,-1%"
set "OUT=%SRC%\dist\app"

set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
  echo .NET Framework compiler not found.
  exit /b 1
)

if exist "%OUT%" rmdir /s /q "%OUT%"
mkdir "%OUT%\data\icons"
mkdir "%OUT%\games"

set "FILES="
for /r "%SRC%\src\app" %%F in (*.cs) do set "FILES=!FILES! "%%F""
"%CSC%" /nologo /target:winexe /optimize+ /platform:anycpu /out:"%OUT%\ZachFreeOrbs.exe" /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.Web.Extensions.dll %FILES%
if errorlevel 1 exit /b 1

"%CSC%" /nologo /target:winexe /optimize+ /platform:anycpu /out:"%OUT%\runner.exe" /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll "%SRC%\src\runner\Runner.cs"
if errorlevel 1 exit /b 1

echo Built to %OUT%
