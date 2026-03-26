using TradingChart.Application.DTOs.Auth;
using TradingChart.Domain.Models;

namespace TradingChart.Application.Interfaces.Auth;

/// <summary>Manages the lifecycle of user sessions.</summary>
public interface ISessionService
{
    /// <summary>The currently active session, or null if not logged in.</summary>
    UserSessionDto? CurrentSession { get; }

    /// <summary>True when a valid session is present.</summary>
    bool HasActiveSession();

    /// <summary>Creates and stores a new session for the given user.</summary>
    Task<UserSessionDto> CreateSessionAsync(User user, bool rememberMe, CancellationToken ct = default);

    /// <summary>Validates a session identifier against stored session data.</summary>
    Task<bool> ValidateSessionAsync(string sessionId, CancellationToken ct = default);

    /// <summary>Terminates the current session.</summary>
    Task EndSessionAsync(CancellationToken ct = default);
}
