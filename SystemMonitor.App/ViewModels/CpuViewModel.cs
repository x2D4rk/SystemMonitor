using CommunityToolkit.Mvvm.ComponentModel;

namespace SystemMonitor.App.ViewModels;

public partial class CpuViewModel : ObservableObject
{
    [ObservableProperty]
    private string coreName = "";

    [ObservableProperty] 
    private double usage;

    public CpuViewModel(string coreName)
    {
        CoreName = coreName;
    }
}