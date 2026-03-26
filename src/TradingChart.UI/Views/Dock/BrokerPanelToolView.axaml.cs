using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace TradingChart.UI.Views.Dock;

/// <summary>View for the Broker Status tool panel.</summary>
public sealed partial class BrokerPanelToolView : UserControl
{
    /// <summary>Initialises a new <see cref="BrokerPanelToolView"/>.</summary>
    public BrokerPanelToolView() => AvaloniaXamlLoader.Load(this);
}
