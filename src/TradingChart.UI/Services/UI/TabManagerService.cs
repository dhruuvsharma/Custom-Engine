using TradingChart.Application.Interfaces.UI;

namespace TradingChart.UI.Services.UI;

/// <summary>Manages the set of open chart document tabs.</summary>
public sealed class TabManagerService : ITabManagerService
{
    /// <inheritdoc/>
    public event EventHandler<string>? DocumentOpened;

    /// <inheritdoc/>
    public event EventHandler<string>? DocumentClosed;

    /// <summary>Raises the DocumentOpened event.</summary>
    public void RaiseDocumentOpened(string documentId)
    {
        ArgumentNullException.ThrowIfNull(documentId);
        DocumentOpened?.Invoke(this, documentId);
    }

    /// <summary>Raises the DocumentClosed event.</summary>
    public void RaiseDocumentClosed(string documentId)
    {
        ArgumentNullException.ThrowIfNull(documentId);
        DocumentClosed?.Invoke(this, documentId);
    }
}
