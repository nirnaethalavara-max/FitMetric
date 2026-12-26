using FitMetricApp.ViewModels;

namespace FitMetricApp.Views;

public partial class MainPage : ContentPage
{
    private readonly MainViewModel _viewModel;

    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
        Loaded += OnMainPageLoaded;
    }

    private async void OnMainPageLoaded(object? sender, EventArgs e)
    {
        Loaded -= OnMainPageLoaded;
        await _viewModel.CheckFirstRunAsync();
    }
}
