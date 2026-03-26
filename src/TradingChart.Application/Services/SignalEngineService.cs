using System.Reactive.Subjects;
using Microsoft.Extensions.Logging;
using TradingChart.Application.Interfaces.Factories;
using TradingChart.Application.Interfaces.Signals;
using TradingChart.Domain.Models;

namespace TradingChart.Application.Services;

/// <summary>
/// Orchestrates multiple <see cref="ISignalStrategy"/> instances and merges their outputs
/// into a single <see cref="SignalStream"/> observable.
/// </summary>
public sealed class SignalEngineService : ISignalEngine, IDisposable
{
    private readonly ISignalStrategyFactory _strategyFactory;
    private readonly ILogger<SignalEngineService> _logger;
    private readonly Subject<TradingSignal> _signalSubject = new();
    private readonly List<string> _activeStrategyIds = [];
    private bool _disposed;

    /// <inheritdoc/>
    public IObservable<TradingSignal> SignalStream => _signalSubject;

    /// <inheritdoc/>
    public IReadOnlyList<string> ActiveStrategyIds => _activeStrategyIds.AsReadOnly();

    /// <summary>Initialises a new <see cref="SignalEngineService"/>.</summary>
    public SignalEngineService(
        ISignalStrategyFactory strategyFactory,
        ILogger<SignalEngineService> logger)
    {
        ArgumentNullException.ThrowIfNull(strategyFactory);
        ArgumentNullException.ThrowIfNull(logger);
        _strategyFactory = strategyFactory;
        _logger = logger;
    }

    /// <inheritdoc/>
    public void AddStrategy(string strategyId)
    {
        ArgumentNullException.ThrowIfNull(strategyId);
        if (_activeStrategyIds.Contains(strategyId, StringComparer.OrdinalIgnoreCase))
            return;
        // Validate it exists
        _strategyFactory.Create(strategyId);
        _activeStrategyIds.Add(strategyId);
        _logger.LogInformation("Activated signal strategy: {StrategyId}", strategyId);
    }

    /// <inheritdoc/>
    public void RemoveStrategy(string strategyId)
    {
        ArgumentNullException.ThrowIfNull(strategyId);
        _activeStrategyIds.RemoveAll(id => string.Equals(id, strategyId, StringComparison.OrdinalIgnoreCase));
        _logger.LogInformation("Deactivated signal strategy: {StrategyId}", strategyId);
    }

    /// <inheritdoc/>
    public async Task ProcessCandleAsync(Candle candle, IEnumerable<Tick> recentTicks, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(candle);
        ArgumentNullException.ThrowIfNull(recentTicks);

        var tickList = recentTicks.ToList();

        foreach (var strategyId in _activeStrategyIds.ToList())
        {
            try
            {
                var strategy = _strategyFactory.Create(strategyId);
                // We need a history; pass just the one candle for now (real usage passes window)
                await foreach (var signal in strategy.ComputeAsync([candle], tickList, ct).ConfigureAwait(false))
                {
                    _signalSubject.OnNext(signal);
                    _logger.LogDebug("Signal: {Direction} from {Source} strength={Strength}",
                        signal.Direction, signal.Source, signal.Strength);
                }
            }
            catch (OperationCanceledException) { throw; }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error running strategy {StrategyId}", strategyId);
            }
        }
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _signalSubject.OnCompleted();
        _signalSubject.Dispose();
    }
}
