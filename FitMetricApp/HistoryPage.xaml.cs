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

    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is MeasurementRecord record)
        {
            await _dbService.DeleteMeasurementAsync(record);
            await LoadDataAsync();
        }
    }
}
