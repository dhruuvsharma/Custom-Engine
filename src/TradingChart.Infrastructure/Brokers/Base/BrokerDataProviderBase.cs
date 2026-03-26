using Microsoft.Extensions.Logging;
using TradingChart.Application.Interfaces.Data;
using TradingChart.Domain.Enums;
using TradingChart.Domain.Models;
using TradingChart.Domain.ValueObjects;
using ConnectionState = TradingChart.Domain.Enums.ConnectionState;

namespace TradingChart.Infrastructure.Brokers.Base;

/// <summary>
/// Abstract base for all broker data providers.
/// Implements connection state machine with exponential-backoff reconnect logic.
/// </summary>
public abstract class BrokerDataProviderBase : IBrokerDataProvider
{
    private ConnectionState _connectionState = ConnectionState.Disconnected;
    private readonly SemaphoreSlim _connectLock = new(1, 1);
    private bool _disposed;

    /// <summary>Logger for the concrete provider.</summary>
    protected ILogger Logger { get; }

    /// <summary>Maximum reconnect attempts before giving up.</summary>
    protected virtual int MaxRetries => 10;

    /// <inheritdoc/>
    public abstract BrokerType BrokerType { get; }

    /// <inheritdoc/>
    public bool IsConnected => _connectionState == ConnectionState.Connected;

    /// <inheritdoc/>
    public event EventHandler<ConnectionStateChangedEventArgs>? ConnectionStateChanged;

    /// <summary>Initialises a new <see cref="BrokerDataProviderBase"/>.</summary>
    protected BrokerDataProviderBase(ILogger logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        Logger = logger;
    }

    /// <summary>Broker-specific connection logic.</summary>
    protected abstract Task OnConnectAsync(CancellationToken ct);

    /// <summary>Broker-specific disconnection logic.</summary>
    protected abstract Task OnDisconnectAsync();

    /// <summary>Returns the human-readable broker name for log messages.</summary>
    protected abstract string GetBrokerName();

    /// <inheritdoc/>
    public async Task ConnectAsync(CancellationToken ct = default)
    {
        await _connectLock.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            if (_connectionState == ConnectionState.Connected) return;

            SetState(ConnectionState.Connecting);
            Logger.LogInformation("[{Broker}] Connecting...", GetBrokerName());

            var backoff = TimeSpan.FromSeconds(1);
            for (int attempt = 1; attempt <= MaxRetries; attempt++)
            {
                ct.ThrowIfCancellationRequested();
                try
                {
                    await OnConnectAsync(ct).ConfigureAwait(false);
                    SetState(ConnectionState.Connected);
                    Logger.LogInformation("[{Broker}] Connected successfully", GetBrokerName());
                    return;
                }
                catch (OperationCanceledException) { throw; }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "[{Broker}] Connect attempt {Attempt}/{Max} failed",
                        GetBrokerName(), attempt, MaxRetries);
                    if (attempt < MaxRetries)
                    {
                        await Task.Delay(backoff, ct).ConfigureAwait(false);
                        backoff = TimeSpan.FromSeconds(Math.Min(backoff.TotalSeconds * 2, 60));
                    }
                }
            }

            SetState(ConnectionState.Disconnected, "Max retries exceeded");
            throw new InvalidOperationException(
                $"[{GetBrokerName()}] Failed to connect after {MaxRetries} attempts.");
        }
        finally
        {
            _connectLock.Release();
        }
    }

    /// <inheritdoc/>
    public async Task DisconnectAsync()
    {
        await _connectLock.WaitAsync().ConfigureAwait(false);
        try
        {
            if (_connectionState == ConnectionState.Disconnected) return;
            SetState(ConnectionState.Disconnecting);
            Logger.LogInformation("[{Broker}] Disconnecting...", GetBrokerName());
            await OnDisconnectAsync().ConfigureAwait(false);
            SetState(ConnectionState.Disconnected);
            Logger.LogInformation("[{Broker}] Disconnected", GetBrokerName());
        }
        finally
        {
            _connectLock.Release();
        }
    }

    private void SetState(ConnectionState newState, string? error = null)
    {
        var previous = _connectionState;
        _connectionState = newState;
        ConnectionStateChanged?.Invoke(this,
            new ConnectionStateChangedEventArgs(newState, previous, error));
    }

    /// <inheritdoc/>
    public abstract Task<IEnumerable<Candle>> GetHistoricalCandlesAsync(
        Instrument instrument, Timeframe tf, TimeRange range, CancellationToken ct = default);

    /// <inheritdoc/>
    public abstract IAsyncEnumerable<Tick> StreamTicksAsync(
        Instrument instrument, CancellationToken ct = default);

    /// <inheritdoc/>
    public abstract IAsyncEnumerable<MarketDepth> StreamDepthAsync(
        Instrument instrument, CancellationToken ct = default);

    /// <inheritdoc/>
    public abstract Task<IEnumerable<Instrument>> SearchInstrumentsAsync(
        string query, AssetClass? filter = null, CancellationToken ct = default);

    /// <inheritdoc/>
    public virtual ValueTask DisposeAsync()
    {
        if (!_disposed)
        {
            _disposed = true;
            _connectLock.Dispose();
        }
        return ValueTask.CompletedTask;
    }
}
