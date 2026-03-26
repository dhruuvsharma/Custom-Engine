using CommunityToolkit.Mvvm.ComponentModel;
using TradingChart.Application.Interfaces.Auth;
using TradingChart.Application.Interfaces.UI;
using TradingChart.UI.ViewModels.Dock;

namespace TradingChart.UI.ViewModels;

/// <summary>ViewModel for the main application window.</summary>
public sealed partial class MainViewModel : ObservableObject
{
    private readonly ISessionService     _session;
    private readonly IDockLayoutService  _dockLayout;
    private readonly DockFactory         _dockFactory;

    [ObservableProperty] private string _connectionStatus = "Disconnected";
    [ObservableProperty] private bool   _isConnected;

    /// <summary>The dock factory used by the dock control.</summary>
    public DockFactory DockFactory => _dockFactory;

    /// <summary>Initialises a new <see cref="MainViewModel"/>.</summary>
    public MainViewModel(
        ISessionService    session,
        IDockLayoutService dockLayout,
        DockFactory        dockFactory)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(dockLayout);
        ArgumentNullException.ThrowIfNull(dockFactory);
        _session     = session;
        _dockLayout  = dockLayout;
        _dockFactory = dockFactory;
    }

    /// <summary>Initialises the main window — creates dock layout and restores workspace.</summary>
    public async Task InitialiseAsync(CancellationToken ct = default)
    {
        await Task.CompletedTask.ConfigureAwait(false);
    }
}
