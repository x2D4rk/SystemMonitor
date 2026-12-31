namespace SystemMonitor.App.Models;

public class DriveSample
{
    public long TotalSpace { get; set; }
    public long UsedSpace { get; set; }
    public long AvailableSpace { get; set; }
    public double Usage { get; set; }

    public DriveSample(long totalSpace, long usedSpace, long availableSpace, double usage)
    {
        TotalSpace = totalSpace;
        UsedSpace = usedSpace;
        AvailableSpace = availableSpace;
        Usage = usage;
    }
}