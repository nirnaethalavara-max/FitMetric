using System.ComponentModel;
using System.Globalization;
using FitMetricApp.Strings;

namespace FitMetricApp.Services;

public class LocalizationResourceManager : INotifyPropertyChanged
{
    public static LocalizationResourceManager Instance { get; } = new();

    public event PropertyChangedEventHandler? PropertyChanged;
    public event EventHandler? CultureChanged;

    public CultureInfo CurrentCulture { get; private set; } =
        CultureInfo.CurrentUICulture.TwoLetterISOLanguageName is "be" or "ru"
            ? new CultureInfo("be")
            : new CultureInfo("en");

    public bool IsBelarusian => CurrentCulture.TwoLetterISOLanguageName == "be";

    public string this[string resourceKey] =>
        AppResources.ResourceManager.GetString(resourceKey, CurrentCulture) ?? resourceKey;

    public void SetCulture(CultureInfo culture)
    {
        CurrentCulture = culture;
        AppResources.Culture = culture;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
        CultureChanged?.Invoke(this, EventArgs.Empty);
    }

    public void ToggleLanguage()
    {
        var nextCulture = new CultureInfo(IsBelarusian ? "en" : "be");
        SetCulture(nextCulture);
    }
}
