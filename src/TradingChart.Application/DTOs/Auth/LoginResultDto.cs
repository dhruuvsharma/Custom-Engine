using TradingChart.Domain.Enums;

namespace TradingChart.Application.DTOs.Auth;

/// <summary>Outcome of an authentication attempt.</summary>
public sealed record LoginResultDto(AuthResult Result, UserSessionDto? Session = null)
{
    /// <summary>True when authentication succeeded.</summary>
    public bool IsSuccess => Result == AuthResult.Success;
}
