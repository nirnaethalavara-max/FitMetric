# FitMetric

*[Беларуская](#беларуская) | [English](#english)*

---

## Беларуская

**FitMetric** — кросплатформавы мабільны і дэсктопны дадатак для разліку працэнта падскурнага тлушчу ў арганізме па формуле ВМС ЗША (US Navy Body Fat Formula). Праект спалучае высокапрадукцыйнае матэматычнае ядро на **C++** і сучасны карыстальніцкі інтэрфейс на **.NET MAUI**.

### Асноўныя магчымасці
* **Разлік працэнта тлушчу** для мужчын (па росце, аб'ёме шыі і таліі) і жанчын (з дадатковым улікам аб'ёму сцёгнаў).
* **Валідацыя ўваходных дадзеных:** абарона ад некарэктных замераў на ўзроўні натыўнай C++ бібліятэкі і інтэрфейсу.
* **Ацэнка выніку:** аўтаматычны вывад рэкамендацый на аснове атрыманага паказчыка.
* **Пакрыццё тэстамі:** модульнае тэсціраванне натыўных функцый праз P/Invoke з выкарыстаннем xUnit.

### Архітэктура праекта
* **`FitMetric/`** — натыўная бібліятэка на C++ (CMake), якая рэалізуе матэматычныя формулы разліку (`FatPercentMale`, `FatPercentFemale`) з экспартам функцый праз `extern "C"`.
* **`FitMetricApp/`** — кліенцкі дадатак на .NET 10 MAUI (Android, Windows, iOS, macOS), які ўзаемадзейнічае з C++ ядром (`libFitMetric.so` / `FitMetric.dll`).
* **`FitMetricTests/`** — праект модульнага тэсціравання на базе xUnit для праверкі карэктнасці разлікаў і апрацоўкі памылак.
* **`build_android.bat`** — скрыпт аўтаматызацыі зборкі натыўных `.so` бібліятэк пад Android (`arm64-v8a`, `x86_64`).

### Тэхналогіі
* **Ядро:** C++ (CMake, `<cmath>`)
* **Інтэрфейс:** C#, .NET 10, .NET MAUI (XAML)
* **Узаемадзеянне:** P/Invoke (`DllImport`)
* **Тэсціраванне:** xUnit

### Зборка і запуск

1. **Кланаванне рэпазіторыя:**
   ```bash
   git clone https://github.com
   cd FitMetric
   ```

2. **Зборка C++ ядра:**
   * Для Windows (x64-Debug): збярыце CMake-праект у папку `out/build/x64-Debug` (неабходна для запуску тэстаў).
   * Для Android: запусціце скрыпт `build_android.bat`, каб скомпіляваць `libFitMetric.so` для архітэктур `arm64-v8a` і `x86_64`.

3. **Запуск дадатку і тэстаў:**
   * Адкрыйце рашэнне ў Visual Studio або выканайце праз CLI:
   ```bash
   dotnet test FitMetricTests/FitMetricTests.csproj
   dotnet build FitMetricApp/FitMetricApp.csproj
   ```

---

## English

**FitMetric** is a cross-platform mobile and desktop application for calculating body fat percentage using the US Navy Body Fat Formula. The project combines a high-performance **C++** mathematical core with a modern **.NET MAUI** user interface.

### Key Features
* **Body Fat Calculation** for males (based on height, neck, and waist circumferences) and females (additionally accounting for hip circumference).
* **Input Validation:** Built-in protection against invalid measurements both in the native C++ library and the UI layer.
* **Result Assessment:** Instant feedback and recommendations based on the calculated body fat percentage.
* **Unit Testing:** Automated testing of native C++ functions via P/Invoke using xUnit.

### Project Structure
* **`FitMetric/`** — Native C++ library (CMake) implementing the core calculation formulas (`FatPercentMale`, `FatPercentFemale`) exported via `extern "C"`.
* **`FitMetricApp/`** — .NET 10 MAUI client application (Android, Windows, iOS, macOS) interacting with the native C++ core (`libFitMetric.so` / `FitMetric.dll`).
* **`FitMetricTests/`** — xUnit test suite verifying calculation accuracy and error handling (`-1.0` error code for invalid inputs).
* **`build_android.bat`** — Automation script for building native Android `.so` libraries (`arm64-v8a`, `x86_64`).

### Tech Stack
* **Core:** C++ (CMake, `<cmath>`)
* **UI:** C#, .NET 10, .NET MAUI (XAML)
* **Interop:** P/Invoke (`DllImport`)
* **Testing:** xUnit

### Build & Run

1. **Clone the repository:**
   ```bash
   git clone https://github.com
   cd FitMetric
   ```

2. **Build the C++ Core:**
   * For Windows (`x64-Debug`): Build the CMake project into `out/build/x64-Debug` (required for running unit tests).
   * For Android: Run `build_android.bat` to compile `libFitMetric.so` for `arm64-v8a` and `x86_64` ABIs.

3. **Run Tests & Application:**
   * Open the solution in Visual Studio or run via .NET CLI:
   ```bash
   dotnet test FitMetricTests/FitMetricTests.csproj
   dotnet build FitMetricApp/FitMetricApp.csproj
   ```
