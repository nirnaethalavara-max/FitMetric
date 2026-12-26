namespace FitMetricApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(InstructionPage), typeof(InstructionPage));
    }
}
