using TradingChart.Domain.Enums;
using TradingChart.Domain.ValueObjects;

namespace TradingChart.Domain.Models;

/// <summary>Volume Profile for a symbol over a given timeframe.</summary>
public sealed record VolumeProfile
{
    /// <summary>Instrument symbol.</summary>
    public required Symbol Symbol { get; init; }

    /// <summary>Timeframe used to build this profile.</summary>
    public required Timeframe Timeframe { get; init; }

    /// <summary>All price-volume nodes, ordered by price ascending.</summary>
    public required IReadOnlyList<VolumeNode> Levels { get; init; }

    /// <summary>Point of Control price (highest volume node).</summary>
    public required decimal POC { get; init; }

    /// <summary>Value Area High price.</summary>
    public required decimal VAH { get; init; }

    /// <summary>Value Area Low price.</summary>
    public required decimal VAL { get; init; }
}
