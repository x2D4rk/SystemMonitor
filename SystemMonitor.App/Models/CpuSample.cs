using System.ComponentModel.DataAnnotations;

namespace SystemMonitor.App.Models;

public class CpuSample
{
    public required string CoreName  { get; set; }
    public long TotalTime  { get; set; }
    public long IdleTime {get; set;}
}