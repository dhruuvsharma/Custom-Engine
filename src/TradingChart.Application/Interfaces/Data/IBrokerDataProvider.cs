using TradingChart.Domain.Enums;
using TradingChart.Domain.Models;
using TradingChart.Domain.ValueObjects;

namespace TradingChart.Application.Interfaces.Data;

/// <summary>
/// Abstraction over a market-data source / broker connection.
/// Each concrete implementation wraps one specific broker API.
/// </summary>
public interface IBrokerDataProvider : IAsyncDisposable
{
    /// <summary>Identifies which broker this provider targets.</summary>
    BrokerType BrokerType { get; }

    /// <summary>True when the underlying connection is active.</summary>
    bool IsConnected { get; }

    /// <summary>Raised when the connection state transitions.</summary>
    event EventHandler<ConnectionStateChangedEventArgs>? ConnectionStateChanged;

    /// <summary>Establishes the broker connection.</summary>
    Task ConnectAsync(CancellationToken ct = default);

    /// <summary>Gracefully closes the broker connection.</summary>
    Task DisconnectAsync();

    /// <summary>Retrieves historical OHLCV candles for the given instrument and range.</summary>
    Task<IEnumerable<Candle>> GetHistoricalCandlesAsync(
        Instrument instrument,
        Timeframe tf,
        TimeRange range,
        CancellationToken ct = default);

    /// <summary>Streams live tick events for the given instrument.</summary>
    IAsyncEnumerable<Tick> StreamTicksAsync(
        Instrument instrument,
        CancellationToken ct = default);

    /// <summary>Streams live order-book snapshots for the given instrument.</summary>
    IAsyncEnumerable<MarketDepth> StreamDepthAsync(
        Instrument instrument,
        CancellationToken ct = default);

    /// <summary>Searches for instruments matching the query string and optional asset class filter.</summary>
    Task<IEnumerable<Instrument>> SearchInstrumentsAsync(
        string query,
        AssetClass? filter = null,
        CancellationToken ct = default);
}

/// <summary>Arguments for the <see cref="IBrokerDataProvider.ConnectionStateChanged"/> event.</summary>
public sealed class ConnectionStateChangedEventArgs : EventArgs
{
    /// <summary>New connection state.</summary>
    public ConnectionState NewState { get; }

    /// <summary>Previous connection state.</summary>
    public ConnectionState PreviousState { get; }

    /// <summary>Optional error message if the state change was caused by a fault.</summary>
    public string? ErrorMessage { get; }

    /// <summary>Initialises a new <see cref="ConnectionStateChangedEventArgs"/>.</summary>
    public ConnectionStateChangedEventArgs(
        ConnectionState newState,
        ConnectionState previousState,
        string? errorMessage = null)
    {
        NewState = newState;
        PreviousState = previousState;
        ErrorMessage = errorMessage;
    }
}
