using TradingChart.Application.Interfaces.Signals;
using TradingChart.Domain.Enums;
using TradingChart.Domain.Models;

namespace TradingChart.Application.Signals.Strategies;

/// <summary>
/// Detects divergence between price and order-flow delta.
/// Higher price high + lower delta high → Short.
/// Lower price low  + higher delta low  → Long.
/// </summary>
public sealed class DeltaDivergenceStrategy : ISignalStrategy
{
    /// <summary>Factory key used to register and resolve this strategy.</summary>
    public const string Id = "DeltaDivergence";

    private readonly int _lookback;

    /// <inheritdoc/>
    public string StrategyId => Id;

    /// <inheritdoc/>
    public string DisplayName => "Delta Divergence";

    /// <summary>Initialises a new <see cref="DeltaDivergenceStrategy"/>.</summary>
    /// <param name="lookback">Number of bars to look back for the comparison pivot.</param>
    public DeltaDivergenceStrategy(int lookback = 3)
    {
        if (lookback < 2) throw new ArgumentOutOfRangeException(nameof(lookback), "Must be >= 2");
        _lookback = lookback;
    }

    /// <inheritdoc/>
    public async IAsyncEnumerable<TradingSignal> ComputeAsync(
        IEnumerable<Candle> candles,
        IEnumerable<Tick> recentTicks,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
    {
        await Task.CompletedTask.ConfigureAwait(false);

        var list = candles.ToList();
        if (list.Count < _lookback + 1) yield break;

        for (int i = _lookback; i < list.Count; i++)
        {
            ct.ThrowIfCancellationRequested();
            var cur   = list[i];
            var prior = list[i - _lookback];

            decimal curDelta   = cur.BuyVolume   - cur.SellVolume;
            decimal priorDelta = prior.BuyVolume  - prior.SellVolume;

            SignalDirection? dir = null;
            int strength        = 0;

            if (cur.High > prior.High && curDelta < priorDelta)
            {
                dir      = SignalDirection.Short;
                strength = DivStrength(curDelta, priorDelta);
            }
            else if (cur.Low < prior.Low && curDelta > priorDelta)
            {
                dir      = SignalDirection.Long;
                strength = DivStrength(curDelta, priorDelta);
            }

            if (!dir.HasValue) continue;

            yield return new TradingSignal
            {
                SignalId   = Guid.NewGuid(),
                Instrument = BuildInstrument(cur),
                Direction  = dir.Value,
                Timestamp  = cur.Timestamp,
                Timeframe  = cur.Timeframe,
                Strength   = Math.Clamp(strength, 0, 100),
                Source     = StrategyId,
                Metadata   = new Dictionary<string, object>
                {
                    ["CurrentDelta"] = curDelta,
                    ["PriorDelta"]   = priorDelta
                }
            };
        }
    }

    private static int DivStrength(decimal cur, decimal prior)
    {
        var denom = Math.Abs(prior) + 1;
        return 50 + (int)(Math.Min(Math.Abs(cur - prior) / denom * 50, 50));
    }

    private static Instrument BuildInstrument(Candle c) => new()
    {
        Symbol = c.Symbol, Name = c.Symbol.Value,
        AssetClass = AssetClass.Futures, Exchange = "SIM",
        TickSize = 0.25m, LotSize = 1m, Currency = "USD"
    };
}
