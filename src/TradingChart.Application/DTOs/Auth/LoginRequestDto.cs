namespace TradingChart.Application.DTOs.Auth;

/// <summary>Data required to initiate an authentication request.</summary>
public sealed record LoginRequestDto(string Username, string Password, bool RememberMe);
