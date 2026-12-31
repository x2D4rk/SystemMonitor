using System;
using System.Linq;
using SystemMonitor.App.Models;

namespace SystemMonitor.App.Services;

public class MemoryService
{
    // gets and creates a memorysample 
    public MemorySample GetMemorySample()
    {
        
        // takes all lines from /proc/meminfo
        string[] lines = System.IO.File.ReadAllLines("/proc/meminfo");
        
        // takes only the lines I need from meminfo
        string totalMemStr = lines.First(l => l.StartsWith("MemTotal:")).Trim();
        string availableMemStr = lines.First(l => l.StartsWith("MemAvailable:")).Trim();
        
        // parses the strings value to longs
        long totalMem = long.Parse(totalMemStr.Split(' ', StringSplitOptions.RemoveEmptyEntries)[1]);
        long availableMem = long.Parse(availableMemStr.Split(' ', StringSplitOptions.RemoveEmptyEntries)[1]);
        
        //returns sample with the parsed values
        return new  MemorySample(totalMem, availableMem);
    }

}