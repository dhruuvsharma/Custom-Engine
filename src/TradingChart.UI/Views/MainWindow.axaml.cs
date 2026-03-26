using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Dock.Avalonia.Controls;
using TradingChart.UI.ViewModels;

namespace TradingChart.UI.Views;

/// <summary>Main application window containing the dock layout.</summary>
public sealed partial class MainWindow : Window
{
    /// <summary>Initialises a new <see cref="MainWindow"/>.</summary>
    public MainWindow() => AvaloniaXamlLoader.Load(this);

    /// <inheritdoc/>
    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (DataContext is MainViewModel vm)
        {
            var dockControl = this.FindControl<DockControl>("DockControl");
            if (dockControl is not null)
            {
                dockControl.Factory = vm.DockFactory;
                dockControl.Layout  = vm.DockFactory.CreateLayout();
                vm.DockFactory.InitLayout(dockControl.Layout);
            }
        }
    }
}
