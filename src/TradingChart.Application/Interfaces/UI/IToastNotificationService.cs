namespace TradingChart.Application.Interfaces.UI;

/// <summary>Displays transient toast notification overlays.</summary>
public interface IToastNotificationService
{
    /// <summary>Shows a toast with the given message for the specified duration.</summary>
    void Show(string message, TimeSpan duration);
}
