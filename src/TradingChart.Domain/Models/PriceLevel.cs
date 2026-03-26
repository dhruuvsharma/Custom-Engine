namespace TradingChart.Domain.Models;

/// <summary>A single price level in an order book.</summary>
public readonly record struct PriceLevel
{
    /// <summary>Price at this level.</summary>
    public required decimal Price { get; init; }

    /// <summary>Aggregate size at this level.</summary>
    public required decimal Size { get; init; }

    /// <summary>Number of resting orders at this level.</summary>
    public int OrderCount { get; init; }
}
