namespace TradingChart.Domain.Enums;

/// <summary>Represents the current broker connection state.</summary>
public enum ConnectionState
{
    /// <summary>Not connected.</summary>
    Disconnected,
    /// <summary>Connection attempt in progress.</summary>
    Connecting,
    /// <summary>Successfully connected.</summary>
    Connected,
    /// <summary>Disconnection in progress.</summary>
    Disconnecting
}
