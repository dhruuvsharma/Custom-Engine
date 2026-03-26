using TradingChart.Application.DTOs.Auth;
using TradingChart.Application.Interfaces.UI;

namespace TradingChart.UI.Services.UI;

/// <summary>Creates and manages the lifecycle of all top-level application windows.</summary>
public sealed class WindowManager : IWindowManager
{
    private readonly IServiceProvider _services;

    /// <summary>Initialises a new <see cref="WindowManager"/>.</summary>
    public WindowManager(IServiceProvider services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _services = services;
    }

    /// <inheritdoc/>
    public void ShowSplashWindow() { }

    /// <inheritdoc/>
    public void CloseSplashWindow() { }

    /// <inheritdoc/>
    public Task<LoginResultDto?> ShowLoginWindowAsync(CancellationToken ct = default)
        => Task.FromResult<LoginResultDto?>(null);

    /// <inheritdoc/>
    public void ShowMainWindow() { }

    /// <inheritdoc/>
    public Task<string?> ShowInputDialogAsync(string title, string prompt, CancellationToken ct = default)
        => Task.FromResult<string?>(null);

    /// <inheritdoc/>
    public void ShowAboutWindow() { }
}
