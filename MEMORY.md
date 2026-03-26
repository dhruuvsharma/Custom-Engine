# TradingChart — Project Memory File
# DO NOT EDIT MANUALLY. Updated programmatically by Claude after each change.
# Last Full Sync: 2026-03-25

## PROJECT METADATA
Solution      : TradingChart.sln
Framework     : .NET 8
UI Framework  : Avalonia UI 11 + Dock.Avalonia (docking framework)
DI Container  : Microsoft.Extensions.DependencyInjection
Logging       : Serilog
Reactive      : System.Reactive (Rx.NET)
MVVM Toolkit  : CommunityToolkit.Mvvm
Charting      : SkiaSharp (custom controls)
Phase         : 2 (in progress)

## FILE REGISTRY
# Format: FilePath | ClassName | Layer | Purpose | LastModified | Version

[Phase 1 - Domain]
src/TradingChart.Domain/Models/Candle.cs | Candle | Domain | Immutable OHLCV candle record | 2026-03-25 | v1.0
src/TradingChart.Domain/Models/Instrument.cs | Instrument | Domain | Tradeable instrument descriptor | 2026-03-25 | v1.0
src/TradingChart.Domain/Models/Tick.cs | Tick | Domain | Single trade tick | 2026-03-25 | v1.0
src/TradingChart.Domain/Models/MarketDepth.cs | MarketDepth | Domain | Order book snapshot | 2026-03-25 | v1.0
src/TradingChart.Domain/Models/PriceLevel.cs | PriceLevel | Domain | Single price level in order book | 2026-03-25 | v1.0
src/TradingChart.Domain/Models/TradingSignal.cs | TradingSignal | Domain | Generated trading signal | 2026-03-25 | v1.0
src/TradingChart.Domain/Models/VolumeNode.cs | VolumeNode | Domain | Volume at price node | 2026-03-25 | v1.0
src/TradingChart.Domain/Models/VolumeProfile.cs | VolumeProfile | Domain | Volume profile for an instrument | 2026-03-25 | v1.0
src/TradingChart.Domain/Models/DeltaBar.cs | DeltaBar | Domain | Delta (buy-sell) bar data | 2026-03-25 | v1.0
src/TradingChart.Domain/Enums/AssetClass.cs | AssetClass | Domain | Asset class enum | 2026-03-25 | v1.0
src/TradingChart.Domain/Enums/BrokerType.cs | BrokerType | Domain | Broker type enum | 2026-03-25 | v1.0
src/TradingChart.Domain/Enums/ConnectionState.cs | ConnectionState | Domain | Connection state enum | 2026-03-25 | v1.0
src/TradingChart.Domain/Enums/SignalDirection.cs | SignalDirection | Domain | Signal direction enum | 2026-03-25 | v1.0
src/TradingChart.Domain/Enums/Timeframe.cs | Timeframe | Domain | Chart timeframe enum | 2026-03-25 | v1.0
src/TradingChart.Domain/ValueObjects/Price.cs | Price | Domain | Price value object | 2026-03-25 | v1.0
src/TradingChart.Domain/ValueObjects/Symbol.cs | Symbol | Domain | Symbol value object | 2026-03-25 | v1.0
src/TradingChart.Domain/ValueObjects/TimeRange.cs | TimeRange | Domain | Time range value object | 2026-03-25 | v1.0

[Phase 2 - Domain additions]
src/TradingChart.Domain/Models/User.cs | User | Domain | Application user with credentials | 2026-03-25 | v1.0
src/TradingChart.Domain/Models/UserSession.cs | UserSession | Domain | Active user session | 2026-03-25 | v1.0
src/TradingChart.Domain/Enums/UserRole.cs | UserRole | Domain | User role enum | 2026-03-25 | v1.0
src/TradingChart.Domain/Enums/AuthResult.cs | AuthResult | Domain | Authentication result enum | 2026-03-25 | v1.0
src/TradingChart.Domain/Collections/CircularBuffer.cs | CircularBuffer | Domain | Generic O(1) ring buffer | 2026-03-25 | v1.0
src/TradingChart.Domain/Exceptions/TradingChartException.cs | TradingChartException | Domain | Base exception | 2026-03-25 | v1.0
src/TradingChart.Domain/Exceptions/BrokerConnectionException.cs | BrokerConnectionException | Domain | Broker connection exception | 2026-03-25 | v1.0
src/TradingChart.Domain/Exceptions/AuthenticationException.cs | AuthenticationException | Domain | Auth exception | 2026-03-25 | v1.0
src/TradingChart.Domain/Exceptions/WorkspaceException.cs | WorkspaceException | Domain | Workspace exception | 2026-03-25 | v1.0

[Phase 1 - Application]
src/TradingChart.Application/DTOs/CandleDto.cs | CandleDto | Application | Candle data transfer object | 2026-03-25 | v1.0
src/TradingChart.Application/DTOs/SignalDto.cs | SignalDto | Application | Signal data transfer object | 2026-03-25 | v1.0
src/TradingChart.Application/DTOs/TickDto.cs | TickDto | Application | Tick data transfer object | 2026-03-25 | v1.0
src/TradingChart.Application/Factories/BrokerDataProviderFactory.cs | BrokerDataProviderFactory | Application | Creates broker adapters | 2026-03-25 | v1.0
src/TradingChart.Application/Factories/SignalStrategyFactory.cs | SignalStrategyFactory | Application | Creates signal strategies | 2026-03-25 | v1.0
src/TradingChart.Application/Interfaces/Charting/IChartingEngine.cs | IChartingEngine | Application | Chart engine contract | 2026-03-25 | v1.0
src/TradingChart.Application/Interfaces/Charting/IIndicatorRenderer.cs | IIndicatorRenderer | Application | Indicator renderer contract | 2026-03-25 | v1.0
src/TradingChart.Application/Interfaces/Data/IBrokerDataProvider.cs | IBrokerDataProvider | Application | Broker data provider contract | 2026-03-25 | v1.0
src/TradingChart.Application/Interfaces/Data/ICandleRepository.cs | ICandleRepository | Application | Candle repository contract | 2026-03-25 | v1.0
src/TradingChart.Application/Interfaces/Data/IMarketDataAggregator.cs | IMarketDataAggregator | Application | Market data aggregator contract | 2026-03-25 | v1.0
src/TradingChart.Application/Interfaces/Data/ITickStream.cs | ITickStream | Application | Tick stream contract | 2026-03-25 | v1.0
src/TradingChart.Application/Interfaces/Factories/IBrokerDataProviderFactory.cs | IBrokerDataProviderFactory | Application | Broker factory contract | 2026-03-25 | v1.0
src/TradingChart.Application/Interfaces/Factories/ISignalStrategyFactory.cs | ISignalStrategyFactory | Application | Strategy factory contract | 2026-03-25 | v1.0
src/TradingChart.Application/Interfaces/Signals/ISignalEngine.cs | ISignalEngine | Application | Signal engine contract | 2026-03-25 | v1.0
src/TradingChart.Application/Interfaces/Signals/ISignalStrategy.cs | ISignalStrategy | Application | Signal strategy contract | 2026-03-25 | v1.0
src/TradingChart.Application/Services/CandleBuilderService.cs | CandleBuilderService | Application | Builds candles from ticks | 2026-03-25 | v1.0
src/TradingChart.Application/Services/ChartingEngineService.cs | ChartingEngineService | Application | Chart engine implementation | 2026-03-25 | v1.0
src/TradingChart.Application/Services/InstrumentService.cs | InstrumentService | Application | Instrument management service | 2026-03-25 | v1.0
src/TradingChart.Application/Services/MarketDataAggregatorService.cs | MarketDataAggregatorService | Application | Aggregates market data streams | 2026-03-25 | v1.0
src/TradingChart.Application/Services/SignalEngineService.cs | SignalEngineService | Application | Orchestrates signal strategies | 2026-03-25 | v1.0

[Phase 2 - Application additions]
src/TradingChart.Application/Interfaces/Auth/ILoginService.cs | ILoginService | Application | Login service contract | 2026-03-25 | v1.0
src/TradingChart.Application/Interfaces/Auth/ISessionService.cs | ISessionService | Application | Session management contract | 2026-03-25 | v1.0
src/TradingChart.Application/Interfaces/Auth/IUserRepository.cs | IUserRepository | Application | User repository contract | 2026-03-25 | v1.0
src/TradingChart.Application/Interfaces/Auth/ICurrentSessionStore.cs | ICurrentSessionStore | Application | Current session storage contract | 2026-03-25 | v1.0
src/TradingChart.Application/Interfaces/UI/IWindowManager.cs | IWindowManager | Application | Window lifecycle manager contract | 2026-03-25 | v1.0
src/TradingChart.Application/Interfaces/UI/ILoadingScreenService.cs | ILoadingScreenService | Application | Loading screen service contract | 2026-03-25 | v1.0
src/TradingChart.Application/Interfaces/UI/IDockLayoutService.cs | IDockLayoutService | Application | Dock layout persistence contract | 2026-03-25 | v1.0
src/TradingChart.Application/Interfaces/UI/ITabManagerService.cs | ITabManagerService | Application | Chart tab manager contract | 2026-03-25 | v1.0
src/TradingChart.Application/Interfaces/UI/IIconResolver.cs | IIconResolver | Application | Icon resolution contract | 2026-03-25 | v1.0
src/TradingChart.Application/Interfaces/UI/IToastNotificationService.cs | IToastNotificationService | Application | Toast notifications contract | 2026-03-25 | v1.0
src/TradingChart.Application/Interfaces/UI/IScreenshotService.cs | IScreenshotService | Application | Chart screenshot contract | 2026-03-25 | v1.0
src/TradingChart.Application/Interfaces/UI/ILogViewerBuffer.cs | ILogViewerBuffer | Application | Log viewer buffer contract | 2026-03-25 | v1.0
src/TradingChart.Application/Interfaces/Navigation/INavigationService.cs | INavigationService | Application | Navigation service contract | 2026-03-25 | v1.0
src/TradingChart.Application/Interfaces/Factories/IChartDocumentViewModelFactory.cs | IChartDocumentViewModelFactory | Application | Chart document VM factory contract | 2026-03-25 | v1.0
src/TradingChart.Application/Interfaces/Workspace/IWorkspaceService.cs | IWorkspaceService | Application | Workspace save/restore contract | 2026-03-25 | v1.0
src/TradingChart.Application/DTOs/Auth/LoginRequestDto.cs | LoginRequestDto | Application | Login request DTO | 2026-03-25 | v1.0
src/TradingChart.Application/DTOs/Auth/LoginResultDto.cs | LoginResultDto | Application | Login result DTO | 2026-03-25 | v1.0
src/TradingChart.Application/DTOs/Auth/UserSessionDto.cs | UserSessionDto | Application | User session DTO | 2026-03-25 | v1.0
src/TradingChart.Application/DTOs/Workspace/WorkspaceDto.cs | WorkspaceDto | Application | Workspace snapshot DTO | 2026-03-25 | v1.0
src/TradingChart.Application/Services/Auth/LoginService.cs | LoginService | Application | Login authentication service | 2026-03-25 | v1.0
src/TradingChart.Application/Services/Auth/SessionService.cs | SessionService | Application | Session lifecycle service | 2026-03-25 | v1.0
src/TradingChart.Application/Services/Auth/CurrentSessionStore.cs | CurrentSessionStore | Application | In-memory current session holder | 2026-03-25 | v1.0

[Phase 1 - Infrastructure]
src/TradingChart.Infrastructure/Brokers/Base/BrokerDataProviderBase.cs | BrokerDataProviderBase | Infrastructure | Base broker adapter with reconnect | 2026-03-25 | v1.0
src/TradingChart.Infrastructure/Brokers/InteractiveBrokers/IbBrokerDataProvider.cs | IbBrokerDataProvider | Infrastructure | IB broker adapter | 2026-03-25 | v1.0
src/TradingChart.Infrastructure/Brokers/InteractiveBrokers/IbConfiguration.cs | IbConfiguration | Infrastructure | IB connection configuration | 2026-03-25 | v1.0
src/TradingChart.Infrastructure/Brokers/InteractiveBrokers/IbConnectionManager.cs | IbConnectionManager | Infrastructure | IB connection state machine | 2026-03-25 | v1.0
src/TradingChart.Infrastructure/Brokers/InteractiveBrokers/IbDataNormalizer.cs | IbDataNormalizer | Infrastructure | Normalizes IB data to domain types | 2026-03-25 | v1.0
src/TradingChart.Infrastructure/Brokers/Simulated/SimulatedBrokerConfiguration.cs | SimulatedBrokerConfiguration | Infrastructure | Simulated broker config | 2026-03-25 | v1.0
src/TradingChart.Infrastructure/Brokers/Simulated/SimulatedBrokerDataProvider.cs | SimulatedBrokerDataProvider | Infrastructure | Simulated broker data provider | 2026-03-25 | v1.0
src/TradingChart.Infrastructure/Brokers/Simulated/SimulatedDataGenerator.cs | SimulatedDataGenerator | Infrastructure | Generates simulated market data | 2026-03-25 | v1.0
src/TradingChart.Infrastructure/DependencyInjection/InfrastructureServiceExtensions.cs | InfrastructureServiceExtensions | Infrastructure | Infrastructure DI registration | 2026-03-25 | v1.0
src/TradingChart.Infrastructure/Persistence/CsvCandleRepository.cs | CsvCandleRepository | Infrastructure | CSV-backed candle storage | 2026-03-25 | v1.0
src/TradingChart.Infrastructure/Persistence/InMemoryCandleRepository.cs | InMemoryCandleRepository | Infrastructure | In-memory candle storage | 2026-03-25 | v1.0

[Phase 2 - Infrastructure additions]
src/TradingChart.Infrastructure/Auth/LiteDbUserRepository.cs | LiteDbUserRepository | Infrastructure | LiteDB user storage | 2026-03-25 | v1.0
src/TradingChart.Infrastructure/Auth/DefaultUserSeeder.cs | DefaultUserSeeder | Infrastructure | Seeds default admin account | 2026-03-25 | v1.0
src/TradingChart.Infrastructure/Persistence/LiteDbContext.cs | LiteDbContext | Infrastructure | LiteDB database context | 2026-03-25 | v1.0

[Phase 1 - UI]
src/TradingChart.UI/App.axaml | App | UI | Avalonia application root | 2026-03-25 | v1.0
src/TradingChart.UI/App.axaml.cs | App | UI | Application startup logic | 2026-03-25 | v1.0
src/TradingChart.UI/Program.cs | Program | UI | Application entry point | 2026-03-25 | v1.0
src/TradingChart.UI/Controls/CandlestickChart.axaml | CandlestickChart | UI | Custom candlestick chart control | 2026-03-25 | v2.0
src/TradingChart.UI/Controls/CandlestickChart.axaml.cs | CandlestickChart | UI | Candlestick chart rendering | 2026-03-25 | v2.0
src/TradingChart.UI/Controls/VolumeChart.axaml | VolumeChart | UI | Volume histogram control | 2026-03-25 | v1.0
src/TradingChart.UI/Controls/VolumeChart.axaml.cs | VolumeChart | UI | Volume chart rendering | 2026-03-25 | v1.0
src/TradingChart.UI/DependencyInjection/UiServiceExtensions.cs | UiServiceExtensions | UI | UI DI registration | 2026-03-25 | v2.0
src/TradingChart.UI/ViewModels/Base/ViewModelBase.cs | ViewModelBase | UI | Base ViewModel class | 2026-03-25 | v1.0
src/TradingChart.UI/ViewModels/BrokerConnectionViewModel.cs | BrokerConnectionViewModel | UI | Broker connection state VM | 2026-03-25 | v1.0
src/TradingChart.UI/ViewModels/ChartViewModel.cs | ChartViewModel | UI | Chart state VM | 2026-03-25 | v1.0
src/TradingChart.UI/ViewModels/InstrumentSearchViewModel.cs | InstrumentSearchViewModel | UI | Instrument search VM | 2026-03-25 | v1.0
src/TradingChart.UI/ViewModels/MainViewModel.cs | MainViewModel | UI | Main window VM | 2026-03-25 | v2.0
src/TradingChart.UI/ViewModels/SignalPanelViewModel.cs | SignalPanelViewModel | UI | Signal panel VM | 2026-03-25 | v1.0
src/TradingChart.UI/ViewModels/TimeframeSelectorViewModel.cs | TimeframeSelectorViewModel | UI | Timeframe selector VM | 2026-03-25 | v1.0
src/TradingChart.UI/Views/InstrumentSearchView.axaml | InstrumentSearchView | UI | Instrument search panel | 2026-03-25 | v1.0
src/TradingChart.UI/Views/InstrumentSearchView.axaml.cs | InstrumentSearchView | UI | Instrument search code-behind | 2026-03-25 | v1.0
src/TradingChart.UI/Views/MainWindow.axaml | MainWindow | UI | Main application window | 2026-03-25 | v2.0
src/TradingChart.UI/Views/MainWindow.axaml.cs | MainWindow | UI | Main window code-behind | 2026-03-25 | v2.0
src/TradingChart.UI/Views/SignalPanelView.axaml | SignalPanelView | UI | Signal panel view | 2026-03-25 | v1.0
src/TradingChart.UI/Views/SignalPanelView.axaml.cs | SignalPanelView | UI | Signal panel code-behind | 2026-03-25 | v1.0

[Phase 2 - UI additions]
src/TradingChart.UI/Theme/Colors.axaml | Colors | UI | Color resource dictionary | 2026-03-25 | v1.0
src/TradingChart.UI/Theme/Typography.axaml | Typography | UI | Font and text style resources | 2026-03-25 | v1.0
src/TradingChart.UI/Theme/TradingViewTheme.axaml | TradingViewTheme | UI | Global control style overrides | 2026-03-25 | v1.0
src/TradingChart.UI/Theme/ChartStyles.axaml | ChartStyles | UI | Chart-specific styles | 2026-03-25 | v1.0
src/TradingChart.UI/Theme/DockStyles.axaml | DockStyles | UI | Dock panel style overrides | 2026-03-25 | v1.0
src/TradingChart.UI/Theme/Icons.axaml | Icons | UI | Inline SVG path icon resources | 2026-03-25 | v1.0
src/TradingChart.UI/Assets/Icons/DaxAlgoLogo.ico | (asset) | UI | Application icon | 2026-03-25 | v1.0
src/TradingChart.UI/Assets/Icons/DaxAlgoLogo.png | (asset) | UI | Application logo | 2026-03-25 | v1.0
src/TradingChart.UI/Services/UI/IconResolver.cs | IconResolver | UI | Resolves app icon paths | 2026-03-25 | v1.0

## INTERFACE REGISTRY
# Format: InterfaceName | FilePath | Implementations | Purpose

IBrokerDataProvider | src/TradingChart.Application/Interfaces/Data/IBrokerDataProvider.cs | IbBrokerDataProvider, SimulatedBrokerDataProvider | Broker data contract
IMarketDataAggregator | src/TradingChart.Application/Interfaces/Data/IMarketDataAggregator.cs | MarketDataAggregatorService | Market data aggregation
ICandleRepository | src/TradingChart.Application/Interfaces/Data/ICandleRepository.cs | InMemoryCandleRepository, CsvCandleRepository | Candle storage
ISignalEngine | src/TradingChart.Application/Interfaces/Signals/ISignalEngine.cs | SignalEngineService | Signal orchestration
ISignalStrategy | src/TradingChart.Application/Interfaces/Signals/ISignalStrategy.cs | VolumeImbalanceStrategy, DeltaDivergenceStrategy, MomentumSlopeStrategy, SlidingWindowBreakoutStrategy | Signal strategy
IChartingEngine | src/TradingChart.Application/Interfaces/Charting/IChartingEngine.cs | ChartingEngineService | Chart computation
ILoginService | src/TradingChart.Application/Interfaces/Auth/ILoginService.cs | LoginService | Authentication
ISessionService | src/TradingChart.Application/Interfaces/Auth/ISessionService.cs | SessionService | Session management
IUserRepository | src/TradingChart.Application/Interfaces/Auth/IUserRepository.cs | LiteDbUserRepository | User storage
ICurrentSessionStore | src/TradingChart.Application/Interfaces/Auth/ICurrentSessionStore.cs | CurrentSessionStore | Current session holder
IWindowManager | src/TradingChart.Application/Interfaces/UI/IWindowManager.cs | WindowManager | Window lifecycle
ILoadingScreenService | src/TradingChart.Application/Interfaces/UI/ILoadingScreenService.cs | LoadingScreenService | Loading screen
IDockLayoutService | src/TradingChart.Application/Interfaces/UI/IDockLayoutService.cs | DockLayoutService | Dock persistence
ITabManagerService | src/TradingChart.Application/Interfaces/UI/ITabManagerService.cs | TabManagerService | Chart tab management
IIconResolver | src/TradingChart.Application/Interfaces/UI/IIconResolver.cs | IconResolver | Icon resolution
IWorkspaceService | src/TradingChart.Application/Interfaces/Workspace/IWorkspaceService.cs | WorkspaceService | Workspace management
INavigationService | src/TradingChart.Application/Interfaces/Navigation/INavigationService.cs | NavigationService | App navigation
IToastNotificationService | src/TradingChart.Application/Interfaces/UI/IToastNotificationService.cs | ToastNotificationService | Toast notifications
IScreenshotService | src/TradingChart.Application/Interfaces/UI/IScreenshotService.cs | ScreenshotService | Chart screenshots
ILogViewerBuffer | src/TradingChart.Application/Interfaces/UI/ILogViewerBuffer.cs | LogViewerBuffer | Log viewer data
IChartDocumentViewModelFactory | src/TradingChart.Application/Interfaces/Factories/IChartDocumentViewModelFactory.cs | ChartDocumentViewModelFactory | Creates chart document VMs

## CHANGELOG
# Format: [DATE] [VERSION] [FILES CHANGED] — Description

[2026-03-25] [v2.0] [All files] — Phase 2 implementation: UI overhaul, docking, login, splash screen, TradingView theme, workspace management
