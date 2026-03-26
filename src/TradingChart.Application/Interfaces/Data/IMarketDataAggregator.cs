using TradingChart.Domain.Enums;
using TradingChart.Domain.Models;

namespace TradingChart.Application.Interfaces.Data;

/// <summary>
/// Aggregates market data streams from a broker and exposes them
/// as typed Rx observables consumable by the UI and signal engine.
/// </summary>
public interface IMarketDataAggregator
{
    /// <summary>Observable stream of closed (and partial) candles.</summary>
    IObservable<Candle> CandleStream { get; }

    /// <summary>Observable stream of raw ticks.</summary>
    IObservable<Tick> TickStream { get; }

    /// <summary>Observable stream of order-book depth snapshots.</summary>
    IObservable<MarketDepth> DepthStream { get; }

    /// <summary>Subscribes to live data for the given instrument and timeframe.</summary>
    Task SubscribeAsync(Instrument instrument, Timeframe tf, CancellationToken ct = default);

    /// <summary>Unsubscribes from data for the given instrument.</summary>
    Task UnsubscribeAsync(Instrument instrument);
}
