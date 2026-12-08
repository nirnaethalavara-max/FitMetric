using System.Runtime.InteropServices;

namespace FitMetricTests;

public static class MathCoreWrapper
{
    [DllImport("FitMetric.dll", CallingConvention = CallingConvention.Cdecl)]
    public static extern double FatPercentMale(double height, double neck, double waist);

    [DllImport("FitMetric.dll", CallingConvention = CallingConvention.Cdecl)]
    public static extern double FatPercentFemale(double height, double neck, double waist, double hip);
}
