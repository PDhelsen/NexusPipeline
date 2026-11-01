@echo off
setlocal EnableDelayedExpansion

set Root=%~dp0..\

set Target=%1
if [%Target%] == [] (set /p Target=Enter target directory:)

set Deploy=%Target%\NexusPipeline\
if exist %Deploy% rmdir /s /q %Deploy%
mkdir %Deploy%

set FolderLastIndex=3
set Folders[0]=NexusCLI
set Folders[1]=NexusLauncher
set Folders[2]=NexusPipeline
set Folders[3]=NexusPipeline.Common

mkdir %Deploy%Assets
mkdir %Deploy%Libraries
mkdir %Deploy%Resources
mkdir %Deploy%Scripts
robocopy %Root%Configs %Deploy%Configs /it /is /e /v
call :CopyFolder %Root%Sources %Deploy%Sources "*.cs *.xaml *.xaml.cs"
call :CopyFolder %Root%builds\binaries %Deploy%Builds "*.dll *.lib *.pdb *.json"
robocopy %Root%builds\artifacts %Deploy%

if errorlevel 1 (
	pause
) else (
	choice /M "Do you want to save %Deploy% to the NexusPipeline environment variable?"
	if %errorlevel%==1 (
		setx NexusPipeline %Target%\NexusPipeline
	)
	
	exit /b 0
)

::------------------------------------------------
:CopyFolder
setlocal

for /d %%F in (%1\*) do (
	call :ContainsSubstring %%~nxF
	if !Result!==true (
		robocopy %%F %2\%%~nxF %~3 /it /is /e /v
	)
)

endlocal
exit /b 0

::------------------------------------------------
:ContainsSubstring
setlocal
set "Contains=false"

for /L %%I in (0,1,%FolderLastIndex%) do (
	set "Folder=!Folders[%%I]!"
	echo %1 | findstr /i /c:"!Folder!" > nul
	if not errorlevel 1 (
		set "Contains=true"
	)
)

(endlocal & set "Result=%Contains%")
exit /b 0
