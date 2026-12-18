@echo off
setlocal
cd /d "%~dp0"
rem Prefer the platform matching a registered ACE InprocServer32 provider (64-bit vs 32-bit).
reg query "HKLM\SOFTWARE\Classes\CLSID\{3BE786A2-0366-4F5C-9434-25CF162E475E}\InprocServer32" /reg:64 >nul 2>&1 && goto run64
reg query "HKLM\SOFTWARE\Classes\CLSID\{3BE786A0-0366-4F5C-9434-25CF162E475E}\InprocServer32" /reg:64 >nul 2>&1 && goto run64
reg query "HKLM\SOFTWARE\Classes\CLSID\{3BE786A2-0366-4F5C-9434-25CF162E475E}\InprocServer32" /reg:32 >nul 2>&1 && goto run32
reg query "HKLM\SOFTWARE\Classes\CLSID\{3BE786A0-0366-4F5C-9434-25CF162E475E}\InprocServer32" /reg:32 >nul 2>&1 && goto run32
echo Microsoft Access ACE provider not detected. Trying 32-bit.
:run32
start "" /wait "%~dp0Run\x86\InventoryManagementSystem.exe"
exit /b %errorlevel%
:run64
start "" /wait "%~dp0Run\x64\InventoryManagementSystem.exe"
exit /b %errorlevel%
