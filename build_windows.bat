@echo off
setlocal

for /f "usebackq tokens=*" %%i in (`"%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe" -latest -property installationPath`) do (
    set "VS_PATH=%%i"
)

set "CMAKE_EXE=%VS_PATH%\Common7\IDE\CommonExtensions\Microsoft\CMake\CMake\bin\cmake.exe"

echo VS: "%VS_PATH%"
echo Building FitMetric.dll for Windows...

call "%VS_PATH%\VC\Auxiliary\Build\vcvars64.bat"
"%CMAKE_EXE%" --preset x64-release
"%CMAKE_EXE%" --build out/build/x64-release

echo DONE! FitMetric.dll is ready.
pause

