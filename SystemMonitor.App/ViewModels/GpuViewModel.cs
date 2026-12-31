using CommunityToolkit.Mvvm.ComponentModel;
using SystemMonitor.App.Models;
using SystemMonitor.App.Services;

namespace SystemMonitor.App.ViewModels;

public partial class GpuViewModel : ObservableObject
{
    private readonly GpuService _gpuService;

    [ObservableProperty] 
    private string name;
    
    [ObservableProperty]
    private double clockSpeed;
    
    [ObservableProperty]
    private double usage;
    
    public GpuViewModel(GpuService gpuService)
    {
        _gpuService = gpuService;
        
    }

    public void updateGpuInfo()
    {
        GpuSample? sample = _gpuService.GetGpuInfo();
        
        if(sample == null) return;
        
        Name =  sample.Name;
        ClockSpeed =  sample.ClockSpeed;
        Usage = sample.Usage;
    }

}