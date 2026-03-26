using TradingChart.Application.DTOs.Auth;

namespace TradingChart.Application.Interfaces.Auth;

/// <summary>Authenticates users and establishes sessions.</summary>
public interface ILoginService
{
    /// <summary>Attempts to authenticate with the given credentials.</summary>
    Task<LoginResultDto> AuthenticateAsync(
        string username,
        string password,
        bool rememberMe,
        CancellationToken ct = default);
}
