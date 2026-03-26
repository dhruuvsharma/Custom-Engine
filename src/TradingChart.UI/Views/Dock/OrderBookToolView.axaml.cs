using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace TradingChart.UI.Views.Dock;

/// <summary>View for the Order Book tool panel.</summary>
public sealed partial class OrderBookToolView : UserControl
{
    /// <summary>Initialises a new <see cref="OrderBookToolView"/>.</summary>
    public OrderBookToolView() => AvaloniaXamlLoader.Load(this);
}
