using Microsoft.Extensions.Logging;
using TradingChart.Application.Interfaces.Data;
using TradingChart.Application.Interfaces.Factories;
using TradingChart.Domain.Enums;
using TradingChart.Domain.Models;

namespace TradingChart.Application.Services;

/// <summary>Application service for instrument search and retrieval.</summary>
public sealed class InstrumentService
{
    private readonly IBrokerDataProviderFactory _factory;
    private readonly ILogger<InstrumentService> _logger;

    /// <summary>Initialises a new <see cref="InstrumentService"/>.</summary>
    public InstrumentService(
        IBrokerDataProviderFactory factory,
        ILogger<InstrumentService> logger)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(logger);
        _factory = factory;
        _logger = logger;
    }

    /// <summary>Searches for instruments across the specified broker.</summary>
    public async Task<IEnumerable<Instrument>> SearchAsync(
        string query,
        BrokerType brokerType,
        AssetClass? filter = null,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        _logger.LogInformation("Instrument search: '{Query}' on {Broker}", query, brokerType);
        var provider = _factory.Create(brokerType);
        return await provider.SearchInstrumentsAsync(query, filter, ct).ConfigureAwait(false);
    }

    /// <summary>Returns a default NQ Futures instrument for quick startup.</summary>
    public static Instrument GetDefaultInstrument() => new()
    {
        Symbol = "NQ",
        Name = "NASDAQ 100 E-Mini Futures",
        AssetClass = AssetClass.Futures,
        Exchange = "CME",
        TickSize = 0.25m,
        LotSize = 1,
        Currency = "USD"
    };
}
