
@echo off

set "VSWHERE=%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe"

for /f "usebackq tokens=*" %%i in (`"%VSWHERE%" -latest -products * -property installationPath`) do set "VSINSTALL=%%i"

if not defined VSINSTALL (
    echo Visual Studio installation not found.
    exit /b 1
)

call "%VSINSTALL%\Common7\Tools\VsDevCmd.bat"

powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0RunActiveCs.ps1" %*
