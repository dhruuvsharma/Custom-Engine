namespace TradingChart.Domain.Models;

/// <summary>A single price-row in a Volume Profile histogram.</summary>
public sealed record VolumeNode
{
    /// <summary>Price level represented by this node.</summary>
    public required decimal Price { get; init; }

    /// <summary>Volume traded on the buy side at this price.</summary>
    public required decimal BuyVolume { get; init; }

    /// <summary>Volume traded on the sell side at this price.</summary>
    public required decimal SellVolume { get; init; }

    /// <summary>Total volume (buy + sell).</summary>
    public decimal TotalVolume => BuyVolume + SellVolume;

    /// <summary>True if this is the Point of Control (highest volume node).</summary>
    public bool IsPOC { get; init; }

    /// <summary>True if this node is at or above the Value Area High.</summary>
    public bool IsVAH { get; init; }

    /// <summary>True if this node is at or below the Value Area Low.</summary>
    public bool IsVAL { get; init; }

    /// <summary>Delta (buy minus sell) volume.</summary>
    public decimal Delta => BuyVolume - SellVolume;
}
