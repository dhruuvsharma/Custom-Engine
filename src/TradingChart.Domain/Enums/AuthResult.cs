namespace TradingChart.Domain.Enums;

/// <summary>Outcome of an authentication attempt.</summary>
public enum AuthResult
{
    /// <summary>Authentication succeeded.</summary>
    Success,

    /// <summary>Username or password did not match.</summary>
    InvalidCredentials,

    /// <summary>Account has been locked.</summary>
    AccountLocked,

    /// <summary>The session token has expired.</summary>
    SessionExpired,

    /// <summary>No user found with the given identifier.</summary>
    UserNotFound,
}
