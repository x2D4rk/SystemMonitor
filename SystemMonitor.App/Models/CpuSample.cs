using System.ComponentModel.DataAnnotations;

namespace SystemMonitor.App.Models;

public class CpuSample
{
    public string CoreName { get; set; } = "";
    public long TotalTime  { get; set; }
    public long IdleTime {get; set;}

    //constructor
    public CpuSample(string name, long totalTime, long idleTime)
    {
        CoreName = name;
        TotalTime = totalTime;
        IdleTime = idleTime;
    }
}