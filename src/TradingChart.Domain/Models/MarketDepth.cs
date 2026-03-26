using TradingChart.Domain.ValueObjects;

namespace TradingChart.Domain.Models;

/// <summary>Full order book snapshot for an instrument.</summary>
public sealed record MarketDepth
{
    /// <summary>Instrument symbol.</summary>
    public required Symbol Symbol { get; init; }

    /// <summary>Bid side levels, sorted descending by price.</summary>
    public required IReadOnlyList<PriceLevel> Bids { get; init; }

    /// <summary>Ask side levels, sorted ascending by price.</summary>
    public required IReadOnlyList<PriceLevel> Asks { get; init; }

    /// <summary>Snapshot timestamp (UTC).</summary>
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>Best bid price, or null if no bids.</summary>
    public decimal? BestBid => Bids.Count > 0 ? Bids[0].Price : null;

    /// <summary>Best ask price, or null if no asks.</summary>
    public decimal? BestAsk => Asks.Count > 0 ? Asks[0].Price : null;

    /// <summary>Bid-ask spread, or null if incomplete.</summary>
    public decimal? Spread => BestAsk.HasValue && BestBid.HasValue
        ? BestAsk.Value - BestBid.Value
        : null;
}
