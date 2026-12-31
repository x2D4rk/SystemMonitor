namespace SystemMonitor.App.Models;

public class MemorySample
{
    public long TotalMem { get; set; }
    public long AvailableMem { get; set; }

    public MemorySample(long totalMem, long availableMem)
    {
        TotalMem = totalMem;
        AvailableMem = availableMem;
    }
}