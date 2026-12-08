cmake_minimum_required(VERSION 3.10)

if(ANDROID OR CMAKE_SYSTEM_NAME STREQUAL "Android")
    file(GLOB NDK_DIRS "C:/Program Files (x86)/Android/android-sdk/ndk/*")
    list(SORT NDK_DIRS ORDER DESCENDING)
    list(GET NDK_DIRS 0 LATEST_NDK)
    set(CMAKE_TOOLCHAIN_FILE "${LATEST_NDK}/build/cmake/android.toolchain.cmake" CACHE FILEPATH "" FORCE)
    set(ANDROID_ABI "arm64-v8a" CACHE STRING "" FORCE)
    set(ANDROID_PLATFORM "android-24" CACHE STRING "" FORCE)
endif()
# Назва бібліятэкі
project(FitMetric VERSION 1.0)

# Указваем сучасны стандарт C++
set(CMAKE_CXX_STANDARD 17)
set(CMAKE_CXX_STANDARD_REQUIRED ON)

# Аўтаматычны выбар тыпу бібліятэкі пад платформу:
# Для iOS патрэбна статычная бібліятэка (.a), для Windows і Android — дынамічная (.dll / .so)
if(IOS)
    set(LIB_TYPE STATIC)
else()
    set(LIB_TYPE SHARED)
endif()

# Галоўная каманда: збіраем бібліятэку замест выканальнага файла
add_library(FitMetric ${LIB_TYPE}
    "FitMetric/FitMetric.cpp"
    "FitMetric/FitMetric.h"
)

# Падключаем матэматычную бібліятэку (m) для Linux/Android, калі патрабуецца
if(UNIX AND NOT APPLE)
    target_link_libraries(FitMetric m)
endif()
