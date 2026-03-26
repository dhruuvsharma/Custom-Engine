using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace TradingChart.UI.Views.Dock;

/// <summary>View for a chart document tab.</summary>
public sealed partial class ChartDocumentView : UserControl
{
    /// <summary>Initialises a new <see cref="ChartDocumentView"/>.</summary>
    public ChartDocumentView() => AvaloniaXamlLoader.Load(this);
}
