namespace FitMetricApp.Services;

public interface IFatCalculatorService
{
    double CalculateFatPercent(bool isFemale, double height, double neck, double waist, double hip = 0);
}
