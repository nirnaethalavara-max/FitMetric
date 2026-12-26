using System.Globalization;

namespace FitMetricApp;

public partial class MainPage : ContentPage
{
    private bool _isBelarusian = true;
    private bool _isBusy = false;
    private readonly DatabaseService _dbService = new();
    private bool _isWelcomeShown = false;


    public MainPage()
    {
        InitializeComponent();

        // Бярэм мову, якая зараз актыўная ў менеджары
        _isBelarusian = LocalizationResourceManager.Instance.CurrentCulture.TwoLetterISOLanguageName == "be";
        UpdatePickerItems();
        // Падпісваемся на поўную загрузку старонкі ў візуальнае дрэва
        this.Loaded += OnMainPageLoaded;
    }


    private async void OnInstructionToolbarClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(InstructionPage));
    }



    private void UpdatePickerItems()
    {
        int currentIndex = GenderPicker.SelectedIndex;
        GenderPicker.Items.Clear();
        GenderPicker.Items.Add(LocalizationResourceManager.Instance["Male"]);
        GenderPicker.Items.Add(LocalizationResourceManager.Instance["Female"]);
        GenderPicker.SelectedIndex = currentIndex >= 0 ? currentIndex : 0;
    }

    private void OnLanguageClicked(object? sender, EventArgs e)
    {
        _isBelarusian = !_isBelarusian;
        var culture = new CultureInfo(_isBelarusian ? "be" : "en");
        LocalizationResourceManager.Instance.SetCulture(culture);
        UpdatePickerItems();

        // Бяспечна абнаўляем назвы ўкладак без знішчэння акна праграмы
        if (Shell.Current is AppShell appShell)
        {
            appShell.UpdateTabTitles();
        }

        // Скідаем тэкст выніку пры змене мовы
        ResultLabel.Text = LocalizationResourceManager.Instance["DefaultResult"];
        AdviceLabel.Text = "";
    }



    private void OnGenderChanged(object? sender, EventArgs e)
    {
        bool isFemale = GenderPicker.SelectedIndex == 1;
        HipEntry.IsVisible = isFemale;
    }

    private bool TryParseInput(string? text, out double value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(text)) return false;

        string normalized = text.Trim().Replace(',', '.');
        return double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out value);
    }

    private async void OnCalculateClicked(object? sender, EventArgs e)
    {
        // Абарона ад выпадковага двайнога кліку
        if (_isBusy) return;
        _isBusy = true;

        try
        {
            bool isFemale = GenderPicker.SelectedIndex == 1;

            if (!TryParseInput(HeightEntry.Text, out double height) ||
                !TryParseInput(NeckEntry.Text, out double neck) ||
                !TryParseInput(WaistEntry.Text, out double waist))
            {
                ResultLabel.Text = LocalizationResourceManager.Instance["ErrorInvalidInput"];
                AdviceLabel.Text = "";
                return;
            }

            double fatPercent;
            double hip = 0;

            if (isFemale)
            {
                if (!TryParseInput(HipEntry.Text, out hip))
                {
                    ResultLabel.Text = LocalizationResourceManager.Instance["ErrorEnterHip"];
                    AdviceLabel.Text = "";
                    return;
                }
                fatPercent = MathCoreWrapper.FatPercentFemale(height, neck, waist, hip);
            }
            else
            {
                fatPercent = MathCoreWrapper.FatPercentMale(height, neck, waist);
            }

            if (fatPercent < 0)
            {
                ResultLabel.Text = LocalizationResourceManager.Instance["ErrorMeasurements"];
                AdviceLabel.Text = "";
                return;
            }

            // Выводзім вынік на абранай мове
            string format = LocalizationResourceManager.Instance["ResultFormat"];
            ResultLabel.Text = string.Format(format, fatPercent);

            double limit = isFemale ? 31.0 : 24.0;
            if (fatPercent > limit)
            {
                AdviceLabel.Text = LocalizationResourceManager.Instance["AdviceReduce"];
                AdviceLabel.TextColor = Colors.OrangeRed;
            }
            else
            {
                AdviceLabel.Text = LocalizationResourceManager.Instance["AdviceNormal"];
                AdviceLabel.TextColor = Colors.Green;
            }

            // Захоўваем вынік у SQLite
            // Захоўваем вынік у SQLite
            var record = new MeasurementRecord
            {
                Date = DateTime.Now,
                IsFemale = isFemale,
                Height = height,
                Neck = neck,
                Waist = waist,
                Hip = hip,
                FatPercent = Math.Round(fatPercent, 1)
            };

            bool isSaved = await _dbService.SaveMeasurementAsync(record);
            if (!isSaved)
            {
                await DisplayAlertAsync(
                    "FitMetric",
                    _isBelarusian
                        ? "Вынік разлічаны, але не ўдалося захаваць яго ў гісторыю."
                        : "Result calculated, but failed to save to history.",
                    "OK"
                );
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Calculate Error]: {ex.Message}");
            await DisplayAlertAsync(
                "Error",
                _isBelarusian
                    ? "Адбылася нечаканая памылка пры разліку."
                    : "An unexpected error occurred during calculation.",
                "OK"
            );
        }
        finally
        {
            _isBusy = false;
        }

    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Абнаўляем спіс полу пры вяртанні са старонкі інструкцыі
        _isBelarusian = LocalizationResourceManager.Instance.CurrentCulture.TwoLetterISOLanguageName == "be";
        UpdatePickerItems();
    }

    private async void OnMainPageLoaded(object? sender, EventArgs e)
    {
        if (_isWelcomeShown) return;
        _isWelcomeShown = true;

        bool readInstruction = await DisplayAlertAsync(
            "FitMetric",
            "Жадаеце прачытаць інструкцыю?\nWould you like to read the instructions?",
            "Інструкцыя / Instructions",
            "Калькулятар / Calculator"
        );

        if (readInstruction)
        {
            await Shell.Current.GoToAsync(nameof(InstructionPage));
        }
    }

}
