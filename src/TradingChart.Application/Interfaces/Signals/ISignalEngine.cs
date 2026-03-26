using TradingChart.Domain.Models;

namespace TradingChart.Application.Interfaces.Signals;

/// <summary>
/// Orchestrates multiple signal strategies against live market data.
/// </summary>
public interface ISignalEngine
{
    /// <summary>Observable stream of generated signals across all active strategies.</summary>
    IObservable<TradingSignal> SignalStream { get; }

    /// <summary>Activates a strategy by its identifier.</summary>
    void AddStrategy(string strategyId);

    /// <summary>Deactivates a strategy by its identifier.</summary>
    void RemoveStrategy(string strategyId);

    /// <summary>Returns the identifiers of all currently active strategies.</summary>
    IReadOnlyList<string> ActiveStrategyIds { get; }

    /// <summary>Feeds new candle data into all active strategies.</summary>
    Task ProcessCandleAsync(Candle candle, IEnumerable<Tick> recentTicks, CancellationToken ct = default);
}
