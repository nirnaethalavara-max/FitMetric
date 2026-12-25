@echo off
setlocal

for /f "usebackq tokens=*" %%i in (`"%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe" -latest -property installationPath`) do (
    set "VS_PATH=%%i"
)

set "CMAKE_EXE=%VS_PATH%\Common7\IDE\CommonExtensions\Microsoft\CMake\CMake\bin\cmake.exe"
set "NINJA_EXE=%VS_PATH%\Common7\IDE\CommonExtensions\Microsoft\CMake\Ninja\ninja.exe"
set "NDK_PATH=C:\Program Files (x86)\Android\android-sdk\ndk"

echo === 1. Building for Windows (x64) ===
call "%VS_PATH%\VC\Auxiliary\Build\vcvars64.bat"
"%CMAKE_EXE%" --preset x64-release
"%CMAKE_EXE%" --build out/build/x64-release

echo === 2. Checking Android NDK ===
if not exist "%NDK_PATH%" (
    echo [INFO] Android NDK not found. Skipping Android build.
    goto :done
)

for /f "delims=" %%i in ('dir /b /ad /o-n "%NDK_PATH%"') do (
    set "LATEST_NDK=%NDK_PATH%\%%i"
    goto :build_android
)

:build_android
echo === 3. Building for Android (x86_64 and arm64-v8a) ===
"%CMAKE_EXE%" -B build_android_x64 -G Ninja -DCMAKE_MAKE_PROGRAM="%NINJA_EXE%" -DCMAKE_TOOLCHAIN_FILE="%LATEST_NDK%\build\cmake\android.toolchain.cmake" -DANDROID_ABI=x86_64 -DANDROID_PLATFORM=android-24
"%CMAKE_EXE%" --build build_android_x64

"%CMAKE_EXE%" -B build_android_arm64 -G Ninja -DCMAKE_MAKE_PROGRAM="%NINJA_EXE%" -DCMAKE_TOOLCHAIN_FILE="%LATEST_NDK%\build\cmake\android.toolchain.cmake" -DANDROID_ABI=arm64-v8a -DANDROID_PLATFORM=android-24
"%CMAKE_EXE%" --build build_android_arm64

mkdir "FitMetricApp\Platforms\Android\NativeLibs\x86_64" 2>nul
mkdir "FitMetricApp\Platforms\Android\NativeLibs\arm64-v8a" 2>nul

copy /Y "build_android_x64\libFitMetric.so" "FitMetricApp\Platforms\Android\NativeLibs\x86_64\"
copy /Y "build_android_arm64\libFitMetric.so" "FitMetricApp\Platforms\Android\NativeLibs\arm64-v8a\"

:done
echo === ALL DONE! ===
pause
