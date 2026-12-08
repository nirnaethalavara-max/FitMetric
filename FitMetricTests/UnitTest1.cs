using Xunit;

namespace FitMetricTests;

public class UnitTest1
{
    [Fact]
    public void FatPercentMale_ValidData_ReturnsExpectedResult()
    {
        // Падрыхтоўка дадзеных: рост 180 см, шыя 40 см, талія 90 см
        double height = 180.0;
        double neck = 40.0;
        double waist = 90.0;

        // Выклік вашай C++ формулы
        double result = MathCoreWrapper.FatPercentMale(height, neck, waist);

        // Правяраем, што вынік знаходзіцца ў разумных межах (напрыклад, ад 15% да 22%)
        Assert.InRange(result, 15.0, 22.0);
    }

    [Fact]
    public void FatPercentFemale_ValidData_ReturnsExpectedResult()
    {
        // Падрыхтоўка дадзеных: рост 165 см, шыя 34 см, талія 70 см, сцёгны 95 см
        double height = 165.0;
        double neck = 34.0;
        double waist = 70.0;
        double hip = 95.0;

        double result = MathCoreWrapper.FatPercentFemale(height, neck, waist, hip);

        // Правяраем чаканы дыяпазон для жанчын (прыкладна 20% - 26%)
        Assert.InRange(result, 20.0, 26.0);
    }

    [Fact]
    public void FatPercentMale_InvalidWaist_ReturnsErrorCode()
    {
        // Памылковыя дадзеныя: талія меншая за шыю
        double result = MathCoreWrapper.FatPercentMale(180.0, 45.0, 40.0);

        // Правяраем, што C++ вярнуў наш код памылкі -1.0
        Assert.Equal(-1.0, result);
    }
}
