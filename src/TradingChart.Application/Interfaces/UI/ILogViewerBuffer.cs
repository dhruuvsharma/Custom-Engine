namespace TradingChart.Application.Interfaces.UI;

/// <summary>Holds the rolling log buffer consumed by the log viewer window.</summary>
public interface ILogViewerBuffer
{
    /// <summary>Observable sequence of new log lines as they are written.</summary>
    IObservable<string> NewLine { get; }

    /// <summary>Returns the current buffer contents (most recent last).</summary>
    IReadOnlyList<string> GetLines();
}
