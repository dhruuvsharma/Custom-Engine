using System.Collections.Concurrent;
using TradingChart.Application.Interfaces.Data;
using TradingChart.Domain.Enums;
using TradingChart.Domain.Models;
using TradingChart.Domain.ValueObjects;

namespace TradingChart.Infrastructure.Persistence;

/// <summary>Thread-safe in-memory candle store. Data is not persisted across restarts.</summary>
public sealed class InMemoryCandleRepository : ICandleRepository
{
    private readonly ConcurrentDictionary<string, List<Candle>> _store = new();
    private readonly SemaphoreSlim _lock = new(1, 1);

    /// <inheritdoc/>
    public async Task SaveAsync(IEnumerable<Candle> candles, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(candles);
        await _lock.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            foreach (var candle in candles)
            {
                var key = Key(candle.Symbol, candle.Timeframe);
                if (!_store.TryGetValue(key, out var list))
                {
                    list = [];
                    _store[key] = list;
                }
                list.Add(candle);
                list.Sort((a, b) => a.Timestamp.CompareTo(b.Timestamp));
            }
        }
        finally { _lock.Release(); }
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Candle>> GetAsync(
        Symbol symbol, Timeframe timeframe, TimeRange range, CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            if (!_store.TryGetValue(Key(symbol, timeframe), out var list))
                return [];
            return list.Where(c => range.Contains(c.Timestamp)).ToList();
        }
        finally { _lock.Release(); }
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Candle>> GetLatestAsync(
        Symbol symbol, Timeframe timeframe, int count, CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            if (!_store.TryGetValue(Key(symbol, timeframe), out var list))
                return [];
            return list.TakeLast(count).ToList();
        }
        finally { _lock.Release(); }
    }

    private static string Key(Symbol symbol, Timeframe tf) => $"{symbol.Value}_{tf}";
}
