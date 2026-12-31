using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using SystemMonitor.App.Services;
using SystemMonitor.App.ViewModels;
using SystemMonitor.App.Views;

namespace SystemMonitor.App;

public partial class App : Application
{
    private ServiceProvider? _serviceProvider;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // creates dependency injection container
            var services = new ServiceCollection();

            // adds singletons to services
            services.AddSingleton<CpuService>();
            services.AddSingleton<MemoryService>();
            services.AddSingleton<TemperatureService>();
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<DriveService>();
            services.AddSingleton<DriveViewModel>();
            services.AddSingleton<GpuService>();
            services.AddSingleton<GpuViewModel>();
            
            _serviceProvider = services.BuildServiceProvider();
            
            var mainViewModel = _serviceProvider.GetRequiredService<MainViewModel>();

            desktop.MainWindow = new MainWindow
            {
                DataContext = mainViewModel,
            };

        
            desktop.Exit += (_, _) => mainViewModel.StopMonitoring();

        }

        base.OnFrameworkInitializationCompleted();
    }
}