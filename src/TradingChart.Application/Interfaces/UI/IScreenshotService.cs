namespace TradingChart.Application.Interfaces.UI;

/// <summary>Captures chart screenshots to disk.</summary>
public interface IScreenshotService
{
    /// <summary>Saves a PNG screenshot of the active chart to the user's Desktop.</summary>
    /// <returns>The full path of the saved file.</returns>
    Task<string> CaptureActiveChartAsync(CancellationToken ct = default);
}
