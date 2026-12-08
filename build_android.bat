@echo off
chcp 65001 >nul
setlocal

:: 1. Аўтаматычна знаходзім шлях да любой усталяванай Visual Studio (2022, 2026 і г.д.)
for /f "usebackq tokens=*" %%i in (`"%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe" -latest -property installationPath`) do (
    set "VS_PATH=%%i"
)

set "CMAKE_EXE=%VS_PATH%\Common7\IDE\CommonExtensions\Microsoft\CMake\CMake\bin\cmake.exe"
set "NINJA_EXE=%VS_PATH%\Common7\IDE\CommonExtensions\Microsoft\CMake\Ninja\ninja.exe"
set "NDK_PATH=C:\Program Files (x86)\Android\android-sdk\ndk"

:: 2. Шукаем усталяваны Android NDK
if not exist "%NDK_PATH%" (
    echo [ПАМЫЛКА] Папка NDK не знойдзена: %NDK_PATH%
    echo Усталюйце NDK праз Tools - Android - Android SDK Manager - Tools - NDK!
    pause
    exit /b 1
)

for /f "delims=" %%i in ('dir /b /ad /o-n "%NDK_PATH%"') do (
    set "LATEST_NDK=%NDK_PATH%\%%i"
    goto :found_ndk
)

:found_ndk
echo Выкарыстоўваецца VS: %VS_PATH%
echo Выкарыстоўваецца NDK: %LATEST_NDK%

:: 3. Зборка для эмулятара Android (x86_64)
"%CMAKE_EXE%" -B build_android_x64 -G Ninja ^
    -DCMAKE_MAKE_PROGRAM="%NINJA_EXE%" ^
    -DCMAKE_TOOLCHAIN_FILE="%LATEST_NDK%\build\cmake\android.toolchain.cmake" ^
    -DANDROID_ABI=x86_64 ^
    -DANDROID_PLATFORM=android-24
"%CMAKE_EXE%" --build build_android_x64

:: 4. Зборка для рэальных тэлефонаў (arm64-v8a)
"%CMAKE_EXE%" -B build_android_arm64 -G Ninja ^
    -DCMAKE_MAKE_PROGRAM="%NINJA_EXE%" ^
    -DCMAKE_TOOLCHAIN_FILE="%LATEST_NDK%\build\cmake\android.toolchain.cmake" ^
    -DANDROID_ABI=arm64-v8a ^
    -DANDROID_PLATFORM=android-24
"%CMAKE_EXE%" --build build_android_arm64

:: 5. Аўтаматычнае капіраванне ў праект MAUI
mkdir "FitMetricApp\Platforms\Android\NativeLibs\x86_64" 2>nul
mkdir "FitMetricApp\Platforms\Android\NativeLibs\arm64-v8a" 2>nul

copy /Y "build_android_x64\libFitMetric.so" "FitMetricApp\Platforms\Android\NativeLibs\x86_64\"
copy /Y "build_android_arm64\libFitMetric.so" "FitMetricApp\Platforms\Android\NativeLibs\arm64-v8a\"

echo Гатова! Бібліятэкі для Android сабраныя і скапіяваныя.
pause