using TradingChart.Application.Interfaces.Signals;

namespace TradingChart.Application.Interfaces.Factories;

/// <summary>Factory for resolving signal strategy instances by identifier.</summary>
public interface ISignalStrategyFactory
{
    /// <summary>All strategy identifiers registered with this factory.</summary>
    IReadOnlyList<string> RegisteredStrategyIds { get; }

    /// <summary>Creates the strategy matching the given identifier.</summary>
    /// <exception cref="KeyNotFoundException">Thrown if the strategy is not registered.</exception>
    ISignalStrategy Create(string strategyId);

    /// <summary>Registers an additional strategy at runtime.</summary>
    void Register(string strategyId, Func<ISignalStrategy> factory);
}
