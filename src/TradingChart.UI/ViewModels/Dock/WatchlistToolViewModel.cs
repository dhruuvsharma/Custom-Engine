using Dock.Model.ReactiveUI.Controls;
using ReactiveUI;

namespace TradingChart.UI.ViewModels.Dock;

/// <summary>ViewModel for the Watchlist tool panel.</summary>
public sealed class WatchlistToolViewModel : Tool
{
    private string _filterText = string.Empty;

    /// <summary>Text used to filter the instrument list.</summary>
    public string FilterText
    {
        get => _filterText;
        set => this.RaiseAndSetIfChanged(ref _filterText, value);
    }

    /// <summary>Initialises a new <see cref="WatchlistToolViewModel"/>.</summary>
    public WatchlistToolViewModel() { }
}
