using Dock.Model.ReactiveUI.Controls;
using ReactiveUI;
using TradingChart.Domain.Enums;
using TradingChart.Domain.Models;

namespace TradingChart.UI.ViewModels.Dock;

/// <summary>ViewModel for a single chart document tab.</summary>
public sealed class ChartDocumentViewModel : Document
{
    private string    _symbol      = "NQ";
    private Timeframe _timeframe   = Timeframe.Minute1;
    private bool      _isLoading;
    private Candle?   _hoveredCandle;

    /// <summary>Instrument symbol displayed in the tab.</summary>
    public string Symbol
    {
        get => _symbol;
        set => this.RaiseAndSetIfChanged(ref _symbol, value);
    }

    /// <summary>Active timeframe for this chart.</summary>
    public Timeframe Timeframe
    {
        get => _timeframe;
        set => this.RaiseAndSetIfChanged(ref _timeframe, value);
    }

    /// <summary>True while chart data is loading.</summary>
    public bool IsLoading
    {
        get => _isLoading;
        set => this.RaiseAndSetIfChanged(ref _isLoading, value);
    }

    /// <summary>Candle currently under the crosshair, or null.</summary>
    public Candle? HoveredCandle
    {
        get => _hoveredCandle;
        set => this.RaiseAndSetIfChanged(ref _hoveredCandle, value);
    }

    /// <summary>Tab display title derived from symbol and timeframe.</summary>
    public string TabTitle => $"{Symbol} {Timeframe}";

    /// <summary>Initialises a new <see cref="ChartDocumentViewModel"/>.</summary>
    public ChartDocumentViewModel() { }
}
