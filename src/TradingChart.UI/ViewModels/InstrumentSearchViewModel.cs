using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using TradingChart.Application.Services;
using TradingChart.Domain.Enums;
using TradingChart.Domain.Models;
using TradingChart.UI.ViewModels.Base;

namespace TradingChart.UI.ViewModels;

/// <summary>ViewModel for the instrument search panel.</summary>
public sealed partial class InstrumentSearchViewModel : ViewModelBase
{
    private readonly InstrumentService _instrumentService;
    private readonly ILogger<InstrumentSearchViewModel> _logger;

    [ObservableProperty] private string _searchQuery = string.Empty;
    [ObservableProperty] private BrokerType _activeBroker = BrokerType.Simulated;
    [ObservableProperty] private bool _isSearching;
    [ObservableProperty] private Instrument? _selectedInstrument;

    /// <summary>Search results.</summary>
    public ObservableCollection<Instrument> Results { get; } = [];

    /// <summary>Raised when the user selects an instrument.</summary>
    public event EventHandler<Instrument>? InstrumentSelected;

    /// <summary>Initialises a new <see cref="InstrumentSearchViewModel"/>.</summary>
    public InstrumentSearchViewModel(
        InstrumentService instrumentService,
        ILogger<InstrumentSearchViewModel> logger)
    {
        ArgumentNullException.ThrowIfNull(instrumentService);
        ArgumentNullException.ThrowIfNull(logger);
        _instrumentService = instrumentService;
        _logger            = logger;
    }

    /// <summary>Executes an instrument search.</summary>
    [RelayCommand]
    private async Task SearchAsync(CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(SearchQuery)) return;
        IsSearching = true;
        Results.Clear();
        try
        {
            var results = await _instrumentService.SearchAsync(SearchQuery, ActiveBroker, null, ct)
                .ConfigureAwait(false);
            Avalonia.Threading.Dispatcher.UIThread.Post(() =>
            {
                foreach (var i in results) Results.Add(i);
            });
        }
        catch (OperationCanceledException) { }
        catch (Exception ex) { _logger.LogError(ex, "Instrument search failed"); }
        finally { IsSearching = false; }
    }

    /// <summary>Selects an instrument from the results list.</summary>
    [RelayCommand]
    private void SelectInstrument(Instrument instrument)
    {
        ArgumentNullException.ThrowIfNull(instrument);
        SelectedInstrument = instrument;
        InstrumentSelected?.Invoke(this, instrument);
    }
}
