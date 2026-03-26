using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TradingChart.Application.Interfaces.Data;
using TradingChart.Application.Interfaces.Factories;
using TradingChart.Domain.Enums;

namespace TradingChart.Application.Factories;

/// <summary>
/// Resolves <see cref="IBrokerDataProvider"/> instances from the DI container
/// using keyed service registration.
/// </summary>
public sealed class BrokerDataProviderFactory : IBrokerDataProviderFactory
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<BrokerDataProviderFactory> _logger;
    private static readonly BrokerType[] _supported =
        [BrokerType.InteractiveBrokers, BrokerType.Simulated];

    /// <inheritdoc/>
    public IReadOnlyList<BrokerType> SupportedBrokers => _supported;

    /// <summary>Initialises a new <see cref="BrokerDataProviderFactory"/>.</summary>
    public BrokerDataProviderFactory(
        IServiceProvider serviceProvider,
        ILogger<BrokerDataProviderFactory> logger)
    {
        ArgumentNullException.ThrowIfNull(serviceProvider);
        ArgumentNullException.ThrowIfNull(logger);
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    /// <inheritdoc/>
    public IBrokerDataProvider Create(BrokerType brokerType)
    {
        var provider = _serviceProvider.GetKeyedService<IBrokerDataProvider>(brokerType);
        if (provider is null)
            throw new NotSupportedException(
                $"Broker type '{brokerType}' is not registered. Supported: {string.Join(", ", _supported)}");

        _logger.LogInformation("Resolved data provider for broker: {BrokerType}", brokerType);
        return provider;
    }
}
