using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace TradingChart.UI.Views.Dock;

/// <summary>View for the Watchlist tool panel.</summary>
public sealed partial class WatchlistToolView : UserControl
{
    /// <summary>Initialises a new <see cref="WatchlistToolView"/>.</summary>
    public WatchlistToolView() => AvaloniaXamlLoader.Load(this);
}
