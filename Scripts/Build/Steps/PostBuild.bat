@echo off

set Root=%~dp0..\..\..\

set Project=""
set Configuration=""
for /F "tokens=1-2 delims=_" %%A in ("%1") do (
    set Project=%%A
    set Configuration=%%B
)

set Artifacts=%Root%builds\artifacts\
set Binaries=%Root%builds\binaries\%Project%_%Configuration%\
robocopy %Binaries% %Artifacts% "*.exe" "*.dll" "*.deps.json" "*.runtimeconfig.json" /it /is /v 

if errorlevel 1 (pause) else (exit /b 0)
