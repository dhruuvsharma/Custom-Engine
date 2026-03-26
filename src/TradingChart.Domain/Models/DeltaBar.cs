namespace TradingChart.Domain.Models;

/// <summary>Delta analysis metrics attached to a candle.</summary>
public sealed record DeltaBar
{
    /// <summary>The candle this delta bar describes.</summary>
    public required Candle Candle { get; init; }

    /// <summary>Net delta (buy volume minus sell volume) for this bar.</summary>
    public required decimal Delta { get; init; }

    /// <summary>Running cumulative delta up to and including this bar.</summary>
    public required decimal CumulativeDelta { get; init; }

    /// <summary>Maximum intra-bar delta reached.</summary>
    public required decimal MaxDelta { get; init; }

    /// <summary>Minimum intra-bar delta reached.</summary>
    public required decimal MinDelta { get; init; }

    /// <summary>Ratio indicating relative imbalance (|buy - sell| / total volume).</summary>
    public decimal DeltaImbalance =>
        Candle.Volume == 0 ? 0m : Math.Abs(Delta) / Candle.Volume;
}
