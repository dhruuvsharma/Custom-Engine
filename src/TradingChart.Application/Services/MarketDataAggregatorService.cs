using System.Reactive.Subjects;
using System.Threading.Channels;
using Microsoft.Extensions.Logging;
using TradingChart.Application.Interfaces.Data;
using TradingChart.Application.Interfaces.Factories;
using TradingChart.Domain.Enums;
using TradingChart.Domain.Models;

namespace TradingChart.Application.Services;

/// <summary>
/// Aggregates market data from a broker provider and exposes Rx observable streams.
/// Uses a bounded <see cref="Channel{T}"/> internally for back-pressure on ticks.
/// </summary>
public sealed class MarketDataAggregatorService : IMarketDataAggregator, IAsyncDisposable
{
    private readonly IBrokerDataProviderFactory _brokerFactory;
    private readonly ILogger<MarketDataAggregatorService> _logger;

    private readonly Subject<Candle> _candleSubject = new();
    private readonly Subject<Tick> _tickSubject = new();
    private readonly Subject<MarketDepth> _depthSubject = new();

    private readonly Channel<Tick> _tickChannel = Channel.CreateBounded<Tick>(
        new BoundedChannelOptions(4096) { FullMode = BoundedChannelFullMode.DropOldest });

    private IBrokerDataProvider? _currentProvider;
    private CancellationTokenSource? _streamCts;
    private readonly SemaphoreSlim _lock = new(1, 1);
    private bool _disposed;

    /// <inheritdoc/>
    public IObservable<Candle> CandleStream => _candleSubject;

    /// <inheritdoc/>
    public IObservable<Tick> TickStream => _tickSubject;

    /// <inheritdoc/>
    public IObservable<MarketDepth> DepthStream => _depthSubject;

    /// <summary>Initialises a new <see cref="MarketDataAggregatorService"/>.</summary>
    public MarketDataAggregatorService(
        IBrokerDataProviderFactory brokerFactory,
        ILogger<MarketDataAggregatorService> logger)
    {
        ArgumentNullException.ThrowIfNull(brokerFactory);
        ArgumentNullException.ThrowIfNull(logger);
        _brokerFactory = brokerFactory;
        _logger = logger;
    }

    /// <inheritdoc/>
    public async Task SubscribeAsync(Instrument instrument, Timeframe tf, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(instrument);
        await _lock.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            _logger.LogInformation("Subscribing to {Symbol} [{Timeframe}]", instrument.Symbol, tf);

            _streamCts?.Cancel();
            _streamCts?.Dispose();
            _streamCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            var token = _streamCts.Token;

            // Start tick pump in background
            _ = Task.Run(() => PumpTicksAsync(token), token);
            _ = Task.Run(() => StreamTicksFromBrokerAsync(instrument, token), token);
        }
        finally
        {
            _lock.Release();
        }
    }

    /// <inheritdoc/>
    public async Task UnsubscribeAsync(Instrument instrument)
    {
        ArgumentNullException.ThrowIfNull(instrument);
        await _lock.WaitAsync().ConfigureAwait(false);
        try
        {
            _logger.LogInformation("Unsubscribing from {Symbol}", instrument.Symbol);
            _streamCts?.Cancel();
        }
        finally
        {
            _lock.Release();
        }
    }

    /// <summary>Sets the active broker provider. Call before subscribing.</summary>
    public void SetProvider(BrokerType brokerType)
    {
        _currentProvider = _brokerFactory.Create(brokerType);
    }

    private async Task StreamTicksFromBrokerAsync(Instrument instrument, CancellationToken ct)
    {
        if (_currentProvider is null)
        {
            _logger.LogWarning("No broker provider configured. Call SetProvider first.");
            return;
        }

        var backoff = TimeSpan.FromSeconds(1);
        const int maxRetries = 10;
        int attempt = 0;

        while (!ct.IsCancellationRequested && attempt < maxRetries)
        {
            try
            {
                if (!_currentProvider.IsConnected)
                    await _currentProvider.ConnectAsync(ct).ConfigureAwait(false);

                await foreach (var tick in _currentProvider.StreamTicksAsync(instrument, ct).ConfigureAwait(false))
                {
                    await _tickChannel.Writer.WriteAsync(tick, ct).ConfigureAwait(false);
                }
                attempt = 0; // reset on clean exit
            }
            catch (OperationCanceledException) { break; }
            catch (Exception ex)
            {
                attempt++;
                _logger.LogError(ex, "Tick stream error (attempt {Attempt}/{Max}). Retrying in {Backoff}s",
                    attempt, maxRetries, backoff.TotalSeconds);
                await Task.Delay(backoff, ct).ConfigureAwait(false);
                backoff = TimeSpan.FromSeconds(Math.Min(backoff.TotalSeconds * 2, 60));
            }
        }
    }

    private async Task PumpTicksAsync(CancellationToken ct)
    {
        await foreach (var tick in _tickChannel.Reader.ReadAllAsync(ct).ConfigureAwait(false))
        {
            try { _tickSubject.OnNext(tick); }
            catch (Exception ex) { _logger.LogError(ex, "Error publishing tick to subscribers"); }
        }
    }

    /// <summary>Publishes a candle to the candle stream. Called by CandleBuilderService.</summary>
    public void PublishCandle(Candle candle)
    {
        ArgumentNullException.ThrowIfNull(candle);
        try { _candleSubject.OnNext(candle); }
        catch (Exception ex) { _logger.LogError(ex, "Error publishing candle"); }
    }

    /// <summary>Publishes a depth snapshot.</summary>
    public void PublishDepth(MarketDepth depth)
    {
        ArgumentNullException.ThrowIfNull(depth);
        try { _depthSubject.OnNext(depth); }
        catch (Exception ex) { _logger.LogError(ex, "Error publishing depth"); }
    }

    /// <inheritdoc/>
    public async ValueTask DisposeAsync()
    {
        if (_disposed) return;
        _disposed = true;
        _streamCts?.Cancel();
        _tickChannel.Writer.Complete();
        _candleSubject.OnCompleted();
        _tickSubject.OnCompleted();
        _depthSubject.OnCompleted();
        _candleSubject.Dispose();
        _tickSubject.Dispose();
        _depthSubject.Dispose();
        if (_currentProvider is not null)
            await _currentProvider.DisposeAsync().ConfigureAwait(false);
        _streamCts?.Dispose();
        _lock.Dispose();
    }
}
