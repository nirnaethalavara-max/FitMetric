using System.Diagnostics;
using System.Runtime.InteropServices;

namespace FitMetricApp.Services;

public class FatCalculatorService : IFatCalculatorService
{
#if IOS
    private const string LibraryName = "__Internal";
#else
    private const string LibraryName = "FitMetric";
#endif

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    private static extern double FatPercentMale(double height, double neck, double waist);

    [DllImport(LibraryName, CallingConvention = CallingConvention.Cdecl)]
    private static extern double FatPercentFemale(double height, double neck, double waist, double hip);

    public double CalculateFatPercent(bool isFemale, double height, double neck, double waist, double hip = 0)
    {
        try
        {
            return isFemale
                ? FatPercentFemale(height, neck, waist, hip)
                : FatPercentMale(height, neck, waist);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Native Math Error]: {ex.Message}");
            return -1;
        }
    }
}
