@echo off
setlocal
cd /d "%~dp0"
set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
    echo Compiler .NET Framework tidak ditemukan. Pembantu cetak tidak dapat dijalankan.
    pause
    exit /b 1
)
"%CSC%" /nologo /target:exe /out:"PembantuCetakRP58.exe" /reference:System.Web.Extensions.dll "PembantuCetakRP58.cs"
if errorlevel 1 (
    echo Gagal menyiapkan pembantu cetak.
    pause
    exit /b 1
)
"%~dp0PembantuCetakRP58.exe"
if errorlevel 1 (
    echo Pembantu cetak berhenti karena kesalahan.
    pause
)
endlocal
