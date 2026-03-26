namespace TradingChart.Application.Interfaces.Navigation;

/// <summary>Coordinates top-level application navigation between screens.</summary>
public interface INavigationService
{
    /// <summary>Navigates to the splash screen.</summary>
    void NavigateToSplash();

    /// <summary>Navigates to the login screen.</summary>
    Task NavigateToLoginAsync(CancellationToken ct = default);

    /// <summary>Navigates to the main application window.</summary>
    void NavigateToMain();
}
