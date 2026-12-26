using FitMetricApp.Models;
using FitMetricApp.Services;

namespace FitMetricTests;

public class FakeDatabaseService : IDatabaseService
{
    public List<MeasurementRecord> Storage { get; } = [];
    public bool ShouldFail { get; set; }

    public Task<bool> SaveMeasurementAsync(MeasurementRecord record)
    {
        if (ShouldFail) return Task.FromResult(false);
        record.Id = Storage.Count + 1;
        Storage.Add(record);
        return Task.FromResult(true);
    }

    public Task<List<MeasurementRecord>> GetMeasurementsAsync()
    {
        if (ShouldFail) return Task.FromResult(new List<MeasurementRecord>());
        return Task.FromResult(Storage.OrderBy(m => m.Date).ToList());
    }

    public Task<bool> DeleteMeasurementAsync(MeasurementRecord record)
    {
        if (ShouldFail) return Task.FromResult(false);
        return Task.FromResult(Storage.Remove(record));
    }
}

public class FakeFatCalculatorService : IFatCalculatorService
{
    public double FixedResult { get; set; } = 18.5;

    public double CalculateFatPercent(bool isFemale, double height, double neck, double waist, double hip = 0)
    {
        return FixedResult;
    }
}
