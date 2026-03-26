using TradingChart.Domain.Enums;
using TradingChart.Domain.ValueObjects;

namespace TradingChart.Domain.Models;

/// <summary>Represents a single market trade or quote tick.</summary>
public readonly record struct Tick
{
    /// <summary>Instrument symbol.</summary>
    public required Symbol Symbol { get; init; }

    /// <summary>Tick price.</summary>
    public required decimal Price { get; init; }

    /// <summary>Tick size (quantity traded).</summary>
    public required decimal Size { get; init; }

    /// <summary>Tick timestamp (UTC).</summary>
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>Source broker.</summary>
    public required BrokerType BrokerType { get; init; }

    /// <summary>Whether this tick represents a bid quote.</summary>
    public bool IsBid { get; init; }

    /// <summary>Whether this tick represents an ask quote.</summary>
    public bool IsAsk { get; init; }

    /// <summary>Whether this tick is an aggressor buy (lifted the ask).</summary>
    public bool IsAggressorBuy => !IsBid && !IsAsk;
}
