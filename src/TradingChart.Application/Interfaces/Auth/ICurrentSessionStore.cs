using TradingChart.Application.DTOs.Auth;

namespace TradingChart.Application.Interfaces.Auth;

/// <summary>In-process holder for the currently authenticated session.</summary>
public interface ICurrentSessionStore
{
    /// <summary>The active session, or null.</summary>
    UserSessionDto? Current { get; }

    /// <summary>Stores the active session.</summary>
    void Set(UserSessionDto session);

    /// <summary>Clears the stored session.</summary>
    void Clear();
}
