namespace TradingChart.Application.DTOs.Auth;

/// <summary>Transferable representation of an active user session.</summary>
public sealed record UserSessionDto(
    string SessionId,
    string UserId,
    string Username,
    DateTimeOffset LoginTime,
    DateTimeOffset ExpiresAt,
    bool IsRemembered);
