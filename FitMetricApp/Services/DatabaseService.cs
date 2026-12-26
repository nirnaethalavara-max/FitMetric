using System.Diagnostics;
using FitMetricApp.Models;
using SQLite;

namespace FitMetricApp.Services;

public class DatabaseService : IDatabaseService
{
    private SQLiteAsyncConnection? _database;
    private readonly SemaphoreSlim _initLock = new(1, 1);

    private async Task InitAsync()
    {
        if (_database is not null)
            return;

        await _initLock.WaitAsync();
        try
        {
            if (_database is not null)
                return;

            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "FitMetricData.db3");
            _database = new SQLiteAsyncConnection(dbPath);
            await _database.CreateTableAsync<MeasurementRecord>();
        }
        finally
        {
            _initLock.Release();
        }
    }

    public async Task<bool> SaveMeasurementAsync(MeasurementRecord record)
    {
        try
        {
            await InitAsync();
            await _database!.InsertAsync(record);
            return true;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[DB Error - Save]: {ex.Message}");
            return false;
        }
    }

    public async Task<List<MeasurementRecord>> GetMeasurementsAsync()
    {
        try
        {
            await InitAsync();
            return await _database!.Table<MeasurementRecord>()
                .OrderBy(m => m.Date)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[DB Error - Get]: {ex.Message}");
            return [];
        }
    }

    public async Task<bool> DeleteMeasurementAsync(MeasurementRecord record)
    {
        try
        {
            await InitAsync();
            await _database!.DeleteAsync(record);
            return true;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[DB Error - Delete]: {ex.Message}");
            return false;
        }
    }
}
