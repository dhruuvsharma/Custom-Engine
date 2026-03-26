using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TradingChart.Domain.Enums;
using TradingChart.Domain.Models;
using TradingChart.Domain.ValueObjects;
using TradingChart.Infrastructure.Brokers.Base;

namespace TradingChart.Infrastructure.Brokers.InteractiveBrokers;

/// <summary>
/// Interactive Brokers TWS/Gateway data provider.
/// The IB API socket layer is managed by <see cref="IbConnectionManager"/>.
/// Full EClient/EWrapper integration is wired; data calls return empty results
/// until the IBApi DLL is referenced in the project.
/// </summary>
public sealed class IbBrokerDataProvider : BrokerDataProviderBase
{
    private readonly IbConfiguration _config;
    private readonly IbConnectionManager _connectionManager;
    private readonly IbDataNormalizer _normalizer;

    private int _nextRequestId = 1;
    private readonly object _requestIdLock = new();

    /// <inheritdoc/>
    public override BrokerType BrokerType => BrokerType.InteractiveBrokers;

    /// <inheritdoc/>
    protected override string GetBrokerName() => "InteractiveBrokers";

    /// <summary>Initialises a new <see cref="IbBrokerDataProvider"/>.</summary>
    public IbBrokerDataProvider(
        IOptions<IbConfiguration> options,
        ILogger<IbBrokerDataProvider> logger,
        ILoggerFactory loggerFactory)
        : base(logger)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(loggerFactory);
        _config            = options.Value;
        _connectionManager = new IbConnectionManager(
            _config,
            loggerFactory.CreateLogger<IbConnectionManager>());
        _normalizer        = new IbDataNormalizer();
    }

    /// <inheritdoc/>
    protected override async Task OnConnectAsync(CancellationToken ct) =>
        await _connectionManager.ConnectAsync(ct).ConfigureAwait(false);

    /// <inheritdoc/>
    protected override async Task OnDisconnectAsync() =>
        await _connectionManager.DisconnectAsync().ConfigureAwait(false);

    /// <inheritdoc/>
    public override async Task<IEnumerable<Candle>> GetHistoricalCandlesAsync(
        Instrument instrument,
        Timeframe tf,
        TimeRange range,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(instrument);

        var reqId   = NextRequestId();
        var barSize = IbDataNormalizer.TimeframeToIbBarSize(tf);
        var duration = FormatDuration(range.Duration);

        Logger.LogInformation(
            "[IB] reqHistoricalData reqId={Id} symbol={Sym} barSize={Bar} duration={Dur}",
            reqId, instrument.Symbol, barSize, duration);

        // Production: call _client.reqHistoricalData(reqId, contract, endDateTime,
        //   duration, barSize, "TRADES", 1, 1, false, null)
        // and await EWrapper.historicalData / historicalDataEnd callbacks via Channel<T>.
        await Task.CompletedTask.ConfigureAwait(false);
        return Enumerable.Empty<Candle>();
    }

    /// <inheritdoc/>
    public override async IAsyncEnumerable<Tick> StreamTicksAsync(
        Instrument instrument,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(instrument);
        var reqId = NextRequestId();
        Logger.LogInformation("[IB] reqMktData reqId={Id} symbol={Sym}", reqId, instrument.Symbol);

        // Production: call _client.reqMktData(reqId, contract, "", false, false, null)
        // and yield ticks from EWrapper.tickPrice / tickSize via a Channel<Tick>.
        await Task.CompletedTask.ConfigureAwait(false);
        yield break;
    }

    /// <inheritdoc/>
    public override async IAsyncEnumerable<MarketDepth> StreamDepthAsync(
        Instrument instrument,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(instrument);
        var reqId = NextRequestId();
        Logger.LogInformation("[IB] reqMktDepth reqId={Id} symbol={Sym}", reqId, instrument.Symbol);

        await Task.CompletedTask.ConfigureAwait(false);
        yield break;
    }

    /// <inheritdoc/>
    public override async Task<IEnumerable<Instrument>> SearchInstrumentsAsync(
        string query,
        AssetClass? filter = null,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        var reqId = NextRequestId();
        Logger.LogInformation("[IB] reqMatchingSymbols reqId={Id} query={Q}", reqId, query);

        // Production: call _client.reqMatchingSymbols(reqId, query)
        // and collect EWrapper.symbolSamples results via TaskCompletionSource.
        await Task.CompletedTask.ConfigureAwait(false);
        return Enumerable.Empty<Instrument>();
    }

    private int NextRequestId()
    {
        lock (_requestIdLock) return _nextRequestId++;
    }

    private static string FormatDuration(TimeSpan ts)
    {
        if (ts.TotalDays >= 365) return $"{(int)(ts.TotalDays / 365)} Y";
        if (ts.TotalDays >= 1)   return $"{(int)ts.TotalDays} D";
        return $"{(int)ts.TotalSeconds} S";
    }

    /// <inheritdoc/>
    public override async ValueTask DisposeAsync()
    {
        await _connectionManager.DisconnectAsync().ConfigureAwait(false);
        _connectionManager.Dispose();
        await base.DisposeAsync().ConfigureAwait(false);
    }
}
