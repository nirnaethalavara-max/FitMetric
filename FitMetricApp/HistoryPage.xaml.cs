using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace FitMetricApp;

public partial class HistoryPage : ContentPage
{
    private readonly DatabaseService _dbService = new();

    public HistoryPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        try
        {
            var records = await _dbService.GetMeasurementsAsync();

            // Паказваем спіс (самыя новыя зверху)
            MeasurementsList.ItemsSource = records.OrderByDescending(r => r.Date).ToList();

            // Будуем лінейны графік (ад старых да новых)
            var values = records.Select(r => r.FatPercent).ToArray();
            var dates = records.Select(r => r.Date.ToString("dd.MM")).ToArray();

            FatChart.Series = new ISeries[]
            {
                new LineSeries<double>
                {
                    Values = values,
                    Name = "%",
                    Stroke = new SolidColorPaint(SKColors.DodgerBlue) { StrokeThickness = 3 },
                    GeometrySize = 10
                }
            };

            FatChart.XAxes = new Axis[]
            {
                new Axis { Labels = dates }
            };
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[History Load Error]: {ex.Message}");
        }
    }

    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        try
        {
            if (sender is Button btn && btn.CommandParameter is MeasurementRecord record)
            {
                bool deleted = await _dbService.DeleteMeasurementAsync(record);
                if (deleted)
                {
                    await LoadDataAsync();
                }
                else
                {
                    bool isBe = LocalizationResourceManager.Instance.CurrentCulture.TwoLetterISOLanguageName == "be";
                    await DisplayAlertAsync(
                        "Error",
                        isBe ? "Не ўдалося выдаліць запіс." : "Failed to delete record.",
                        "OK"
                    );
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Delete Error]: {ex.Message}");
        }
    }

}
