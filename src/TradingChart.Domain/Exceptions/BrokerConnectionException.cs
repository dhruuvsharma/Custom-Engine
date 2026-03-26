namespace TradingChart.Domain.Exceptions;

/// <summary>Thrown when a broker connection operation fails.</summary>
public sealed class BrokerConnectionException : TradingChartException
{
    /// <summary>Initialises a new <see cref="BrokerConnectionException"/>.</summary>
    public BrokerConnectionException(string message) : base(message) { }

    /// <summary>Initialises a new <see cref="BrokerConnectionException"/> with an inner exception.</summary>
    public BrokerConnectionException(string message, Exception innerException)
        : base(message, innerException) { }
}
