using System.Runtime.InteropServices;

namespace FitMetricApp.Services;

public static class MathCoreWrapper
{
#if IOS
    private const string LibraryName = "__Internal";
#else
    // Для Android аўтаматычна падхопіць libFitMetric.so, а для Windows — FitMetric.dll
    private const string LibraryName = "FitMetric";
#endif

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern double FatPercentMale(double height, double neck, double waist);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    public static extern double FatPercentFemale(double height, double neck, double waist, double hip);
}
