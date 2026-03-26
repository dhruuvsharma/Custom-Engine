using Microsoft.Extensions.DependencyInjection;
using TradingChart.Application.Interfaces.Auth;
using TradingChart.Application.Interfaces.Charting;
using TradingChart.Application.Interfaces.Navigation;
using TradingChart.Application.Interfaces.UI;
using TradingChart.Application.Interfaces.Workspace;
using TradingChart.Application.Services;
using TradingChart.Application.Services.Auth;
using TradingChart.UI.Services.Navigation;
using TradingChart.UI.Services.UI;
using TradingChart.UI.Services.Workspace;
using TradingChart.UI.ViewModels;
using TradingChart.UI.ViewModels.Dock;

namespace TradingChart.UI.DependencyInjection;

/// <summary>Extension methods to register all UI-layer services and ViewModels.</summary>
public static class UiServiceExtensions
{
    /// <summary>Registers all UI services, ViewModels, and supporting infrastructure.</summary>
    public static IServiceCollection AddUiServices(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        // Application services used by UI
        services.AddSingleton<IChartingEngine, ChartingEngineService>();
        services.AddSingleton<CandleBuilderService>();
        services.AddSingleton<InstrumentService>();

        // Auth services
        services.AddSingleton<ICurrentSessionStore, CurrentSessionStore>();
        services.AddSingleton<ISessionService,      SessionService>();
        services.AddSingleton<ILoginService,         LoginService>();

        // Icon resolver
        services.AddSingleton<IIconResolver, IconResolver>();

        // Loading screen (singleton so SplashViewModel and Program share same instance)
        services.AddSingleton<ILoadingScreenService, LoadingScreenService>();

        // Dock layout + tab management
        services.AddSingleton<IDockLayoutService, DockLayoutService>();
        services.AddSingleton<ITabManagerService, TabManagerService>();
        services.AddSingleton<DockFactory>();

        // Workspace
        services.AddSingleton<IWorkspaceService, WorkspaceService>();

        // Window + navigation (IWindowManager registered as singleton; WindowManager needs IServiceProvider)
        services.AddSingleton<IWindowManager>(sp => new WindowManager(sp));
        services.AddSingleton<INavigationService, NavigationService>();

        // ViewModels (transient — new instance per window/panel creation)
        services.AddTransient<SplashViewModel>();
        services.AddTransient<LoginViewModel>();
        services.AddTransient<MainViewModel>();

        // Dock tool ViewModels
        services.AddTransient<ChartDocumentViewModel>();
        services.AddTransient<WatchlistToolViewModel>();
        services.AddTransient<OrderBookViewModel>();
        services.AddTransient<SignalLogViewModel>();
        services.AddTransient<BrokerPanelToolViewModel>();
        services.AddTransient<StrategyTabViewModel>();

        // Legacy ViewModels (kept for compatibility)
        services.AddTransient<BrokerConnectionViewModel>();
        services.AddTransient<ChartViewModel>();
        services.AddTransient<InstrumentSearchViewModel>();
        services.AddTransient<SignalPanelViewModel>();
        services.AddTransient<TimeframeSelectorViewModel>();

        return services;
    }
}
