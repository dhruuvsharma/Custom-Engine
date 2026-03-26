using Microsoft.Extensions.Logging;
using TradingChart.Application.Interfaces.Factories;
using TradingChart.Application.Interfaces.Signals;

namespace TradingChart.Application.Factories;

/// <summary>
/// Registry and factory for <see cref="ISignalStrategy"/> instances.
/// Supports runtime registration via <see cref="Register"/>.
/// </summary>
public sealed class SignalStrategyFactory : ISignalStrategyFactory
{
    private readonly Dictionary<string, Func<ISignalStrategy>> _registry = new(StringComparer.OrdinalIgnoreCase);
    private readonly ILogger<SignalStrategyFactory> _logger;

    /// <inheritdoc/>
    public IReadOnlyList<string> RegisteredStrategyIds => [.. _registry.Keys];

    /// <summary>Initialises a new <see cref="SignalStrategyFactory"/>.</summary>
    public SignalStrategyFactory(ILogger<SignalStrategyFactory> logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        _logger = logger;
    }

    /// <inheritdoc/>
    public ISignalStrategy Create(string strategyId)
    {
        ArgumentNullException.ThrowIfNull(strategyId);
        if (!_registry.TryGetValue(strategyId, out var factory))
            throw new KeyNotFoundException(
                $"Strategy '{strategyId}' is not registered. Available: {string.Join(", ", _registry.Keys)}");

        _logger.LogDebug("Creating strategy instance: {StrategyId}", strategyId);
        return factory();
    }

    /// <inheritdoc/>
    public void Register(string strategyId, Func<ISignalStrategy> factory)
    {
        ArgumentNullException.ThrowIfNull(strategyId);
        ArgumentNullException.ThrowIfNull(factory);
        _registry[strategyId] = factory;
        _logger.LogInformation("Registered signal strategy: {StrategyId}", strategyId);
    }
}
