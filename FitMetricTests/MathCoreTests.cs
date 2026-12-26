using FitMetricApp.Services;

namespace FitMetricTests;

public class MathCoreTests
{
    private readonly FatCalculatorService _calculator = new();

    [Fact]
    public void Calculate_MaleValidData_ReturnsExpectedRange()
    {
        double result = _calculator.CalculateFatPercent(isFemale: false, height: 180, neck: 40, waist: 90);
        Assert.InRange(result, 15.0, 22.0);
    }

    [Fact]
    public void Calculate_FemaleValidData_ReturnsExpectedRange()
    {
        double result = _calculator.CalculateFatPercent(isFemale: true, height: 165, neck: 34, waist: 70, hip: 95);
        Assert.InRange(result, 20.0, 26.0);
    }

    [Theory]
    [InlineData(false, 180, 45, 40, 0)]   // талія меншая за шыю
    [InlineData(true, 165, 35, 20, 15)]   // сума таліі і сцёгнаў меншая за шыю
    [InlineData(false, 0, 40, 90, 0)]     // нулявы рост
    [InlineData(false, -180, 40, 90, 0)]  // адмоўны рост
    public void Calculate_InvalidMeasurements_ReturnsErrorCode(bool isFemale, double h, double n, double w, double hip)
    {
        double result = _calculator.CalculateFatPercent(isFemale, h, n, w, hip);
        Assert.Equal(-1.0, result);
    }
}
