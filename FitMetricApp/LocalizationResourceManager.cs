using System.ComponentModel;
using System.Globalization;
using FitMetricApp.Strings;

namespace FitMetricApp;

public class LocalizationResourceManager : INotifyPropertyChanged
{
    public static LocalizationResourceManager Instance { get; } = new();

    public event PropertyChangedEventHandler? PropertyChanged;

    public CultureInfo CurrentCulture { get; private set; } =
    CultureInfo.CurrentUICulture.TwoLetterISOLanguageName is "be" or "ru"
        ? new CultureInfo("be")
        : new CultureInfo("en");


    public string this[string resourceKey] =>
        AppResources.ResourceManager.GetString(resourceKey, CurrentCulture) ?? resourceKey;

    public void SetCulture(CultureInfo culture)
    {
        CurrentCulture = culture;
        AppResources.Culture = culture;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
    }
}
