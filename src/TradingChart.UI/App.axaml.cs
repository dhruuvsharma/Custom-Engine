using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using TradingChart.UI.ViewModels;
using TradingChart.UI.Views;
using AvaloniaApplication = Avalonia.Application;

namespace TradingChart.UI;

/// <summary>Avalonia application entry-point.</summary>
public sealed partial class App : AvaloniaApplication
{
    /// <summary>Service provider set by Program.cs before startup.</summary>
    public static IServiceProvider? Services { get; set; }

    /// <inheritdoc/>
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    /// <inheritdoc/>
    public override async void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var vm  = Services!.GetRequiredService<MainViewModel>();
            desktop.MainWindow = new MainWindow { DataContext = vm };
            desktop.MainWindow.Show();

            await vm.InitialiseAsync().ConfigureAwait(false);
        }

        base.OnFrameworkInitializationCompleted();
    }
}
