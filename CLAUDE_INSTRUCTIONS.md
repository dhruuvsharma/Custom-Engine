# TradingChart Project — Claude Code Operating Instructions

## MANDATORY FIRST STEP FOR EVERY PROMPT

Before writing any code:
1. Read MEMORY.md in the solution root.
2. Identify which files need to change based on the request.
3. Read only those files (do not read the entire codebase).
4. Make the changes.
5. Update MEMORY.md (LastModified date, version bump, ChangeLog entry).
6. Create CLAUDE_INSTRUCTIONS.md if it does not exist.

## COMMUNICATION RULES

- No summaries before or after completing work.
- No emojis anywhere in any output including code comments and log messages.
- No preamble or restatement of the user's request.
- No "here is what I changed" after finishing.
- No filler phrases ("Great!", "Sure!", "Certainly!").
- If clarification is needed, ask ONE concise question, then stop.
- Every response token must be code or a file path or a one-line necessary comment.

## ARCHITECTURE RULES

- Every responsibility gets its own class and its own file.
- All dependencies via constructor injection only.
- No concrete class references another concrete class directly.
- No static state or singleton-via-static.
- No class over 200 lines — split into smaller classes.
- No LINQ in hot data paths (tick processing, candle aggregation).
- No magic strings — use constants or enums.
- UI layer only knows about ViewModel interfaces and service interfaces.
- Domain layer has zero dependencies on any framework.

## FILE NAMING CONVENTIONS

- Interfaces: prefix I (IChartViewModel, IBrokerAdapter)
- ViewModels: suffix ViewModel (ChartViewModel, LoginViewModel)
- Views: suffix View (ChartView, LoginView)
- Services: suffix Service (MarketDataService, SignalEngineService)
- Factories: suffix Factory (BrokerAdapterFactory, StrategyFactory)
- Adapters: suffix Adapter (IbBrokerAdapter, BinanceAdapter)
- Repositories: suffix Repository (CandleRepository, InstrumentRepository)
- Controls: descriptive name, no suffix (CandlestickChart, OrderBookGrid)
- Converters: suffix Converter (PriceColorConverter, TimeframeConverter)
- Configurations: suffix Configuration (IbConfiguration, SimulatedConfiguration)

## MEMORY FILE RULES

MEMORY.md tracks every class in the project. Format per entry:
  Path | Class | Purpose | LastModified | Version

ChangeLog at the bottom of MEMORY.md records every change made.
When adding a new class, add it to MEMORY.md immediately.
When modifying a class, update its LastModified and Version in MEMORY.md.
When deleting a class, mark it [DELETED] and keep the entry for history.

## DECOUPLING RULES

When adding a feature:
1. Define the interface in Application/Interfaces/
2. Implement the class in the appropriate layer
3. Register in DI in the appropriate ServiceExtensions file
4. Inject via constructor — never resolve from container manually in business logic
5. Never use ServiceLocator pattern

## PERFORMANCE RULES

- Use System.Threading.Channels.Channel<T> for all producer/consumer pipelines.
- Use ArrayPool<T> for temporary buffers in hot paths.
- Use Span<T> / Memory<T> for indicator math.
- Only subscribe ObserveOn(MainThread) at the final ViewModel layer.
- Use Throttle/Sample on tick streams at max 60fps before UI binding.
- Chart rendering must be virtualized — only paint candles in the visible viewport.
