using TradingChart.Domain.Models;

namespace TradingChart.Application.Interfaces.Signals;

/// <summary>
/// Encapsulates a signal-generation algorithm.
/// Strategies are stateless and compute signals from the supplied candle + tick data.
/// </summary>
public interface ISignalStrategy
{
    /// <summary>Unique string identifier used for factory resolution.</summary>
    string StrategyId { get; }

    /// <summary>Human-readable name shown in the UI.</summary>
    string DisplayName { get; }

    /// <summary>
    /// Analyses the supplied candle history and recent ticks and yields
    /// zero or more trading signals.
    /// </summary>
    IAsyncEnumerable<TradingSignal> ComputeAsync(
        IEnumerable<Candle> candles,
        IEnumerable<Tick> recentTicks,
        CancellationToken ct = default);
}
