namespace SystemMonitor.App.Models;

public class TempReading
{
    public required string SensorName { get; set; }
    public double Temperature { get; set; }
}