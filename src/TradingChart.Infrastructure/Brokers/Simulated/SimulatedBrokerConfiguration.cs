namespace TradingChart.Infrastructure.Brokers.Simulated;

/// <summary>Configuration for the <see cref="SimulatedBrokerDataProvider"/>.</summary>
public sealed class SimulatedBrokerConfiguration
{
    /// <summary>Default instrument symbol.</summary>
    public string DefaultSymbol { get; set; } = "NQ";

    /// <summary>Starting price for the random walk.</summary>
    public decimal BasePrice { get; set; } = 21000m;

    /// <summary>Delay between generated ticks in milliseconds.</summary>
    public int TickRateMs { get; set; } = 100;

    /// <summary>Per-tick price volatility factor (e.g. 0.0003 = 0.03%).</summary>
    public decimal Volatility { get; set; } = 0.0003m;

    /// <summary>Bid-ask spread in price units.</summary>
    public decimal Spread { get; set; } = 0.25m;
}
