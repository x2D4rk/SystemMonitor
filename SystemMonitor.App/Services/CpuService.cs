
using System;
using System.Collections.Generic;
using SystemMonitor.App.Models;
using System.Linq;
using System.IO;

namespace SystemMonitor.App.Services;

public class CpuService
{
   public List<CpuSample> GetCpuSamples()
   {
     // what I will return
     List<CpuSample> samples = new List<CpuSample>();
    // gets all the lines from /proc/stats, and filters only "cpu"
      string[] lines = File.ReadAllLines("/proc/stat");
      List<string> cpuLines = [];
      
      foreach (string line in lines)
      {
         if (line.StartsWith("cpu") && (line.Length == 3 || char.IsDigit(line[3])))
         {
            cpuLines.Add(line);
         }
         
      }
      // Loop through CPU lines
      foreach (string line in cpuLines)
      {
         //splits the parts of a line and puts it into an array ["cpu0", "8257", "7", ...]
         string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
         string name = parts[0];
         long[] values = parts.Skip(1).Select(long.Parse).ToArray();

         // calculates the total and idle time
         long totalTime = values.Take(8).Sum();
         long  idleTime = values[3] + values[4];
         
         //creates a sample from the model, and adds it to the list
         samples.Add(new CpuSample(name, totalTime, idleTime));
      }

      return samples;
   }
   
   // key value pair to hold previous samples
   private Dictionary<string, CpuSample> _prevSamples = new();
   
   // method that gets and calculates cpu usage
   public Dictionary<string, double> GetCpuUsage()
   {
      List<CpuSample> currentSamples = GetCpuSamples();
      Dictionary<string, double> cpuUsage = new();
      
      foreach (CpuSample sample in currentSamples)
      {
         // Check whether we have a previous sample for this CPU core
         if (_prevSamples.TryGetValue(sample.CoreName, out CpuSample? previous))
         {
            // total - prev 
            long deltaTotal = sample.TotalTime - previous.TotalTime;
            long deltaIdle = sample.IdleTime - previous.IdleTime;

            // Avoid division by zero
            if (deltaTotal > 0)
            {
               // calculates usage
               double usage = 100.0 * (1.0 - (double)deltaIdle / deltaTotal);
               cpuUsage[sample.CoreName] = Math.Clamp(usage, 0.0, 100.0);
            }
            else
            {
               cpuUsage[sample.CoreName] = 0.0;
            }
         }
         else
         {
            // First reading has no previous sample to compare against
            cpuUsage[sample.CoreName] = 0.0;
         }

         // Save this reading for the next refresh
         _prevSamples[sample.CoreName] = sample;
      }

      return cpuUsage;
   }
}