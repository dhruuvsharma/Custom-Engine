using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TradingChart.Domain.Enums;
using TradingChart.Domain.Models;
using TradingChart.Domain.ValueObjects;
using TradingChart.Infrastructure.Brokers.Base;

namespace TradingChart.Infrastructure.Brokers.Simulated;

/// <summary>
/// Full <see cref="TradingChart.Application.Interfaces.Data.IBrokerDataProvider"/> implementation
/// that generates synthetic market data — no live broker connection required.
/// </summary>
public sealed class SimulatedBrokerDataProvider : BrokerDataProviderBase
{
    private readonly SimulatedBrokerConfiguration _config;
    private SimulatedDataGenerator? _generator;

    /// <inheritdoc/>
    public override BrokerType BrokerType => BrokerType.Simulated;

    /// <inheritdoc/>
    protected override string GetBrokerName() => "Simulated";

    /// <summary>Initialises a new <see cref="SimulatedBrokerDataProvider"/>.</summary>
    public SimulatedBrokerDataProvider(
        IOptions<SimulatedBrokerConfiguration> options,
        ILogger<SimulatedBrokerDataProvider> logger)
        : base(logger)
    {
        ArgumentNullException.ThrowIfNull(options);
        _config = options.Value;
    }

    /// <inheritdoc/>
    protected override Task OnConnectAsync(CancellationToken ct)
    {
        _generator = new SimulatedDataGenerator(_config);
        Logger.LogInformation("[Simulated] Generator initialised (BasePrice={P})", _config.BasePrice);
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    protected override Task OnDisconnectAsync()
    {
        _generator = null;
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public override Task<IEnumerable<Candle>> GetHistoricalCandlesAsync(
        Instrument instrument,
        Timeframe tf,
        TimeRange range,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(instrument);
        EnsureGenerator();

        var barSecs  = TimeframeToSeconds(tf);
        var count    = (int)Math.Ceiling(range.Duration.TotalSeconds / barSecs);
        count = Math.Max(1, count);

        var candles = _generator!.GenerateHistoricalCandles(
            instrument.Symbol, tf, count, BrokerType);

        Logger.LogInformation("[Simulated] Generated {Count} historical candles for {Symbol}",
            count, instrument.Symbol);

        return Task.FromResult(candles);
    }

    /// <inheritdoc/>
    public override async IAsyncEnumerable<Tick> StreamTicksAsync(
        Instrument instrument,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(instrument);
        EnsureGenerator();

        Logger.LogInformation("[Simulated] Starting tick stream for {Symbol}", instrument.Symbol);

        await foreach (var tick in _generator!
            .GenerateTicksAsync(instrument.Symbol, BrokerType, ct)
            .ConfigureAwait(false))
        {
            yield return tick;
        }
    }

    /// <inheritdoc/>
    public override async IAsyncEnumerable<MarketDepth> StreamDepthAsync(
        Instrument instrument,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(instrument);
        EnsureGenerator();

        await foreach (var depth in _generator!
            .GenerateDepthAsync(instrument.Symbol, ct)
            .ConfigureAwait(false))
        {
            yield return depth;
        }
    }

    /// <inheritdoc/>
    public override Task<IEnumerable<Instrument>> SearchInstrumentsAsync(
        string query,
        AssetClass? filter = null,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        IEnumerable<Instrument> catalog =
        [
            new() { Symbol = "NQ",     Name = "NASDAQ 100 E-Mini Futures",  AssetClass = AssetClass.Futures, Exchange = "CME",     TickSize = 0.25m,  LotSize = 1m,     Currency = "USD" },
            new() { Symbol = "ES",     Name = "S&P 500 E-Mini Futures",     AssetClass = AssetClass.Futures, Exchange = "CME",     TickSize = 0.25m,  LotSize = 1m,     Currency = "USD" },
            new() { Symbol = "MNQ",    Name = "Micro NASDAQ 100 Futures",   AssetClass = AssetClass.Futures, Exchange = "CME",     TickSize = 0.25m,  LotSize = 1m,     Currency = "USD" },
            new() { Symbol = "AAPL",   Name = "Apple Inc.",                 AssetClass = AssetClass.Equity,  Exchange = "NASDAQ",  TickSize = 0.01m,  LotSize = 1m,     Currency = "USD" },
            new() { Symbol = "BTCUSD", Name = "Bitcoin / USD",              AssetClass = AssetClass.Crypto,  Exchange = "Binance", TickSize = 0.01m,  LotSize = 0.001m, Currency = "USD" },
        ];

        var results = catalog
            .Where(i => i.Symbol.Value.Contains(query, StringComparison.OrdinalIgnoreCase)
                     || i.Name.Contains(query,    StringComparison.OrdinalIgnoreCase))
            .Where(i => filter is null || i.AssetClass == filter);

        return Task.FromResult(results);
    }

    private void EnsureGenerator()
    {
        if (_generator is null)
            throw new InvalidOperationException(
                "SimulatedBrokerDataProvider is not connected. Call ConnectAsync first.");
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
