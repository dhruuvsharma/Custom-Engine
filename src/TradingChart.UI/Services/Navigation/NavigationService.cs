using TradingChart.Application.Interfaces.Navigation;
using TradingChart.Application.Interfaces.UI;

namespace TradingChart.UI.Services.Navigation;

/// <summary>Coordinates top-level application navigation between screens.</summary>
public sealed class NavigationService : INavigationService
{
    private readonly IWindowManager _windows;

    /// <summary>Initialises a new <see cref="NavigationService"/>.</summary>
    public NavigationService(IWindowManager windows)
    {
        ArgumentNullException.ThrowIfNull(windows);
        _windows = windows;
    }

    /// <inheritdoc/>
    public void NavigateToSplash() => _windows.ShowSplashWindow();

    /// <inheritdoc/>
    public async Task NavigateToLoginAsync(CancellationToken ct = default)
    {
        await _windows.ShowLoginWindowAsync(ct).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public void NavigateToMain() => _windows.ShowMainWindow();
}
