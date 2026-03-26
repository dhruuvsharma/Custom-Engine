using Microsoft.Extensions.Logging;
using TradingChart.Application.Interfaces.Charting;
using TradingChart.Application.Interfaces.Data;
using TradingChart.Domain.Enums;
using TradingChart.Domain.Models;
using TradingChart.Domain.ValueObjects;

namespace TradingChart.Application.Services;

/// <summary>Implementation of <see cref="IChartingEngine"/> providing data for chart display.</summary>
public sealed class ChartingEngineService : IChartingEngine
{
    private readonly ICandleRepository _repository;
    private readonly ILogger<ChartingEngineService> _logger;

    /// <summary>Initialises a new <see cref="ChartingEngineService"/>.</summary>
    public ChartingEngineService(
        ICandleRepository repository,
        ILogger<ChartingEngineService> logger)
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(logger);
        _repository = repository;
        _logger = logger;
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Candle>> LoadHistoricalCandlesAsync(
        Instrument instrument,
        Timeframe timeframe,
        int count,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(instrument);
        _logger.LogInformation("Loading {Count} historical candles for {Symbol} [{Timeframe}]",
            count, instrument.Symbol, timeframe);

        var candles = await _repository.GetLatestAsync(instrument.Symbol, timeframe, count, ct)
            .ConfigureAwait(false);
        return candles.ToList().AsReadOnly();
    }

    /// <inheritdoc/>
    public VolumeProfile ComputeVolumeProfile(
        IEnumerable<Candle> candles,
        Symbol symbol,
        Timeframe timeframe)
    {
        ArgumentNullException.ThrowIfNull(candles);

        var candleList = candles.ToList();
        if (candleList.Count == 0)
        {
            return new VolumeProfile
            {
                Symbol = symbol,
                Timeframe = timeframe,
                Levels = [],
                POC = 0,
                VAH = 0,
                VAL = 0
            };
        }

        // Build price → volume buckets
        var priceMap = new Dictionary<decimal, (decimal buy, decimal sell)>();
        foreach (var c in candleList)
        {
            var roundedMid = Math.Round(c.MidPrice, 2);
            if (!priceMap.TryGetValue(roundedMid, out var vol))
                vol = (0, 0);
            priceMap[roundedMid] = (vol.buy + c.BuyVolume, vol.sell + c.SellVolume);
        }

        var totalVolume = priceMap.Values.Sum(v => v.buy + v.sell);
        var valueAreaTarget = totalVolume * 0.70m;
        var pocPrice = priceMap.MaxBy(kv => kv.Value.buy + kv.Value.sell).Key;
        var sortedPrices = priceMap.Keys.OrderBy(p => p).ToList();

        // Value area calculation
        decimal vaAccum = 0;
        var vaLow = pocPrice;
        var vaHigh = pocPrice;
        var sorted = sortedPrices.OrderByDescending(p => priceMap[p].buy + priceMap[p].sell).ToList();
        foreach (var p in sorted)
        {
            vaAccum += priceMap[p].buy + priceMap[p].sell;
            vaLow = Math.Min(vaLow, p);
            vaHigh = Math.Max(vaHigh, p);
            if (vaAccum >= valueAreaTarget) break;
        }

        var nodes = sortedPrices.Select(p => new VolumeNode
        {
            Price = p,
            BuyVolume = priceMap[p].buy,
            SellVolume = priceMap[p].sell,
            IsPOC = p == pocPrice,
            IsVAH = p == vaHigh,
            IsVAL = p == vaLow
        }).ToList();

        return new VolumeProfile
        {
            Symbol = symbol,
            Timeframe = timeframe,
            Levels = nodes,
            POC = pocPrice,
            VAH = vaHigh,
            VAL = vaLow
        };
    }

    /// <inheritdoc/>
    public IReadOnlyList<DeltaBar> ComputeDeltaBars(IEnumerable<Candle> candles)
    {
        ArgumentNullException.ThrowIfNull(candles);
        var result = new List<DeltaBar>();
        decimal cumDelta = 0;

        foreach (var c in candles)
        {
            var delta = c.BuyVolume - c.SellVolume;
            cumDelta += delta;
            result.Add(new DeltaBar
            {
                Candle = c,
                Delta = delta,
                CumulativeDelta = cumDelta,
                MaxDelta = delta,
                MinDelta = delta
            });
        }
        return result.AsReadOnly();
    }
}
