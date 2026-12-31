namespace SystemMonitor.App.Models;

public class GpuSample
{
    public double Usage { get; set; }
    public double ClockSpeed { get; set; }
    
    public string Name { get; set; }
    public string Vendor { get; set; }

    public GpuSample(double usage, double clockSpeed, string name, string vendor)
    {
        Usage = usage;
        ClockSpeed = clockSpeed;
        Name = name;
        Vendor = vendor;
    }
}