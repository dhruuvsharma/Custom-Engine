using System.Reflection;
using CommunityToolkit.Mvvm.ComponentModel;
using TradingChart.Application.Interfaces.UI;

namespace TradingChart.UI.ViewModels;

/// <summary>ViewModel for the splash / loading screen shown at application startup.</summary>
public sealed partial class SplashViewModel : ObservableObject
{
    private readonly ILoadingScreenService _loading;

    [ObservableProperty] private double _progressValue;
    [ObservableProperty] private string _stageMessage = "Initializing...";
    [ObservableProperty] private bool   _isComplete;

    /// <summary>Application version string read from the assembly.</summary>
    public string AppVersion =>
        Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "1.0.0";

    /// <summary>Initialises a new <see cref="SplashViewModel"/>.</summary>
    public SplashViewModel(ILoadingScreenService loading)
    {
        ArgumentNullException.ThrowIfNull(loading);
        _loading = loading;

        if (loading is TradingChart.UI.Services.UI.LoadingScreenService svc)
            svc.RegisterCallbacks(OnProgress, OnComplete);
    }

    /// <summary>Runs the initialization sequence through all stages.</summary>
    public async Task RunInitializationAsync(CancellationToken ct = default)
    {
        await RunStageAsync("Initializing services...",        10, ct).ConfigureAwait(false);
        await RunStageAsync("Loading configuration...",        20, ct).ConfigureAwait(false);
        await RunStageAsync("Connecting to data providers...", 40, ct).ConfigureAwait(false);
        await RunStageAsync("Loading instruments...",          60, ct).ConfigureAwait(false);
        await RunStageAsync("Preparing chart engine...",       80, ct).ConfigureAwait(false);
        await RunStageAsync("Restoring workspace...",          95, ct).ConfigureAwait(false);
        await RunStageAsync("Ready",                          100, ct).ConfigureAwait(false);
        _loading.Complete();
    }

    private async Task RunStageAsync(string message, double progress, CancellationToken ct)
    {
        _loading.ReportProgress(message, progress);
        await Task.Delay(200, ct).ConfigureAwait(false);
    }

    private void OnProgress(string message, double progress)
    {
        Avalonia.Threading.Dispatcher.UIThread.Post(() =>
        {
            StageMessage   = message;
            ProgressValue  = progress;
        });
    }

    private void OnComplete()
    {
        Avalonia.Threading.Dispatcher.UIThread.Post(() => IsComplete = true);
    }
}
