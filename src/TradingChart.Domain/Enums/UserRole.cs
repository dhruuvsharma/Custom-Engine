namespace TradingChart.Domain.Enums;

/// <summary>Defines user permission levels.</summary>
public enum UserRole
{
    /// <summary>Full administrative access.</summary>
    Admin,

    /// <summary>Can trade and configure strategies.</summary>
    Trader,

    /// <summary>Read-only market data access.</summary>
    Viewer,
}
