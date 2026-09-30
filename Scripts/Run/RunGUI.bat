@echo off

set Root=%~dp0..\..\

pushd %Root%
call %Root%builds\artifacts\NexusLauncher.exe %*
popd

if errorlevel 1 (pause) else (exit /b 0)