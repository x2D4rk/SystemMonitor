# System Monitor

A desktop dashboard that shows what your machine is doing at a glance, built with C#, [Avalonia UI](https://avaloniaui.net/) and the MVVM pattern.

![System Monitor dashboard](docs/screenshot.png)

## Features

- **CPU:** total usage, plus a usage bar for each logical core
- **GPU:** usage and clock speed
- **Memory:** percentage of RAM in use
- **Disk:** usage and capacity
- **Temperatures:** readings from hardware sensors (CPU, GPU, NVMe, network and more)

## Built with

| Part | Technology |
| --- | --- |
| Language | C# / .NET |
| UI | Avalonia UI |
| Architecture | MVVM (Model–View–ViewModel) |

## Getting started

### Requirements

- Linux
- [.NET SDK](https://dotnet.microsoft.com/download)

### Run it

From the repository root:

```bash
dotnet run --project SystemMonitor.App
```

You can also open the project in JetBrains Rider and press **Run**.

## Notes

The sensors listed under **Temperatures** depend on your hardware and drivers, so your list may differ from the screenshot.
