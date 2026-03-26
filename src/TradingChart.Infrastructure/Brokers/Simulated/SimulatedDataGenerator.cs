using TradingChart.Domain.Enums;
using TradingChart.Domain.Models;
using TradingChart.Domain.ValueObjects;

namespace TradingChart.Infrastructure.Brokers.Simulated;

/// <summary>
/// Generates realistic OHLCV candles and ticks using a Gaussian random-walk price model.
/// </summary>
public sealed class SimulatedDataGenerator
{
    private readonly SimulatedBrokerConfiguration _config;
    private readonly Random _rng;
    private decimal _currentPrice;

    /// <summary>Initialises the generator with the given configuration.</summary>
    public SimulatedDataGenerator(SimulatedBrokerConfiguration config)
    {
        ArgumentNullException.ThrowIfNull(config);
        _config = config;
        _rng = new Random();
        _currentPrice = config.BasePrice;
    }

    /// <summary>Generates a continuous live tick stream until cancellation.</summary>
    public async IAsyncEnumerable<Tick> GenerateTicksAsync(
        Symbol symbol,
        BrokerType brokerType,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
    {
        while (!ct.IsCancellationRequested)
        {
            await Task.Delay(_config.TickRateMs, ct).ConfigureAwait(false);

            var move = _currentPrice * _config.Volatility *
                       (decimal)(_rng.NextDouble() * 2.0 - 1.0);
            _currentPrice = Math.Max(_currentPrice + move, 0.01m);

            var isBuy = _rng.NextDouble() > 0.5;
            var size = Math.Round((decimal)(_rng.NextDouble() * 10 + 1), 0);

            yield return new Tick
            {
                Symbol = symbol,
                Price  = Math.Round(_currentPrice, 2),
                Size   = size,
                Timestamp  = DateTimeOffset.UtcNow,
                BrokerType = brokerType,
                IsBid = !isBuy,
                IsAsk =  isBuy
            };
        }
    }

    /// <summary>Generates a block of historical candles ending at the current time.</summary>
    public IEnumerable<Candle> GenerateHistoricalCandles(
        Symbol symbol,
        Timeframe timeframe,
        int count,
        BrokerType brokerType)
    {
        var result    = new List<Candle>(count);
        var barSecs   = TimeframeToSeconds(timeframe);
        var startTs   = DateTimeOffset.UtcNow.AddSeconds(-barSecs * count);
        decimal price = _config.BasePrice;

        for (int i = 0; i < count; i++)
        {
            var barStart = startTs.AddSeconds(barSecs * i);
            decimal open = price;
            decimal high = open, low = open, close = open;
            decimal buyVol = 0m, sellVol = 0m;

            int ticks = _rng.Next(5, 30);
            for (int t = 0; t < ticks; t++)
            {
                var move = price * _config.Volatility *
                           (decimal)(_rng.NextDouble() * 2.0 - 1.0);
                price  = Math.Max(price + move, 0.01m);
                if (price > high)  high  = price;
                if (price < low)   low   = price;
                close = price;

                decimal vol = (decimal)(_rng.NextDouble() * 50 + 1);
                if (_rng.NextDouble() > 0.5) buyVol  += vol;
                else                          sellVol += vol;
            }

            result.Add(new Candle
            {
                Symbol     = symbol,
                Open       = Math.Round(open,  2),
                High       = Math.Round(high,  2),
                Low        = Math.Round(low,   2),
                Close      = Math.Round(close, 2),
                Volume     = Math.Round(buyVol + sellVol, 0),
                BuyVolume  = Math.Round(buyVol,  0),
                SellVolume = Math.Round(sellVol, 0),
                Timestamp  = barStart,
                Timeframe  = timeframe,
                BrokerType = brokerType,
                IsPartial  = false
            });
        }

        return result;
    }

    /// <summary>Generates a continuous order-book depth stream until cancellation.</summary>
    public async IAsyncEnumerable<MarketDepth> GenerateDepthAsync(
        Symbol symbol,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
    {
        while (!ct.IsCancellationRequested)
        {
            await Task.Delay(500, ct).ConfigureAwait(false);

            var bids = Enumerable.Range(1, 5).Select(i => new PriceLevel
            {
                Price      = Math.Round(_currentPrice - i * _config.Spread, 2),
                Size       = (decimal)(_rng.NextDouble() * 100 + 10),
                OrderCount = _rng.Next(1, 20)
            }).ToList();

            var asks = Enumerable.Range(1, 5).Select(i => new PriceLevel
            {
                Price      = Math.Round(_currentPrice + i * _config.Spread, 2),
                Size       = (decimal)(_rng.NextDouble() * 100 + 10),
                OrderCount = _rng.Next(1, 20)
            }).ToList();

            yield return new MarketDepth
            {
                Symbol    = symbol,
                Bids      = bids,
                Asks      = asks,
                Timestamp = DateTimeOffset.UtcNow
            };
        }
    }

    private static long TimeframeToSeconds(Timeframe tf) => tf switch
    {
        Timeframe.Second1  =>     1,
        Timeframe.Second5  =>     5,
        Timeframe.Minute1  =>    60,
        Timeframe.Minute5  =>   300,
        Timeframe.Minute15 =>   900,
        Timeframe.Minute30 =>  1800,
        Timeframe.Hour1    =>  3600,
        Timeframe.Hour4    => 14400,
        Timeframe.Daily    => 86400,
        Timeframe.Weekly   => 604800,
        _                  =>    60
    };
}
