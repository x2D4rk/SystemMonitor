namespace SystemMonitor.App.Models;

public class TempReading
{
    public string SensorName { get; set; } = "";
    public string Label { get; set; } = "";
    public double Temperature { get; set; }

    public TempReading(string sensorName, string label, double temperature)
    {
        SensorName = sensorName;
        Label = label;
        Temperature = temperature;
    }
}