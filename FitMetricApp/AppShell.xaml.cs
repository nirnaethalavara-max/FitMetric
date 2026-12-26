using FitMetricApp.Services;
using FitMetricApp.Views;

namespace FitMetricApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(InstructionPage), typeof(InstructionPage));

        LocalizationResourceManager.Instance.CultureChanged += (_, _) => UpdateTabTitles();
        UpdateTabTitles();
    }

    private void UpdateTabTitles()
    {
        CalculatorTab.Title = LocalizationResourceManager.Instance["TabCalculator"];
        HistoryTab.Title = LocalizationResourceManager.Instance["TabHistory"];
    }
}
