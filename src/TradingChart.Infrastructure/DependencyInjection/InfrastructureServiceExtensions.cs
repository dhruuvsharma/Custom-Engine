using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TradingChart.Application.Interfaces.Auth;
using TradingChart.Application.Interfaces.Data;
using TradingChart.Domain.Enums;
using TradingChart.Infrastructure.Auth;
using TradingChart.Infrastructure.Brokers.InteractiveBrokers;
using TradingChart.Infrastructure.Brokers.Simulated;
using TradingChart.Infrastructure.Persistence;

namespace TradingChart.Infrastructure.DependencyInjection;

/// <summary>Extension methods that register all Infrastructure-layer services.</summary>
public static class InfrastructureServiceExtensions
{
    /// <summary>Registers broker providers, repositories, and infrastructure utilities.</summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        // Broker config
        services.Configure<SimulatedBrokerConfiguration>(
            configuration.GetSection("Brokers:Simulated"));
        services.Configure<IbConfiguration>(
            configuration.GetSection("Brokers:InteractiveBrokers"));

        // Broker providers
        services.AddKeyedSingleton<IBrokerDataProvider, SimulatedBrokerDataProvider>(
            BrokerType.Simulated);
        services.AddKeyedSingleton<IBrokerDataProvider, IbBrokerDataProvider>(
            BrokerType.InteractiveBrokers);

        // Repositories
        services.AddSingleton<ICandleRepository, InMemoryCandleRepository>();

        // LiteDB + user auth
        services.AddSingleton<LiteDbContext>();
        services.AddSingleton<IUserRepository, LiteDbUserRepository>();
        services.AddSingleton<DefaultUserSeeder>();

        return services;
    }

    /// <summary>Seeds the default admin account. Call after the container is built.</summary>
    public static async Task SeedAsync(IServiceProvider sp, CancellationToken ct = default)
    {
        var seeder = sp.GetRequiredService<DefaultUserSeeder>();
        await seeder.SeedAsync(ct).ConfigureAwait(false);
    }
}
