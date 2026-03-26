using System.Collections.ObjectModel;
using System.Reactive.Linq;
using Avalonia.ReactiveUI;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using TradingChart.Application.Interfaces.Charting;
using TradingChart.Application.Interfaces.Data;
using TradingChart.Application.Services;
using TradingChart.Domain.Enums;
using TradingChart.Domain.Models;
using TradingChart.UI.ViewModels.Base;

namespace TradingChart.UI.ViewModels;

/// <summary>ViewModel for the main chart area.</summary>
public sealed partial class ChartViewModel : ViewModelBase
{
    private readonly IMarketDataAggregator _aggregator;
    private readonly IChartingEngine _chartingEngine;
    private readonly CandleBuilderService _candleBuilder;
    private readonly ILogger<ChartViewModel> _logger;

    [ObservableProperty] private Instrument? _selectedInstrument;
    [ObservableProperty] private Timeframe _selectedTimeframe = Timeframe.Minute1;
    [ObservableProperty] private Candle? _liveCandle;
    [ObservableProperty] private VolumeProfile? _volumeProfile;
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private string _statusMessage = "Ready";

    // Zoom/pan state
    [ObservableProperty] private int _visibleCandleCount = 100;
    [ObservableProperty] private int _panOffset;

    /// <summary>Historical + live closed candles for chart rendering.</summary>
    public ObservableCollection<Candle> Candles { get; } = [];

    /// <summary>Delta bars aligned to <see cref="Candles"/>.</summary>
    public ObservableCollection<DeltaBar> DeltaBars { get; } = [];

    /// <summary>Initialises a new <see cref="ChartViewModel"/>.</summary>
    public ChartViewModel(
        IMarketDataAggregator aggregator,
        IChartingEngine chartingEngine,
        CandleBuilderService candleBuilder,
        ILogger<ChartViewModel> logger)
    {
        ArgumentNullException.ThrowIfNull(aggregator);
        ArgumentNullException.ThrowIfNull(chartingEngine);
        ArgumentNullException.ThrowIfNull(candleBuilder);
        ArgumentNullException.ThrowIfNull(logger);

        _aggregator    = aggregator;
        _chartingEngine = chartingEngine;
        _candleBuilder = candleBuilder;
        _logger        = logger;

        WireSubscriptions();
    }

    private void WireSubscriptions()
    {
        // Partial (live) candle — throttled to ~60fps
        _candleBuilder.PartialCandles
            .Sample(TimeSpan.FromMilliseconds(16))
            .ObserveOn(AvaloniaScheduler.Instance)
            .Subscribe(c => LiveCandle = c, ex => _logger.LogError(ex, "Partial candle stream error"))
            .AddTo(Disposables);

        // Closed candles
        _candleBuilder.ClosedCandles
            .ObserveOn(AvaloniaScheduler.Instance)
            .Subscribe(OnClosedCandle, ex => _logger.LogError(ex, "Closed candle stream error"))
            .AddTo(Disposables);

        // Start building candles from the tick stream
        _candleBuilder.Start(_aggregator.TickStream, SelectedTimeframe);
    }

    private void OnClosedCandle(Candle candle)
    {
        Candles.Add(candle);
        // Keep bounded
        while (Candles.Count > 2000)
            Candles.RemoveAt(0);

        // Recompute delta bars incrementally
        var delta = candle.BuyVolume - candle.SellVolume;
        var cumDelta = DeltaBars.Count > 0
            ? DeltaBars[^1].CumulativeDelta + delta
            : delta;

        DeltaBars.Add(new DeltaBar
        {
            Candle          = candle,
            Delta           = delta,
            CumulativeDelta = cumDelta,
            MaxDelta        = delta,
            MinDelta        = delta
        });
        while (DeltaBars.Count > 2000)
            DeltaBars.RemoveAt(0);

        StatusMessage = $"Candles: {Candles.Count} | Last: {candle.Close:F2}";
    }

    /// <summary>Loads historical candles for the selected instrument and timeframe.</summary>
    [RelayCommand]
    private async Task LoadHistoricalDataAsync(CancellationToken ct)
    {
        if (SelectedInstrument is null) return;
        IsLoading     = true;
        StatusMessage = "Loading historical data...";
        try
        {
            var historical = await _chartingEngine
                .LoadHistoricalCandlesAsync(SelectedInstrument, SelectedTimeframe, 500, ct)
                .ConfigureAwait(false);

            await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
            {
                Candles.Clear();
                DeltaBars.Clear();
                decimal cum = 0;
                foreach (var c in historical)
                {
                    Candles.Add(c);
                    var d = c.BuyVolume - c.SellVolume;
                    cum += d;
                    DeltaBars.Add(new DeltaBar
                    {
                        Candle          = c,
                        Delta           = d,
                        CumulativeDelta = cum,
                        MaxDelta        = d,
                        MinDelta        = d
                    });
                }

                VolumeProfile = _chartingEngine.ComputeVolumeProfile(
                    historical, SelectedInstrument.Symbol, SelectedTimeframe);

                StatusMessage = $"Loaded {historical.Count} candles";
            });
        }
        catch (OperationCanceledException)  { StatusMessage = "Load cancelled"; }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load historical data");
            StatusMessage = $"Error: {ex.Message}";
        }
        finally { IsLoading = false; }
    }

    /// <summary>Changes the active timeframe and restarts candle building.</summary>
    [RelayCommand]
    private async Task ChangeTimeframeAsync(Timeframe timeframe)
    {
        SelectedTimeframe = timeframe;
        _candleBuilder.Start(_aggregator.TickStream, timeframe);
        await LoadHistoricalDataAsync(CancellationToken.None).ConfigureAwait(false);
    }

    [RelayCommand] private void ZoomIn()  => VisibleCandleCount = Math.Max(10,  VisibleCandleCount - 20);
    [RelayCommand] private void ZoomOut() => VisibleCandleCount = Math.Min(500, VisibleCandleCount + 20);
    [RelayCommand] private void PanLeft()  => PanOffset = Math.Max(0,                     PanOffset - 10);
    [RelayCommand] private void PanRight() => PanOffset = Math.Min(Math.Max(0, Candles.Count - VisibleCandleCount), PanOffset + 10);

    /// <summary>Sets the active instrument and subscribes to its live data stream.</summary>
    public async Task SetInstrumentAsync(Instrument instrument, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(instrument);
        SelectedInstrument = instrument;
        StatusMessage      = $"Subscribing to {instrument.Symbol}...";

        await _aggregator.SubscribeAsync(instrument, SelectedTimeframe, ct).ConfigureAwait(false);
        await LoadHistoricalDataAsync(ct).ConfigureAwait(false);
    }
}
