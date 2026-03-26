using TradingChart.Application.Interfaces.Signals;
using TradingChart.Domain.Enums;
using TradingChart.Domain.Models;

namespace TradingChart.Application.Signals.Strategies;

/// <summary>
/// Emits Long when price closes above the rolling N-bar high,
/// Short when price closes below the rolling N-bar low.
/// </summary>
public sealed class SlidingWindowBreakoutStrategy : ISignalStrategy
{
    /// <summary>Factory key used to register and resolve this strategy.</summary>
    public const string Id = "SlidingWindowBreakout";

    private readonly int _windowSize;

    /// <inheritdoc/>
    public string StrategyId => Id;

    /// <inheritdoc/>
    public string DisplayName => "Sliding Window Breakout";

    /// <summary>Initialises a new <see cref="SlidingWindowBreakoutStrategy"/>.</summary>
    public SlidingWindowBreakoutStrategy(int windowSize = 20)
    {
        if (windowSize < 2)
            throw new ArgumentOutOfRangeException(nameof(windowSize), "Must be >= 2");
        _windowSize = windowSize;
    }

    /// <inheritdoc/>
    public async IAsyncEnumerable<TradingSignal> ComputeAsync(
        IEnumerable<Candle> candles,
        IEnumerable<Tick> recentTicks,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
    {
        await Task.CompletedTask.ConfigureAwait(false);

        var list = candles.ToList();
        if (list.Count <= _windowSize) yield break;

        for (int i = _windowSize; i < list.Count; i++)
        {
            ct.ThrowIfCancellationRequested();

            decimal wHigh = decimal.MinValue;
            decimal wLow  = decimal.MaxValue;

            for (int j = i - _windowSize; j < i; j++)
            {
                if (list[j].High > wHigh) wHigh = list[j].High;
                if (list[j].Low  < wLow)  wLow  = list[j].Low;
            }

            var cur = list[i];
            SignalDirection? dir = null;

            if      (cur.Close > wHigh) dir = SignalDirection.Long;
            else if (cur.Close < wLow)  dir = SignalDirection.Short;

            if (!dir.HasValue) continue;

            var magnitude = dir == SignalDirection.Long
                ? (cur.Close - wHigh) / wHigh
                : (wLow - cur.Close)  / wLow;

            yield return new TradingSignal
            {
                SignalId   = Guid.NewGuid(),
                Instrument = BuildInstrument(cur),
                Direction  = dir.Value,
                Timestamp  = cur.Timestamp,
                Timeframe  = cur.Timeframe,
                Strength   = Math.Clamp((int)(magnitude * 10000), 50, 100),
                Source     = StrategyId,
                Metadata   = new Dictionary<string, object>
                {
                    ["WindowHigh"] = wHigh,
                    ["WindowLow"]  = wLow,
                    ["Magnitude"]  = magnitude,
                    ["Window"]     = _windowSize
                }
            };
        }
    }

    private static Instrument BuildInstrument(Candle c) => new()
    {
        Symbol = c.Symbol, Name = c.Symbol.Value,
        AssetClass = AssetClass.Futures, Exchange = "SIM",
        TickSize = 0.25m, LotSize = 1m, Currency = "USD"
    };
}
