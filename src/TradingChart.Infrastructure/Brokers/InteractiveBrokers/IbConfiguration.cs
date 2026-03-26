namespace TradingChart.Infrastructure.Brokers.InteractiveBrokers;

/// <summary>Configuration for the Interactive Brokers TWS/Gateway connection.</summary>
public sealed class IbConfiguration
{
    /// <summary>TWS/Gateway hostname or IP address.</summary>
    public string Host { get; set; } = "127.0.0.1";

    /// <summary>TWS/Gateway port (paper: 7497, live: 7496).</summary>
    public int Port { get; set; } = 7497;

    /// <summary>Unique client identifier for this connection session.</summary>
    public int ClientId { get; set; } = 1;

    /// <summary>IB account identifier (optional — leave empty to use default).</summary>
    public string AccountId { get; set; } = string.Empty;

    /// <summary>Socket connection timeout in milliseconds.</summary>
    public int TimeoutMs { get; set; } = 5000;
}
