using Dock.Model.ReactiveUI.Controls;
using ReactiveUI;
using TradingChart.Domain.Enums;

namespace TradingChart.UI.ViewModels.Dock;

/// <summary>ViewModel for the Broker Status tool panel.</summary>
public sealed class BrokerPanelToolViewModel : Tool
{
    private ConnectionState _connectionState = ConnectionState.Disconnected;
    private string          _statusText      = "Disconnected";

    /// <summary>Current broker connection state.</summary>
    public ConnectionState ConnectionState
    {
        get => _connectionState;
        set => this.RaiseAndSetIfChanged(ref _connectionState, value);
    }

    /// <summary>Human-readable status string.</summary>
    public string StatusText
    {
        get => _statusText;
        set => this.RaiseAndSetIfChanged(ref _statusText, value);
    }

    /// <summary>Initialises a new <see cref="BrokerPanelToolViewModel"/>.</summary>
    public BrokerPanelToolViewModel() { }
}
