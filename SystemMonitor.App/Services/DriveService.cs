using System.IO;
using SystemMonitor.App.Models;

namespace SystemMonitor.App.Services;

public class DriveService
{
    public DriveSample GetDiskUsage()
    {
        DriveInfo drive = new DriveInfo("/");

        // calculates used
        long total = drive.TotalSize;
        long available = drive.AvailableFreeSpace;
        long used = total - available;
        double usage = (double)used / total * 100;
        //returns sample
        return new DriveSample(total, available, used, usage);
    }
}