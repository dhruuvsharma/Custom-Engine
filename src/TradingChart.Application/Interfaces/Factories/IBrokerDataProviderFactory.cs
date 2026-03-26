using TradingChart.Domain.Enums;
using TradingChart.Application.Interfaces.Data;

namespace TradingChart.Application.Interfaces.Factories;

/// <summary>Abstract factory for creating broker data provider instances.</summary>
public interface IBrokerDataProviderFactory
{
    /// <summary>List of broker types this factory can create.</summary>
    IReadOnlyList<BrokerType> SupportedBrokers { get; }

    /// <summary>Creates (or retrieves) a data provider for the specified broker type.</summary>
    /// <exception cref="NotSupportedException">Thrown if the broker type is not supported.</exception>
    IBrokerDataProvider Create(BrokerType brokerType);
}
