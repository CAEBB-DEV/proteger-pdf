using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using ProtegerPdf.Core.Services;
using ProtegerPdf.Desktop.Services;
using ProtegerPdf.Desktop.ViewModels;
using ProtegerPdf.Desktop.Views;

namespace ProtegerPdf.Desktop;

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
            var services = new ServiceCollection();
            ConfigureServices(services, desktop);
            _serviceProvider = services.BuildServiceProvider();

            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            _serviceProvider.GetRequiredService<IThemeService>().ApplySavedTheme();
            mainWindow.DataContext = _serviceProvider.GetRequiredService<MainWindowViewModel>();
            desktop.MainWindow = mainWindow;
            desktop.Exit += (_, _) => _serviceProvider?.Dispose();
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static void ConfigureServices(
        IServiceCollection services,
        IClassicDesktopStyleApplicationLifetime desktop)
    {
        services.AddSingleton<IPdfProtectionService, PdfSharpProtectionService>();
        services.AddSingleton<IFileLauncherService, FileLauncherService>();
        services.AddSingleton<IThemeService, ThemeService>();
        services.AddSingleton<MainWindow>();
        services.AddSingleton<IFileDialogService>(sp =>
            new FileDialogService(() => sp.GetRequiredService<MainWindow>()));
        services.AddSingleton<IDialogService>(sp =>
            new DialogService(() => sp.GetRequiredService<MainWindow>()));
        services.AddSingleton(sp =>
            new MainWindowViewModel(
                sp.GetRequiredService<IPdfProtectionService>(),
                sp.GetRequiredService<IFileDialogService>(),
                sp.GetRequiredService<IDialogService>(),
                sp.GetRequiredService<IFileLauncherService>(),
                sp.GetRequiredService<IThemeService>(),
                () => desktop.Shutdown()));
    }
}
