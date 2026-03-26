namespace TradingChart.Domain.Exceptions;

/// <summary>Thrown when a workspace operation fails.</summary>
public sealed class WorkspaceException : TradingChartException
{
    /// <summary>Initialises a new <see cref="WorkspaceException"/>.</summary>
    public WorkspaceException(string message) : base(message) { }

    /// <summary>Initialises a new <see cref="WorkspaceException"/> with an inner exception.</summary>
    public WorkspaceException(string message, Exception innerException)
        : base(message, innerException) { }
}
