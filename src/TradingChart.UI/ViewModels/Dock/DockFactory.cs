using Dock.Model.Controls;
using Dock.Model.Core;
using Dock.Model.ReactiveUI;
using Dock.Model.ReactiveUI.Controls;

namespace TradingChart.UI.ViewModels.Dock;

/// <summary>
/// Builds and manages the default dock layout for the main window.
/// Creates document area (charts) plus left/right/bottom tool panels.
/// </summary>
public sealed class DockFactory : Factory
{
    private IRootDock? _rootDock;

    /// <summary>Gets the root dock, or null until <see cref="CreateLayout"/> is called.</summary>
    public IRootDock? RootDock => _rootDock;

    /// <inheritdoc/>
    public override IRootDock CreateLayout()
    {
        // --- Documents (center chart area) ---
        var chartDoc = new ChartDocumentViewModel
        {
            Id    = "chart-nq",
            Title = "NQ 1m",
        };

        var strategyDoc = new StrategyTabViewModel
        {
            Id    = "strategy-lab",
            Title = "Strategy Lab",
        };

        var documentsPane = new DocumentDock
        {
            Id               = "documents",
            Title            = "Documents",
            ActiveDockable   = chartDoc,
            VisibleDockables = CreateList<IDockable>(chartDoc, strategyDoc),
            CanCreateDocument = false,
        };

        // --- Left tools ---
        var watchlist = new WatchlistToolViewModel
        {
            Id    = "watchlist",
            Title = "Watchlist",
        };

        var leftPane = new ToolDock
        {
            Id               = "left-tools",
            Title            = "Left Tools",
            ActiveDockable   = watchlist,
            VisibleDockables = CreateList<IDockable>(watchlist),
            Proportion       = 0.15,
            Alignment        = Alignment.Left,
        };

        // --- Right tools ---
        var orderBook = new OrderBookViewModel
        {
            Id    = "orderbook",
            Title = "Order Book",
        };

        var rightPane = new ToolDock
        {
            Id               = "right-tools",
            Title            = "Right Tools",
            ActiveDockable   = orderBook,
            VisibleDockables = CreateList<IDockable>(orderBook),
            Proportion       = 0.16,
            Alignment        = Alignment.Right,
        };

        // --- Bottom tools ---
        var signalLog = new SignalLogViewModel
        {
            Id    = "signal-log",
            Title = "Signal Log",
        };

        var brokerPanel = new BrokerPanelToolViewModel
        {
            Id    = "broker-status",
            Title = "Broker Status",
        };

        var bottomPane = new ToolDock
        {
            Id               = "bottom-tools",
            Title            = "Bottom Tools",
            ActiveDockable   = signalLog,
            VisibleDockables = CreateList<IDockable>(signalLog, brokerPanel),
            Proportion       = 0.2,
            Alignment        = Alignment.Bottom,
        };

        // --- Main vertical split (center column) ---
        var centerColumn = new ProportionalDock
        {
            Id               = "center",
            Orientation      = Orientation.Vertical,
            VisibleDockables = CreateList<IDockable>(documentsPane, bottomPane),
        };

        // --- Main horizontal split ---
        var mainLayout = new ProportionalDock
        {
            Id               = "main-layout",
            Orientation      = Orientation.Horizontal,
            VisibleDockables = CreateList<IDockable>(leftPane, centerColumn, rightPane),
        };

        var root = CreateRootDock();
        root.Id               = "root";
        root.Title            = "Root";
        root.ActiveDockable   = mainLayout;
        root.VisibleDockables = CreateList<IDockable>(mainLayout);
        root.DefaultDockable  = mainLayout;

        _rootDock = root;
        return root;
    }

    /// <inheritdoc/>
    public override void InitLayout(IDockable layout)
    {
        ContextLocator = new Dictionary<string, Func<object?>>
        {
            ["chart-nq"]      = () => new ChartDocumentViewModel   { Id = "chart-nq",      Title = "NQ 1m" },
            ["strategy-lab"]  = () => new StrategyTabViewModel     { Id = "strategy-lab",  Title = "Strategy Lab" },
            ["watchlist"]     = () => new WatchlistToolViewModel   { Id = "watchlist",     Title = "Watchlist" },
            ["orderbook"]     = () => new OrderBookViewModel       { Id = "orderbook",     Title = "Order Book" },
            ["signal-log"]    = () => new SignalLogViewModel       { Id = "signal-log",    Title = "Signal Log" },
            ["broker-status"] = () => new BrokerPanelToolViewModel { Id = "broker-status", Title = "Broker Status" },
        };
        base.InitLayout(layout);
    }
}
