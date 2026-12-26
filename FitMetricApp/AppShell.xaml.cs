namespace FitMetricApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(InstructionPage), typeof(InstructionPage));
        UpdateTabTitles();
    }

    public void UpdateTabTitles()
    {
        CalculatorTab.Title = LocalizationResourceManager.Instance["TabCalculator"];
        HistoryTab.Title = LocalizationResourceManager.Instance["TabHistory"];
    }
}
