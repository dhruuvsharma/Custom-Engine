namespace TradingChart.Domain.Enums;

/// <summary>Supported broker / data-feed types.</summary>
public enum BrokerType
{
    /// <summary>Interactive Brokers TWS/Gateway.</summary>
    InteractiveBrokers,
    /// <summary>Alpaca Markets.</summary>
    Alpaca,
    /// <summary>Binance exchange.</summary>
    Binance,
    /// <summary>Simulated data provider for development and testing.</summary>
    Simulated
}
