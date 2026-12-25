using System.Globalization;

namespace FitMetricApp;

public partial class MainPage : ContentPage
{
    private bool _isBelarusian = true;
    public MainPage()
    {
        InitializeComponent();
        GenderPicker.SelectedIndex = 0; // Па змаўчанні абраны "Мужчына"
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

        // Скідаем тэкст выніку пры змене мовы
        ResultLabel.Text = LocalizationResourceManager.Instance["DefaultResult"];
        AdviceLabel.Text = "";
    }

    // Паказваем або хаваем поле сцёгнаў пры змене полу
    private void OnGenderChanged(object? sender, EventArgs e)
    {
        bool isFemale = GenderPicker.SelectedIndex == 1;
        HipEntry.IsVisible = isFemale;
    }

    // Дапаможны метад для бяспечнага чытання лічбаў (працуе і з кропкай, і з коскай)
    private bool TryParseInput(string? text, out double value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(text)) return false;

        string normalized = text.Trim().Replace(',', '.');
        return double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out value);
    }

    private void OnCalculateClicked(object? sender, EventArgs e)
    {
        bool isFemale = GenderPicker.SelectedIndex == 1;

        if (!TryParseInput(HeightEntry.Text, out double height) ||
            !TryParseInput(NeckEntry.Text, out double neck) ||
            !TryParseInput(WaistEntry.Text, out double waist))
        {
            ResultLabel.Text = "Калі ласка, увядзіце карэктныя лічбы!";
            AdviceLabel.Text = "";
            return;
        }

        double fatPercent;

        if (isFemale)
        {
            if (!TryParseInput(HipEntry.Text, out double hip))
            {
                ResultLabel.Text = "Увядзіце аб'ём сцёгнаў!";
                AdviceLabel.Text = "";
                return;
            }
            fatPercent = MathCoreWrapper.FatPercentFemale(height, neck, waist, hip);
        }
        else
        {
            fatPercent = MathCoreWrapper.FatPercentMale(height, neck, waist);
        }

        // Праверка на код памылкі -1.0, які вяртае наш C++ код
        if (fatPercent < 0)
        {
            ResultLabel.Text = "Памылка ў замерах (талія павінна быць большая за шыю).";
            AdviceLabel.Text = "";
            return;
        }

        ResultLabel.Text = $"Ваш працэнт тлушчу: {fatPercent:F1}%";

        // Ацэнка выніку (парогі можна змяніць пад вашы патрабаванні)
        double limit = isFemale ? 31.0 : 24.0;
        if (fatPercent > limit)
        {
            AdviceLabel.Text = "Рэкамендуецца знізіць вагу";
            AdviceLabel.TextColor = Colors.OrangeRed;
        }
        else
        {
            AdviceLabel.Text = "Ваша форма ў межах нормы!";
            AdviceLabel.TextColor = Colors.Green;
        }
    }
}
