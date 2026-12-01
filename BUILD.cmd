@echo off
setlocal
cd /d "%~dp0"
set "VSWHERE=%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe"
if not exist "%VSWHERE%" (
  echo Install Visual Studio 2022 with .NET desktop development first.
  pause
  exit /b 1
)
set "MSBUILD="
for /f "usebackq delims=" %%i in (`"%VSWHERE%" -latest -products * -requires Microsoft.Component.MSBuild -find MSBuild\Current\Bin\MSBuild.exe`) do set "MSBUILD=%%i"
if not defined MSBUILD (
  echo MSBuild not found. Install .NET desktop development workload.
  pause
  exit /b 1
)
"%MSBUILD%" WindowsApplication2.sln /t:Rebuild /p:Configuration=Debug /p:Platform="Any CPU" /nologo /fl /flp:LogFile=build.log;Verbosity=normal
if errorlevel 1 (
  echo Build failed. See build.log.
  pause
  exit /b 1
)
echo Build successful. Open WindowsApplication2\bin\Debug\WindowsApplication2.exe
pause
