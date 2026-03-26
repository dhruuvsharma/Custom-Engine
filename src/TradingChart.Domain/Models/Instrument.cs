using TradingChart.Domain.Enums;
using TradingChart.Domain.ValueObjects;

namespace TradingChart.Domain.Models;

/// <summary>Describes a tradeable financial instrument.</summary>
public sealed record Instrument
{
    /// <summary>Ticker symbol.</summary>
    public required Symbol Symbol { get; init; }

    /// <summary>Human-readable name.</summary>
    public required string Name { get; init; }

    /// <summary>Asset class.</summary>
    public required AssetClass AssetClass { get; init; }

    /// <summary>Primary exchange or venue.</summary>
    public required string Exchange { get; init; }

    /// <summary>Minimum price increment.</summary>
    public required decimal TickSize { get; init; }

    /// <summary>Minimum trade quantity.</summary>
    public required decimal LotSize { get; init; }

    /// <summary>Settlement / pricing currency.</summary>
    public required string Currency { get; init; }

    /// <inheritdoc/>
    public override string ToString() => $"{Symbol} ({Name}) [{AssetClass}]";
}
