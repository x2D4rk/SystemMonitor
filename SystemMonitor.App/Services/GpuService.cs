using System.Linq;
using System.Diagnostics;
using SystemMonitor.App.Models;
namespace SystemMonitor.App.Services;
using System.IO;
public class GpuService
{
    
    // detects gpus on your system (prioritizes nvidia)
    private string? DetectGpu()
    {
        string[] devices = Directory.GetDirectories("/sys/class/drm/", "card*");

        string? fallbackGpu = null;

        foreach (string device in devices)
        {
            string vendorPath = Path.Combine(device, "device/vendor");

            if (!File.Exists(vendorPath))
                continue;

            string vendor = File.ReadAllText(vendorPath).Trim();
            
            string? gpu = vendor switch
            {
                "0x10de" => "NVIDIA",
                "0x1002" => "AMD",
                "0x8086" => "Intel",
                _ => null
            };

            if (gpu == null)
                continue;

            // prefer NVIDIA
            if (gpu == "NVIDIA")
                return gpu;

            fallbackGpu ??= gpu;
        }

        return fallbackGpu;
    }
    
    //returns info based on result of DetectGpu()
    public GpuSample? GetGpuInfo()
    {
        string? gpu = DetectGpu();

        if (gpu == "NVIDIA") return GetNvidiaGpu();
        if (gpu == "AMD") return GetAmdGpu();
        if (gpu == "Intel") return GetIntelGpu();

        return null;
    }
    
    // finds amd gpus
    private string? FindAmdGpu()
    {
        //gets all the devices in drm directory
        string[] devices = Directory.GetDirectories("/sys/class/drm", "card*");

        foreach (string device in devices)
        {
            
            //gets all the paths for the vendors and drivers
            string vendorPath = Path.Combine(device, "device/vendor");
            string driverPath = Path.Combine(device, "device/driver");

            if (!File.Exists(vendorPath))
                continue;

            string vendor = File.ReadAllText(vendorPath).Trim();

            if (vendor != "0x1002")
                continue;

            if (!Directory.Exists(driverPath))
                continue;

            string driver = Path.GetFileName(Directory.ResolveLinkTarget(driverPath, true)?.FullName);

            if (driver == "amdgpu")
                return Path.Combine(device, "device");
        }

        return null;
    }
    
    // gets the amd gpu
    private GpuSample? GetAmdGpu()
    {
        // uses the device path from findamdgpu
        string? devicePath = FindAmdGpu();

        if (devicePath == null)
            return null;

        string usagePath = Path.Combine(devicePath, "gpu_busy_percent");

        if (!File.Exists(usagePath))
            return null;

        double usage = double.Parse(
            File.ReadAllText(usagePath).Trim()
        );

        string clockPath = Path.Combine(devicePath, "pp_dpm_sclk");

        double clock = 0;

        if (File.Exists(clockPath))
        {
            string? activeClock = File.ReadLines(clockPath)
                .FirstOrDefault(line => line.Contains('*'));

            if (activeClock != null)
            {
                // formats the string by removing everything around it
                string clockValue = activeClock.Split(':')[1]
                    .Replace("Mhz", "")
                    .Replace("*", "")
                    .Trim();

                if (double.TryParse(clockValue, out double mhz))
                    clock = mhz / 1000.0;
            }
        }
        // returns amd gpu sample
        return new GpuSample(usage, clock, "AMD Radeon", "AMD");
    }
    
    // finds the intel gpu
    private string? FindIntelGpu()
    {
        // same as other methods, finds devices in drm
        string[] devices = Directory.GetDirectories("/sys/class/drm", "card*");

        foreach (string device in devices)
        {
            string vendorPath = Path.Combine(device, "device/vendor");
            string driverPath = Path.Combine(device, "device/driver");

            if (!File.Exists(vendorPath))
                continue;

            string vendor = File.ReadAllText(vendorPath).Trim();

            if (vendor != "0x8086")
                continue;

            if (!Directory.Exists(driverPath))
                continue;

            string? driver = Directory.ResolveLinkTarget(driverPath, true)?.Name;

            if (driver == "i915" || driver == "xe")
                return Path.Combine(device, "device");
        }

        return null;
    }
    
    // gets and returns gpu sample for intel
    private GpuSample? GetIntelGpu()
    {
        string? devicePath = FindIntelGpu();

        if (devicePath == null)
            return null;

        string usagePath = Path.Combine(devicePath, "gt_busy_percent");
        string clockPath = Path.Combine(devicePath, "gt_cur_freq_mhz");

        if (!File.Exists(usagePath))
            return null;

        if (!double.TryParse(File.ReadAllText(usagePath).Trim(), out double usage))
            return null;

        double clock = 0;

        if (File.Exists(clockPath) &&
            double.TryParse(File.ReadAllText(clockPath).Trim(), out double mhz))
        {
            clock = mhz / 1000.0;
        }

        return new GpuSample(usage, clock, "Intel GPU", "Intel");
    }
    
    // if the GPU is Nvidia
    private GpuSample? GetNvidiaGpu()
    {
        try
        {
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = "nvidia-smi",
                Arguments = "--query-gpu=name,utilization.gpu,clocks.gr --format=csv,noheader,nounits",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            //gets info from nvidia-smi
            using Process? process = Process.Start(startInfo);

            if (process == null)
                return null;

            string output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();

            if (process.ExitCode != 0)
                return null;

            // splits values into an array
            string[] values = output.Trim().Split(',');

            if (values.Length < 3)
                return null;

            string name = values[0].Trim();

            if (!double.TryParse(values[1].Trim(), out double usage) ||
                !double.TryParse(values[2].Trim(), out double clock))
                return null;

            return new GpuSample(usage, clock / 1000.0, name, "NVIDIA");
        }
        catch
        {
            return null;
        }
    }
}