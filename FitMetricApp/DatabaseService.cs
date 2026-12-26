using System.Diagnostics;
using SQLite;

namespace FitMetricApp;

public class DatabaseService
{
    private SQLiteAsyncConnection? _database;

    private async Task InitAsync()
    {
        if (_database is not null)
            return;

        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "FitMetricData.db3");
        _database = new SQLiteAsyncConnection(dbPath);
        await _database.CreateTableAsync<MeasurementRecord>();
    }

    // Захаваць новы замер (вяртае true, калі паспяхова)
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

    // Атрымаць усе замеры (пры памылцы вяртае пусты спіс, каб не зламаць інтэрфейс)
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
            return new List<MeasurementRecord>();
        }
    }

    // Выдаліць замер (вяртае true, калі паспяхова)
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
