using System.Globalization;

namespace FitMetricApp;

public partial class InstructionPage : ContentPage
{
    public InstructionPage()
    {
        InitializeComponent();
    }

    private void OnLanguageClicked(object? sender, EventArgs e)
    {
        bool isBe = LocalizationResourceManager.Instance.CurrentCulture.TwoLetterISOLanguageName == "be";
        var culture = new CultureInfo(isBe ? "en" : "be");
        LocalizationResourceManager.Instance.SetCulture(culture);

        // Абнаўляем загалоўкі ўкладак Shell
        if (Shell.Current is AppShell appShell)
        {
            foreach (var item in appShell.Items)
            {
                if (item is TabBar tabBar)
                {
                    foreach (var section in tabBar.Items)
                    {
                        if (section.CurrentItem?.Route == "MainPage")
                            section.Title = LocalizationResourceManager.Instance["TabCalculator"];
                        else if (section.CurrentItem?.Route == "HistoryPage")
                            section.Title = LocalizationResourceManager.Instance["TabHistory"];
                    }
                }
            }
        }
    }

    private async void OnBackToCalculatorClicked(object? sender, EventArgs e)
    {
        // Вяртаемся назад да калькулятара
        await Shell.Current.GoToAsync("..");
    }
}
