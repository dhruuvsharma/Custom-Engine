using Avalonia;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;
using TradingChart.Application.Factories;
using TradingChart.Application.Interfaces.Data;
using TradingChart.Application.Interfaces.Factories;
using TradingChart.Application.Interfaces.Signals;
using TradingChart.Application.Services;
using TradingChart.Application.Signals.Strategies;
using TradingChart.Infrastructure.DependencyInjection;
using TradingChart.UI;
using TradingChart.UI.DependencyInjection;

// ─── AppData directories ─────────────────────────────────────────────────────
var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
var appDir  = Path.Combine(appData, "TradingChart");
Directory.CreateDirectory(appDir);
Directory.CreateDirectory(Path.Combine(appDir, "Workspaces"));
Directory.CreateDirectory(Path.Combine(appDir, "Logs"));
Directory.CreateDirectory(Path.Combine(appDir, "Sessions"));

// ─── Logging ─────────────────────────────────────────────────────────────────
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console(outputTemplate:
        "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .WriteTo.File(
        Path.Combine(appDir, "Logs", "log-.txt"),
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 7)
    .CreateLogger();

try
{
    Log.Information("TradingChart starting up...");

    // ─── Configuration ───────────────────────────────────────────────────────
    var configuration = new ConfigurationBuilder()
        .SetBasePath(AppContext.BaseDirectory)
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
        .Build();

    // ─── DI Container ────────────────────────────────────────────────────────
    var services = new ServiceCollection();

    services.AddLogging(lb =>
    {
        lb.ClearProviders();
        lb.AddSerilog(Log.Logger, dispose: false);
    });

    services.AddSingleton<IConfiguration>(configuration);

    // Application layer
    services.AddSingleton<IBrokerDataProviderFactory, BrokerDataProviderFactory>();
    services.AddSingleton<ISignalStrategyFactory,     SignalStrategyFactory>();
    services.AddSingleton<IMarketDataAggregator,      MarketDataAggregatorService>();
    services.AddSingleton<ISignalEngine,              SignalEngineService>();

    // Infrastructure layer
    services.AddInfrastructure(configuration);

    // UI layer
    services.AddUiServices();

    var serviceProvider = services.BuildServiceProvider();

    // ─── Seed default user ───────────────────────────────────────────────────
    await InfrastructureServiceExtensions.SeedAsync(serviceProvider).ConfigureAwait(false);

    // ─── Signal strategies ───────────────────────────────────────────────────
    var signalFactory = serviceProvider.GetRequiredService<ISignalStrategyFactory>();
    signalFactory.Register(VolumeImbalanceStrategy.Id,       () => new VolumeImbalanceStrategy());
    signalFactory.Register(DeltaDivergenceStrategy.Id,       () => new DeltaDivergenceStrategy());
    signalFactory.Register(MomentumSlopeStrategy.Id,         () => new MomentumSlopeStrategy());
    signalFactory.Register(SlidingWindowBreakoutStrategy.Id, () => new SlidingWindowBreakoutStrategy());

    // ─── Default broker ──────────────────────────────────────────────────────
    var aggregator = serviceProvider.GetRequiredService<IMarketDataAggregator>();
    if (aggregator is MarketDataAggregatorService svc)
    {
        var defaultBroker = configuration["Brokers:Default"] ?? "Simulated";
        if (Enum.TryParse<TradingChart.Domain.Enums.BrokerType>(defaultBroker, out var brokerType))
            svc.SetProvider(brokerType);
    }

    // ─── Default strategies ──────────────────────────────────────────────────
    var signalEngine      = serviceProvider.GetRequiredService<ISignalEngine>();
    var defaultStrategies = configuration.GetSection("Signals:DefaultStrategies")
        .Get<string[]>() ?? [];
    foreach (var stratId in defaultStrategies)
    {
        try { signalEngine.AddStrategy(stratId); }
        catch (Exception ex) { Log.Warning(ex, "Could not activate default strategy {Id}", stratId); }
    }

    // ─── Launch Avalonia ─────────────────────────────────────────────────────
    App.Services = serviceProvider;

    AppBuilder.Configure<App>()
        .UsePlatformDetect()
        .LogToTrace()
        .StartWithClassicDesktopLifetime(args);
}
catch (Exception ex)
{
    Log.Fatal(ex, "TradingChart terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
