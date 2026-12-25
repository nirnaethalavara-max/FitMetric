using SQLite;

namespace FitMetricApp;

public class DatabaseService
{
    private SQLiteAsyncConnection? _database;

    // Аўтаматычнае стварэнне файла БД і табліцы пры першым звароце
    private async Task InitAsync()
    {
        if (_database is not null)
            return;

        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "FitMetricData.db3");
        _database = new SQLiteAsyncConnection(dbPath);
        await _database.CreateTableAsync<MeasurementRecord>();
    }

    // Захаваць новы замер
    public async Task<int> SaveMeasurementAsync(MeasurementRecord record)
    {
        await InitAsync();
        return await _database!.InsertAsync(record);
    }

    // Атрымаць усе замеры (ад самых старых да новых — зручна для графіка)
    public async Task<List<MeasurementRecord>> GetMeasurementsAsync()
    {
        await InitAsync();
        return await _database!.Table<MeasurementRecord>()
            .OrderBy(m => m.Date)
            .ToListAsync();
    }

    // Выдаліць замер (на выпадак памылковага ўводу)
    public async Task<int> DeleteMeasurementAsync(MeasurementRecord record)
    {
        await InitAsync();
        return await _database!.DeleteAsync(record);
    }
}
