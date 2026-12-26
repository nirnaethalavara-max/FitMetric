using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitMetricApp.Models;
using FitMetricApp.Services;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace FitMetricApp.ViewModels;

public partial class HistoryViewModel : ObservableObject
{
    private readonly IDatabaseService _dbService;
    private readonly LocalizationResourceManager _localization = LocalizationResourceManager.Instance;

    [ObservableProperty]
    private ObservableCollection<MeasurementRecord> _measurements = [];

    [ObservableProperty]
    private ISeries[] _series = [];

    [ObservableProperty]
    private Axis[] _xAxes = [];

    public HistoryViewModel(IDatabaseService dbService)
    {
        _dbService = dbService;
    }

    [RelayCommand]
    public async Task LoadDataAsync()
    {
        try
        {
            var records = await _dbService.GetMeasurementsAsync();

            Measurements = new ObservableCollection<MeasurementRecord>(
                records.OrderByDescending(r => r.Date));

            var values = records.Select(r => r.FatPercent).ToArray();
            var dates = records.Select(r => r.Date.ToString("dd.MM")).ToArray();

            Series =
            [
                new LineSeries<double>
                {
                    Values = values,
                    Name = "%",
                    Stroke = new SolidColorPaint(SKColors.DodgerBlue) { StrokeThickness = 3 },
                    GeometrySize = 10
                }
            ];

            XAxes =
            [
                new Axis { Labels = dates }
            ];
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[History Load Error]: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task DeleteMeasurementAsync(MeasurementRecord? record)
    {
        if (record is null) return;

        try
        {
            bool deleted = await _dbService.DeleteMeasurementAsync(record);
            if (deleted)
            {
                await LoadDataAsync();
            }
            else if (Shell.Current is not null)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    _localization.IsBelarusian
                        ? "Не ўдалося выдаліць запіс."
                        : "Failed to delete record.",
                    "OK");
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Delete Error]: {ex.Message}");
            if (Shell.Current is not null)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Error",
                    _localization.IsBelarusian
                        ? "Адбылася памылка пры выдаленні."
                        : "An error occurred while deleting.",
                    "OK");
            }
        }
    }
}
