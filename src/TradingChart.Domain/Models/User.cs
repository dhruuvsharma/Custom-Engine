using TradingChart.Domain.Enums;

namespace TradingChart.Domain.Models;

/// <summary>Represents an application user.</summary>
public sealed record User
{
    /// <summary>Unique user identifier.</summary>
    public required string UserId { get; init; }

    /// <summary>Login username.</summary>
    public required string Username { get; init; }

    /// <summary>BCrypt password hash.</summary>
    public required string PasswordHash { get; init; }

    /// <summary>User role determining permissions.</summary>
    public required UserRole Role { get; init; }

    /// <summary>UTC timestamp when the account was created.</summary>
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>Whether this account is locked out.</summary>
    public bool IsLocked { get; init; }
}
