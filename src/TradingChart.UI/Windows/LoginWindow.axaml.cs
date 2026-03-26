using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Markup.Xaml;

namespace TradingChart.UI.Windows;

/// <summary>Frameless login window with drag support.</summary>
public sealed partial class LoginWindow : Window
{
    /// <summary>Initialises a new <see cref="LoginWindow"/>.</summary>
    public LoginWindow()
    {
        AvaloniaXamlLoader.Load(this);
        PointerPressed += OnPointerPressed;
    }

    private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Position.Y < 60)
            BeginMoveDrag(e);
    }
}
