using TradingChart.Application.DTOs.Auth;
using TradingChart.Application.Interfaces.Auth;
using TradingChart.Domain.Enums;

namespace TradingChart.Application.Services.Auth;

/// <summary>Authenticates users against the user repository using BCrypt password verification.</summary>
public sealed class LoginService : ILoginService
{
    private readonly IUserRepository  _users;
    private readonly ISessionService  _sessions;

    /// <summary>Initialises a new <see cref="LoginService"/>.</summary>
    public LoginService(IUserRepository users, ISessionService sessions)
    {
        ArgumentNullException.ThrowIfNull(users);
        ArgumentNullException.ThrowIfNull(sessions);
        _users    = users;
        _sessions = sessions;
    }

    /// <inheritdoc/>
    public async Task<LoginResultDto> AuthenticateAsync(
        string username,
        string password,
        bool rememberMe,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(username);
        ArgumentNullException.ThrowIfNull(password);

        var user = await _users.FindByUsernameAsync(username, ct).ConfigureAwait(false);
        if (user is null)
            return new LoginResultDto(AuthResult.UserNotFound);

        if (user.IsLocked)
            return new LoginResultDto(AuthResult.AccountLocked);

        bool passwordValid;
        try
        {
            passwordValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
        }
        catch
        {
            return new LoginResultDto(AuthResult.InvalidCredentials);
        }

        if (!passwordValid)
            return new LoginResultDto(AuthResult.InvalidCredentials);

        var session = await _sessions.CreateSessionAsync(user, rememberMe, ct).ConfigureAwait(false);
        return new LoginResultDto(AuthResult.Success, session);
    }
}
