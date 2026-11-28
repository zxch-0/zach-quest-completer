@echo off
setlocal EnableExtensions
title Zach Free Orbs - Pack

set "SRC=%~dp0"
if "%SRC:~-1%"=="\" set "SRC=%SRC:~0,-1%"
set "DIST=%SRC%\dist"
set "STAGE=%DIST%\zach-free-orbs"

if not exist "%DIST%" mkdir "%DIST%"
if exist "%STAGE%" rmdir /s /q "%STAGE%"
mkdir "%STAGE%"

robocopy "%SRC%\src" "%STAGE%\src" /E /NFL /NDL /NJH /NJS >nul
copy /y "%SRC%\Install.cmd" "%STAGE%\Install.cmd" >nul
copy /y "%SRC%\Uninstall.cmd" "%STAGE%\Uninstall.cmd" >nul
copy /y "%SRC%\LICENSE" "%STAGE%\LICENSE" >nul
copy /y "%SRC%\README.md" "%STAGE%\README.md" >nul

if exist "%DIST%\zach-free-orbs.zip" del /q "%DIST%\zach-free-orbs.zip"
powershell -NoProfile -ExecutionPolicy Bypass -Command "Compress-Archive -Path '%STAGE%\*' -DestinationPath '%DIST%\zach-free-orbs.zip' -Force"

echo Packed: %DIST%\zach-free-orbs.zip
