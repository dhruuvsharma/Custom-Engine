namespace TradingChart.Domain.Models;

/// <summary>Represents an active authenticated user session.</summary>
public sealed record UserSession
{
    /// <summary>Unique session identifier.</summary>
    public required string SessionId { get; init; }

    /// <summary>The authenticated user's identifier.</summary>
    public required string UserId { get; init; }

    /// <summary>The authenticated user's display name.</summary>
    public required string Username { get; init; }

    /// <summary>UTC time the session was established.</summary>
    public required DateTimeOffset LoginTime { get; init; }

    /// <summary>UTC time after which the session is invalid.</summary>
    public required DateTimeOffset ExpiresAt { get; init; }

    /// <summary>Whether the session expiry is extended (remember me).</summary>
    public bool IsRemembered { get; init; }

    /// <summary>True when the session has not yet expired.</summary>
    public bool IsValid => DateTimeOffset.UtcNow < ExpiresAt;
}
