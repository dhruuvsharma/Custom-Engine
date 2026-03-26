using System.Globalization;
using TradingChart.Application.Interfaces.Data;
using TradingChart.Domain.Enums;
using TradingChart.Domain.Models;
using TradingChart.Domain.ValueObjects;

namespace TradingChart.Infrastructure.Persistence;

/// <summary>
/// CSV-backed candle repository for loading historical backtesting data.
/// CSV columns: Timestamp,Open,High,Low,Close,Volume,BuyVolume,SellVolume
/// </summary>
public sealed class CsvCandleRepository : ICandleRepository
{
    private readonly string _dataDirectory;

    /// <summary>Initialises a new <see cref="CsvCandleRepository"/>.</summary>
    public CsvCandleRepository(string dataDirectory)
    {
        ArgumentNullException.ThrowIfNull(dataDirectory);
        _dataDirectory = dataDirectory;
        Directory.CreateDirectory(dataDirectory);
    }

    /// <inheritdoc/>
    public async Task SaveAsync(IEnumerable<Candle> candles, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(candles);
        foreach (var group in candles.GroupBy(c => (c.Symbol, c.Timeframe)))
        {
            var path = FilePath(group.Key.Symbol, group.Key.Timeframe);
            await using var w = new StreamWriter(path, append: true);
            foreach (var c in group)
                await w.WriteLineAsync(
                    FormattableString.Invariant(
                        $"{c.Timestamp:O},{c.Open},{c.High},{c.Low},{c.Close},{c.Volume},{c.BuyVolume},{c.SellVolume}"))
                    .ConfigureAwait(false);
        }
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Candle>> GetAsync(
        Symbol symbol, Timeframe timeframe, TimeRange range, CancellationToken ct = default)
    {
        var all = await LoadAllAsync(symbol, timeframe, ct).ConfigureAwait(false);
        return all.Where(c => range.Contains(c.Timestamp));
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<Candle>> GetLatestAsync(
        Symbol symbol, Timeframe timeframe, int count, CancellationToken ct = default)
    {
        var all = await LoadAllAsync(symbol, timeframe, ct).ConfigureAwait(false);
        return all.TakeLast(count);
    }

    private async Task<List<Candle>> LoadAllAsync(
        Symbol symbol, Timeframe timeframe, CancellationToken ct)
    {
        var path = FilePath(symbol, timeframe);
        if (!File.Exists(path)) return [];

        var lines  = await File.ReadAllLinesAsync(path, ct).ConfigureAwait(false);
        var result = new List<Candle>(lines.Length);

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var p = line.Split(',');
            if (p.Length < 8) continue;

            if (!DateTimeOffset.TryParse(p[0], null,
                    DateTimeStyles.RoundtripKind, out var ts)) continue;

            if (!decimal.TryParse(p[1], NumberStyles.Any, CultureInfo.InvariantCulture, out var o) ||
                !decimal.TryParse(p[2], NumberStyles.Any, CultureInfo.InvariantCulture, out var h) ||
                !decimal.TryParse(p[3], NumberStyles.Any, CultureInfo.InvariantCulture, out var l) ||
                !decimal.TryParse(p[4], NumberStyles.Any, CultureInfo.InvariantCulture, out var c) ||
                !decimal.TryParse(p[5], NumberStyles.Any, CultureInfo.InvariantCulture, out var v))
                continue;

            decimal.TryParse(p[6], NumberStyles.Any, CultureInfo.InvariantCulture, out var bv);
            decimal.TryParse(p[7], NumberStyles.Any, CultureInfo.InvariantCulture, out var sv);

            result.Add(new Candle
            {
                Symbol = symbol, Open = o, High = h, Low = l, Close = c,
                Volume = v, BuyVolume = bv, SellVolume = sv,
                Timestamp = ts, Timeframe = timeframe,
                BrokerType = BrokerType.Simulated, IsPartial = false
            });
        }

        result.Sort((a, b) => a.Timestamp.CompareTo(b.Timestamp));
        return result;
    }

    private string FilePath(Symbol symbol, Timeframe tf) =>
        Path.Combine(_dataDirectory, $"{symbol.Value}_{tf}.csv");
}
