using TradingChart.Domain.Enums;
using TradingChart.Domain.ValueObjects;

namespace TradingChart.Domain.Models;

/// <summary>Represents a single OHLCV candlestick bar.</summary>
public sealed record Candle
{
    /// <summary>The instrument symbol.</summary>
    public required Symbol Symbol { get; init; }

    /// <summary>Opening price.</summary>
    public required decimal Open { get; init; }

    /// <summary>Highest price during the bar.</summary>
    public required decimal High { get; init; }

    /// <summary>Lowest price during the bar.</summary>
    public required decimal Low { get; init; }

    /// <summary>Closing price.</summary>
    public required decimal Close { get; init; }

    /// <summary>Total traded volume.</summary>
    public required decimal Volume { get; init; }

    /// <summary>Buy-side volume (aggressor buys).</summary>
    public decimal BuyVolume { get; init; }

    /// <summary>Sell-side volume (aggressor sells).</summary>
    public decimal SellVolume { get; init; }

    /// <summary>Bar open timestamp (UTC).</summary>
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>Timeframe / bar interval.</summary>
    public required Timeframe Timeframe { get; init; }

    /// <summary>Source broker.</summary>
    public required BrokerType BrokerType { get; init; }

    /// <summary>Whether this is a partial (still-forming) bar.</summary>
    public bool IsPartial { get; init; }

    /// <summary>True if the bar closed higher than it opened.</summary>
    public bool IsBullish => Close >= Open;

    /// <summary>Mid-point price of the bar.</summary>
    public decimal MidPrice => (High + Low) / 2m;

    /// <summary>Body height (absolute difference between open and close).</summary>
    public decimal BodySize => Math.Abs(Close - Open);
}
