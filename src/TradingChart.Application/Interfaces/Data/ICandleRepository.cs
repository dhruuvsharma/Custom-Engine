using TradingChart.Domain.Enums;
using TradingChart.Domain.Models;
using TradingChart.Domain.ValueObjects;

namespace TradingChart.Application.Interfaces.Data;

/// <summary>Persistence abstraction for candle data.</summary>
public interface ICandleRepository
{
    /// <summary>Persists a collection of candles.</summary>
    Task SaveAsync(IEnumerable<Candle> candles, CancellationToken ct = default);

    /// <summary>Retrieves candles for the given symbol, timeframe and date range.</summary>
    Task<IEnumerable<Candle>> GetAsync(
        Symbol symbol,
        Timeframe timeframe,
        TimeRange range,
        CancellationToken ct = default);

    /// <summary>Returns the most recent N candles for a symbol and timeframe.</summary>
    Task<IEnumerable<Candle>> GetLatestAsync(
        Symbol symbol,
        Timeframe timeframe,
        int count,
        CancellationToken ct = default);
}
