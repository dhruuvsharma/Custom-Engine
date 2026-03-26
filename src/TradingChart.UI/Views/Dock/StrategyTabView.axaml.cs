using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace TradingChart.UI.Views.Dock;

/// <summary>View for the Strategy Lab placeholder tab.</summary>
public sealed partial class StrategyTabView : UserControl
{
    /// <summary>Initialises a new <see cref="StrategyTabView"/>.</summary>
    public StrategyTabView() => AvaloniaXamlLoader.Load(this);
}
