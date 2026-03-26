namespace TradingChart.Domain.Enums;

/// <summary>Direction of a generated trading signal.</summary>
public enum SignalDirection
{
    /// <summary>Bullish / buy signal.</summary>
    Long,
    /// <summary>Bearish / sell signal.</summary>
    Short,
    /// <summary>No directional bias.</summary>
    Neutral
}
