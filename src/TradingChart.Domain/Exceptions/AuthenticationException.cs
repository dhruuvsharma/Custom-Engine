namespace TradingChart.Domain.Exceptions;

/// <summary>Thrown when an authentication operation fails unexpectedly.</summary>
public sealed class AuthenticationException : TradingChartException
{
    /// <summary>Initialises a new <see cref="AuthenticationException"/>.</summary>
    public AuthenticationException(string message) : base(message) { }

    /// <summary>Initialises a new <see cref="AuthenticationException"/> with an inner exception.</summary>
    public AuthenticationException(string message, Exception innerException)
        : base(message, innerException) { }
}
