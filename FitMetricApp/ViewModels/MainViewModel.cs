using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitMetricApp.Models;
using FitMetricApp.Services;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;

namespace FitMetricApp.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IDatabaseService _dbService;
    private readonly IFatCalculatorService _calculatorService;
    private readonly LocalizationResourceManager _localization = LocalizationResourceManager.Instance;

    [ObservableProperty]
    private ObservableCollection<string> _genders = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsFemale))]
    private int _selectedGenderIndex;

    public bool IsFemale => SelectedGenderIndex == 1;

    [ObservableProperty]
    private string _heightText = string.Empty;

    [ObservableProperty]
    private string _neckText = string.Empty;

    [ObservableProperty]
    private string _waistText = string.Empty;

    [ObservableProperty]
    private string _hipText = string.Empty;

    [ObservableProperty]
    private string _resultText = string.Empty;

    [ObservableProperty]
    private string _adviceText = string.Empty;

    [ObservableProperty]
    private Color _adviceColor = Colors.Transparent;

    public MainViewModel(IDatabaseService dbService, IFatCalculatorService calculatorService)
    {
        _dbService = dbService;
        _calculatorService = calculatorService;

        UpdateLocalizedTexts(resetResult: true);
        _localization.CultureChanged += (_, _) => UpdateLocalizedTexts(resetResult: true);
    }

    private void UpdateLocalizedTexts(bool resetResult)
    {
        int savedIndex = SelectedGenderIndex;
        Genders =
        [
            _localization["Male"],
            _localization["Female"]
        ];
        SelectedGenderIndex = savedIndex >= 0 ? savedIndex : 0;

        if (resetResult)
        {
            ResultText = _localization["DefaultResult"];
            AdviceText = string.Empty;
        }
    }

    [RelayCommand]
    private void ToggleLanguage()
    {
        _localization.ToggleLanguage();
    }

    [RelayCommand]
    private async Task OpenInstructionAsync()
    {
        try
        {
            await Shell.Current.GoToAsync("InstructionPage");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Navigation Error]: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task CalculateAsync()
    {
        try
        {
            if (!TryParseInput(HeightText, out double height) ||
                !TryParseInput(NeckText, out double neck) ||
                !TryParseInput(WaistText, out double waist))
            {
                SetErrorState(_localization["ErrorInvalidInput"]);
                return;
            }

            double hip = 0;
            if (IsFemale && !TryParseInput(HipText, out hip))
            {
                SetErrorState(_localization["ErrorEnterHip"]);
                return;
            }

            double fatPercent = _calculatorService.CalculateFatPercent(IsFemale, height, neck, waist, hip);

            if (fatPercent < 0 || double.IsNaN(fatPercent) || double.IsInfinity(fatPercent))
            {
                SetErrorState(_localization["ErrorMeasurements"]);
                return;
            }

            string format = _localization["ResultFormat"];
            ResultText = string.Format(format, fatPercent);

            double limit = IsFemale ? 31.0 : 24.0;
            if (fatPercent > limit)
            {
                AdviceText = _localization["AdviceReduce"];
                AdviceColor = Colors.OrangeRed;
            }
            else
            {
                AdviceText = _localization["AdviceNormal"];
                AdviceColor = Colors.Green;
            }

            var record = new MeasurementRecord
            {
                Date = DateTime.Now,
                IsFemale = IsFemale,
                Height = height,
                Neck = neck,
                Waist = waist,
                Hip = hip,
                FatPercent = Math.Round(fatPercent, 1)
            };

            bool isSaved = await _dbService.SaveMeasurementAsync(record);
            if (!isSaved && Shell.Current is not null)
            {
                await Shell.Current.DisplayAlertAsync(
                    "FitMetric",
                    _localization.IsBelarusian
                        ? "Вынік разлічаны, але не ўдалося захаваць яго ў гісторыю."
                        : "Result calculated, but failed to save to history.",
                    "OK");
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Calculate Error]: {ex.Message}");
            if (Shell.Current is not null)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    _localization.IsBelarusian
                        ? "Адбылася нечаканая памылка пры разліку."
                        : "An unexpected error occurred during calculation.",
                    "OK");
            }
        }
    }

    public async Task CheckFirstRunAsync()
    {
        try
        {
            const string welcomeKey = "IsWelcomeShown";
            if (Preferences.Default.Get(welcomeKey, false))
                return;

            Preferences.Default.Set(welcomeKey, true);

            if (Shell.Current is null) return;

            bool readInstruction = await Shell.Current.DisplayAlertAsync(
                "FitMetric",
                "Жадаеце прачытаць інструкцыю?\nWould you like to read the instructions?",
                "Інструкцыя / Instructions",
                "Калькулятар / Calculator");

            if (readInstruction)
            {
                await Shell.Current.GoToAsync("InstructionPage");
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Welcome Dialog Error]: {ex.Message}");
        }
    }

    private void SetErrorState(string message)
    {
        ResultText = message;
        AdviceText = string.Empty;
    }

    private static bool TryParseInput(string? text, out double value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(text)) return false;

        string normalized = text.Trim().Replace(',', '.');
        return double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out value) && value > 0;
    }
}
