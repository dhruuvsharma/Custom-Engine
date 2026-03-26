using TradingChart.Application.Interfaces.UI;

namespace TradingChart.UI.Services.UI;

/// <summary>Relays loading progress to the splash screen view model.</summary>
public sealed class LoadingScreenService : ILoadingScreenService
{
    private Action<string, double>? _progressCallback;
    private Action? _completeCallback;

    /// <summary>Registers callbacks used by the SplashViewModel to receive progress updates.</summary>
    public void RegisterCallbacks(Action<string, double> onProgress, Action onComplete)
    {
        ArgumentNullException.ThrowIfNull(onProgress);
        ArgumentNullException.ThrowIfNull(onComplete);
        _progressCallback = onProgress;
        _completeCallback = onComplete;
    }

    /// <inheritdoc/>
    public void ReportProgress(string message, double progressPercent)
    {
        ArgumentNullException.ThrowIfNull(message);
        _progressCallback?.Invoke(message, progressPercent);
    }

    /// <inheritdoc/>
    public void Complete() => _completeCallback?.Invoke();
}
