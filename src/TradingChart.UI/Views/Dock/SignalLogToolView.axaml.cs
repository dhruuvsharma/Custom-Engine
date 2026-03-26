using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace TradingChart.UI.Views.Dock;

/// <summary>View for the Signal Log tool panel.</summary>
public sealed partial class SignalLogToolView : UserControl
{
    /// <summary>Initialises a new <see cref="SignalLogToolView"/>.</summary>
    public SignalLogToolView() => AvaloniaXamlLoader.Load(this);
}
