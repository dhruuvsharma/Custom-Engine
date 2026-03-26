using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace TradingChart.UI.Windows;

/// <summary>Frameless splash window shown during application initialization.</summary>
public sealed partial class SplashWindow : Window
{
    /// <summary>Initialises a new <see cref="SplashWindow"/>.</summary>
    public SplashWindow() => AvaloniaXamlLoader.Load(this);
}
