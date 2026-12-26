using SQLite;

namespace FitMetricApp.Models;

[Table("Measurements")]
public class MeasurementRecord
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public DateTime Date { get; set; }
    public bool IsFemale { get; set; }
    public double Height { get; set; }
    public double Neck { get; set; }
    public double Waist { get; set; }
    public double Hip { get; set; }
    public double FatPercent { get; set; }
}
