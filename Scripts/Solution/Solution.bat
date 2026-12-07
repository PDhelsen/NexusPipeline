@echo off

set Root=%~dp0..\..\
python %Root%Scripts\Solution\Solution.py

if errorlevel 1 (pause) else (exit /b 0)
