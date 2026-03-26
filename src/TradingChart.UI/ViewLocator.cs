using System.Reflection;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using TradingChart.UI.ViewModels.Dock;

namespace TradingChart.UI;

/// <summary>Avalonia DataTemplate factory that maps ViewModels to their corresponding Views.</summary>
public sealed class ViewLocator : IDataTemplate
{
    /// <inheritdoc/>
    public Control? Build(object? param)
    {
        if (param is null) return null;

        var vmType   = param.GetType();
        var viewName = vmType.FullName!
            .Replace(".ViewModels.Dock.", ".Views.Dock.")
            .Replace(".ViewModels.", ".Views.")
            .Replace("ViewModel", "View");

        var viewType = Assembly.GetExecutingAssembly().GetType(viewName);
        if (viewType is null)
            return new TextBlock { Text = $"View not found: {viewName}" };

        return (Control?)Activator.CreateInstance(viewType)
               ?? new TextBlock { Text = $"Could not create: {viewName}" };
    }

    /// <inheritdoc/>
    public bool Match(object? data) => data is
        ChartDocumentViewModel  or
        StrategyTabViewModel    or
        WatchlistToolViewModel  or
        OrderBookViewModel      or
        SignalLogViewModel      or
        BrokerPanelToolViewModel;
}
