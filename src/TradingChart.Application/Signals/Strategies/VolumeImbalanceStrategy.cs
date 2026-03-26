using TradingChart.Application.Interfaces.Signals;
using TradingChart.Domain.Enums;
using TradingChart.Domain.Models;

namespace TradingChart.Application.Signals.Strategies;

/// <summary>
/// Detects candles where buy/sell volume ratio exceeds a configurable threshold.
/// Emits Long on heavy buy imbalance, Short on heavy sell imbalance.
/// </summary>
public sealed class VolumeImbalanceStrategy : ISignalStrategy
{
    /// <summary>Factory key used to register and resolve this strategy.</summary>
    public const string Id = "VolumeImbalance";

    private readonly decimal _threshold;

    /// <inheritdoc/>
    public string StrategyId => Id;

    /// <inheritdoc/>
    public string DisplayName => "Volume Imbalance";

    /// <summary>Initialises a new <see cref="VolumeImbalanceStrategy"/>.</summary>
    /// <param name="threshold">Ratio threshold (buy/sell or sell/buy) to trigger a signal.</param>
    public VolumeImbalanceStrategy(decimal threshold = 2.0m)
    {
        if (threshold <= 1.0m)
            throw new ArgumentOutOfRangeException(nameof(threshold), "Must be > 1.0");
        _threshold = threshold;
    }

    /// <inheritdoc/>
    public async IAsyncEnumerable<TradingSignal> ComputeAsync(
        IEnumerable<Candle> candles,
        IEnumerable<Tick> recentTicks,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
    {
        await Task.CompletedTask.ConfigureAwait(false);

        foreach (var c in candles)
        {
            ct.ThrowIfCancellationRequested();
            if (c.Volume == 0 || (c.BuyVolume == 0 && c.SellVolume == 0)) continue;

            SignalDirection? dir = null;
            int strength        = 0;

            if (c.SellVolume > 0 && c.BuyVolume / c.SellVolume >= _threshold)
            {
                dir      = SignalDirection.Long;
                strength = Strength(c.BuyVolume / c.SellVolume);
            }
            else if (c.BuyVolume > 0 && c.SellVolume / c.BuyVolume >= _threshold)
            {
                dir      = SignalDirection.Short;
                strength = Strength(c.SellVolume / c.BuyVolume);
            }

            if (!dir.HasValue) continue;

            yield return new TradingSignal
            {
                SignalId   = Guid.NewGuid(),
                Instrument = BuildInstrument(c),
                Direction  = dir.Value,
                Timestamp  = c.Timestamp,
                Timeframe  = c.Timeframe,
                Strength   = strength,
                Source     = StrategyId,
                Metadata   = new Dictionary<string, object>
                {
                    ["BuyVolume"]  = c.BuyVolume,
                    ["SellVolume"] = c.SellVolume,
                    ["Threshold"]  = _threshold
                }
            };
        }
    }

    private int Strength(decimal ratio) =>
        50 + (int)(Math.Clamp((ratio - _threshold) / (10m - _threshold), 0m, 1m) * 50);

    private static Instrument BuildInstrument(Candle c) => new()
    {
        Symbol     = c.Symbol,
        Name       = c.Symbol.Value,
        AssetClass = AssetClass.Futures,
        Exchange   = "SIM",
        TickSize   = 0.25m,
        LotSize    = 1m,
        Currency   = "USD"
    };
}
