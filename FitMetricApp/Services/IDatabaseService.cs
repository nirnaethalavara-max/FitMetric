using FitMetricApp.Models;

namespace FitMetricApp.Services;

public interface IDatabaseService
{
    Task<bool> SaveMeasurementAsync(MeasurementRecord record);
    Task<List<MeasurementRecord>> GetMeasurementsAsync();
    Task<bool> DeleteMeasurementAsync(MeasurementRecord record);
}
