using TradingChart.Application.Interfaces.Signals;
using TradingChart.Domain.Enums;
using TradingChart.Domain.Models;

namespace TradingChart.Application.Signals.Strategies;

/// <summary>
/// Computes a linear regression slope over N candle closing prices.
/// Emits Long when slope exceeds +threshold, Short when below -threshold.
/// Signal strength scales with absolute slope magnitude.
/// </summary>
public sealed class MomentumSlopeStrategy : ISignalStrategy
{
    /// <summary>Factory key used to register and resolve this strategy.</summary>
    public const string Id = "MomentumSlope";

    private readonly int _period;
    private readonly decimal _slopeThreshold;

    /// <inheritdoc/>
    public string StrategyId => Id;

    /// <inheritdoc/>
    public string DisplayName => "Momentum Slope";

    /// <summary>Initialises a new <see cref="MomentumSlopeStrategy"/>.</summary>
    public MomentumSlopeStrategy(int period = 20, decimal slopeThreshold = 0.05m)
    {
        if (period < 3) throw new ArgumentOutOfRangeException(nameof(period), "Must be >= 3");
        _period         = period;
        _slopeThreshold = slopeThreshold;
    }

    /// <inheritdoc/>
    public async IAsyncEnumerable<TradingSignal> ComputeAsync(
        IEnumerable<Candle> candles,
        IEnumerable<Tick> recentTicks,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
    {
        await Task.CompletedTask.ConfigureAwait(false);

        var list = candles.ToList();
        if (list.Count < _period) yield break;

        for (int i = _period - 1; i < list.Count; i++)
        {
            ct.ThrowIfCancellationRequested();

            // Compute slope over window [i-_period+1 .. i]
            var window = list.GetRange(i - _period + 1, _period);
            var slope  = LinearRegressionSlope(window);
            var abs    = Math.Abs(slope);

            if (abs < _slopeThreshold) continue;

            var cur      = list[i];
            var dir      = slope > 0 ? SignalDirection.Long : SignalDirection.Short;
            var strength = Math.Clamp((int)(abs / (_slopeThreshold * 10) * 100), 0, 100);

            yield return new TradingSignal
            {
                SignalId   = Guid.NewGuid(),
                Instrument = BuildInstrument(cur),
                Direction  = dir,
                Timestamp  = cur.Timestamp,
                Timeframe  = cur.Timeframe,
                Strength   = strength,
                Source     = StrategyId,
                Metadata   = new Dictionary<string, object>
                {
                    ["Slope"]     = slope,
                    ["Period"]    = _period,
                    ["Threshold"] = _slopeThreshold
                }
            };
        }
    }

    private static decimal LinearRegressionSlope(List<Candle> w)
    {
        int n = w.Count;
        decimal sumX = 0, sumY = 0, sumXY = 0, sumX2 = 0;
        for (int i = 0; i < n; i++)
        {
            decimal x = i;
            decimal y = w[i].Close;
            sumX  += x;
            sumY  += y;
            sumXY += x * y;
            sumX2 += x * x;
        }
        var denom = n * sumX2 - sumX * sumX;
        return denom == 0 ? 0 : (n * sumXY - sumX * sumY) / denom;
    }

    private static Instrument BuildInstrument(Candle c) => new()
    {
        Symbol = c.Symbol, Name = c.Symbol.Value,
        AssetClass = AssetClass.Futures, Exchange = "SIM",
        TickSize = 0.25m, LotSize = 1m, Currency = "USD"
    };
}
