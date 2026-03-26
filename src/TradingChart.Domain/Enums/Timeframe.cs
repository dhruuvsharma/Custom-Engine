namespace TradingChart.Domain.Enums;

/// <summary>Represents a chart timeframe / bar interval.</summary>
public enum Timeframe
{
    /// <summary>1-second bars.</summary>
    Second1,
    /// <summary>5-second bars.</summary>
    Second5,
    /// <summary>1-minute bars.</summary>
    Minute1,
    /// <summary>5-minute bars.</summary>
    Minute5,
    /// <summary>15-minute bars.</summary>
    Minute15,
    /// <summary>30-minute bars.</summary>
    Minute30,
    /// <summary>1-hour bars.</summary>
    Hour1,
    /// <summary>4-hour bars.</summary>
    Hour4,
    /// <summary>Daily bars.</summary>
    Daily,
    /// <summary>Weekly bars.</summary>
    Weekly
}
