using CommunityToolkit.Mvvm.ComponentModel;
using SystemMonitor.App.Models;

namespace SystemMonitor.App.ViewModels;

public partial class SensorViewModel : ObservableObject
{
    [ObservableProperty]
    private string label = "";
    
    [ObservableProperty]
    private string sensorName = "";
    
    [ObservableProperty]
    private double temperature;
    
    
    public SensorViewModel(TempReading reading)
    {
        SensorName = reading.SensorName;
        Label =  reading.Label;
        Temperature = reading.Temperature;
    }
}