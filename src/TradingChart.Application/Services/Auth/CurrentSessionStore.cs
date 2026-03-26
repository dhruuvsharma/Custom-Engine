using TradingChart.Application.DTOs.Auth;
using TradingChart.Application.Interfaces.Auth;

namespace TradingChart.Application.Services.Auth;

/// <summary>Thread-safe in-process holder for the current authenticated session.</summary>
public sealed class CurrentSessionStore : ICurrentSessionStore
{
    private volatile UserSessionDto? _current;

    /// <inheritdoc/>
    public UserSessionDto? Current => _current;

    /// <inheritdoc/>
    public void Set(UserSessionDto session)
    {
        ArgumentNullException.ThrowIfNull(session);
        _current = session;
    }

    /// <inheritdoc/>
    public void Clear() => _current = null;
}
