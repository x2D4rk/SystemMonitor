
using System;
using System.Collections.Generic;
using System.IO;
using SystemMonitor.App.Models;

namespace SystemMonitor.App.Services;

public class TemperatureService
{
    public List<TempReading> GetTemperatureSamples()
    {
        List<TempReading> samples = new();

        // Check all hardware monitoring devices
        if (Directory.Exists("/sys/class/hwmon"))
        {
            string[] devices = Directory.GetDirectories("/sys/class/hwmon");

            foreach (string device in devices)
            {
                try
                {
                    // Get the device name
                    string sensorName = File.ReadAllText(
                        Path.Combine(device, "name")).Trim();

                    // Find all temperature input files
                    string[] temperatureFiles = Directory.GetFiles(
                        device, "temp*_input");

                    foreach (string file in temperatureFiles)
                    {
                        try
                        {
                            // Read the temperature in millidegrees Celsius
                            string rawValue = File.ReadAllText(file).Trim();

                            if (!long.TryParse(rawValue, out long rawTemperature))
                                continue;

                            // Convert to Celsius
                            double temperature = rawTemperature / 1000.0;

                            // Find the matching label file
                            string labelFile = file.Replace("_input", "_label");

                            string label = File.Exists(labelFile)
                                ? File.ReadAllText(labelFile).Trim()
                                : Path.GetFileName(file).Replace("_input", "");

                            // Create a temperature reading
                            samples.Add(new TempReading(
                                sensorName, label, temperature));
                        }
                        catch (IOException)
                        {
                            // Skip unreadable temperature files
                        }
                        catch (UnauthorizedAccessException)
                        {
                            // Skip files we cannot access
                        }
                    }
                }
                catch (IOException)
                {
                    // Skip unreadable hardware devices
                }
                catch (UnauthorizedAccessException)
                {
                    // Skip devices we cannot access
                }
            }
        }

        // Check additional thermal zones
        if (Directory.Exists("/sys/class/thermal"))
        {
            string[] thermalZones = Directory.GetDirectories(
                "/sys/class/thermal", "thermal_zone*");

            foreach (string zone in thermalZones)
            {
                try
                {
                    // Get the thermal zone name
                    string sensorName = File.ReadAllText(
                        Path.Combine(zone, "type")).Trim();

                    // Read the temperature
                    string rawValue = File.ReadAllText(
                        Path.Combine(zone, "temp")).Trim();

                    if (!long.TryParse(rawValue, out long rawTemperature))
                        continue;

                    // Convert to Celsius
                    double temperature = rawTemperature / 1000.0;

                    // Create a temperature reading
                    samples.Add(new TempReading(
                        sensorName, sensorName, temperature));
                }
                catch (IOException)
                {
                    // Skip unreadable thermal zones
                }
                catch (UnauthorizedAccessException)
                {
                    // Skip zones we cannot access
                }
            }
        }
        return samples;
    }
}
