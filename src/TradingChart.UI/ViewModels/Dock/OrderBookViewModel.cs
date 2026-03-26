using Dock.Model.ReactiveUI.Controls;
using ReactiveUI;

namespace TradingChart.UI.ViewModels.Dock;

/// <summary>ViewModel for the Order Book tool panel.</summary>
public sealed class OrderBookViewModel : Tool
{
    private string _symbol        = string.Empty;
    private double _imbalanceRatio = 0.5;

    /// <summary>Instrument symbol being displayed.</summary>
    public string Symbol
    {
        get => _symbol;
        set => this.RaiseAndSetIfChanged(ref _symbol, value);
    }

    /// <summary>Bid/ask imbalance ratio (0–1).</summary>
    public double ImbalanceRatio
    {
        get => _imbalanceRatio;
        set => this.RaiseAndSetIfChanged(ref _imbalanceRatio, value);
    }

    /// <summary>Initialises a new <see cref="OrderBookViewModel"/>.</summary>
    public OrderBookViewModel() { }
}
