using FitMetricApp.Services;
using FitMetricApp.ViewModels;
using System.Drawing;

namespace FitMetricTests;

public class MainViewModelTests
{
    [Fact]
    public async Task CalculateCommand_ValidMaleInput_SavesToDbAndSetsNormalAdvice()
    {
        var fakeDb = new FakeDatabaseService();
        var fakeCalc = new FakeFatCalculatorService { FixedResult = 18.0 }; // норма для мужчын <= 24%
        var vm = new MainViewModel(fakeDb, fakeCalc)
        {
            SelectedGenderIndex = 0, // Male
            HeightText = "180,5",    // правяраем парсінг з коскай
            NeckText = "40",
            WaistText = "85"
        };

        await vm.CalculateCommand.ExecuteAsync(null);

        Assert.Single(fakeDb.Storage);
        Assert.Equal(18.0, fakeDb.Storage[0].FatPercent);
        Assert.Equal(Colors.Green, vm.AdviceColor);
        Assert.Contains("18", vm.ResultText);
    }

    [Fact]
    public async Task CalculateCommand_HighFatFemale_SetsReduceAdvice()
    {
        var fakeDb = new FakeDatabaseService();
        var fakeCalc = new FakeFatCalculatorService { FixedResult = 34.5 }; // вышэй за норму 31% для жанчын
        var vm = new MainViewModel(fakeDb, fakeCalc)
        {
            SelectedGenderIndex = 1, // Female
            HeightText = "165",
            NeckText = "35",
            WaistText = "88",
            HipText = "105"
        };

        await vm.CalculateCommand.ExecuteAsync(null);

        Assert.Single(fakeDb.Storage);
        Assert.Equal(Colors.OrangeRed, vm.AdviceColor);
    }

    [Fact]
    public async Task CalculateCommand_EmptyOrInvalidInput_DoesNotSaveToDb()
    {
        var fakeDb = new FakeDatabaseService();
        var fakeCalc = new FakeFatCalculatorService();
        var vm = new MainViewModel(fakeDb, fakeCalc)
        {
            HeightText = "abc",
            NeckText = "",
            WaistText = "-10"
        };

        await vm.CalculateCommand.ExecuteAsync(null);

        Assert.Empty(fakeDb.Storage);
        Assert.Equal(string.Empty, vm.AdviceText);
    }

    [Fact]
    public void ToggleLanguageCommand_SwitchesBetweenBelarusianAndEnglish()
    {
        var vm = new MainViewModel(new FakeDatabaseService(), new FakeFatCalculatorService());
        bool initialIsBe = LocalizationResourceManager.Instance.IsBelarusian;

        vm.ToggleLanguageCommand.Execute(null);

        Assert.NotEqual(initialIsBe, LocalizationResourceManager.Instance.IsBelarusian);
    }
}
