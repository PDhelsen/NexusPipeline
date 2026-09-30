@echo off

set Root=%~dp0..\..\..\

set Configuration=%1
if [%Configuration%] == [] (set /p Configuration=Enter Configuration:)

dotnet build %Root%NexusPipeline.sln -c %Configuration%

if errorlevel 1 (pause) else (exit /b 0)
