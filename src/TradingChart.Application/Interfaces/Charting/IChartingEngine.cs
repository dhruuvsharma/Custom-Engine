using TradingChart.Domain.Enums;
using TradingChart.Domain.Models;
using TradingChart.Domain.ValueObjects;

namespace TradingChart.Application.Interfaces.Charting;

/// <summary>High-level charting engine — coordinates data retrieval for chart display.</summary>
public interface IChartingEngine
{
    /// <summary>Loads historical candles for display.</summary>
    Task<IReadOnlyList<Candle>> LoadHistoricalCandlesAsync(
        Instrument instrument,
        Timeframe timeframe,
        int count,
        CancellationToken ct = default);

    /// <summary>Computes the volume profile for a given candle set.</summary>
    VolumeProfile ComputeVolumeProfile(
        IEnumerable<Candle> candles,
        Symbol symbol,
        Timeframe timeframe);

    /// <summary>Computes delta bars for a given candle set.</summary>
    IReadOnlyList<DeltaBar> ComputeDeltaBars(IEnumerable<Candle> candles);
}
