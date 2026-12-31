using CommunityToolkit.Mvvm.ComponentModel;
using SystemMonitor.App.Models;
using SystemMonitor.App.Services;

namespace SystemMonitor.App.ViewModels;

public partial class DriveViewModel : ObservableObject
{
    [ObservableProperty]
    private double usage;
    
    [ObservableProperty]
    private long usedSpace;

    [ObservableProperty]
    private long totalSpace;
    
    // displays info better (31gb of 150gb)
    public string SpaceDisplay =>
        $"{UsedSpace / 1_000_000_000.0:F0} of {TotalSpace / 1_000_000_000.0:F0} GB";
    
    private readonly DriveService _driveService;

    public DriveViewModel(DriveService driveService)
    {
        _driveService = driveService;
        UpdateUsage();
    }
    
    public void UpdateUsage()
    {
        DriveSample drive = _driveService.GetDiskUsage();

        Usage = drive.Usage;
        UsedSpace = drive.UsedSpace;
        TotalSpace = drive.TotalSpace;
    }
}