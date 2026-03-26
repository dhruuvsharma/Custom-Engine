using System.Reactive.Subjects;
using Microsoft.Extensions.Logging;
using TradingChart.Domain.Enums;
using TradingChart.Domain.Models;

namespace TradingChart.Application.Services;

/// <summary>
/// Consumes a tick stream and builds OHLCV candles in real-time for a given timeframe.
/// Emits both partial (live) candles and closed candles.
/// </summary>
public sealed class CandleBuilderService : IDisposable
{
    private readonly ILogger<CandleBuilderService> _logger;
    private readonly Subject<Candle> _closedCandleSubject = new();
    private readonly Subject<Candle> _partialCandleSubject = new();
    private IDisposable? _tickSubscription;

    private Candle? _currentCandle;
    private DateTimeOffset _currentBarStart;
    private Timeframe _currentTimeframe;
    private bool _disposed;

    /// <summary>Observable of fully closed candles.</summary>
    public IObservable<Candle> ClosedCandles => _closedCandleSubject;

    /// <summary>Observable of the current partially-formed candle (updated on each tick).</summary>
    public IObservable<Candle> PartialCandles => _partialCandleSubject;

    /// <summary>Initialises a new <see cref="CandleBuilderService"/>.</summary>
    public CandleBuilderService(ILogger<CandleBuilderService> logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        _logger = logger;
    }

    /// <summary>
    /// Starts building candles from the given tick observable for the specified timeframe.
    /// </summary>
    public void Start(IObservable<Tick> tickSource, Timeframe timeframe)
    {
        ArgumentNullException.ThrowIfNull(tickSource);
        _currentTimeframe = timeframe;
        _tickSubscription?.Dispose();
        _tickSubscription = tickSource.Subscribe(OnTick, OnError, OnCompleted);
        _logger.LogInformation("CandleBuilder started for timeframe {Timeframe}", timeframe);
    }

    private void OnTick(Tick tick)
    {
        var barStart = GetBarStart(tick.Timestamp, _currentTimeframe);

        if (_currentCandle is null || barStart > _currentBarStart)
        {
            // Close previous bar
            if (_currentCandle is not null)
            {
                var closed = _currentCandle with { IsPartial = false };
                _closedCandleSubject.OnNext(closed);
                _logger.LogDebug("Closed candle: {Symbol} {Timestamp} O={Open} H={High} L={Low} C={Close} V={Volume}",
                    closed.Symbol, closed.Timestamp, closed.Open, closed.High, closed.Low, closed.Close, closed.Volume);
            }

            // Open new bar
            _currentBarStart = barStart;
            _currentCandle = new Candle
            {
                Symbol = tick.Symbol,
                Open = tick.Price,
                High = tick.Price,
                Low = tick.Price,
                Close = tick.Price,
                Volume = tick.Size,
                BuyVolume = tick.IsAggressorBuy ? tick.Size : 0,
                SellVolume = !tick.IsAggressorBuy ? tick.Size : 0,
                Timestamp = barStart,
                Timeframe = _currentTimeframe,
                BrokerType = tick.BrokerType,
                IsPartial = true
            };
        }
        else
        {
            // Update current bar
            _currentCandle = _currentCandle with
            {
                High = Math.Max(_currentCandle.High, tick.Price),
                Low = Math.Min(_currentCandle.Low, tick.Price),
                Close = tick.Price,
                Volume = _currentCandle.Volume + tick.Size,
                BuyVolume = _currentCandle.BuyVolume + (tick.IsAggressorBuy ? tick.Size : 0),
                SellVolume = _currentCandle.SellVolume + (!tick.IsAggressorBuy ? tick.Size : 0),
                IsPartial = true
            };
        }

        _partialCandleSubject.OnNext(_currentCandle);
    }

    private void OnError(Exception ex) =>
        _logger.LogError(ex, "CandleBuilder tick stream error");

    private void OnCompleted()
    {
        if (_currentCandle is not null)
            _closedCandleSubject.OnNext(_currentCandle with { IsPartial = false });
        _closedCandleSubject.OnCompleted();
        _partialCandleSubject.OnCompleted();
    }

    private static DateTimeOffset GetBarStart(DateTimeOffset ts, Timeframe tf)
    {
        var seconds = TimeframeToSeconds(tf);
        var totalSeconds = (long)(ts - DateTimeOffset.UnixEpoch).TotalSeconds;
        var barSeconds = (totalSeconds / seconds) * seconds;
        return DateTimeOffset.UnixEpoch.AddSeconds(barSeconds);
    }

    private static long TimeframeToSeconds(Timeframe tf) => tf switch
    {
        Timeframe.Second1  => 1,
        Timeframe.Second5  => 5,
        Timeframe.Minute1  => 60,
        Timeframe.Minute5  => 300,
        Timeframe.Minute15 => 900,
        Timeframe.Minute30 => 1800,
        Timeframe.Hour1    => 3600,
        Timeframe.Hour4    => 14400,
        Timeframe.Daily    => 86400,
        Timeframe.Weekly   => 604800,
        _ => throw new ArgumentOutOfRangeException(nameof(tf), tf, null)
    };

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _tickSubscription?.Dispose();
        _closedCandleSubject.Dispose();
        _partialCandleSubject.Dispose();
    }
}
