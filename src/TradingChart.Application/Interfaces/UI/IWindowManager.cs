using TradingChart.Application.DTOs.Auth;

namespace TradingChart.Application.Interfaces.UI;

/// <summary>Controls the lifecycle of all top-level application windows.</summary>
public interface IWindowManager
{
    /// <summary>Shows the splash window.</summary>
    void ShowSplashWindow();

    /// <summary>Closes the splash window.</summary>
    void CloseSplashWindow();

    /// <summary>Shows the login window and awaits the result.</summary>
    Task<LoginResultDto?> ShowLoginWindowAsync(CancellationToken ct = default);

    /// <summary>Shows the main application window.</summary>
    void ShowMainWindow();

    /// <summary>Shows a small input dialog and returns the entered string, or null if cancelled.</summary>
    Task<string?> ShowInputDialogAsync(string title, string prompt, CancellationToken ct = default);

    /// <summary>Shows the About window.</summary>
    void ShowAboutWindow();
}
