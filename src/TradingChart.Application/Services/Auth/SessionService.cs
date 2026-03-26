using TradingChart.Application.DTOs.Auth;
using TradingChart.Application.Interfaces.Auth;
using TradingChart.Domain.Models;

namespace TradingChart.Application.Services.Auth;

/// <summary>Manages user session creation, validation, and termination.</summary>
public sealed class SessionService : ISessionService
{
    private static readonly TimeSpan DefaultExpiry  = TimeSpan.FromHours(4);
    private static readonly TimeSpan ExtendedExpiry = TimeSpan.FromDays(30);

    private readonly ICurrentSessionStore _store;

    /// <summary>Initialises a new <see cref="SessionService"/>.</summary>
    public SessionService(ICurrentSessionStore store)
    {
        ArgumentNullException.ThrowIfNull(store);
        _store = store;
    }

    /// <inheritdoc/>
    public UserSessionDto? CurrentSession => _store.Current;

    /// <inheritdoc/>
    public bool HasActiveSession()
    {
        var session = _store.Current;
        return session is not null && session.ExpiresAt > DateTimeOffset.UtcNow;
    }

    /// <inheritdoc/>
    public Task<UserSessionDto> CreateSessionAsync(
        User user, bool rememberMe, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(user);
        ct.ThrowIfCancellationRequested();

        var expiry   = rememberMe ? ExtendedExpiry : DefaultExpiry;
        var now      = DateTimeOffset.UtcNow;
        var session  = new UserSessionDto(
            SessionId   : Guid.NewGuid().ToString("N"),
            UserId      : user.UserId,
            Username    : user.Username,
            LoginTime   : now,
            ExpiresAt   : now + expiry,
            IsRemembered: rememberMe);

        _store.Set(session);
        return Task.FromResult(session);
    }

    /// <inheritdoc/>
    public Task<bool> ValidateSessionAsync(string sessionId, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(sessionId);
        ct.ThrowIfCancellationRequested();

        var current = _store.Current;
        var valid   = current is not null
            && current.SessionId == sessionId
            && current.ExpiresAt > DateTimeOffset.UtcNow;

        return Task.FromResult(valid);
    }

    /// <inheritdoc/>
    public Task EndSessionAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        _store.Clear();
        return Task.CompletedTask;
    }
}
