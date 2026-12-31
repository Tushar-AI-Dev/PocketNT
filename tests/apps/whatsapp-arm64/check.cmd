@echo off
cd /d "%~dp0"
C:\Windows\Microsoft.NET\FrameworkArm64\v4.0.30319\csc.exe /target:library /out:Hook.dll Hook.cs > build.txt 2>&1 || exit /b 1
set "DOTNET_STARTUP_HOOKS=%~dp0Hook.dll"
@echo off
cd /d "%~dp0app"
set "PATH=%~dp0runtime;%~dp0desktop;%~dp0vc;%PATH%"
set DOTNET_HOST_TRACE=1
set COREHOST_TRACE=1
set DOTNET_HOST_TRACEFILE=%~dp0trace.txt
set COREHOST_TRACEFILE=%~dp0trace.txt
echo starting > "%~dp0status.txt"
WhatsApp.Root.exe > "%~dp0log.txt" 2>&1
echo exit %errorlevel% >> "%~dp0status.txt"
