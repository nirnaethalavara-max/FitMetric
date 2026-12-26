using FitMetricApp.ViewModels;

namespace FitMetricApp.Views;

public partial class InstructionPage : ContentPage
{
    public InstructionPage(InstructionViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
