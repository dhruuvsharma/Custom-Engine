namespace TradingChart.Application.Interfaces.UI;

/// <summary>Controls the loading screen stage and progress reporting.</summary>
public interface ILoadingScreenService
{
    /// <summary>Reports a new stage message and target progress value.</summary>
    void ReportProgress(string message, double progressPercent);

    /// <summary>Marks loading as complete.</summary>
    void Complete();
}
