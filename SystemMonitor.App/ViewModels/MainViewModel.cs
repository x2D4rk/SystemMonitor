
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Threading;
using SystemMonitor.App.Models;
using SystemMonitor.App.Services;

namespace SystemMonitor.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    // Services
    private readonly CpuService _cpuService;
    private readonly MemoryService _memoryService;
    private readonly TemperatureService _temperatureService;


    private readonly DispatcherTimer _timer;

    [ObservableProperty]
    private double cpuUsage;

    [ObservableProperty]
    private double memoryUsage;

    [ObservableProperty]
    private double mainTemperature;
    
    [ObservableProperty]
    private string status = "Starting...";
    
    [ObservableProperty]
    private DriveViewModel drive;
    
    [ObservableProperty]
    private GpuViewModel gpu;

    // Individual CPU cores
    public ObservableCollection<CpuViewModel> Cores { get; } = new();

    // Individual temperature sensors
    public ObservableCollection<SensorViewModel> Sensors { get; } = new();

    public MainViewModel(CpuService cpuService, MemoryService memoryService, TemperatureService temperatureService,
        DriveViewModel drive, GpuViewModel gpu)
    {
        _cpuService = cpuService;
        _memoryService = memoryService;
        _temperatureService = temperatureService;

        Drive =  drive;
        Gpu = gpu;
        
        // Create timer
        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };

        _timer.Tick += (_, _) => RefreshData();

        // Get initial system information
        RefreshData();

        // Start automatic updates
        _timer.Start();
    }

    // Refresh all system information
    private void RefreshData()
    {
        try
        {
            UpdateCpuUsage();
            UpdateMemoryUsage();
            UpdateTemperatures();
            Drive.UpdateUsage();
            Gpu.updateGpuInfo();
            Status = "Monitoring system";
        }
        catch (Exception ex)
        {
            Status = $"Error: {ex.Message}";
        }
    }

    // Update CPU usage
    private void UpdateCpuUsage()
    {
        Dictionary<string, double> cpuReadings = _cpuService.GetCpuUsage();

        // Get overall CPU usage
        if (cpuReadings.TryGetValue("cpu", out double overallUsage))
        {
            CpuUsage = overallUsage;
        }

        // Update individual CPU cores
        foreach (var reading in cpuReadings)
        {
            if (reading.Key == "cpu")
                continue;

            CpuViewModel? core = Cores.FirstOrDefault(
                c => c.CoreName == reading.Key);

            if (core == null)
            {
                core = new CpuViewModel(reading.Key);
                Cores.Add(core);
            }

            core.Usage = reading.Value;
        }
    }

    // Update memory usage
    private void UpdateMemoryUsage()
    {
        MemorySample memory = _memoryService.GetMemorySample();
        if (memory.TotalMem <= 0)
        {
            MemoryUsage = 0;
            return;
        }
        long usedMemory = memory.TotalMem - memory.AvailableMem;
        MemoryUsage = 100.0 * usedMemory / memory.TotalMem;
    }

    // Update temperature readings
    private void UpdateTemperatures()
    {
        List<TempReading> readings = _temperatureService.GetTemperatureSamples();

        foreach (TempReading reading in readings)
        {
            SensorViewModel? sensor = Sensors.FirstOrDefault(
                s => s.SensorName == reading.SensorName &&
                     s.Label == reading.Label);

            if (sensor == null)
            {
                sensor = new SensorViewModel(reading);
                Sensors.Add(sensor);
            }
            else
            {
                sensor.Temperature = reading.Temperature;
            }
        }

        // Use the first available sensor as the headline temperature
        if (Sensors.Count > 0)
        {
            MainTemperature = Sensors[0].Temperature;
        }
    }

    // Stop timer when the application closes
    public void StopMonitoring()
    {
        _timer.Stop();
    }
}
