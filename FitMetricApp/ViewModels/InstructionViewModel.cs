using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitMetricApp.Services;

namespace FitMetricApp.ViewModels;

public partial class InstructionViewModel : ObservableObject
{
    [RelayCommand]
    private void ToggleLanguage()
    {
        LocalizationResourceManager.Instance.ToggleLanguage();
    }

    [RelayCommand]
    private async Task GoBackAsync()
    {
        try
        {
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Navigation Back Error]: {ex.Message}");
        }
    }
}
