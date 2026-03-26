using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using TradingChart.Application.Interfaces.Data;
using TradingChart.Application.Interfaces.Factories;
using TradingChart.Domain.Enums;
using TradingChart.UI.ViewModels.Base;
using ConnectionState = TradingChart.Domain.Enums.ConnectionState;

namespace TradingChart.UI.ViewModels;

/// <summary>ViewModel for broker selection and connection management.</summary>
public sealed partial class BrokerConnectionViewModel : ViewModelBase
{
    private readonly IBrokerDataProviderFactory _factory;
    private readonly ILogger<BrokerConnectionViewModel> _logger;
    private IBrokerDataProvider? _activeProvider;

    [ObservableProperty] private BrokerType _selectedBroker = BrokerType.Simulated;
    [ObservableProperty] private ConnectionState _connectionState = ConnectionState.Disconnected;
    [ObservableProperty] private string _lastError = string.Empty;
    [ObservableProperty] private bool _isBusy;

    /// <summary>The currently connected (or last connected) broker provider.</summary>
    public IBrokerDataProvider? ActiveProvider => _activeProvider;

    /// <summary>Available broker types to display in UI.</summary>
    public ObservableCollection<BrokerType> AvailableBrokers { get; } =
        [BrokerType.Simulated, BrokerType.InteractiveBrokers];

    /// <summary>Raised when the active provider changes.</summary>
    public event EventHandler<IBrokerDataProvider?>? ProviderChanged;

    /// <summary>Initialises a new <see cref="BrokerConnectionViewModel"/>.</summary>
    public BrokerConnectionViewModel(
        IBrokerDataProviderFactory factory,
        ILogger<BrokerConnectionViewModel> logger)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(logger);
        _factory = factory;
        _logger  = logger;
    }

    /// <summary>Connects to the selected broker.</summary>
    [RelayCommand(CanExecute = nameof(CanConnect))]
    private async Task ConnectAsync()
    {
        IsBusy      = true;
        LastError   = string.Empty;
        try
        {
            _activeProvider = _factory.Create(SelectedBroker);
            _activeProvider.ConnectionStateChanged += OnConnectionStateChanged;
            await _activeProvider.ConnectAsync().ConfigureAwait(false);
            ProviderChanged?.Invoke(this, _activeProvider);
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            _logger.LogError(ex, "Connection failed");
        }
        finally { IsBusy = false; }
    }

    private bool CanConnect() =>
        ConnectionState == ConnectionState.Disconnected && !IsBusy;

    /// <summary>Disconnects from the active broker.</summary>
    [RelayCommand(CanExecute = nameof(CanDisconnect))]
    private async Task DisconnectAsync()
    {
        if (_activeProvider is null) return;
        IsBusy = true;
        try
        {
            await _activeProvider.DisconnectAsync().ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            _logger.LogError(ex, "Disconnect failed");
        }
        finally { IsBusy = false; }
    }

    private bool CanDisconnect() =>
        ConnectionState == ConnectionState.Connected && !IsBusy;

    private void OnConnectionStateChanged(object? sender, ConnectionStateChangedEventArgs e)
    {
        Avalonia.Threading.Dispatcher.UIThread.Post(() =>
        {
            ConnectionState = e.NewState;
            if (e.ErrorMessage is not null)
                LastError = e.ErrorMessage;
            ConnectCommand.NotifyCanExecuteChanged();
            DisconnectCommand.NotifyCanExecuteChanged();
        });
    }

    /// <inheritdoc/>
    protected override void OnDispose()
    {
        if (_activeProvider is not null)
            _activeProvider.ConnectionStateChanged -= OnConnectionStateChanged;
    }
}
