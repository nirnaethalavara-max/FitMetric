using FitMetricApp.Models;
using FitMetricApp.ViewModels;

namespace FitMetricTests;

public class HistoryViewModelTests
{
    [Fact]
    public async Task LoadDataCommand_OrdersMeasurementsNewestFirst()
    {
        var fakeDb = new FakeDatabaseService();
        var oldDate = new DateTime(2026, 1, 1);
        var newDate = new DateTime(2026, 12, 1);

        await fakeDb.SaveMeasurementAsync(new MeasurementRecord { Date = oldDate, FatPercent = 22.0 });
        await fakeDb.SaveMeasurementAsync(new MeasurementRecord { Date = newDate, FatPercent = 19.5 });

        var vm = new HistoryViewModel(fakeDb);
        await vm.LoadDataCommand.ExecuteAsync(null);

        Assert.Equal(2, vm.Measurements.Count);
        Assert.Equal(newDate, vm.Measurements[0].Date);
        Assert.Equal(19.5, vm.Measurements[0].FatPercent);
        Assert.Single(vm.Series);
    }

    [Fact]
    public async Task DeleteMeasurementCommand_RemovesRecordAndRefreshesList()
    {
        var fakeDb = new FakeDatabaseService();
        var record = new MeasurementRecord { Date = DateTime.Now, FatPercent = 20.0 };
        await fakeDb.SaveMeasurementAsync(record);

        var vm = new HistoryViewModel(fakeDb);
        await vm.LoadDataCommand.ExecuteAsync(null);
        Assert.Single(vm.Measurements);

        await vm.DeleteMeasurementCommand.ExecuteAsync(record);

        Assert.Empty(vm.Measurements);
        Assert.Empty(fakeDb.Storage);
    }
}
