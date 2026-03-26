namespace TradingChart.Application.Interfaces.UI;

/// <summary>Manages the set of open chart document tabs.</summary>
public interface ITabManagerService
{
    /// <summary>Raised when a new document tab is opened.</summary>
    event EventHandler<string>? DocumentOpened;

    /// <summary>Raised when a document tab is closed.</summary>
    event EventHandler<string>? DocumentClosed;
}
