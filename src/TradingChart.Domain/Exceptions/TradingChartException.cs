namespace TradingChart.Domain.Exceptions;

/// <summary>Base exception for all domain-level errors.</summary>
public class TradingChartException : Exception
{
    /// <summary>Initialises a new <see cref="TradingChartException"/>.</summary>
    public TradingChartException(string message) : base(message) { }

    /// <summary>Initialises a new <see cref="TradingChartException"/> with an inner exception.</summary>
    public TradingChartException(string message, Exception innerException)
        : base(message, innerException) { }
}
